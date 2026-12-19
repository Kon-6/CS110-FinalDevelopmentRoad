using UnityEngine;
using UnityEngine.InputSystem;

public class FlashLightToggle : MonoBehaviour
{
    private Light flashlight;
    public bool hasFlashlight = false;

    void Awake()
    {
        flashlight = GetComponent<Light>();

        if (flashlight == null)
        {
            Debug.LogWarning("Missing Light component.");
            enabled = false;
            return;
        }

        flashlight.enabled = false;
    }

    void Update()
    {
        if (!hasFlashlight || flashlight == null)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }

    public void CollectFlashlight()
    {
        if (flashlight == null)
            return;

        hasFlashlight = true;
        flashlight.enabled = true;

        Debug.Log("Flashlight collected!");
    }
}