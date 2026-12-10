using UnityEngine;
using Unity.Netcode;

// This script was developed with AI assistance from ChatGPT. The initial approach of having an inventory that records the player having a ball on them wiht
// the ability to throw it and pick it up was discussed and refined through testing, with final changes and integration completed by me. Suggestions from
// ChatGPT were reviewed and analysed before considering using the code/parts of the codes in the script.


public class BallInventory : NetworkBehaviour
{
    [Header("Ball Holding")]
    [SerializeField] private Transform ballHoldPoint;

    [Header("Ball Spawning")]
    [SerializeField] private NetworkObject ballPrefab;

    [Header("Pickup")]
    [SerializeField] private float pickupRange = 2f;

    [Header("Throwing")]
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private float throwUpwardForce = 3f;

    [Header("Catching")]
    [SerializeField] private float catchRange = 1.5f;
    [SerializeField] private float minimumCatchSpeed = 0.5f;

    [SerializeField] private TwoBoneArmIK armIK;
    [SerializeField] private Transform rightHandIKTarget;

    private Vector3 originalIKPosition;
    private Quaternion originalIKRotation;
    private Sphere heldBall;
    private Animator animator;
    private AudioSource audioSource;

    [Header("Ball Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip throwSound;

    private void Start()
    {
        if (armIK == null)
            armIK = GetComponent<TwoBoneArmIK>();

        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        if (rightHandIKTarget != null)
        {
            originalIKPosition = rightHandIKTarget.localPosition;
            originalIKRotation = rightHandIKTarget.localRotation;
        }
    }

    private void Update()
    {
        if (IsSpawned && !IsOwner)
            return;

        if (Input.GetKeyDown(KeyCode.E) && heldBall == null)
            TryPickupBall();

        if (Input.GetKeyDown(KeyCode.G) && heldBall != null)
            ThrowBall();

        if (Input.GetKeyDown(KeyCode.Z))
            RequestSpawnBallServerRpc();

        if (Input.GetKey(KeyCode.F) && heldBall == null)
            TryCatchBall();
    }

    private void TryPickupBall()
    {
        Sphere[] spheres =
            FindObjectsByType<Sphere>(FindObjectsSortMode.None);

        Sphere closestBall = null;
        float closestDistance = pickupRange;

        foreach (Sphere sphere in spheres)
        {
            NetworkObject ballObject =
                sphere.GetComponent<NetworkObject>();

            Debug.Log(
                "PICKUP SCAN | Player: " + OwnerClientId +
                " | Ball: " + sphere.name +
                " | IsHeld: " + sphere.isHeld.Value +
                " | Parent: " +
                (sphere.transform.parent != null
                    ? sphere.transform.parent.name
                    : "None")
            );

            if (sphere.isHeld.Value || sphere.isStatic ||
                (ballObject != null &&
                 ballObject.transform.parent != null))
                continue;

            float distance = Vector3.Distance(
                transform.position,
                sphere.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestBall = sphere;
            }
        }

        if (closestBall != null)
        {
            Debug.Log(
                "PICKUP REQUEST | Player: " + OwnerClientId +
                " | Selected ball: " + closestBall.name
            );

            PickupBall(closestBall);
        }
        else
        {
            Debug.Log("PICKUP SCAN | No available ball found.");
        }
    }

    private void TryCatchBall()
    {
        Sphere[] spheres =
            FindObjectsByType<Sphere>(FindObjectsSortMode.None);

        Sphere closestBall = null;
        float closestDistance = catchRange;

        foreach (Sphere sphere in spheres)
        {
            NetworkObject ballObject =
                sphere.GetComponent<NetworkObject>();

            if (sphere.isHeld.Value || sphere.isStatic ||
                (ballObject != null &&
                 ballObject.transform.parent != null))
                continue;

            if (sphere.velocity.magnitude < minimumCatchSpeed)
                continue;

            Vector3 directionToPlayer =
                transform.position - sphere.transform.position;

            if (Vector3.Dot(
                sphere.velocity.normalized,
                directionToPlayer.normalized) <= 0f)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                sphere.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestBall = sphere;
            }
        }

        if (closestBall != null)
        {
            Debug.Log(
                "CATCH REQUEST | Player: " + OwnerClientId +
                " | Selected ball: " + closestBall.name
            );

            PickupBall(closestBall);
        }
    }

    private void PickupBall(Sphere ball)
    {
        NetworkObject ballNetworkObject =
            ball.GetComponent<NetworkObject>();

        if (ballNetworkObject == null)
        {
            Debug.LogError(
                "Cannot pick up ball: missing NetworkObject."
            );
            return;
        }

        PickupBallServerRpc(
            new NetworkObjectReference(ballNetworkObject)
        );
    }

    [ServerRpc]
    private void PickupBallServerRpc(
    NetworkObjectReference ballReference)
    {
        if (!ballReference.TryGet(out NetworkObject ballObject))
        {
            Debug.LogWarning(
                "PICKUP REJECTED | Player: " + OwnerClientId +
                " | Ball reference could not be found."
            );

            RejectPickupClientRpc(new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[] { OwnerClientId }
                }
            });
            return;
        }

        Sphere ball = ballObject.GetComponent<Sphere>();

        Debug.Log(
            "SERVER PICKUP CHECK | Player: " + OwnerClientId +
            " | Ball: " + ballObject.name +
            " | IsHeld: " +
            (ball != null ? ball.isHeld.Value.ToString() : "No Sphere") +
            " | Parent: " +
            (ballObject.transform.parent != null
                ? ballObject.transform.parent.name
                : "None")
        );

