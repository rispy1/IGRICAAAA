using UnityEngine;

public class Crosshair : MonoBehaviour
{
    void Start()
    {
        // Sakriva sistemski kursor miša da se ne vide dva
        Cursor.visible = false;
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0; // Drži ga u 2D ravni
        transform.position = mousePos;
    }
}