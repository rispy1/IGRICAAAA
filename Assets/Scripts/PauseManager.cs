using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public GameObject gameOverPanel;
    
    private bool isPaused = false;
    private Health playerHealth; // Referenca za dodatnu sigurnost

    void Start()
    {
        // Pronalazimo igrača na početku
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // PROVERA 1: Da li je GameOver panel već uključen?
            // PROVERA 2: Da li je igrač mrtav (preko skripte)?
            bool isPlayerDead = playerHealth != null && playerHealth.GetCurrentHealth() <= 0;

            if (!gameOverPanel.activeSelf && !isPlayerDead)
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }
    }

    public void PauseGame()
    {
        // Dodatna zaštita: ne dozvoli pauzu ako je igrač upravo umro
        if (gameOverPanel.activeSelf) return;

        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        
        // Sakrij kursor/otključaj ga zavisno od tvojih postavki
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        
        // Vraćamo vreme na 1 samo ako nas GameOver panel ne blokira
        if (!gameOverPanel.activeSelf)
        {
            Time.timeScale = 1f;
        }

        isPaused = false;
        
        // Ako imaš igru gde se kursor krije tokom igranja:
        // Cursor.visible = false;
        // Cursor.lockState = CursorLockMode.Locked;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MMenu"); 
    }

    public void QuitGame()
    {
        Debug.Log("Igrica se gasi...");
        Application.Quit();
    }
}