
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FPSMovement : MonoBehaviour
{
    [Header("Walking")]
    public float moveSpeed = 5f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Swimming")]
    public BoxCollider waterVolume;
    public float swimSpeed = 3f;
    public float swimDepth = 1.0f;
    public float eyeHeight = 1.6f;
    public float eyeAboveWater = 0.15f;
    public float floatStrength = 3f;
    public float maxSwimVerticalSpeed = 3f;

    private CharacterController controller;
    private Animator animator;
    private float verticalSpeed;
    private bool isSwimming;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(h, 0f, v);
        input = Vector3.ClampMagnitude(input, 1f);

        // WASD theo hướng nhìn FPS
        Vector3 movement =
            transform.TransformDirection(input);

        // Kiểm tra độ sâu nước
        bool shouldSwim = IsInDeepWater();

        if (shouldSwim != isSwimming)
        {
            isSwimming = shouldSwim;
            verticalSpeed = 0f;

            if (animator != null)
                animator.SetBool("IsSwimming", isSwimming);
        }

        if (isSwimming)
        {
            movement *= swimSpeed;

            // Nổi lên gần mặt nước
            float surfaceY = waterVolume.bounds.max.y;

            float targetY = surfaceY
                - eyeHeight + eyeAboveWater;

            float difference = targetY - transform.position.y;

            verticalSpeed = Mathf.Clamp(
                difference * floatStrength,
                -maxSwimVerticalSpeed,
                maxSwimVerticalSpeed
            );
        }
        else
        {
            movement *= moveSpeed;

            if (controller.isGrounded && verticalSpeed < 0f)
                verticalSpeed = -2f;

            if (Input.GetKeyDown(KeyCode.Space)
                && controller.isGrounded)
            {
                verticalSpeed = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );
            }

            verticalSpeed += gravity * Time.deltaTime;
        }

        movement.y = verticalSpeed;

        // Di chuyển có va chạm
        controller.Move(movement * Time.deltaTime);
    }

    bool IsInDeepWater()
    {
        if (waterVolume == null)
            return false;

        Bounds water = waterVolume.bounds;
        Bounds player = controller.bounds;

        Vector3 p = player.center;

        // Kiểm tra nhân vật nằm trong vùng biển
        bool insideXZ =
            p.x >= water.min.x &&
            p.x <= water.max.x &&
            p.z >= water.min.z &&
            p.z <= water.max.z;

        // Độ sâu nước tính từ chân nhân vật
        float feetY = player.min.y;
        float depth = water.max.y - feetY;

        bool insideHeight =
            feetY >= water.min.y &&
            feetY <= water.max.y;

        return insideXZ && insideHeight
            && depth >= swimDepth;
    }
}
