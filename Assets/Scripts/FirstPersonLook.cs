
using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    public Transform playerCamera;
    public float mouseSensitivity = 2f;

    private float verticalRotation = 0f;

    void Start()
    {
        LockCursor();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            LockCursor();
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Xoay toàn bộ nhân vật sang trái/phải
        transform.Rotate(Vector3.up * mouseX);

        // Chỉ xoay camera lên/xuống
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(
            verticalRotation, -85f, 85f
        );

        if (playerCamera != null)
        {
            playerCamera.localRotation =
                Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
