using UnityEngine;
using TMPro;  // Required for TextMeshPro

public class RoomTextDisplay : MonoBehaviour
{
    public GameObject textPanel;
    public TextMeshProUGUI roomText;  // Assign your UI Text element in Inspector
    public string roomMessage = "This is a room"; // Custom message per room
    private bool isTextVisible = false; // Track text visibility

    private void Start()
    {
        if (roomText != null)
        {
            roomText.gameObject.SetActive(false); // Hide text at start
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure player has the "Player" tag
        {
            isTextVisible = !isTextVisible; // Toggle visibility
            roomText.text = roomMessage;
            textPanel.SetActive(true);
            roomText.gameObject.SetActive(isTextVisible);
        }
        
    }
    
}