        if (ballHoldPoint == null)
        {
            Debug.LogError("BallHoldPoint is not assigned.");

            RejectPickupClientRpc(new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[] { OwnerClientId }
                }
            });
            return;
        }

        if (ball == null || ball.isHeld.Value || ball.isStatic)
        {
            Debug.LogWarning(
                "PICKUP REJECTED | Player: " + OwnerClientId +
                " | Ball: " + ballObject.name +
                " | Reason: Ball is missing, held or static."
            );

            RejectPickupClientRpc(new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[] { OwnerClientId }
                }
            });
            return;
        }

        if (ballObject.transform.parent != null)
        {
            Debug.LogWarning(
                "PICKUP REJECTED | Player: " + OwnerClientId +
                " | Ball: " + ballObject.name +
                " | Reason: Ball already has a parent."
            );

            RejectPickupClientRpc(new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[] { OwnerClientId }
                }
            });
            return;
        }

        if (!ballObject.TrySetParent(NetworkObject, false))
        {
            Debug.LogError(
                "PICKUP FAILED | Could not parent ball to player."
            );

            RejectPickupClientRpc(new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new ulong[] { OwnerClientId }
                }
            });
            return;
        }

        ball.isHeld.Value = true;
        ball.velocity = Vector3.zero;
        heldBall = ball;

        ballObject.transform.position = ballHoldPoint.position;
        ballObject.transform.rotation = ballHoldPoint.rotation;

        Debug.Log(
            "PICKUP ACCEPTED | Player: " + OwnerClientId +
            " | Ball: " + ballObject.name
        );

        ConfirmPickupClientRpc(ballReference);
    }

    [ClientRpc]
    private void ConfirmPickupClientRpc(
        NetworkObjectReference ballReference)
    {
        if (!IsOwner)
            return;
        Debug.Log("CONFIRM PICKUP RECEIVED | Player: " + OwnerClientId);

        if (!ballReference.TryGet(out NetworkObject ballObject))
            return;

        heldBall = ballObject.GetComponent<Sphere>();

        if (heldBall == null)
            return;

        animator.SetBool("HoldingBall", true);

        if (audioSource != null && pickupSound != null)
            audioSource.PlayOneShot(pickupSound);

        if (armIK != null)
            armIK.ikEnabled = true;
    }

    [ClientRpc]
    private void RejectPickupClientRpc(
    ClientRpcParams clientRpcParams = default)
    {
        Debug.Log(
            "REJECT CALLBACK | Player: " + OwnerClientId +
            " | IsOwner: " + IsOwner
        );

        if (!IsOwner)
            return;

        heldBall = null;

        if (animator != null)
            animator.SetBool("HoldingBall", false);

        if (armIK != null)
            armIK.ikEnabled = false;
    }

    public void ReleaseBall()
    {
        if (IsSpawned && !IsOwner)
            return;

        if (armIK != null)
            armIK.ikEnabled = false;

        if (heldBall == null)
            return;

        NetworkObject ballObject =
            heldBall.GetComponent<NetworkObject>();

        if (ballObject != null)
        {
            ReleaseBallServerRpc(
                new NetworkObjectReference(ballObject)
            );
        }

        heldBall = null;
        animator.SetBool("HoldingBall", false);
    }

    [ServerRpc]
    private void ReleaseBallServerRpc(
        NetworkObjectReference ballReference)
    {
        if (!ballReference.TryGet(out NetworkObject ballObject))
            return;

        Sphere ball = ballObject.GetComponent<Sphere>();

        if (ball == null ||
            !ball.isHeld.Value ||
            ballObject.transform.parent != NetworkObject.transform)
            return;

        ballObject.TryRemoveParent(true);

        ball.isHeld.Value = false;

        ball.velocity =
            transform.forward * throwForce +
            Vector3.up * throwUpwardForce;

        heldBall = null;
    }

    public void PlayThrowSound()
    {
        if (audioSource != null && throwSound != null)
            audioSource.PlayOneShot(throwSound);
    }

    private void ThrowBall()
    {
        if (heldBall == null || !heldBall.isHeld.Value)
            return;

        animator.SetTrigger("Throw");
    }

    private void LateUpdate()
    {
        if (!IsSpawned || !IsServer)
            return;

        if (heldBall == null || ballHoldPoint == null)
            return;

        heldBall.transform.position = ballHoldPoint.position;
        heldBall.transform.rotation = ballHoldPoint.rotation;
    }
    [ServerRpc]
    private void RequestSpawnBallServerRpc()
    {
        // Only allow one ball in the entire game.
        Sphere[] existingBalls =
            FindObjectsByType<Sphere>(FindObjectsSortMode.None);

        if (existingBalls.Length > 0)
        {
            Debug.Log("SPAWN REJECTED | A ball already exists.");
            return;
        }

        if (ballPrefab == null)
        {
            Debug.LogError("Ball prefab is not assigned.");
            return;
        }

        GameObject spawnPointObject =
            GameObject.Find("BallSpawnPoint");

        if (spawnPointObject == null)
        {
            Debug.LogError("BallSpawnPoint could not be found.");
            return;
        }

        Transform spawnPoint = spawnPointObject.transform;

        NetworkObject newBall = Instantiate(
            ballPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        newBall.Spawn();
        PhysicsManager physicsManager = FindFirstObjectByType<PhysicsManager>();

        if (physicsManager != null)
            physicsManager.RefreshCollidables();
        Debug.Log("BALL SPAWNED BY PLAYER: " + OwnerClientId);
    }
}
