using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ShadowMovement : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 1.5f;
    public float stopDistance = 1.2f;
    public GameObject deathPanel;
    public AudioSource jumpscareAudio;
    public AudioSource monsterFootstepAudio;
    public Transform monsterHead;
    public Camera playerCamera;
    public AudioSource monsterBreathingAudio;
    public float jumpscareDuration = 1.2f;
    public Animator monsterAnimator;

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

            StartCoroutine(PlayJumpscare());
        }
    }



    IEnumerator PlayJumpscare()
    {
        if (monsterBreathingAudio != null)
            monsterBreathingAudio.Stop();

        Time.timeScale = 0f;

        if (playerCamera != null && monsterHead != null)
        {
            MouseLook mouseLook =
                playerCamera.GetComponent<MouseLook>();

            if (mouseLook != null)
                mouseLook.enabled = false;

            Light flashlight =
                playerCamera.GetComponentInChildren<Light>();

            if (flashlight != null)
                flashlight.enabled = false;

            Vector3 direction = transform.forward;
            direction.y = 0f;
            direction.Normalize();

            Vector3 cameraPosition =
                monsterHead.position + direction * 0.85f;

            cameraPosition.y += 0.35f;

            playerCamera.transform.position = cameraPosition;
            playerCamera.transform.LookAt(
                monsterHead.position + Vector3.up * 0.25f);

            Quaternion cameraRotation =
                playerCamera.transform.rotation;

            GameObject scareLight =
                new GameObject("JumpscareLight");

            scareLight.transform.SetParent(
                playerCamera.transform, false);

            Light light = scareLight.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.65f, 0.5f);
            light.intensity = 0.3f;
            light.range = 2f;

            if (monsterAnimator != null)
            {
                monsterAnimator.updateMode =
                    AnimatorUpdateMode.UnscaledTime;

                monsterAnimator.Play("MonsterAttack", 0, 0f);
            }

            float timer = 0f;

            while (timer < jumpscareDuration)
            {
                playerCamera.transform.position =
                    cameraPosition +
                    Random.insideUnitSphere * 0.015f;

                playerCamera.transform.rotation =
                    cameraRotation;

                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            Destroy(scareLight);
        }
        else
        {
            yield return new WaitForSecondsRealtime(
                jumpscareDuration);
        }

        if (monsterAnimator != null)
            monsterAnimator.speed = 0f;

        if (deathPanel != null)
            deathPanel.SetActive(true);
    }


}