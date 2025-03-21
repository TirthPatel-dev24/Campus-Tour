using UnityEngine;
using UnityEngine.UI;

public class ChangeLocationUI : MonoBehaviour
{
    public GameObject locationMenu;  // Reference to the UI Panel
    public Button changeLocationButton; // Reference to the button
    private bool isAutoClicking = false; // Flag to prevent 'M' interference

    void Start()
    {
        locationMenu.SetActive(false);
        LockCursor(true);

        // Add button click event
        changeLocationButton.onClick.AddListener(ToggleMenu);

        // Check if we should auto-click
        if (PlayerPrefs.GetInt("shouldAutoClick", 0) == 1)
        {
            PlayerPrefs.SetInt("shouldAutoClick", 0); // Reset flag
            PlayerPrefs.Save();
            isAutoClicking = true; // Prevent M from working temporarily
            Invoke("AutoClickButton", 0.5f); // Click after 0.5 sec
        }
    }

    void Update()
    {
        // Allow 'M' key only if it's not auto-clicking
        if (!isAutoClicking && Input.GetKeyDown(KeyCode.M))
        {
            ToggleMenu();
        }
    }

    void AutoClickButton()
    {
        changeLocationButton.onClick.Invoke(); // Simulate button click
        isAutoClicking = false; // Allow 'M' key to work normally after auto-click
    }

    void ToggleMenu()
    {
        bool isActive = !locationMenu.activeSelf;
        locationMenu.SetActive(isActive);
        LockCursor(!isActive);
    }

    void LockCursor(bool shouldLock)
    {
        Cursor.lockState = shouldLock ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !shouldLock;
    }
}
