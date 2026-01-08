using UnityEngine;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    public Text rankText;
    public Text totalKillsText;
    public Text highScoreText;

    void OnEnable()
    {
        UpdateStats();
    }

    public void UpdateStats()
    {
        string rankName = DataManager.GetRankName();
        int totalKills = DataManager.GetTotalKills();
        int highScore = DataManager.GetHighScore();

        if (rankText != null) 
            rankText.text = "RANK: " + rankName;
        
        if (totalKillsText != null) 
            totalKillsText.text = "TOTAL KILLS: " + totalKills.ToString();
        
        if (highScoreText != null) 
            highScoreText.text = "BEST RUN: " + highScore.ToString();
    }
}