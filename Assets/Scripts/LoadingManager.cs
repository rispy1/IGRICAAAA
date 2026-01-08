using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro; // Ako koristiš TextMeshPro

public class LoadingManager : MonoBehaviour
{
    public string sceneToLoad = "Gameplay"; // Ime tvoje glavne scene
    public TextMeshProUGUI loadingText; // Prevuci tekst ovde
    public Slider progressBar; // Opciono: ako želiš loading bar

    void Start()
    {
        // Pokrećemo proces učitavanja čim se scena otvori
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneToLoad);

        // Dokle god učitavanje traje
        while (!operation.isDone)
        {
            // Izračunaj napredak (ide od 0 do 0.9, pa skaliramo na 0-1)
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            
            if (progressBar != null)
                progressBar.value = progress;

            // Opciono: Menjanje teksta da izgleda "živo"
            loadingText.text = "Initializing... " + (progress * 100f).ToString("F0") + "%";

            yield return null; // Čekaj sledeći frejm
        }
    }
}