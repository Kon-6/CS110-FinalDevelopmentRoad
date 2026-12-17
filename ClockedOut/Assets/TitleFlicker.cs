using UnityEngine;
using TMPro;
using System.Collections;

public class TitleFlicker : MonoBehaviour
{
    private TMP_Text title;
    private float originalAlpha;

    void Awake()
    {
        title = GetComponent<TMP_Text>();
        originalAlpha = title.alpha;
    }

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(
                Random.Range(5f, 12f));

            title.alpha = 0.45f;

            yield return new WaitForSecondsRealtime(0.15f);

            title.alpha = originalAlpha;

            yield return new WaitForSecondsRealtime(0.2f);

            title.alpha = 0.7f;

            yield return new WaitForSecondsRealtime(0.18f);

            title.alpha = originalAlpha;
        }
    }

    void OnDisable()
    {
        if (title != null)
            title.alpha = originalAlpha;
    }
}