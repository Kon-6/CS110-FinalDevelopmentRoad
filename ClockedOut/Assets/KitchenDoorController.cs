
using UnityEngine;
using UnityEngine.InputSystem;

public class KitchenDoorController : MonoBehaviour
{
    public Transform leftHinge;
    public Transform rightHinge;
    public Transform player;

    public float interactDistance = 3f;
    public float doorSpeed = 3f;

    private bool isOpen = false;
    private AudioSource doorAudio;
    public void OpenForMonster()
    {
        if (!isOpen)
        {
            isOpen = true;

            if (doorAudio != null)
                doorAudio.Play();
        }
    }

    void Start()
    {
        doorAudio = GetComponent<AudioSource>();
    }
    void Update()
    {
        if (player == null || leftHinge == null || rightHinge == null)
            return;

        float distance = Vector3.Distance(
            player.position, transform.position);

        if (distance <= interactDistance &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            isOpen = !isOpen;
            if (doorAudio != null)
                doorAudio.Play();
        }

        float leftAngle = isOpen ? -90f : 0f;
        float rightAngle = isOpen ? 90f : 0f;

        leftHinge.localRotation = Quaternion.Slerp(
            leftHinge.localRotation,
            Quaternion.Euler(0, leftAngle, 0),
            Time.deltaTime * doorSpeed);

        rightHinge.localRotation = Quaternion.Slerp(
            rightHinge.localRotation,
            Quaternion.Euler(0, rightAngle, 0),
            Time.deltaTime * doorSpeed);
    }
}
