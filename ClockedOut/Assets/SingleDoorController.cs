using UnityEngine;
using UnityEngine.InputSystem;

public class SingleDoorController : MonoBehaviour
{
    public Transform player;
    public float interactDistance = 2f;
    public float doorSpeed = 3f;
    public float openAngle = 90f;

    public bool requiresOfficeKey = false;

    private bool isOpen = false;
    private bool isUnlocked = false;
    private AudioSource doorAudio;

    public void OpenForMonster()
    {
        if (requiresOfficeKey && !isUnlocked)
            return;

        if (!isOpen)
        {
            isOpen = true;

            if (doorAudio != null)
                doorAudio.Play();
        }
    }

    public void UnlockOffice()
    {
        isUnlocked = true;
        Debug.Log("Manager's office unlocked!");
    }

    public bool IsLocked()
    {
        return requiresOfficeKey && !isUnlocked;
    }

    void Start()
    {
        doorAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            player.position, transform.position);

        if (distance <= interactDistance &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (IsLocked())
            {
                Debug.Log("Locked. I need the office key.");
            }
            else
            {
                isOpen = !isOpen;

                if (doorAudio != null)
                    doorAudio.Play();
            }
        }

        float targetAngle = isOpen ? openAngle : 0f;

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            Quaternion.Euler(0, targetAngle, 0),
            Time.deltaTime * doorSpeed);
    }
}