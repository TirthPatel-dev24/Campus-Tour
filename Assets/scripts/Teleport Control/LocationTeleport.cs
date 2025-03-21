using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LocationTeleport : MonoBehaviour
{
    public Transform player;
    public TMP_Dropdown locationDropdown;
    public Button okButton;
    public Button quitButton;

    public GameObject locationMenu;
   


    public Transform lobbyPoint, labPoint, classroomPoint;

    void Start()
    {
        locationMenu.SetActive(false);
        okButton.onClick.AddListener(OnOkButtonClicked);
        quitButton.onClick.AddListener(QuitToMainMenu);

        
    }

    void OnOkButtonClicked()
    {
        int selectedIndex = locationDropdown.value;
        Vector3 targetPosition = player.position;

        switch (selectedIndex)
        {
            case 0:
                targetPosition = lobbyPoint.position;
                break;
            case 1:
                targetPosition = labPoint.position;
                break;
            case 2:
                targetPosition = classroomPoint.position;
                break;
            default:
                Debug.Log("Invalid selection");
                return;
        }

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
            player.position = targetPosition;
            controller.enabled = true;
        }
        else
        {
            Debug.LogError("CharacterController not found on Player!");
        }

        locationMenu.SetActive(false);
        LockCursor(true);
    }

    void QuitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
    void LockCursor(bool shouldLock)
    {
        Cursor.lockState = shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !shouldLock;
    }

    // Open Sound Settings
   

    // Apply Sound Settings and return to game


    // Cancel and return to teleport menu
 
}
