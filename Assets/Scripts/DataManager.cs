using UnityEngine;

public static class DataManager
{
    private const string TOTAL_KILLS_KEY = "TotalKills";
    private const string HIGH_SCORE_KEY = "HighScore";

    public static void AddKills(int amount)
    {
        // 1. Proveravamo čin pre dodavanja
        string stariRank = GetRankName();

        // 2. DODAVANJE: Ovde amount MORA biti 1 (to rešavamo u Health skripti)
        int trenutnaUbistva = GetTotalKills();
        PlayerPrefs.SetInt(TOTAL_KILLS_KEY, trenutnaUbistva + amount);
        PlayerPrefs.Save();

        // 3. Proveravamo čin nakon dodavanja
        string noviRank = GetRankName();

        // 4. Pop-up se aktivira samo ako je noviRank drugačiji od starog
        if (stariRank != noviRank && RankNotification.instance != null)
        {
            RankNotification.instance.ShowRankUp(noviRank);
            Debug.Log("RANK UP: " + noviRank);
        }
    }

    public static void CheckHighScore(int currentRunKills)
    {
        int best = GetHighScore();
        if (currentRunKills > best)
        {
            PlayerPrefs.SetInt(HIGH_SCORE_KEY, currentRunKills);
            PlayerPrefs.Save();
        }
    }

    public static int GetTotalKills() { return PlayerPrefs.GetInt(TOTAL_KILLS_KEY, 0); }
    public static int GetHighScore() { return PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0); }

    public static string GetRankName()
    {
        int total = GetTotalKills();
        
        // Ovde su tvoje granice. Igrač je "Rookie" dok ne skupi 10 kilova (0-9).
        // Tek na 10. killu on postaje "Recruit".
        if (total < 10) return "Rookie";
        if (total < 30) return "Recruit";
        if (total < 60) return "Private";
        if (total < 100) return "Soldier";
        if (total < 150) return "Warrior";
        if (total < 200) return "Elite Soldier";
        if (total < 250) return "Veteran";
        if (total < 360) return "Commando";
        if (total < 450) return "Assassin";
        if (total < 550) return "Slayer";
        if (total < 700) return "Gladiator";
        if (total < 900) return "Knight";
        if (total < 1200) return "Champion";
        if (total < 1500) return "Master";
        if (total < 2000) return "Grandmaster";
        if (total < 2700) return "Warlord";
        if (total < 3500) return "Overlord";
        if (total < 4500) return "Immortal";
        if (total < 6000) return "Demigod";
        return "Legendary God"; 
    }
}