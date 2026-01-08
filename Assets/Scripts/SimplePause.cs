using UnityEngine;

public class SimplePause : MonoBehaviour
{
    public GameObject pausePanel; // Ovde prevuci PausePanel
    private bool isPaused = false;
    private Health playerHealth; 

    void Start()
    {
        // Na pocetku gasimo CEO Canvas objekat da ne blokira mis
        gameObject.SetActive(false); 

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerHealth = player.GetComponent<Health>();
    }

    void Update()
    {
        // Ova skripta se nece pokretati dok je PauseCanvas ugasen, 
        // zato cemo proveru tastera staviti na poseban objekat ili 
        // koristiti poseban trik.
    }

    public void TogglePause()
    {
        if (playerHealth != null && playerHealth.IsDead()) return;

        isPaused = !isPaused;
        
        if (isPaused)
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            gameObject.SetActive(false); // Gasimo ceo Canvas da ne smeta
        }
    }
}