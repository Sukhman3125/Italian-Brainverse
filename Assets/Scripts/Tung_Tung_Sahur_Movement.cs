using UnityEngine;

public class Tung_Tung_Sahur_Movement : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Transform mainCamera;
    [SerializeField] CharacterController controller;
    [SerializeField] float turnSmoothTime;
    [SerializeField] float turnSmoothVelocity;
    [SerializeField] float walkSpeed = 2f;
    [SerializeField] float sprintSpeed = 5f;

    #region  Walking Movements
    public void walking_movements(Vector2 moveInput,float inputValue)
    {
        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

        if (direction.magnitude >= 0.1f)
        {
            animator.SetBool("isWalking", true);
            Tung_Tung_Tung_Sahur_Movement(direction, inputValue*walkSpeed);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }
    }
    #endregion----------

    #region Sprinting Movements
    public void sprinting_movements(Vector2 moveInput, float inputValue)
    {
        Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

        if (direction.magnitude >= 0.1f)
        {
            animator.SetBool("isWalking", false);
            animator.SetBool("isSprinting", true);
            Tung_Tung_Tung_Sahur_Movement(direction, inputValue * sprintSpeed);
        }
        else
        {
            animator.SetBool("isSprinting", false);
        }
    }
    #endregion

    #region Crouch and Crawling Movements
    public void crouch_and_crawling_movements(Vector2 moveInput, bool isCrawling, float crouchSpeed, float crawlingSpeed)
    {
        if (!isCrawling)
         { //Crouch Movements
            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);

            if (direction.magnitude >= 0.1f)
            {

                animator.SetBool("isCrouchIdle", false);
                animator.SetBool("isCrouch", true);
                Tung_Tung_Tung_Sahur_Movement(direction, crouchSpeed);
            }
            else
            {
                animator.SetBool("isJump", false);
                animator.SetBool("isCrouch", false);
                animator.SetBool("isCrouchIdle", true);
            }
        }
        else
        { //Crawling Movements
            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
            if (direction.magnitude >= 0.1f)
            {
                animator.SetBool("isCrawlIdle", false);
                animator.SetBool("isCrawling", true);
                Tung_Tung_Tung_Sahur_Movement(direction, crawlingSpeed);
            }
            else
            {
                animator.SetBool("isCrawling", false);
                animator.SetBool("isCrawlIdle", true);
            }
        }
    }
    #endregion

    #region  Player Movements-------
    public void Tung_Tung_Tung_Sahur_Movement(Vector3 direction, float speed)
    {
        float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;
        float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);

        transform.rotation = Quaternion.Euler(0, angle, 0);

        Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
        controller.Move(moveDir.normalized * speed * Time.deltaTime);
    }
    #endregion-------
}
