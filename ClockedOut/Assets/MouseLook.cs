using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 0.1f;
    private float verticalLook = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
        }

        if (Mouse.current == null) return;

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;

            return;
        }

        Vector2 look = Mouse.current.delta.ReadValue() * sensitivity;

        transform.parent.Rotate(Vector3.up * look.x);

        verticalLook -= look.y;
        verticalLook = Mathf.Clamp(verticalLook, -80f, 80f);
        transform.localRotation = Quaternion.Euler(verticalLook, 0f, 0f);
    }
}