using UnityEngine;
using System.Collections;

public class FighterController : MonoBehaviour
{
    // === Control Type ===
    public enum ControlType { Player, AI }
    public ControlType currentControlType = ControlType.Player;

    // === Movement Settings ===
    public float moveSpeed = 5f;
    public float rotationSpeed = 500f;
    public Transform opponent; // Link to the other character
    public float minDistanceToRotate = 1.5f;

    // === Jump/Crouch Settings ===
    [Header("Jump/Crouch Settings")]
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public float crouchHeight = 0.9f;
    public float originalHeight = 1.8f;
    public float crouchSpeedMultiplier = 0.5f;

    // === AI Settings ===
    [Header("AI Settings (If ControlType is AI)")]
    public float attackRange = 2.0f;
    public float attackInterval = 2.5f;
    private float timeSinceLastAttack = 0f;

    // === Private Components/State ===
    private CharacterController controller;
    private Animator animator;
    private Vector3 moveDirection = Vector3.zero; // Stores X/Z movement and Y (gravity/jump)
    private bool isCrouching = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller != null)
        {
            originalHeight = controller.height;
        }
        else
        {
            Debug.LogError(gameObject.name + " requires a CharacterController component!");
            enabled = false;
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError(gameObject.name + " requires an Animator component!");
            enabled = false;
        }

        // Set control type based on the inspector setting (optional, can be done via Inspector)
        // if (gameObject.CompareTag("Player")) { currentControlType = ControlType.Player; }
        // else if (gameObject.CompareTag("Enemy")) { currentControlType = ControlType.AI; }
    }

    void Update()
    {
        if (opponent == null) return;

        // --- 1. AI Time Tracking ---
        if (currentControlType == ControlType.AI)
        {
            timeSinceLastAttack += Time.deltaTime;
        }

        // --- 2. Control Handling ---
        if (currentControlType == ControlType.Player)
        {
            HandlePlayerMovement();
            HandlePlayerInput();
        }
        else // AI
        {
            RotateTowardsOpponent(); // AI always faces opponent
            HandleAIMovement();
        }

        // --- 3. Vertical Physics (Gravity and Movement) ---
        ApplyGravityAndMovement();

        // --- 4. Animation (Speed Parameter) ---
        UpdateAnimationSpeed();
    }

    // =================================================================
    // CORE PHYSICS & MOVEMENT METHODS
    // =================================================================

    void ApplyGravityAndMovement()
    {
        // 1. Separate Y (Vertical) from X/Z (Horizontal)
        Vector3 horizontalVelocity = new Vector3(moveDirection.x, 0, moveDirection.z);
        float verticalVelocity = moveDirection.y;

        // 2. If grounded, aggressively reset vertical velocity 
        //    and apply a small downward push to guarantee isGrounded = true
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
            {
                verticalVelocity = -2f; // Fixed downward force for stability
            }
        }
        
        // 3. Apply gravity continuously
        verticalVelocity -= gravity * Time.deltaTime;

        // 4. Recombine and apply movement
        moveDirection = horizontalVelocity;
        moveDirection.y = verticalVelocity;

        controller.Move(moveDirection * Time.deltaTime);
    }

    void RotateTowardsOpponent()
    {
        Vector3 directionToOpponent = opponent.position - transform.position;
        directionToOpponent.y = 0;

        float distance = directionToOpponent.magnitude;

        if (distance > minDistanceToRotate)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToOpponent);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    // =================================================================
    // PLAYER INPUT & COMBAT METHODS
    // =================================================================

    void HandlePlayerMovement()
    {
        // Standard WASD/Arrow input for free movement
        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");
        
        // Use a vector to represent direction and normalize it
        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // --- Crouch Logic (Toggle) ---
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching; 
            controller.height = isCrouching ? crouchHeight : originalHeight;
            animator.SetBool("IsCrouching", isCrouching);
        }

        // --- Horizontal Movement and Rotation ---
        if (inputDirection.magnitude >= 0.1f)
        {
            // Rotation: Face the direction of input
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

            // Movement: Move in the forward direction
            Vector3 moveVector = transform.forward * moveSpeed;
            if (isCrouching) moveVector *= crouchSpeedMultiplier;

            // Preserve Y (gravity/jump) while updating horizontal movement
            moveDirection = new Vector3(moveVector.x, moveDirection.y, moveVector.z);
        }
        else
        {
            // If no horizontal input, stop horizontal movement but preserve Y
            moveDirection = new Vector3(0f, moveDirection.y, 0f); 
        }

        // --- Jump Logic ---
        if (controller.isGrounded)
        {
            if (Input.GetKeyDown(KeyCode.Space) && !isCrouching)
            {
                moveDirection.y = jumpSpeed;
                animator.SetTrigger("Jump");
            }
        }
    }

    void HandlePlayerInput()
    {
        // Only allow attacks if grounded
        if (!controller.isGrounded) return;

        // 1. Light Attack - Left Click (Attack Trigger)
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
            ActivateWeaponQuickFix(0.5f); 
        }

        // 2. Kick Attack - Right Click (Kick Trigger)
        if (Input.GetMouseButtonDown(1))
        {
            animator.SetTrigger("Kick");
            ActivateWeaponQuickFix(0.4f);
        }

        // 3. Heavy Attack - E Key (HeavyAttack Trigger)
        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.SetTrigger("HeavyAttack");
            ActivateWeaponQuickFix(0.7f);
        }
    }

    // =================================================================
    // AI LOGIC METHODS
    // =================================================================

    void HandleAIMovement()
    {
        Vector3 directionToOpponent = opponent.position - transform.position;
        directionToOpponent.y = 0;
        float distance = directionToOpponent.magnitude;

        // 1. Attack Decision (Highest Priority)
        if (distance <= attackRange && timeSinceLastAttack >= attackInterval)
        {
            animator.SetTrigger("Attack");
            timeSinceLastAttack = 0f;
            ActivateWeaponQuickFix(0.5f);
        }
        // 2. Movement Decision (If not attacking)
        else if (distance > attackRange * 0.9f)
        {
            // Move toward opponent
            Vector3 moveDirectionAI = transform.forward;
            moveDirection = new Vector3(moveDirectionAI.x * moveSpeed, moveDirection.y, moveDirectionAI.z * moveSpeed);
            animator.SetFloat("Speed", 1.0f);
        }
        else // Stop when already within attack range
        {
            moveDirection = new Vector3(0f, moveDirection.y, 0f);
            animator.SetFloat("Speed", 0f);
        }
    }

    // =================================================================
    // HELPER & ANIMATION METHODS
    // =================================================================

    void UpdateAnimationSpeed()
    {
        // Calculate speed for animation blending
        // We only care about horizontal speed for the animator's "Speed" float
        float targetSpeed = new Vector3(moveDirection.x, 0, moveDirection.z).magnitude / moveSpeed;

        // Apply speed reduction for crouching in the animator
        if (isCrouching) targetSpeed *= 0.5f;

        animator.SetFloat("Speed", targetSpeed);
    }

    // QUICK FIX: Activates the weapon hitbox for a set duration
    void ActivateWeaponQuickFix(float duration)
    {
        // Cancel any pending 'DisableWeapon' calls before starting a new one
        CancelInvoke("DisableWeapon"); 
        
        WeaponHitbox weapon = GetComponentInChildren<WeaponHitbox>();
        if (weapon != null)
        {
            weapon.SetDamageActive(true);
            Invoke("DisableWeapon", duration); 
        }
    }

    // Disables the weapon hitbox (Called by Invoke)
    void DisableWeapon()
    {
        WeaponHitbox weapon = GetComponentInChildren<WeaponHitbox>();
        if (weapon != null)
        {
            weapon.SetDamageActive(false);
        }
    }
}