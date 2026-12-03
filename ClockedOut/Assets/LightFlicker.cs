using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public float minIntensity = 2f;
    public float maxIntensity = 8f;
    public float flickerSpeed = 0.3f;

    private Light ceilingLight;
    private float timer;

    void Start()
    {
        ceilingLight = GetComponent<Light>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= flickerSpeed)
        {
            ceilingLight.intensity =
                Random.Range(minIntensity, maxIntensity);

            timer = 0f;
        }
    }
}