using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Tilemaps;
public class Tung_Tung_Sahur_Action : MonoBehaviour
{
    #region Player State
    private enum State { Base, Sprint, Jump, Crouch, Attack, Blocking }
    State currentState = State.Base;
    #endregion
    [Header("Dependencies ")]
    [Space(10)]
    [SerializeField] CharacterController controller;
    [SerializeField] Animator animator;
    [SerializeField] Tung_Tung_Sahur_Movement playerMovement;
    [Header("Constraints")]
    [Space(10)]
    [SerializeField] bool canWalk = true;
    [SerializeField] bool canSprint = true;
    [SerializeField] bool canJump = true;
    [SerializeField] bool canCrouch = true;
    [SerializeField] bool canCrawl = true;
    [SerializeField] bool canAttack = true;

    [Header("Input Attributes ")]
    [Space(10)]
    [SerializeField] float walkingSpeed = 2f;
    [SerializeField] float sprintSpeed = 2f;
    [SerializeField] float crouchSpeed = 6f;
    [SerializeField] float crawlingSpeed = 2f;
    [SerializeField] float jumpHeight = 1.5f;
    [SerializeField] float gravity = -9.81f;
    private bool isCrouch = false;
    private bool isCrawling = false;
    InputSystem_Actions actions;
    Vector2 moveInput;
    Vector3 velocity;
    private bool isGround = false;
    private bool isSprint = false;

    private void Awake()
    {
        actions = new InputSystem_Actions();
    }

