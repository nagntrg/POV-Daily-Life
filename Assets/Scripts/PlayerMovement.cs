using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 10f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    private Animator animator;
    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Kiểm tra nhân vật có đang đứng trên mặt đất/cát không
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(moveX, 0f, moveZ).normalized;

        // Di chuyển và xoay nhân vật
        if (direction.magnitude >= 0.1f)
        {
            animator.SetBool("isRunning", true);
            animator.SetBool("isSitting", false);

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);

            // Dùng controller.Move thay cho Translate để xử lý va chạm
            controller.Move(direction * moveSpeed * Time.deltaTime);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        // Phím Space: Nhảy thật (có độ cao vật lý)
        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            animator.SetTrigger("Jump");
        }

        // Áp dụng trọng lực kéo nhân vật xuống đất
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Phím 1: Tức giận
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            animator.SetTrigger("Angry");
        }

        // Phím 2: Ngồi
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            bool currentSit = animator.GetBool("isSitting");
            animator.SetBool("isSitting", !currentSit);
        }

        // Phím 3: Bơi
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            bool currentSwim = animator.GetBool("isSwimming");
            animator.SetBool("isSwimming", !currentSwim);
        }
    }
}
