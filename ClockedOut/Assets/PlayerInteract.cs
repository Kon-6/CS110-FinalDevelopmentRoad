using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInteract : MonoBehaviour
{
    public float interactDistance = 3f;
    public GameObject interactionPrompt;
    public GameObject notePanel;
    public GameObject employeeReportPanel;
    public GameObject escapePanel;
    public GameObject ceilingLight1;
    public GameObject ceilingLight2;
    public GameObject kitchenCeilingLight;
    public GameObject officeCeilingLight;
    public AudioSource blackoutAudio;
    public GameObject shadowFigure;

    private bool hasKey = false;

    void Update()
    {
        if (escapePanel != null &&
            escapePanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
            return;
        }

        Ray ray = new Ray(transform.position, transform.forward);

        bool lookingAtTable =
            Physics.Raycast(ray, out RaycastHit hit, interactDistance)
            && hit.collider.gameObject.name == "MysteriousNote";

        bool lookingAtKey =
            hit.collider != null &&
            hit.collider.gameObject.name == "Key";

        bool lookingAtDoor =
            hit.collider != null &&
            hit.collider.gameObject.name == "ExitDoor";

        bool lookingAtReport =
            hit.collider != null &&
            hit.collider.gameObject.name == "EmployeeReport";

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (employeeReportPanel != null &&
                (lookingAtReport || employeeReportPanel.activeSelf))
            {
                employeeReportPanel.SetActive(!employeeReportPanel.activeSelf);
                return;
            }

            if (lookingAtKey && !hasKey)
            {
                hasKey = true;
                Destroy(hit.collider.gameObject);
                Debug.Log("Key collected!");

                if (blackoutAudio != null)
                {
                    blackoutAudio.Play();
                }

                if (ceilingLight1 != null)
                {
                    ceilingLight1.SetActive(false);
                }

                if (ceilingLight2 != null)
                {
                    ceilingLight2.SetActive(false);
                }

                if (kitchenCeilingLight != null)
                {
                    kitchenCeilingLight.SetActive(false);
                }

                if (officeCeilingLight != null)
                {
                    officeCeilingLight.SetActive(false);
                }
                
                if (shadowFigure != null)
                {
                    shadowFigure.SetActive(true);
                }

                return;
            }
            if (lookingAtDoor)
            {
                if (hasKey)
                {
                    Debug.Log("You escaped!");

                    if (escapePanel != null)
                    {
                        escapePanel.SetActive(true);
                        Time.timeScale = 0f;

                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;
                    }
                }
                else
                {
                    Debug.Log("The door is locked. Find the key.");
                }
                return;
            }
            Debug.Log(hit.collider != null
            ? "Hit: " + hit.collider.gameObject.name
            : "Hit: nothing");
        }

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(lookingAtTable || lookingAtReport);
        }

        if (Keyboard.current != null &&
    Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (notePanel != null)
            {
                if (notePanel.activeSelf)
                {
                    notePanel.SetActive(false);
                }
                else if (lookingAtTable)
                {
                    notePanel.SetActive(true);
                }
            }
        }
    }
    public void RestartGame()
    {
        Debug.Log("RESTART BUTTON CLICKED");

        Time.timeScale = 1f;
        SceneManager.LoadScene("Restaurant");
    }
}