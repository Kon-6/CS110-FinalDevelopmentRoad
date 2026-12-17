using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject introPanel;
    public GameObject deathPanel;
    public GameObject escapePanel;
    public GameObject notePanel;
    public GameObject employeeReportPanel;

    private bool isPaused = false;

    private List<MonoBehaviour> pausedScripts = new();

    void Start()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
                return;
            }

            if (introPanel != null && introPanel.activeSelf)
                return;

            if (deathPanel != null && deathPanel.activeSelf)
                return;

            if (escapePanel != null && escapePanel.activeSelf)
                return;

            if (notePanel != null && notePanel.activeSelf)
                return;

            if (employeeReportPanel != null &&
                employeeReportPanel.activeSelf)
                return;

            if (Time.timeScale == 0f)
                return;

            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused)
            return;

        isPaused = true;
        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        pausedScripts.Clear();

        foreach (MonoBehaviour script in
            FindObjectsByType<MonoBehaviour>())
        {
            if (script == null || !script.enabled)
                continue;

            string scriptName = script.GetType().Name;

            if (scriptName == "PlayerMovement" ||
                scriptName == "MouseLook" ||
                scriptName == "PlayerInteract" ||
                scriptName == "FlashLightToggle" ||
                scriptName == "FlashlightToggle" ||
                scriptName == "PlayerFootsteps" ||
                scriptName == "SingleDoorController" ||
                scriptName == "KitchenDoorController" ||
                scriptName == "ShadowMovement")
            {
                pausedScripts.Add(script);
                script.enabled = false;
            }
        }
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        pausePanel.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;

        foreach (MonoBehaviour script in pausedScripts)
        {
            if (script != null)
                script.enabled = true;
        }

        pausedScripts.Clear();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    void OnDestroy()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}