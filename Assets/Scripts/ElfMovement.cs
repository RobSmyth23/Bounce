using System;
using UnityEngine;
using Unity.Netcode;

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
    private float jumpBufferTimer;
    private bool isMoving;
    private float coyoteTimer;
    [Header("Footstep Audio")]
    [SerializeField] private AudioClip footstepSound1;
    [SerializeField] private AudioClip footstepSound2;
    private AudioSource audioSource;
    private int nextFootstep = 0;

    [SerializeField] private float jumpBufferTime = 0.15f;
    [SerializeField] private float coyoteTime = 0.12f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

    }

    // Update is called once per frame
    private void Update()
    {
        if (TryGetComponent<NetworkObject>(out var networkObject) && networkObject.IsSpawned && !networkObject.IsOwner)
        {
            return;
        }

        Vector3 moveDirection = Vector3.zero;

        float horizontal = 0f;
        float vertical = 0f;


        if (Input.GetKey(KeyCode.W))
        {
            moveDirection += transform.forward;
            vertical = 1f;
        }

        if (Input.GetKey(KeyCode.S))
        {
            moveDirection -= transform.forward;
            vertical = -1f;
        }

        if (Input.GetKey(KeyCode.A))
        {
            moveDirection -= transform.right;
            horizontal = -1f;
        }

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

        isMoving = Mathf.Abs(horizontal) > 0.01f || Mathf.Abs(vertical) > 0.01f;

        // Remember a jump press briefly.
        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        // Check grounded state.
        if (controller.isGrounded)
        {
            coyoteTimer = coyoteTime;

            if (verticalVelocity < 0f)
                verticalVelocity = -2f;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        // Jump if grounded or recently grounded.
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            verticalVelocity = jumpHeight;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // Combine horizontal and vertical movement.
        Vector3 movement =
            moveDirection * currentSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        animator.SetFloat("Horizontal", horizontal);
        animator.SetFloat("Vertical", vertical);
        animator.SetBool("WaitingToCatch", Input.GetKey(KeyCode.F));

        if (moveDirection != Vector3.zero && vertical >= 0f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }
    }
    public void PlayFootstep()
    {
       // Debug.Log("Footstep event fired. isMoving = " + isMoving);

        if (!isMoving || audioSource == null)
            return;

        AudioClip clip = nextFootstep == 0 ? footstepSound1 : footstepSound2;

        if (clip != null)
        {
        //    Debug.Log("Playing footstep: " + clip.name);
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("Footstep clip is missing!");
        }

        nextFootstep = 1 - nextFootstep;
    }
}