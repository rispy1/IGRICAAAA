using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public float transitionSpeed = 5f;

    private CanvasGroup canvasGroup;

    void Start()
    {
        Time.timeScale = 1f;
        
        if (gameOverPanel != null)
        {
            // Uzimamo ili dodajemo CanvasGroup za providnost
            canvasGroup = gameOverPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameOverPanel.AddComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            gameOverPanel.transform.localScale = Vector3.one * 0.8f; // Krece od malo manjeg
            gameOverPanel.SetActive(false);
        }
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            // --- KORAK 3: SPAŠAVANJE PODATAKA (Dodato u tvoj originalni kod) ---
            // 1. Uzimamo kilove iz partije (iz tvoje KillCounter skripte)
            int killsThisRun = KillCounter.currentKills;
            
            // 2. Dodajemo ih u ukupnu sumu preko tvog DataManagera
            DataManager.AddKills(killsThisRun);
            
            // 3. Proveravamo rekord
            DataManager.CheckHighScore(killsThisRun);
            // ------------------------------------------------------------------

            gameOverPanel.SetActive(true);
            StartCoroutine(PopOutRoutine());
        }
    }

    IEnumerator PopOutRoutine()
    {
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.unscaledDeltaTime * transitionSpeed;
            
            // Povecavamo providnost
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, progress);
            
            // Povecavamo velicinu (skaliranje) za "pop" efekat
            gameOverPanel.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one, progress);
            
            yield return null;
        }

        // Tek kad se animacija zavrsi, zamrzavamo igru
        Time.timeScale = 0f;
        
        // Obavezno palimo kursor da mozes kliknuti na dugmice
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Respawn()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}