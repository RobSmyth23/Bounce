using System;
using UnityEngine;

public class ElfMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float turnSpeed = 2f;

    private CharacterController controller;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
    }

    // Update is called once per frame
    private void Update()
    {
        Vector3 moveDirection = Vector3.zero;

        float horizontal = 0f;
        float vertical = 0f;

        // Forward
        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += transform.forward;
            vertical = 1f;
        }

        // Backward
        if (Input.GetKey(KeyCode.S))
        {
            moveDirection += transform.forward;
            vertical = -1f;
        }

        // Left
        if (Input.GetKey(KeyCode.A))
        {
            moveDirection -= transform.right;
            horizontal = -1f;
        }

        // Right
        if (Input.GetKey(KeyCode.D))
        {
            moveDirection += transform.right;
            horizontal = 1f;
        }

        moveDirection.Normalize();

        controller.Move(
            moveDirection *
            walkSpeed *
            Time.deltaTime);

        animator.SetFloat("Horizontal", horizontal);
        animator.SetFloat("Vertical", vertical);

        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    turnSpeed * Time.deltaTime);
        }
    }
}
