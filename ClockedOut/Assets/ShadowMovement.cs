using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowMovement : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 1.5f;
    public float stopDistance = 1.2f;
    public GameObject deathPanel;
    public AudioSource jumpscareAudio;
    public AudioSource monsterFootstepAudio;

    private bool playerCaught = false;

    void Update()
    {
        if (playerCaught)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

            return;
        }

        if (player == null) return;
        
        if (Time.timeScale == 0f)
        {
            if (monsterFootstepAudio != null)
            {
                monsterFootstepAudio.Stop();
            }

            return;
        }

        Vector3 target = player.position;
        target.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, target);

        if (distance > stopDistance)
        {
            if (monsterFootstepAudio != null && !monsterFootstepAudio.isPlaying)
            {
                monsterFootstepAudio.Play();
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            transform.LookAt(target);
        }
        else if (Time.timeScale > 0f)
        {
            playerCaught = true;

            if (monsterFootstepAudio != null)
            {
                monsterFootstepAudio.Stop();
            }
            if (jumpscareAudio != null)
            {
                jumpscareAudio.Play();
            }

            if (deathPanel != null)
            {
                deathPanel.SetActive(true);
            }

            Time.timeScale = 0f;
        }
    }
}