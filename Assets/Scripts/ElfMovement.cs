using System;
using UnityEngine;

public class ElfMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float turnSpeed = 2f;
    [SerializeField] private float runMultiplier = 2f;
    [SerializeField] private float jumpHeight = 5f;
    [SerializeField] private float gravity = -9.81f;

    private CharacterController controller;
    private Animator animator;
    private float verticalVelocity;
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
            moveDirection -= transform.forward;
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
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        moveDirection.Normalize();

        float currentSpeed = walkSpeed;

        if (isRunning)
        {
            currentSpeed *= runMultiplier;

            horizontal *= 2f;
            vertical *= 2f;
        }

        controller.Move(
            moveDirection *
            currentSpeed *
            Time.deltaTime);

        animator.SetFloat("Horizontal", horizontal);
        animator.SetFloat("Vertical", vertical);
        animator.SetBool("WaitingToCatch", Input.GetKey(KeyCode.F));
        // Jumping
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {
                verticalVelocity = jumpHeight;
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        controller.Move(
            Vector3.up *
            verticalVelocity *
            Time.deltaTime);

        if (moveDirection != Vector3.zero && vertical >= 0f)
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
