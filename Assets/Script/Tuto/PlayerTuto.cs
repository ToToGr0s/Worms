using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTuto : MonoBehaviour
{ 

    [Header("Transforms")]
    [SerializeField] CharacterController controller;
    [SerializeField] Transform cameraPivot;
    public Transform cameraRoot;

    [Header("Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpHeight = 2f;
    public float mouseSensitivity = 1f;
    [SerializeField] float maxLookAngle = 80f;
    [SerializeField] float minLookAngle = -80f;

    [SerializeField] float minShootForce = 5f;
    [SerializeField] float maxShootForce = 20f;
    [SerializeField] float scrollSensitivity = 5f;

    [Header("Weapon")]
    [SerializeField] public Weapon_Tuto currentWeapon;


    Vector2 moveInput;
    Vector2 lookInputValue;

    float rotationX = 0f;
    float rotationY = 0f;
    float verticalVelocity;
    float groundedTimer;
    float groundedDuration = 0.1f;

    float scrollValue;

    bool jumpPressed;
    bool firePressed;

    public bool CanAct { get; private set; } = false;
    public bool IsAlive { get; private set; } = true;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        CanAct = true;
        

    }

    void Update()
    {
        
        HandleJump();
        HandleMovement();
        HandleLook();
        HandleScrollShootForce();
        HandleShoot();

        if (currentWeapon != null)
        {   
            currentWeapon.UpdateTrajectory();
        }



    }

    void HandleMovement()
    {
        Vector2 input = moveInput;
        Vector3 camForward = cameraRoot.forward;
        Vector3 camRight = cameraRoot.right;

        if (input.sqrMagnitude < 0.1f) return;

        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * input.y + camRight * input.x;

        controller.Move(moveDir * moveSpeed * Time.deltaTime);

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, mouseSensitivity * Time.deltaTime);
    }

     void HandleLook()
    {
        Vector2 look = lookInputValue * mouseSensitivity;  

        rotationY += look.x * Time.deltaTime;
        rotationX -= look.y * Time.deltaTime;
        rotationX = Mathf.Clamp(rotationX, minLookAngle, maxLookAngle);  

        transform.rotation = Quaternion.Euler(0, rotationY, 0);
        cameraPivot.localRotation = Quaternion.Euler(rotationX, 0, 0);
    }

    void HandleJump()
    {
        if (controller.isGrounded)
        {
            groundedTimer = groundedDuration;

            if (verticalVelocity < 0f)
                verticalVelocity = -2f;
        }
        else
        {
            groundedTimer -= Time.deltaTime;
        }

        if (groundedTimer > 0f && jumpPressed)
        {
            verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);
            jumpPressed = false;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 verticalMove = Vector3.up * verticalVelocity * Time.deltaTime;
        controller.Move(verticalMove);
    }

    void HandleScrollShootForce()
    {
        float delta = scrollValue;

        if (Mathf.Abs(delta) < 0.001f) return;
        if (currentWeapon == null) return;

        currentWeapon.AdjustForce(delta * scrollSensitivity);
    }

    void HandleShoot()
    {
        if (firePressed && currentWeapon != null)
        {
            currentWeapon.Shoot();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log("Move Input: " + moveInput);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInputValue = context.ReadValue<Vector2>();
        Debug.Log($"Look {lookInputValue}");
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            jumpPressed = true;
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (currentWeapon != null)
                currentWeapon.Shoot();
        }
    }


    public void OnScroll(InputAction.CallbackContext context)
    {
        scrollValue = context.ReadValue<Vector2>().y;
    }
}