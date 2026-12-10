
using UnityEngine;

public class MonsterHeadTwitch : MonoBehaviour
{
    public Transform head;

    public float twitchAngle = 15f;
    public float minDelay = 1.5f;
    public float maxDelay = 4f;
    public float twitchDuration = 0.15f;

    private float nextTwitch;
    private float twitchEnd;
    private float direction;

    void Start()
    {
        nextTwitch = Time.time + Random.Range(minDelay, maxDelay);
    }

    void LateUpdate()
    {
        if (head == null)
            return;

        if (Time.time >= nextTwitch)
        {
            direction = Random.value > 0.5f ? 1f : -1f;
            twitchEnd = Time.time + twitchDuration;

            nextTwitch = twitchEnd +
                Random.Range(minDelay, maxDelay);
        }

        if (Time.time < twitchEnd)
        {
            float strength = Mathf.Clamp01(
                (twitchEnd - Time.time) / twitchDuration);

            head.localRotation *= Quaternion.Euler(
                0f, 0f, twitchAngle * direction * strength);
        }
    }
}
