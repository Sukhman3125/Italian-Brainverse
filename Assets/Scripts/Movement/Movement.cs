using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CharacterController controller;
    [SerializeField] Animator animator;
    [SerializeField] Transform mainCamera;

    [Header("Movement Settings")]
    public bool canWalk = true;
    public bool canSprint = true;
    [SerializeField] float walkingSpeed = 2f;
    [SerializeField] float sprintSpeed = 6f;
    [SerializeField] float turnSmoothTime = 0.1f;

    [Header("Input Keys")]
    [SerializeField] KeyCode[] sprintKeys = { KeyCode.LeftShift }; // Joystick trigger checked separately

    private float speed;
    private float turnSmoothVelocity;
    bool sprinting = false;

    private void Update()
    {
        sprinting = false;
        if (canSprint) HandleSprint();
        if(canWalk) HandleMovement();
    }

    private void HandleSprint()
    {
        foreach (KeyCode key in sprintKeys)
        {
            if (Input.GetKey(key))
            {
                sprinting = true;
                break;
            }
        }

        if (Input.GetAxis("Trigger Left") > 0.2f)
        {
            sprinting = true;
        }

        speed = sprinting ? sprintSpeed : walkingSpeed;
        animator.SetBool("Sprinting", sprinting);
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0, vertical).normalized;

        if (direction.magnitude >= 0.1f)
        {
            animator.SetBool("Walking", true);

            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);

            transform.rotation = Quaternion.Euler(0, angle, 0);

            Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }
        else
        {
            animator.SetBool("Walking", false);
        }
    }
}
