using UnityEngine;

public class BallInventory : MonoBehaviour
{
    [Header("Ball Holding")]
    [SerializeField] private Transform ballHoldPoint;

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

    [Header("Ball Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private AudioClip throwSound;

    private AudioSource audioSource;
    private void Start()
    {
        if (armIK == null)
            armIK = GetComponent<TwoBoneArmIK>();

        animator = GetComponent<Animator>();

        if (armIK == null)
            armIK = GetComponent<TwoBoneArmIK>();

        if (rightHandIKTarget != null)
        {
            originalIKPosition = rightHandIKTarget.localPosition;
        }
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        // Pick up a stationary ball with E
        if (Input.GetKeyDown(KeyCode.E) && heldBall == null)
        {
            TryPickupBall();
        }

        // Throw the ball with G
        if (Input.GetKeyDown(KeyCode.G) && heldBall != null)
        {
            ThrowBall();
        }

        // Catch an approaching ball while holding F
        if (Input.GetKey(KeyCode.F) && heldBall == null)
        {
            TryCatchBall();
        }
    }

    private void TryPickupBall()
    {
        Sphere[] spheres = FindObjectsByType<Sphere>(
            FindObjectsSortMode.None
        );

        Sphere closestBall = null;
        float closestDistance = pickupRange;

        foreach (Sphere sphere in spheres)
        {
            if (sphere.isHeld || sphere.isStatic)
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
            PickupBall(closestBall);
    }

    private void TryCatchBall()
    {
        Sphere[] spheres = FindObjectsByType<Sphere>(
            FindObjectsSortMode.None
        );

        Sphere closestBall = null;
        float closestDistance = catchRange;

        foreach (Sphere sphere in spheres)
        {
            if (sphere.isHeld || sphere.isStatic)
                continue;

            // Only catch a ball that is moving
            if (sphere.velocity.magnitude < minimumCatchSpeed)
                continue;

            Vector3 directionToPlayer =
                transform.position - sphere.transform.position;

            // Only catch balls travelling towards the player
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
            PickupBall(closestBall);
        }
    }
    public void ReleaseBall()
    {
        // Release control of the arm so the throw animation can play.
        if (armIK != null)
            armIK.ikEnabled = false;

        if (heldBall == null)
            return;

        heldBall.transform.SetParent(null);
        heldBall.isHeld = false;

        Vector3 throwDirection =
            transform.forward * throwForce +
            Vector3.up * throwUpwardForce;

        heldBall.velocity = throwDirection;

        heldBall = null;
        animator.SetBool("HoldingBall", false);
    }
    private void PickupBall(Sphere ball)
    {
        heldBall = ball;

        ball.isHeld = true;
        ball.velocity = Vector3.zero;

        ball.transform.SetParent(ballHoldPoint);
        ball.transform.localPosition = Vector3.zero;
        ball.transform.localRotation = Quaternion.identity;

        if (audioSource != null && pickupSound != null)
            audioSource.PlayOneShot(pickupSound);


        animator.SetBool("HoldingBall", true);
        if (armIK != null)
            armIK.ikEnabled = true;
    }
    public void PlayThrowSound()
    {
        if (audioSource != null && throwSound != null)
            audioSource.PlayOneShot(throwSound);
    }
    private void ThrowBall()
    {
        animator.SetTrigger("Throw");
    }
}
