using UnityEngine;
using UnityEngine.UI; 

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public Text scoreText;      
    public Text finalScoreText; 
    private int score = 0;

    // Logika za pragove
    private int nextUpgradeThreshold = 50; 
    private bool firstUpgradeDone = false;

    // NOVO: Brojač dostupnih upgrade-a koji se čuvaju
    public static int availableUpgrades = 0;

    void Awake() {
        if (instance == null) instance = this;
        availableUpgrades = 0; 
    }

    void Start() { UpdateUI(); }

    public void AddPoint() {
        score += 10; 
        UpdateUI(); 
        
        // Provera pomoću while petlje omogućava da "pokupiš" više upgrade-a odjednom
        while (score >= nextUpgradeThreshold) {
            availableUpgrades++;
            
            if (PowerUpManager.instance != null) 
            {
                PowerUpManager.instance.NotifyUpgradeAvailable();
            }
            
            // Postavljanje sljedećeg praga
            if (!firstUpgradeDone)
            {
                nextUpgradeThreshold = 150; 
                firstUpgradeDone = true;
            }
            else
            {
                nextUpgradeThreshold += 100;
            }
        }
    }

    void UpdateUI() {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    public void ShowFinalScore() {
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore) {
            PlayerPrefs.SetInt("HighScore", score);
            highScore = score;
        }
        if (finalScoreText != null) finalScoreText.text = "Final Score: " + score + "\nBest Score: " + highScore;
    }
}