using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    public AudioSource footstepAudio;
    public float stepInterval = 0.45f;

    private float stepTimer;
    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;

        bool isMoving = movement.magnitude > 0.001f;

        if (isMoving)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                if (footstepAudio != null)
                {
                    footstepAudio.Play();
                }

                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }

        lastPosition = transform.position;
    }
}