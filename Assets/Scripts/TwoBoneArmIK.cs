
using UnityEngine;

// This script was developed with AI assistance from ChatGPT. The code used here was discussed and final changes were completed by me. Suggestions from
// ChatGPT were reviewed and analysed before considering using the code/parts of the codes in the script.

public class TwoBoneArmIK : MonoBehaviour
{
    [Header("Arm Bones")]
    [SerializeField] private Transform upperArm;
    [SerializeField] private Transform forearm;
    [SerializeField] private Transform hand;

    [Header("IK Target")]
    [SerializeField] private Transform target;

    [Header("Elbow Direction")]
    [SerializeField] private Transform elbowHint;
    [Header("IK Control")]
    private Vector3 idleTargetPosition;
    private Quaternion idleTargetRotation;
    public bool ikEnabled = false;
    private float upperArmLength;
    private float forearmLength;

    private void Start()
    {
        if (upperArm == null || forearm == null ||
            hand == null || target == null)
        {
            Debug.LogError("TwoBoneArmIK: Assign all required references.");
            enabled = false;
            return;
        }

        upperArmLength = Vector3.Distance(
            upperArm.position, forearm.position);

        forearmLength = Vector3.Distance(
            forearm.position, hand.position);

        if (upperArmLength < 0.001f || forearmLength < 0.001f)
        {
            Debug.LogError("TwoBoneArmIK: Invalid arm bone lengths.");
            enabled = false;
        }

        idleTargetPosition = target.localPosition;
        idleTargetRotation = target.localRotation;
    }
    
    private void LateUpdate()
    {
        if (!ikEnabled)
            return;

        if (target == null || upperArm == null ||
            forearm == null || hand == null)
            return;

        SolveIK();
    }

    private void SolveIK()
    {
        Vector3 shoulder = upperArm.position;
        Vector3 targetPosition = target.position;

        Vector3 toTarget = targetPosition - shoulder;
        float distance = toTarget.magnitude;

        if (distance < 0.001f)
            return;

        Vector3 direction = toTarget.normalized;

        // Keep the target within the arm's reachable distance.
        float maxReach = upperArmLength + forearmLength - 0.001f;
        float minReach = Mathf.Abs(upperArmLength - forearmLength) + 0.001f;

        distance = Mathf.Clamp(distance, minReach, maxReach);

        // Calculate the elbow position using the cosine rule.
        float along = (
            upperArmLength * upperArmLength +
            distance * distance -
            forearmLength * forearmLength
        ) / (2f * distance);

        float height = Mathf.Sqrt(Mathf.Max(
            0f,
            upperArmLength * upperArmLength - along * along
        ));

        // Establish a stable elbow bend direction relative to the character, regardless of the target direction.
        Vector3 bendDirection = Vector3.ProjectOnPlane(
            transform.right,
            direction
        );

        // Fall back to the elbow hint if the directions are almost parallel.
        if (bendDirection.sqrMagnitude < 0.001f && elbowHint != null)
        {
            bendDirection = Vector3.ProjectOnPlane(
                elbowHint.position - shoulder,
                direction
            );
        }

        if (bendDirection.sqrMagnitude < 0.001f)
            return;

        bendDirection.Normalize();

        Vector3 elbowPosition =
            shoulder +
            direction * along +
            bendDirection * height;

        // Rotate the upper arm towards the calculated elbow.
        Vector3 currentUpperDirection =
            forearm.position - upperArm.position;

        Vector3 desiredUpperDirection =
            elbowPosition - shoulder;

        upperArm.rotation =
            Quaternion.FromToRotation(
                currentUpperDirection, desiredUpperDirection
            ) * upperArm.rotation;

        // Recalculate the forearm direction after moving the upper arm.
        Vector3 currentForearmDirection =
            hand.position - forearm.position;

        Vector3 desiredForearmDirection =
            targetPosition - forearm.position;

        if (currentForearmDirection.sqrMagnitude < 0.001f ||
            desiredForearmDirection.sqrMagnitude < 0.001f)
            return;

        // Rotate the forearm towards the target.
        forearm.rotation =
            Quaternion.FromToRotation(
                currentForearmDirection, desiredForearmDirection
            ) * forearm.rotation;
    }
}
