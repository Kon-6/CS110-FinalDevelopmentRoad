using UnityEngine;
using UnityEngine.AI;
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
    public Transform jumpscarePoint;
    public Camera playerCamera;
    public AudioSource monsterBreathingAudio;
    public float jumpscareDuration = 1.2f;
    public Animator monsterAnimator;
    private NavMeshAgent agent;
    public GameObject jumpscareModel;
    public Camera jumpscareCamera;
    public GameObject interactionPrompt;
    public SingleDoorController officeDoor;
    public SingleDoorController storageDoor;
    public SingleDoorController breakRoomDoor;
    public KitchenDoorController kitchenDoor;
    public float doorOpenDistance = 2.5f;

    private bool playerCaught = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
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

        if (officeDoor != null &&
            Vector3.Distance(transform.position,
            officeDoor.transform.position) <= doorOpenDistance)
        {
            officeDoor.OpenForMonster();
        }

        if (storageDoor != null &&
            Vector3.Distance(transform.position,
            storageDoor.transform.position) <= doorOpenDistance)
        {
            storageDoor.OpenForMonster();
        }

        if (breakRoomDoor != null &&
            Vector3.Distance(transform.position,
            breakRoomDoor.transform.position) <= doorOpenDistance)
        {
            breakRoomDoor.OpenForMonster();
        }
        
        if (kitchenDoor != null &&
            Vector3.Distance(transform.position,
            kitchenDoor.transform.position) <= doorOpenDistance)
        {
            kitchenDoor.OpenForMonster();
        }

        Vector3 target = player.position;
        target.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, target);

        bool wallBetween = agent != null &&
            agent.isOnNavMesh &&
            agent.Raycast(target, out NavMeshHit hit);

        if (distance > stopDistance || wallBetween)
        {
            if (monsterFootstepAudio != null && !monsterFootstepAudio.isPlaying)
            {
                monsterFootstepAudio.Play();
            }

            if (agent != null && agent.isOnNavMesh)
            {
                agent.speed = moveSpeed;
                agent.stoppingDistance = stopDistance - 0.2f;
                agent.SetDestination(player.position);
            }
        }
        else if (Time.timeScale > 0f)
        {
            playerCaught = true;
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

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
        Time.timeScale = 0f;

        if (monsterBreathingAudio != null)
            monsterBreathingAudio.Stop();

        if (monsterAnimator != null)
            monsterAnimator.speed = 0f;

        if (interactionPrompt != null)
            interactionPrompt.SetActive(false);

        if (jumpscareModel != null)
            jumpscareModel.SetActive(true);

        if (jumpscareCamera != null)
        {
            jumpscareCamera.gameObject.SetActive(true);

            if (playerCamera != null)
                playerCamera.enabled = false;

            Vector3 originalPosition =
                jumpscareCamera.transform.localPosition;

            float timer = 0f;

            while (timer < jumpscareDuration)
            {
                float progress =
                    Mathf.Clamp01(timer / 0.25f);

                jumpscareCamera.fieldOfView =
                    Mathf.Lerp(30f, 22f, progress);

                jumpscareCamera.transform.localPosition =
                    originalPosition +
                    Random.insideUnitSphere * 0.01f;

                timer += Time.unscaledDeltaTime;

                yield return null;
            }

            jumpscareCamera.transform.localPosition =
                originalPosition;
        }
        else
        {
            yield return new WaitForSecondsRealtime(
                jumpscareDuration);
        }

        if (jumpscareModel != null)
            jumpscareModel.SetActive(false);

        if (deathPanel != null)
            deathPanel.SetActive(true);
    }
}