
using UnityEngine;

// This script was developed with AI assistance from ChatGPT. The code used here was discussed and final changes were completed by me. Suggestions from
// ChatGPT were reviewed and analysed before considering using the code/parts of the codes in the script.

public class RightHandIK : MonoBehaviour
{
    [Header("Right Hand IK")]
    [SerializeField] private Transform rightHandTarget;

    [Range(0f, 1f)]
    [SerializeField] private float positionWeight = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float rotationWeight = 1f;

    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnAnimatorIK(int layerIndex)
    {
        // Apply IK only on the UpperBody layer.
        if (layerIndex != 1 || rightHandTarget == null)
            return;

        animator.SetIKPositionWeight(
            AvatarIKGoal.RightHand, positionWeight);

        animator.SetIKRotationWeight(
            AvatarIKGoal.RightHand, rotationWeight);

        animator.SetIKPosition(
            AvatarIKGoal.RightHand,
            rightHandTarget.position);

        animator.SetIKRotation(
            AvatarIKGoal.RightHand,
            rightHandTarget.rotation);
    }
}
