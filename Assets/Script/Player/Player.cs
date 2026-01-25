using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Action<Player> OnPlayerTurnStarted;

    [Header("References")]
    [SerializeField] HealthBar HealthBar;
    [SerializeField] TeamSettings teamSettings;
    Timer timer;
    PlayerTeamUI playerUI;

    [Header("Transforms")]
    [SerializeField] CharacterController controller;
    [SerializeField] Transform cameraPivot;
    public Transform cameraRoot;

    [Header("Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpHeight = 2f;
    [SerializeField] float mouseSensitivity = 1f;
    [SerializeField] float maxLookAngle = 80f;
    [SerializeField] float minLookAngle = -80f;
    [SerializeField] float maxHealth = 10f;

    [SerializeField] float minShootForce = 5f;
    [SerializeField] float maxShootForce = 20f;
    [SerializeField] float scrollSensitivity = 5f;

    [Header("Multiplayer")]
    [SerializeField] float turnDuration = 10.0f;
    [SerializeField] public int teamId = 0;

    [Header("Inventory")]
    [SerializeField] private bool weaponIsActive = false;

    [Header("Weapon")]
    [SerializeField] public Weapon currentWeapon;

    Vector2 moveInput;
    Vector2 lookInputValue;

    float rotationX = 0f;
    float rotationY = 0f;
    float verticalVelocity;
    float groundedTimer;
    float groundedDuration = 0.1f;
    float currentHealth;
    float turnTimer;
    float scrollValue;

    bool jumpPressed;
    bool firePressed;
    bool hasShotThisTurn;

    public bool CanAct { get; private set; } = false;
    public int TeamId => teamId;
    public bool IsAlive { get; private set; } = true;


    void Awake()
    {
        timer = FindFirstObjectByType<Timer>();
    }
    void Start()
    {
        if (teamSettings != null)
            mouseSensitivity = teamSettings.mouseSensitivity;

        PlayerTeamUI playerUI = FindFirstObjectByType<PlayerTeamUI>();

        currentHealth = maxHealth;
        EndManager.Instance.RegisterPlayer(this);
    }

    void Update()
    {
        if (PauseMenu.GameIsPaused) return;

        if (!CanAct && !hasShotThisTurn) return;

        if (CanAct)
        {
            turnTimer -= Time.deltaTime;
            if (turnTimer <= 0f)
            {
                EndTurn();
                TurnManager.Instance.NextPlayer();
                return;
            }
        }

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
        Vector2 look = lookInputValue;

        rotationY += look.x * mouseSensitivity * Time.deltaTime;
        rotationX -= look.y * mouseSensitivity * Time.deltaTime;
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
        if (hasShotThisTurn) return;
        if (currentWeapon == null) return;

        if (firePressed && !hasShotThisTurn)
        {
            currentWeapon.Shoot();
            hasShotThisTurn = true;
        }
    }



    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log(moveInput);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInputValue = context.ReadValue<Vector2>();
        Debug.Log($"Look {lookInputValue.x}");
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            jumpPressed = true;
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        firePressed = context.ReadValueAsButton();
    }

    public void OnScroll(InputAction.CallbackContext context)
    {
        scrollValue = context.ReadValue<Vector2>().y;
    }


    public void StartTurn()
    {
        OnPlayerTurnStarted?.Invoke(this);
        CanAct = true;
        turnTimer = turnDuration;
        hasShotThisTurn = false;

        moveSpeed = 5f;

        if (currentWeapon != null)
        {
            currentWeapon.SetTrajectoryVisible(true);
        }

        if (timer != null)
        {
            timer.ActivateTimer();
            timer.ShowTimer();
        }
    }

    public void EndTurn()
    {
        CanAct = false;
        if (currentWeapon != null)
        {
            currentWeapon.SetTrajectoryVisible(false);
        }
        moveSpeed = 0f;
    }

    public float GetCurrentHealth()
    {
        if (maxHealth <= 0f) return 0f;
        return currentHealth / maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (HealthBar != null)
        {
            HealthBar.LateUpdate();
        }

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
    }


    public void Die()
    {
        IsAlive = false;

        gameObject.SetActive(false);
        TurnManager.Instance.NextPlayer();
        Debug.Log($"{gameObject.name} has died.");

        EndManager.Instance.OnPlayerDied(this);
    }

    public void UpdateSensitivity(float newSensitivity)
    {
        mouseSensitivity = newSensitivity;
    }

    public void SetTeamSettings(TeamSettings settings)
    {
        teamSettings = settings;
        if (settings != null)
            mouseSensitivity = settings.mouseSensitivity;
    }

    public void OnProjectileHit()
    {
        if (IsInvoking(nameof(EndTurnAfterShot))) return;

        Invoke(nameof(EndTurnAfterShot), 2f);
        Debug.Log("OnProjectileHit appelé - Tour finit dans 2 secondes");
    }

    void EndTurnAfterShot()
    {
        Debug.Log("EndTurnAfterShot - Changement de tour");
        EndTurn();
        TurnManager.Instance.NextPlayer();
    }


}
