using System;
using PurrNet;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : NetworkBehaviour
{
    // Initialize variables for movement, look, and references to other components


    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float jumpForce = 1f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundCheckDistance = 0.2f;

    [Header("Air Boost")]
    [SerializeField] private float boostUpForce = 6f;
    [SerializeField] private float boostDirForce = 8f;
    [SerializeField] private int maxAirBoosts = 1;

    private int airBoostsUsed;

    [Header("Look Settings")]
    [SerializeField] Slider mouseSensitivityScroll;
    [SerializeField] private float lookSensitivity = 0.3f;
    [SerializeField] private float maxLookAngle = 80f;

    [Header("References")]
    [SerializeField] private Transform cameraHolder;

    [SerializeField] private Player player;
    [SerializeField] private NetworkAnimator animator;
    [SerializeField] private UnityEngine.InputSystem.PlayerInput playerInput;
    
    private CharacterController characterController;

    // persist velocity across frames
    private Vector3 velocity;

    protected override void OnSpawned()
    {
        base.OnSpawned();
        characterController = GetComponent<CharacterController>();
        ApplyOwnership();
    }

    private bool cursorCaptured;

    public void CaptureCursor()
    {
        if (!isOwner) return;
        cursorCaptured = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReleaseCursor()
    {
        if (!cursorCaptured) return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDisable()
    {
        ReleaseCursor();
    }

    private void ApplyOwnership()
    {
        Debug.Log($"[{name}] ApplyOwnership isOwner={isOwner} owner={owner} localPlayer={localPlayer} isServer={isServer} isClient={isClient}", this);
        enabled = isOwner;
        if (playerInput)
        {
            playerInput.enabled = isOwner;
            playerInput.camera = CameraController.Main.Camera;
        }
        if (isOwner)
        {
            CaptureCursor();
            CameraController.Main.Follow(cameraHolder);
        }
    }

    private void Update()
    {
        if (!isOwner) return;
        HandleMovement();
        HandleRotation();
    }

    // whether jump was requested
    // should be reset to false after using
    private bool jumpPressed;

    public void OnJump()
    {
        jumpPressed = true;
    }
    // move input from PlayerInput
    private Vector2 moveInput;

    public void OnMovement(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private float airControl = 1f;

    private void HandleMovement()
    {
        bool isGrounded = IsGrounded();

        // if it's grounded and existing y velocity is greater than zero
        // reset to -2f
        // -2f is more stable than 0f
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector3 inputVelocity = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 desiredVelocity = inputVelocity * moveSpeed;

        if (isGrounded)
        {
            velocity.x = desiredVelocity.x;
            velocity.z = desiredVelocity.z;
            airBoostsUsed = 0;
        }
        else if (airControl > 0f)
        {
            Vector3 horizontal = new(velocity.x, 0f, velocity.z);
            // try to move from current position to desired position
            // percent of distance moved is from airControl * moveSpeed * time since last frame (Time.deltaTime)
            horizontal = Vector3.MoveTowards(horizontal, desiredVelocity, airControl * (moveSpeed+5f) * Time.deltaTime);
            velocity.x = horizontal.x;
            velocity.z = horizontal.z;
        }

        if (jumpPressed)
        {
            if (isGrounded)
            {
                animator.SetTrigger("Jump");
                velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            } else if (airBoostsUsed < maxAirBoosts)
            {
                airBoostsUsed++;
                animator.SetTrigger("Jump");
                velocity.y = boostUpForce;
                

                velocity.x += inputVelocity.x * boostDirForce;
                velocity.z += inputVelocity.z * boostDirForce;
            }
        }

        jumpPressed = false; // reset jump

        // apply gravity
        velocity.y += gravity * Time.deltaTime;

        // apply final calculated velocity
        characterController.Move(velocity * Time.deltaTime);

        animator.SetFloat("Forward", moveInput.y);
        animator.SetFloat("Sideways", moveInput.x);
    }
    private bool isAirborne =  false; //I seriously don't understand how to make this work at all. I don't even know how to check whether or not we are grounded!


    private Vector2 lookDirection;
    private float verticalRotation = 0f;

    public void OnLook(InputValue value)
    {
        lookDirection = value.Get<Vector2>();
    }

    private void HandleRotation()
    {
        float mouseX = lookDirection.x * lookSensitivity;
        float mouseY = lookDirection.y * lookSensitivity;

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);
        cameraHolder.transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        
        // make sure body exists
        if (body == null || body.isKinematic) { return; }

        // if the character is falling into the body at less than -0.3 then skip
        if (hit.moveDirection.y < -0.3) { return; }

        var pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        
        // todo: make push force dynamic based on mass and speed
        body.linearVelocity = pushDir * 2.0f;

        // todo: apply force back on character
    }

    private bool IsGrounded()
    {
        // THIS CODE IS FAULTY
        animator.SetTrigger("Land");
        // What this code currently does is makes the trigger "Land" fire every frame.
        return Physics.Raycast(transform.position + Vector3.up * 0.03f, Vector3.down, groundCheckDistance);
    }

    public void ApplyMouseSensitivity()
    {
        lookSensitivity =  mouseSensitivityScroll.value;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position + Vector3.up * 0.03f, Vector3.down * groundCheckDistance);
    }
#endif
}
