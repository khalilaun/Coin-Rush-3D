using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float mouseSensitivity = 0.15f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    public Transform playerCamera;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraRotation;

    public void SpringJump() { verticalVelocity = 11.4f; }
    public void ResetFall() { verticalVelocity = 0; cameraRotation = 0; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard == null || mouse == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 look = mouse.delta.ReadValue();

        transform.Rotate(0, look.x * mouseSensitivity, 0);

        cameraRotation -= look.y * mouseSensitivity;
        cameraRotation = Mathf.Clamp(cameraRotation, -85f, 85f);

        playerCamera.localRotation =
            Quaternion.Euler(cameraRotation, 0, 0);

        float x = 0;
        float z = 0;

        if (keyboard.wKey.isPressed) z += 1;
        if (keyboard.sKey.isPressed) z -= 1;
        if (keyboard.dKey.isPressed) x += 1;
        if (keyboard.aKey.isPressed) x -= 1;

        Vector3 movement =
            (transform.right * x + transform.forward * z).normalized;

        if (controller.isGrounded && verticalVelocity <= 0)
        {
            verticalVelocity = -2f;

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                verticalVelocity =
                    Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        movement *= moveSpeed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }
}
