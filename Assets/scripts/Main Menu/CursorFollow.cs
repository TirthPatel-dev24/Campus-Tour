using UnityEngine;

public class CursorFollow : MonoBehaviour
{
    public RectTransform cursorImage; // Assign the Cursor UI Image

    void Start()
    {
        // Hide system cursor and use our custom cursor
        Cursor.visible = false;
    }

    void Update()
    {
        // Get the mouse position in screen space
        Vector2 mousePos = Input.mousePosition;

        // Move the UI cursor to follow the mouse
        cursorImage.position = mousePos + new Vector2(10, -10); // Adjust X and Y offsets

    }
}
