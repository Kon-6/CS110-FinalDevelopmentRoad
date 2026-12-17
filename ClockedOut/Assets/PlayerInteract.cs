using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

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
    public GameObject storageCeilingLight;
    public GameObject breakRoomCeilingLight;

    public AudioSource blackoutAudio;
    public GameObject shadowFigure;

    public FlashLightToggle flashlightToggle;
    public GameObject flashlightPickup;
    public GameObject officeKey;
    public SingleDoorController officeDoor;

    public IntroSequence introSequence;

    private bool hasKey = false;
    private bool hasOfficeKey = false;
    private bool collectedFlashlight = false;
    private bool readNote = false;
    private bool enteredOffice = false;
    private bool escaped = false;
    private bool showEscapeObjective = false;

    private TMP_Text promptText;

    void Start()
    {
        if (interactionPrompt != null)
        {
            promptText = interactionPrompt
                .GetComponentInChildren<TMP_Text>(true);
        }
    }

    void Update()
    {
        bool pressedE = Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        if (escapePanel != null && escapePanel.activeSelf)
        {
            if (Keyboard.current != null &&
                Keyboard.current.rKey.wasPressedThisFrame)
            {
                RestartGame();
            }

            return;
        }

        // Close mysterious note
        if (notePanel != null && notePanel.activeSelf)
        {
            HidePrompt();

            if (pressedE)
            {
                notePanel.SetActive(false);
                readNote = true;
                UpdateObjective();
            }

            return;
        }

        // Close employee report
        if (employeeReportPanel != null &&
            employeeReportPanel.activeSelf)
        {
            HidePrompt();

            if (pressedE)
            {
                employeeReportPanel.SetActive(false);
                UpdateObjective();
            }

            return;
        }

        // Detect entering the manager's office
        if (hasOfficeKey && !enteredOffice && !hasKey)
        {
            Vector3 pos = transform.position;

            if (pos.x > 10.5f && pos.x < 18f &&
                pos.z > 0f && pos.z < 10f)
            {
                enteredOffice = true;
                UpdateObjective();
            }
        }

        Ray ray = new Ray(transform.position, transform.forward);

        bool hitSomething = Physics.Raycast(
            ray, out RaycastHit hit, interactDistance);

        GameObject target = hitSomething
            ? hit.collider.gameObject
            : null;

        bool lookingAtTable = target != null &&
            target.name == "MysteriousNote";

        bool lookingAtKey = target != null &&
            target.name == "Key";

        bool lookingAtDoor = target != null &&
            target.name == "ExitDoor";

        bool lookingAtReport = target != null &&
            target.name == "EmployeeReport";

        bool lookingAtFlashlight = target != null &&
            flashlightPickup != null &&
            target.transform.IsChildOf(flashlightPickup.transform);

        bool lookingAtOfficeKey = target != null &&
            officeKey != null &&
            target.transform.IsChildOf(officeKey.transform);

        bool lookingAtOfficeDoor = target != null &&
            officeDoor != null &&
            target.transform.IsChildOf(officeDoor.transform);

        // Office key pickup
        if (lookingAtOfficeKey)
        {
            ShowPrompt("E - Pick Up Office Key");

            if (pressedE && officeDoor != null)
            {
                hasOfficeKey = true;
                officeDoor.UnlockOffice();
                officeKey.SetActive(false);
                HidePrompt();

                UpdateObjective();

                Debug.Log("Office key collected!");
            }

            return;
        }

        // Locked office door
        if (lookingAtOfficeDoor && officeDoor.IsLocked())
        {
            ShowPrompt("Locked. I need the office key.");
            return;
        }

        // Interaction prompts
        if (lookingAtFlashlight)
        {
            ShowPrompt("E - Pick Up Flashlight");
        }
        else if (lookingAtTable || lookingAtReport)
        {
            ShowPrompt("E - Inspect");
        }
        else if (lookingAtKey && !hasKey)
        {
            ShowPrompt("E - Pick Up Emergency Exit Key");
        }
        else if (lookingAtDoor)
        {
            ShowPrompt(hasKey
                ? "E - Escape"
                : "Locked. I need the emergency exit key.");
        }
        else
        {
            HidePrompt();
        }

        if (!pressedE)
            return;

        // Collect flashlight
        if (lookingAtFlashlight && flashlightToggle != null)
        {
            flashlightToggle.CollectFlashlight();
            flashlightPickup.SetActive(false);
            collectedFlashlight = true;

            HidePrompt();
            UpdateObjective();

            Debug.Log("Flashlight collected!");
            return;
        }

        // Read mysterious note
        if (lookingAtTable && notePanel != null)
        {
            notePanel.SetActive(true);
            HidePrompt();

            if (introSequence != null)
                introSequence.HideObjective();

            return;
        }

        // Read employee report
        if (lookingAtReport && employeeReportPanel != null)
        {
            employeeReportPanel.SetActive(true);
            HidePrompt();

            if (introSequence != null)
                introSequence.HideObjective();

            return;
        }

        // Collect emergency exit key
        if (lookingAtKey && !hasKey)
        {
            hasKey = true;
            Destroy(target);
            HidePrompt();

            Debug.Log("Key collected!");

            if (blackoutAudio != null)
                blackoutAudio.Play();

            if (ceilingLight1 != null)
                ceilingLight1.SetActive(false);

            if (ceilingLight2 != null)
                ceilingLight2.SetActive(false);

            if (kitchenCeilingLight != null)
                kitchenCeilingLight.SetActive(false);

            if (officeCeilingLight != null)
                officeCeilingLight.SetActive(false);

            if (storageCeilingLight != null)
                storageCeilingLight.SetActive(false);

            if (breakRoomCeilingLight != null)
                breakRoomCeilingLight.SetActive(false);

            if (shadowFigure != null)
                shadowFigure.SetActive(true);

            if (introSequence != null)
                introSequence.ShowObjective("RUN.");

            StartCoroutine(EscapeObjective());

            return;
        }

        // Emergency exit
        if (lookingAtDoor && hasKey)
        {
            if (escapePanel != null)
            {
                escaped = true;
                HidePrompt();

                if (introSequence != null)
                    introSequence.HideObjective();

                escapePanel.SetActive(true);
                Time.timeScale = 0f;

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                Debug.Log("You escaped!");
            }
        }
    }

    // Automatically select the current objective
    void UpdateObjective()
    {
        if (introSequence == null || escaped)
            return;

        if (hasKey)
        {
            introSequence.ShowObjective(
                showEscapeObjective
                ? "Escape through the kitchen."
                : "RUN.");
        }
        else if (enteredOffice)
        {
            introSequence.ShowObjective(
                "Find the emergency exit key.");
        }
        else if (hasOfficeKey)
        {
            introSequence.ShowObjective(
                "Enter the manager's office.");
        }
        else if (collectedFlashlight)
        {
            introSequence.ShowObjective(
                "Search storage for the office key.");
        }
        else if (readNote)
        {
            introSequence.ShowObjective(
                "Find Employee #013's flashlight.");
        }
        else
        {
            introSequence.ShowObjective(
                "Find out what happened.");
        }
    }

    IEnumerator EscapeObjective()
    {
        yield return new WaitForSeconds(3f);

        showEscapeObjective = true;

        if (escaped)
            yield break;

        if (notePanel != null && notePanel.activeSelf)
            yield break;

        if (employeeReportPanel != null &&
            employeeReportPanel.activeSelf)
            yield break;

        UpdateObjective();
    }

    void ShowPrompt(string message)
    {
        if (promptText != null)
            promptText.text = message;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(true);
    }

    void HidePrompt()
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Restaurant");
    }
}