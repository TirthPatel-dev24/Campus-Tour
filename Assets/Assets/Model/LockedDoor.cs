using UnityEngine;
using TMPro;  // Required for TextMeshPro

public class LockedDoor : MonoBehaviour
{
    public TextMeshProUGUI lockedDoorText; // Assign your UI Text element in Inspector
    private bool isPlayerNear = false;

    private void Start()
    {
        if (lockedDoorText != null)
        {
            lockedDoorText.gameObject.SetActive(false); // Hide text at start
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
        }
    }

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            ShowLockedMessage();
        }
    }

    private void ShowLockedMessage()
    {
        if (lockedDoorText != null)
        {
            lockedDoorText.text = "This door is locked";
            lockedDoorText.gameObject.SetActive(true);
            Invoke("HideLockedMessage", 1f); // Hide after 1 second
        }
    }

    private void HideLockedMessage()
    {
        if (lockedDoorText != null)
        {
            lockedDoorText.gameObject.SetActive(false);
        }
    }
}
