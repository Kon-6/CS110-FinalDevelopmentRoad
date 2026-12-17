using UnityEngine;
using UnityEngine.InputSystem;

public class FlashLightToggle : MonoBehaviour
{
    private Light flashlight;
    public bool hasFlashlight = false;

    void Awake()
    {
        flashlight = GetComponent<Light>();
        flashlight.enabled = false;
    }

    void Update()
    {
        if (!hasFlashlight)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }

    public void CollectFlashlight()
    {
        hasFlashlight = true;
        flashlight.enabled = true;

        Debug.Log("Flashlight collected!");
    }
}