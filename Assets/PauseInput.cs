using UnityEngine;

public class PauseInput : MonoBehaviour
{
    public GameObject pauseCanvas; // Prevuci PauseCanvas ovde

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Ako je ugasen, upali ga i pokreni pauzu
            if (!pauseCanvas.activeSelf)
            {
                pauseCanvas.SetActive(true);
                pauseCanvas.GetComponent<SimplePause>().TogglePause();
            }
            else
            {
                pauseCanvas.GetComponent<SimplePause>().TogglePause();
            }
        }
    }
}