using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Tilemaps;

public class MovementFinal : MonoBehaviour
{
    // #region Player State
    // private enum State
    // {
    //     Base,
    //     Sprint,
    //     Jump,
    //     Crouch,
    //     Attack,
    //     Blocking
    // }
    // State currentState = State.Base;
    // #endregion

    // [Header("Dependencies ")]
    // [Space(10)]
    // [SerializeField] CharacterController controller;
    // [SerializeField] Animator animator;
    // [SerializeField] Transform mainCamera;


    // [Header("Constraints")]
    // [Space(10)]
    // // [SerializeField] bool canWalk = true;
    // [SerializeField] bool canSprint = true;
    // [SerializeField] bool canJump = true;
    // [SerializeField] bool canCrouch = true;
    // [SerializeField] bool canCrawl = true;

    // [Header("Input Attributes ")]
    // [Space(10)]
    // [SerializeField] float walkingSpeed = 2f;
    // [SerializeField] float sprintSpeed = 2f;
    // [SerializeField] float crouchSpeed = 6f;
    // [SerializeField] float crawlingSpeed = 2f;
    // [SerializeField] float turnSmoothTime = 0.1f;
    // [SerializeField] float jumpHeight = 1.5f;
    // [SerializeField] float gravity = -9.81f;
    // private bool isCrouch = false;
    // private bool isCrawling = false;
    // InputSystem_Actions actions;
    // Vector2 moveInput;
    // Vector3 velocity;
    // private float turnSmoothVelocity;

    // private bool isGround = false;
    // private bool isSprint = false;


    // private void Awake()
    // {
    //     actions = new InputSystem_Actions();
    //     controller = GetComponent<CharacterController>();
    // }

    // #region Player Input-------------
    // void OnEnable()
    // {
    //     actions.Player.Move.performed += OnMovePerformed;
    //     actions.Player.Move.canceled += OnMoveCanceled;
    //     actions.Player.Jump.performed += OnJumpPerformed;
    //     actions.Player.Sprint.started += OnSprintStart;
    //     actions.Player.Sprint.canceled += OnSprintEnd;
    //     actions.Player.Attack.performed += OnAttackPerformed;
    //     actions.Player.Crouch.performed += OnCrouchPerformed;
    //     actions.Player.Crouch.canceled += OnCrouchCanceled;
    //     actions.Player.Blocking.performed += OnBlockingPerformed;
    //     actions.Player.Blocking.canceled += OnBlockingCanceled;
    //     actions.Player.HeavyAttack.performed += OnHeavyAttackPerformed;
    //     actions.Enable();
    // }
    // void OnDisable()
    // {
    //     actions.Player.Move.performed -= OnMovePerformed;
    //     actions.Player.Move.canceled -= OnMoveCanceled;
    //     actions.Player.Jump.performed -= OnJumpPerformed;
    //     actions.Player.Sprint.started -= OnSprintStart;
    //     actions.Player.Sprint.canceled -= OnSprintEnd;
    //     actions.Player.Attack.performed -= OnAttackPerformed;
    //     actions.Player.Crouch.performed -= OnCrouchPerformed;
    //     actions.Player.Crouch.canceled -= OnCrouchCanceled;
    //     actions.Player.Blocking.performed -= OnBlockingPerformed;
    //     actions.Player.Blocking.canceled -= OnBlockingCanceled;
    //     actions.Player.HeavyAttack.performed -= OnHeavyAttackPerformed;
    //     actions.Disable();
    // }
    // private void OnMovePerformed(InputAction.CallbackContext ctx) {
    //     moveInput = ctx.ReadValue<Vector2>();
    // }
    // private void OnMoveCanceled(InputAction.CallbackContext ctx) {
    //     moveInput = Vector2.zero;
    // }
    // private void OnJumpPerformed(InputAction.CallbackContext ctx)
    // {
    //     Jump();
    // }
    // private void OnSprintStart(InputAction.CallbackContext ctx)
    // {
    //     if (canSprint)
    //     {
    //         isSprint = true;
    //         sprintStart();
    //     }
    // }
    // private void OnSprintEnd(InputAction.CallbackContext ctx)
    // {
    //     if (canSprint)
    //     {
    //         animator.SetBool("isSprinting", false);
    //         isSprint = false;
    //         sprintEnd();
    //     }
    // }
    // private void OnAttackPerformed(InputAction.CallbackContext ctx)
    // {
    //     handleAttackState();
    // }
    // private void OnHeavyAttackPerformed(InputAction.CallbackContext ctx)
    // {
    //     if (currentState != State.Jump && !isCrawling)
    //     {

