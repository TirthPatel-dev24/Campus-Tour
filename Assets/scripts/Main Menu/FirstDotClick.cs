using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SceneChangeOnClick : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string sceneToLoad = "SampleScene";
    private bool isHovering = false;

    void Update()
    {
        if (isHovering && Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false; // Fixed method name
    }
}