    #region Player Input Actions
    void OnEnable()
    {
        actions.Player.Move.performed += OnMovePerformed;
        actions.Player.Move.canceled += OnMoveCanceled;
        actions.Player.Jump.performed += OnJumpPerformed;
        actions.Player.Sprint.started += OnSprintStart;
        actions.Player.Sprint.canceled += OnSprintEnd;
        actions.Player.Attack.performed += OnAttackPerformed;
        actions.Player.Crouch.performed += OnCrouchPerformed;
        actions.Player.Crouch.canceled += OnCrouchCanceled;
        actions.Player.Blocking.performed += OnBlockingPerformed;
        actions.Player.Blocking.canceled += OnBlockingCanceled;
        actions.Player.HeavyAttack.performed += OnHeavyAttackPerformed;
        actions.Enable();
    }
    void OnDisable()
    {
        actions.Player.Move.performed -= OnMovePerformed;
        actions.Player.Move.canceled -= OnMoveCanceled;
        actions.Player.Jump.performed -= OnJumpPerformed;
        actions.Player.Sprint.started -= OnSprintStart;
        actions.Player.Sprint.canceled -= OnSprintEnd;
        actions.Player.Attack.performed -= OnAttackPerformed;
        actions.Player.Crouch.performed -= OnCrouchPerformed;
        actions.Player.Crouch.canceled -= OnCrouchCanceled;
        actions.Player.Blocking.performed -= OnBlockingPerformed;
        actions.Player.Blocking.canceled -= OnBlockingCanceled;
        actions.Player.HeavyAttack.performed -= OnHeavyAttackPerformed;
        actions.Disable();
    }
    private void OnMovePerformed(InputAction.CallbackContext ctx) {
        if (canWalk)
        {
            moveInput = ctx.ReadValue<Vector2>();
        }
    }
    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        if (canWalk)
        {
            moveInput = Vector2.zero;
        }

    }
    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        Jump();
    }
    private void OnSprintStart(InputAction.CallbackContext ctx)
    {
        if (canSprint)
        {
            isSprint = true;
            sprintStart();
        }
    }
    private void OnSprintEnd(InputAction.CallbackContext ctx)
    {
        if (canSprint)
        {
            animator.SetBool("isSprinting", false);
            isSprint = false;
            sprintEnd();
        }
    }
    private void OnAttackPerformed(InputAction.CallbackContext ctx)
    {
        if(canAttack) handleAttackState();
    }
    private void OnHeavyAttackPerformed(InputAction.CallbackContext ctx)
    {
        if (currentState != State.Jump && !isCrawling && canAttack)
        {

            currentState = State.Attack;
            animator.SetBool("isWalking", false);
            animator.SetBool("isSprinting", false);
            animator.SetTrigger("HeavyAttack");
        }
    }
    private void OnCrouchPerformed(InputAction.CallbackContext ctx)
    {
        if (canCrouch)
        {
            if (ctx.interaction is HoldInteraction)
            {
                if (canCrawl) {
                    if (currentState == State.Crouch)
                    {
                        isCrawling = true;
                        Debug.Log("Crawling running");
                        animator.SetBool("isCrouchIdle", false);
                        animator.SetBool("isCrouch", false);
                        animator.SetBool("isCrawlIdle", true);
                    }
                }

            }
            else if (ctx.interaction is TapInteraction)
            {
                if (currentState != State.Crouch)
                {
                    isCrouch = true;
                    currentState = State.Crouch;
                    animator.SetBool("isWalking", false);
                    animator.SetBool("isSprinting", false);
                    animator.SetBool("isCrouchIdle", true);
                }
                else if (isSprint && isCrouch)
                {
                    animator.SetBool("isCrouchIdle", false);
                    animator.SetBool("isCrouch", false);
                    animator.SetBool("isSprinting", true);
                    currentState = State.Sprint;
                }
                else
                {
                    isCrouch = false;
                    currentState = State.Base;
                    animator.SetBool("isCrouchIdle", false);
                    animator.SetBool("isCrouch", false);
                    animator.SetBool("isCrawling", false);
                    animator.SetBool("isCrawlIdle", false);
                }
            }
        }

    }
    private void OnCrouchCanceled(InputAction.CallbackContext ctx)
    {
        if (isCrawling)
        {
            isCrawling = false;
            animator.SetBool("isCrawling", false);
            animator.SetBool("isCrawlIdle", false);
        }
    }

    private void OnBlockingPerformed(InputAction.CallbackContext ctx)
    {
        if (currentState != State.Jump && !isCrawling && canAttack)
        {
        
            currentState = State.Blocking;
            animator.SetBool("isWalking", false);
            animator.SetBool("isSprinting", false);
            animator.SetBool("isCrouchIdle", false);
            animator.SetBool("isCrouch", false);
            animator.SetBool("isBlock", true);
        }
    }

    private void OnBlockingCanceled(InputAction.CallbackContext ctx)
    {
        animator.SetBool("isBlock", false);

        if (isSprint && !isCrouch)
        {
            currentState = State.Sprint;
            animator.SetBool("isSprinting", true);
        }
        else if (isCrouch)
        {
            currentState = State.Crouch;
        }
        else
        {
            currentState = State.Base;
        }
    }
    #endregion
    private void Update()
    {
        switch (currentState)
        {
            case State.Base:
                {
                    playerMovement.walking_movements(moveInput, walkingSpeed);
                    break;
                }
            case State.Sprint:
                {
                    playerMovement.sprinting_movements(moveInput, sprintSpeed);
                    break;
                }
            case State.Jump:
                {
                    handleJumpState();
                    break;
                }
            case State.Crouch:
                {
                    playerMovement.crouch_and_crawling_movements(moveInput,isCrawling,crouchSpeed,crawlingSpeed);
                    break;
                }
        }
        HandleGravity();
        Debug.Log("Current State : " + currentState);
        if (controller.isGrounded)
        {

            if (isGround)
            {
                if (isSprint && !isCrouch)
                {
                    currentState = State.Sprint;
                    animator.SetBool("isSprinting", true);
                    isGround = false;
                }
                else if (isCrouch)
                {
                    currentState = State.Crouch;
                    animator.SetBool("isCrouchIdle", true);
                    isGround = false;
                }
                else
                {
                    currentState = State.Base;
                    isGround = false;
                }
                animator.SetBool("isJump", false);
            }
        }
    }
    #region Handle Gravity
    void HandleGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // small downward force to stay grounded
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    #endregion

    #region  Handle Jump State Logic
    private void Jump()
    {
        if (controller.isGrounded && currentState != State.Attack && currentState != State.Blocking && !isCrawling && canJump)
        {
            isGround = true;
            currentState = State.Jump;
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetBool("isCrouchIdle", false);
            animator.SetBool("isCrouch", false);
            animator.SetBool("isWalking", false);
            animator.SetBool("isSprinting", false);
            animator.SetBool("isJump", true);
        }
    }
    private void handleJumpState()
    {
        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

        if (direction.magnitude >= 0.1f)
        {
            playerMovement.Tung_Tung_Tung_Sahur_Movement(direction, walkingSpeed + 2f);
        }
    }
    #endregion

    #region Sprint Start When user Pressed the Shift button 
    private void sprintStart()
    {
        if (currentState != State.Attack && currentState != State.Blocking)
        {
            if (currentState != State.Crouch)
            {
                currentState = State.Sprint;
            }
        }
    }
    #endregion
    #region Sprint Stop when user releses the Shift button
    private void sprintEnd()
    {
        if (currentState != State.Crouch && currentState != State.Attack && currentState != State.Blocking)
        {
            currentState = State.Base;
        }
    }
    #endregion
    #region  Handle Attack State Logic
    private void handleAttackState()
    {
        if (!isCrawling && currentState != State.Jump )
        {
            currentState = State.Attack;
            animator.SetBool("isWalking", false);
            animator.SetBool("isSprinting", false);
            animator.SetTrigger("Attack");
        }
    }
    // Called by animation Events
    public void setAttackState()
    {
        if (isCrouch)
        {
            animator.SetBool("isCrouchIdle", true);
            currentState = State.Crouch;
        }
        else if (isSprint)
        {
            animator.SetBool("isSprinting", true);
            currentState = State.Sprint;
        }
        else
        {
            animator.SetBool("isSprinting", false);
            currentState = State.Base;
        }
    }
    #endregion------

}