    //         currentState = State.Attack;
    //         animator.SetBool("isWalking", false);
    //         animator.SetBool("isSprinting", false);
    //         animator.SetTrigger("HeavyAttack");
    //     }
    // }
    // private void OnCrouchPerformed(InputAction.CallbackContext ctx)
    // {
    //     if (canCrouch)
    //     {
    //         if (ctx.interaction is HoldInteraction)
    //         {
    //             if (canCrawl) {
    //                 if (currentState == State.Crouch)
    //                 {
    //                     isCrawling = true;
    //                     Debug.Log("Crawling running");
    //                     animator.SetBool("isCrouchIdle", false);
    //                     animator.SetBool("isCrouch", false);
    //                     animator.SetBool("isCrawlIdle", true);
    //                 }
    //             }

    //         }
    //         else if (ctx.interaction is TapInteraction)
    //         {
    //             if (currentState != State.Crouch)
    //             {
    //                 isCrouch = true;
    //                 currentState = State.Crouch;
    //                 animator.SetBool("isWalking", false);
    //                 animator.SetBool("isSprinting", false);
    //                 animator.SetBool("isCrouchIdle", true);
    //             }
    //             else if (isSprint && isCrouch)
    //             {
    //                 animator.SetBool("isCrouchIdle", false);
    //                 animator.SetBool("isCrouch", false);
    //                 animator.SetBool("isSprinting", true);
    //                 currentState = State.Sprint;
    //             }
    //             else
    //             {
    //                 isCrouch = false;
    //                 currentState = State.Base;
    //                 animator.SetBool("isCrouchIdle", false);
    //                 animator.SetBool("isCrouch", false);
    //                 animator.SetBool("isCrawling", false);
    //                 animator.SetBool("isCrawlIdle", false);
    //             }
    //         }
    //     }

    // }
    // private void OnCrouchCanceled(InputAction.CallbackContext ctx)
    // {
    //     if (isCrawling)
    //     {
    //         isCrawling = false;
    //         animator.SetBool("isCrawling", false);
    //         animator.SetBool("isCrawlIdle", false);
    //     }
    // }

    // private void OnBlockingPerformed(InputAction.CallbackContext ctx)
    // {
    //     if (currentState != State.Jump && !isCrawling)
    //     {
        
    //         currentState = State.Blocking;
    //         animator.SetBool("isWalking", false);
    //         animator.SetBool("isSprinting", false);
    //         animator.SetBool("isCrouchIdle", false);
    //         animator.SetBool("isCrouch", false);
    //         animator.SetBool("isBlock", true);
    //     }
    // }

    // private void OnBlockingCanceled(InputAction.CallbackContext ctx)
    // {
    //     animator.SetBool("isBlock", false);

    //     if (isSprint && !isCrouch)
    //     {
    //         currentState = State.Sprint;
    //         animator.SetBool("isSprinting", true);
    //     }
    //     else if (isCrouch)
    //     {
    //         currentState = State.Crouch;
    //     }
    //     else
    //     {
    //         currentState = State.Base;
    //     }
    // }
    // #endregion--------------

    // private void Update()
    // {
    //     switch (currentState)
    //     {
    //         case State.Base:
    //             {
    //                 handleBaseState();
    //                 break;
    //             }
    //         case State.Sprint:
    //             {
    //                 handleSprintState();
    //                 break;
    //             }
    //         case State.Jump:
    //             {
    //                 handleJumpState();
    //                 break;
    //             }
    //         case State.Crouch:
    //             {
    //                 handleCrouchState();
    //                 break;
    //             }
    //     }
    //     HandleGravity();
    //     Debug.Log("Current State : " + currentState);
    //     if (controller.isGrounded)
    //     {

    //         if (isGround)
    //         {
    //             if (isSprint && !isCrouch)
    //             {
    //                 currentState = State.Sprint;
    //                 animator.SetBool("isSprinting", true);
    //                 isGround = false;
    //             }
    //             else if (isCrouch)
    //             {
    //                 currentState = State.Crouch;
    //                 animator.SetBool("isCrouchIdle", true);
    //                 isGround = false;
    //             }
    //             else
    //             {
    //                 currentState = State.Base;
    //                 isGround = false;
    //             }
    //             animator.SetBool("isJump", false);
    //         }
    //     }
    // }

    // #region Handle Gravity----------
    // void HandleGravity()
    // {
    //     if (controller.isGrounded && velocity.y < 0)
    //     {
    //         velocity.y = -2f; // small downward force to stay grounded
    //     }

