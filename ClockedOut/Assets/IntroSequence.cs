using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class IntroSequence : MonoBehaviour
{
    public Image introPanel;
    public TMP_Text introText;
    public TMP_Text objectiveText;
    public GameObject player;

    private List<MonoBehaviour> controls = new();

    private Coroutine objectiveCoroutine;
    private bool introFinished = false;

    void Awake()
    {
        introPanel.color = Color.black;
        introText.alpha = 0f;

        if (objectiveText != null)
            objectiveText.alpha = 0f;

        foreach (MonoBehaviour script in
            player.GetComponentsInChildren<MonoBehaviour>())
        {
            if (script == null || !script.enabled)
                continue;

            string scriptName = script.GetType().Name;

            if (scriptName == "PlayerMovement" ||
                scriptName == "MouseLook" ||
                scriptName == "PlayerInteract" ||
                scriptName == "FlashLightToggle")
            {
                controls.Add(script);
                script.enabled = false;
            }
        }
    }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(2f);

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.unscaledDeltaTime;
            introText.alpha = Mathf.Clamp01(timer);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(2f);

        timer = 0f;

        while (timer < 3f)
        {
            timer += Time.unscaledDeltaTime;

            float alpha = Mathf.Clamp01(1f - timer / 3f);

            introPanel.color = new Color(0, 0, 0, alpha);
            introText.alpha = Mathf.Clamp01(1f - timer);

            yield return null;
        }

        foreach (MonoBehaviour script in controls)
        {
            if (script != null)
                script.enabled = true;
        }

        introPanel.gameObject.SetActive(false);

        introFinished = true;

        ShowObjective("Find out what happened.");
    }

    public void ShowObjective(string message)
    {
        if (!introFinished || objectiveText == null)
            return;

        HideObjective();

        objectiveCoroutine = StartCoroutine(
            DisplayObjective(message));
    }

    public void HideObjective()
    {
        if (objectiveCoroutine != null)
        {
            StopCoroutine(objectiveCoroutine);
            objectiveCoroutine = null;
        }

        if (objectiveText != null)
        {
            objectiveText.alpha = 0f;
            objectiveText.gameObject.SetActive(false);
        }
    }

    IEnumerator DisplayObjective(string message)
    {
        objectiveText.gameObject.SetActive(true);
        objectiveText.text = message;
        objectiveText.alpha = 0f;

        if (message == "RUN.")
            objectiveText.color = Color.red;
        else
            objectiveText.color = Color.white;

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime;
            objectiveText.alpha = Mathf.Clamp01(timer);
            yield return null;
        }

        yield return new WaitForSeconds(5f);

        timer = 0f;

        while (timer < 2f)
        {
            timer += Time.deltaTime;

            objectiveText.alpha =
                Mathf.Clamp01(1f - timer / 2f);

            yield return null;
        }

        objectiveText.gameObject.SetActive(false);
        objectiveCoroutine = null;
    }
}