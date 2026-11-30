using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public GameObject interactionPrompt;
    public GameObject notePanel;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        bool lookingAtTable =
            Physics.Raycast(ray, out RaycastHit hit, interactDistance)
            && hit.collider.gameObject.name == "MysteriousNote";
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log(hit.collider != null
            ? "Hit: " + hit.collider.gameObject.name
            : "Hit: nothing");
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(lookingAtTable);
        }

        if (lookingAtTable &&
                Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("The note reads: Don't stay after closing.");

            if (notePanel != null)
            {
                notePanel.SetActive(true);
            }
        }
                if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame &&
            notePanel != null)
        {
            notePanel.SetActive(false);
        }
    }
}