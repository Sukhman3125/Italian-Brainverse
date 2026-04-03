using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CharacterMovements : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float crouchSpeed = 1f;
    public float turnSpeed = 720f;
    

    [Header("Jump / Gravity")]
    public float jumpForce = 5f;
    public float gravity = -15f;

    [Header("Camera‑Relative?")]
    public bool cameraRelative = true;

    /* private */
    InputSystem_Actions actions;
    CharacterController cc;
    Animator anim;
    Transform cam;

    Vector2 moveInput;
    Vector3 velocity;               // y‑velocity only
    bool onGround;               // cache each frame

    /* ───────────────────────────────── */
    void Awake()
    {
        cc = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        cam = Camera.main.transform;

        actions = new InputSystem_Actions();
    }
    void OnEnable() => actions.Enable();
    void OnDisable() => actions.Disable();

    /* ───────────────────────────────── */
    void Update()
    {
        /* 1. READ INPUT (polling = bullet‑proof) */
        moveInput = actions.Player.Move.ReadValue<Vector2>();
        bool jumpPressed = actions.Player.Jump.triggered;
        bool attackPressed = actions.Player.Attack.triggered;
        bool crouchHeld = actions.Player.Crouch.IsPressed();
        // bool heabyAttack = actions.Player.HeavyAttack.triggered;
        actions.Player.HeavyAttack.performed += ctx => heavyAttack();
        bool isDodge = actions.Player.Dodge.IsPressed();


        /* 2. CHARACTER CONTROLLER GROUND STATE */
        onGround = cc.isGrounded;      // Unity’s built‑in test

        /* 3. JUMP */
        if (jumpPressed && onGround)
            Jump();

    if (crouchHeld)
    {
        Crouch();
        anim.SetBool("Crouching", true);
    }
    else
    {
        HorizontalMove();
        anim.SetBool("Crouching", false);
    }

        if (isDodge)
        {
            anim.SetBool("isDodge", true);
        }
        else
        {
            anim.SetBool("isDodge", false);
        }

        /* 4. ATTACK (for your Animator) */
        if (attackPressed)
            anim.SetTrigger("Attack");

        // if (heabyAttack)
        // {
        //     anim.SetTrigger("HeavyAttack");
        // }

        /* 5. LOCOMOTION */

        ApplyGravity();

        /* 6. ANIMATOR FLAGS */
        anim.SetBool("Running", moveInput.sqrMagnitude > 0.02f);
        anim.SetBool("OnGround", onGround);
    }
    void heavyAttack()
    {
            anim.SetTrigger("HeavyAttack");
    }

    /* ---------- helpers ---------- */
    void HorizontalMove()
    {
        Vector3 dir = new Vector3(moveInput.x, 0f, moveInput.y);

        if (cameraRelative)
        {
            Vector3 flatCamForward = Vector3.Scale(cam.forward, new Vector3(1, 0, 1)).normalized;
            dir = (flatCamForward * moveInput.y + cam.right * moveInput.x).normalized;
        }
        cc.Move(dir * moveSpeed * Time.deltaTime);

        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target,
                                                          turnSpeed * Time.deltaTime);
        }
    }

    void ApplyGravity()
    {
        if (onGround && velocity.y < 0f)
            velocity.y = -2f;          // stick to ground

        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }

    void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        anim.SetTrigger("Jump");
        Debug.Log("Jump! velocity.y = " + velocity.y);     // <‑‑ debug line
    }

    void Crouch()
    {
        Vector3 dir = new Vector3(moveInput.x, 0f, moveInput.y);

        if (cameraRelative)
        {
            Vector3 flatCamForward = Vector3.Scale(cam.forward, new Vector3(1, 0, 1)).normalized;
            dir = (flatCamForward * moveInput.y + cam.right * moveInput.x).normalized;
        }
        cc.Move(dir * crouchSpeed * Time.deltaTime);

        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target,
                                                          turnSpeed * Time.deltaTime);
        }
    }
}
