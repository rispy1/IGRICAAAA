using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Paneli")]
    public GameObject optionsPanel; 
    public GameObject statsPanel;

    [Header("Dugmad")]
    public GameObject statsButton; // OVDE PREVUCI DUGME ZA STATS IZ INSPECTORA

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (statsPanel != null) statsPanel.SetActive(false);
        
        // Osiguravamo da je dugme vidljivo na početku
        if (statsButton != null) statsButton.SetActive(true);
    }

    public void PlayGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Loading");
    }

    // --- STATS SEKCIJA ---
    public void OpenStats()
    {
        if (statsPanel != null)
        {
            statsPanel.SetActive(true);
        }
    }

    public void CloseStats()
    {
        if (statsPanel != null)
        {
            statsPanel.SetActive(false);
        }
    }

    // --- OPTIONS SEKCIJA ---
    public void OpenOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
            
            // KADA SE UPALI OPTIONS, GASIMO STATS DUGME
            if (statsButton != null) statsButton.SetActive(false);
        }
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
            
            // KADA SE UGASE OPTIONS, PONOVO PALIMO STATS DUGME
            if (statsButton != null) statsButton.SetActive(true);
        }
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Debug.Log("Igra se gasi...");
        Application.Quit();
    }
}