using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class SecondDotClick : MonoBehaviour, IPointerClickHandler
{
    public string sceneName = "SampleScene"; // Scene to load

    public void OnPointerClick(PointerEventData eventData)
    {
        PlayerPrefs.SetInt("shouldAutoClick", 1); // Set flag
        PlayerPrefs.Save(); // Save the value
        SceneManager.LoadScene(sceneName); // Load scene
    }
}

