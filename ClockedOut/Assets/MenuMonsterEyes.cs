using UnityEngine;
using TMPro;
using System.Collections;

public class MenuMonsterEyes : MonoBehaviour
{
    private TMP_Text eyes;

    void Awake()
    {
        eyes = GetComponent<TMP_Text>();
        eyes.alpha = 0f;
    }

    IEnumerator Start()
    {
        while (true)
        {
            // Wait in the darkness
            yield return new WaitForSecondsRealtime(
                Random.Range(10f, 25f));

            // Slowly appear
            yield return FadeEyes(0f, 1f, 1.5f);

            yield return new WaitForSecondsRealtime(1f);

            // Occasionally blink
            if (Random.value < 0.5f)
            {
                eyes.alpha = 0f;

                yield return new WaitForSecondsRealtime(0.18f);

                eyes.alpha = 1f;
            }

            yield return new WaitForSecondsRealtime(1f);

            // Disappear into the darkness
            yield return FadeEyes(1f, 0f, 1.2f);
        }
    }

    IEnumerator FadeEyes(float start, float end, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            eyes.alpha = Mathf.Lerp(
                start, end, timer / duration);

            yield return null;
        }

        eyes.alpha = end;
    }
}