    //     velocity.y += gravity * Time.deltaTime;
    //     controller.Move(velocity * Time.deltaTime);
    // }

    // #endregion---------

    // #region  Handle Jump State Logic--------
    // private void Jump()
    // {
    //     if (controller.isGrounded && currentState != State.Attack && currentState != State.Blocking && !isCrawling && canJump)
    //     {
    //         isGround = true;
    //         currentState = State.Jump;
    //         velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    //         animator.SetBool("isCrouchIdle", false);
    //         animator.SetBool("isCrouch", false);
    //         animator.SetBool("isWalking", false);
    //         animator.SetBool("isSprinting", false);
    //         animator.SetBool("isJump", true);
    //     }
    // }
    // private void handleJumpState()
    // {
    //     Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

    //     if (direction.magnitude >= 0.1f)
    //     {
    //         Move(direction, walkingSpeed + 2f);
    //     }
    // }
    // #endregion----------

    // #region  Handle Sprint State Logic--------
    // private void handleSprintState()
    // {
    //     Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

    //     if (direction.magnitude >= 0.1f)
    //     {
    //         animator.SetBool("isWalking", false);
    //         animator.SetBool("isSprinting", true);
    //         Move(direction, sprintSpeed);
    //     }
    //     else
    //     {
    //         animator.SetBool("isSprinting", false);
    //     }
    // }
    // private void sprintStart()
    // {
    //     if (currentState != State.Attack && currentState != State.Blocking)
    //     {
    //         if (currentState != State.Crouch)
    //         {
    //             currentState = State.Sprint;
    //         }
    //     }
    // }
    // private void sprintEnd()
    // {
    //     if (currentState != State.Crouch && currentState != State.Attack && currentState != State.Blocking)
    //     {
    //         currentState = State.Base;
    //     }
    // }
    // #endregion--------

    // #region  Handle Base State Logic---------
    // private void handleBaseState()
    // {
    //     Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

    //     if (direction.magnitude >= 0.1f)
    //     {
    //         animator.SetBool("isWalking", true);
    //         Move(direction, walkingSpeed);
    //     }
    //     else
    //     {
    //         animator.SetBool("isWalking", false);
    //     }
    // }
    // #endregion----------
    // #region  Handle Attack State Logic---------
    // private void handleAttackState()
    // {
    //     if (!isCrawling && currentState != State.Jump)
    //     {
    //         currentState = State.Attack;
    //         animator.SetBool("isWalking", false);
    //         animator.SetBool("isSprinting", false);
    //         animator.SetTrigger("Attack");
    //     }
    // }
    // // Called by animation Events
    // public void setAttackState()
    // {
    //     if (isCrouch)
    //     {
    //         animator.SetBool("isCrouchIdle", true);
    //         currentState = State.Crouch;
    //     }
    //     else if (isSprint)
    //     {
    //         animator.SetBool("isSprinting", true);
    //         currentState = State.Sprint;
    //     }
    //     else
    //     {
    //         animator.SetBool("isSprinting", false);
    //         currentState = State.Base;
    //     }
    // }
    // #endregion------

    // #region  Handle Crouch State Logic------
    // private void handleCrouchState()
    // {
    //     if (!isCrawling)
    //     {
    //         Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

    //         if (direction.magnitude >= 0.1f)
    //         {

    //             animator.SetBool("isCrouchIdle", false);
    //             animator.SetBool("isCrouch", true);
    //             Move(direction, crouchSpeed);
    //         }
    //         else
    //         {
    //             animator.SetBool("isJump", false);
    //             animator.SetBool("isCrouch", false);
    //             animator.SetBool("isCrouchIdle", true);
    //         }
    //     }
    //     else
    //     {
    //         Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
    //         if (direction.magnitude >= 0.1f)
    //         {
    //             animator.SetBool("isCrawlIdle", false);
    //             animator.SetBool("isCrawling", true);
    //             Move(direction, crawlingSpeed);
    //         }
    //         else
    //         {
    //             animator.SetBool("isCrawling", false);
    //             animator.SetBool("isCrawlIdle", true);
    //         }
    //     }
    // }
    // #endregion---------

    // #region  Player Movements-------
    // private void Move(Vector3 direction, float speed)
    // {
    //     float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;
    //     float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);

    //     transform.rotation = Quaternion.Euler(0, angle, 0);

    //     Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
    //     controller.Move(moveDir.normalized * speed * Time.deltaTime);
    // }
    // #endregion-------
}