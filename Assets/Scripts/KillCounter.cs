using UnityEngine;
using UnityEngine.UI;

public class KillCounter : MonoBehaviour
{
    public static int currentKills; 
    public Text scoreText; 

    void Start()
    {
        currentKills = 0;
        UpdateUI();
    }

    public static void AddKill()
{
    // 1. Povećavamo lokalni broj za 1 (SCORE na ekranu)
    currentKills++;

    // 2. Dodajemo tačno JEDAN kill u trajnu memoriju
    // Bez obzira na health enemija, ovdje šaljemo broj 1
    DataManager.AddKills(1); 

    // 3. Vizuelni efekti
    if (TextJuicer.instance != null) TextJuicer.instance.Juice();

    // 4. Osvježavanje UI teksta na ekranu
    KillCounter instance = Object.FindFirstObjectByType<KillCounter>();
    if (instance != null)
    {
        instance.UpdateUI();
    }
}
    public void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "KILLS: " + currentKills.ToString();
        }
    }
}