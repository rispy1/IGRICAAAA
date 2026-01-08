using UnityEngine;
using UnityEngine.UI; 
using System.Collections;
using System.Collections.Generic;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager instance;

    // --- POWER-UP STATS ---
    public static bool hasExplosiveFinish = false;
    public static bool hasBerserkerRage = false;
    public static bool hasVampiricTouch = false; 
    private int vampiricKills = 0; 

    [Header("UI Reference")]
    public GameObject powerUpPanel;
    public GameObject upgradeNotificationText;
    public GameObject deathScreen; 

    [Header("Legacy Timer System")]
    public Transform timerContainer; 
    public GameObject timerPrefab;    

    private bool isMenuOpen = false;

    private Button[] optionButtons;
    private Image[] optionImages;

    private int activeShields = 0;
    private int activeWindRunners = 0;
    private int activeDoubleTaps = 0; 

    [Header("Kartice Slike")]
    public Sprite bullet2Card;
    public Sprite pierceCard;
    public Sprite shieldCard;
    public Sprite windCard;
    public Sprite regenCard;
    public Sprite timeWarpCard;
    public Sprite doubleTapCard;
    public Sprite secondChanceCard; 
    public Sprite explosiveFinishCard; 
    public Sprite berserkerCard; 
    public Sprite vampiricCard;

    private List<int> availableUpgradeIndexes = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

    void Awake()
    {
        if (instance == null) instance = this;
        activeShields = 0;
        activeWindRunners = 0;
        activeDoubleTaps = 0;
        hasExplosiveFinish = false;
        hasBerserkerRage = false;
        hasVampiricTouch = false;
        vampiricKills = 0;
    }

    void Update()
    {
        if (deathScreen != null && deathScreen.activeSelf)
        {
            if (upgradeNotificationText != null && upgradeNotificationText.activeSelf)
                upgradeNotificationText.SetActive(false);
            return; 
        }

        // Koristimo ScoreManager.availableUpgrades za proveru
        if (ScoreManager.availableUpgrades > 0 && Input.GetKeyDown(KeyCode.U) && !isMenuOpen)
        {
            if (IsPlayerAlive()) OpenPowerUpMenu();
            else
            {
                if (upgradeNotificationText != null) upgradeNotificationText.SetActive(false);
            }
        }
    }

    private bool IsPlayerAlive()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Health hp = player.GetComponent<Health>();
            if (hp != null) return hp.GetCurrentHealth() > 0;
        }
        return false;
    }

    public void NotifyUpgradeAvailable()
    {
        if (IsPlayerAlive() && (deathScreen == null || !deathScreen.activeSelf))
        {
            if (upgradeNotificationText != null) 
            {
                upgradeNotificationText.SetActive(true);
                // Opciono: ažuriranje teksta da piše broj (npr: "UPGRADE AVAILABLE (3)")
                Text t = upgradeNotificationText.GetComponent<Text>();
                if(t != null) t.text = "UPGRADE AVAILABLE (" + ScoreManager.availableUpgrades + ")";
            }
        }
    }

    public void OpenPowerUpMenu()
    {
        if (powerUpPanel == null || availableUpgradeIndexes.Count == 0) return;

        isMenuOpen = true;
        powerUpPanel.SetActive(true);
        if (upgradeNotificationText != null) upgradeNotificationText.SetActive(false);

        optionButtons = powerUpPanel.GetComponentsInChildren<Button>(true);
        foreach (Button b in optionButtons) b.gameObject.SetActive(false);

        optionImages = new Image[optionButtons.Length];
        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionImages[i] = optionButtons[i].GetComponent<Image>();
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        List<int> selectedIDs = new List<int>();
        if (availableUpgradeIndexes.Contains(10)) selectedIDs.Add(10);

        List<int> pool = new List<int>(availableUpgradeIndexes);
        if (selectedIDs.Contains(10)) pool.Remove(10);

        while (selectedIDs.Count < 3 && pool.Count > 0)
        {
            int randIdx = Random.Range(0, pool.Count);
            selectedIDs.Add(pool[randIdx]);
            pool.RemoveAt(randIdx);
        }

        for (int i = 0; i < selectedIDs.Count; i++)
        {
            int upgradeID = selectedIDs[i];
            optionButtons[i].gameObject.SetActive(true);

            if (upgradeID == 0) optionImages[i].sprite = bullet2Card;
            else if (upgradeID == 1) optionImages[i].sprite = pierceCard;
            else if (upgradeID == 2) optionImages[i].sprite = shieldCard;
            else if (upgradeID == 3) optionImages[i].sprite = windCard;
            else if (upgradeID == 4) optionImages[i].sprite = regenCard;
            else if (upgradeID == 5) optionImages[i].sprite = timeWarpCard;
            else if (upgradeID == 6) optionImages[i].sprite = doubleTapCard;
            else if (upgradeID == 7) optionImages[i].sprite = secondChanceCard; 
            else if (upgradeID == 8) optionImages[i].sprite = explosiveFinishCard;
            else if (upgradeID == 9) optionImages[i].sprite = berserkerCard;
            else if (upgradeID == 10) optionImages[i].sprite = vampiricCard;

            int finalID = upgradeID;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => ApplyPowerUp(finalID));
        }
    }

    void ApplyPowerUp(int index)
    {
        Health playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();

        switch (index)
        {
            case 0:
                PlayerMovement.bulletCount += 2;
                if (PlayerMovement.bulletCount >= 10)
                {
                    PlayerMovement.bulletCount = 10;
                    availableUpgradeIndexes.Remove(0);
                }
                break;
            case 1:
                PlayerBullet.isPierceActive = true;
                availableUpgradeIndexes.Remove(1);
                break;
            case 2: StartCoroutine(PowerUpTimerRoutine("SHIELD", 30f, 2)); break;
            case 3: StartCoroutine(PowerUpTimerRoutine("WIND RUNNER", 30f, 3)); break;
            case 4:
                if (playerHealth != null)
                {
                    playerHealth.FullHeal();
                }
                break;
            case 5: StartCoroutine(PowerUpTimerRoutine("TIME WARP", 10f, 5)); break;
            case 6: StartCoroutine(PowerUpTimerRoutine("DOUBLE TAP", 30f, 6)); break;
            case 7: 
                Health.hasSecondChance = true; 
                availableUpgradeIndexes.Remove(7); 
                break;
            case 8: 
                hasExplosiveFinish = true;
                availableUpgradeIndexes.Remove(8);
                break;
            case 9:
                hasBerserkerRage = true;
                availableUpgradeIndexes.Remove(9);
                break;
            case 10:
                hasVampiricTouch = true;
                vampiricKills = 0; 
                availableUpgradeIndexes.Remove(10);
                break;
        }

        // --- NOVO: TROŠENJE I ČUVANJE ---
        ScoreManager.availableUpgrades--; // Smanji za jedan

        powerUpPanel.SetActive(false);
        isMenuOpen = false;

        if (index != 5) Time.timeScale = 1f;
        
        Cursor.lockState = CursorLockMode.Confined;

        // Ako ima još upgrade-a na čekanju, ponovo pokaži notifikaciju
        if (ScoreManager.availableUpgrades > 0)
        {
            NotifyUpgradeAvailable();
        }
    }

    public void RegisterVampiricKill()
    {
        if (!hasVampiricTouch) return;
        vampiricKills++;
        if (vampiricKills >= 10)
        {
            vampiricKills = 0;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Health hp = player.GetComponent<Health>();
                if (hp != null && hp.GetCurrentHealth() < hp.maxHealth)
                {
                    hp.AddHealth(1);
                }
            }
        }
    }

    public void StartReviveShieldTimer(float duration)
    {
        StartCoroutine(PowerUpTimerRoutine("REVIVE SHIELD", duration, 2));
    }

    private IEnumerator PowerUpTimerRoutine(string label, float duration, int typeIndex)
    {
        GameObject timerObj = Instantiate(timerPrefab, timerContainer);
        if (timerObj == null) yield break;
        
        Text timerText = timerObj.GetComponent<Text>();
        Color originalColor = timerText != null ? timerText.color : Color.white;
        float timeLeft = duration;

        if (typeIndex == 2) { activeShields++; PlayerMovement.isInvincible = true; }
        if (typeIndex == 3) { activeWindRunners++; PlayerMovement.hasInfiniteDash = true; }
        if (typeIndex == 6) { activeDoubleTaps++; PlayerMovement.isDoubleTapActive = true; } 
        
        if (typeIndex == 5)
        {
            Time.timeScale = 0.5f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }

        while (timeLeft > 0)
        {
            if (deathScreen != null && deathScreen.activeSelf)
            {
                if (typeIndex == 2) activeShields = 0;
                if (typeIndex == 3) activeWindRunners = 0;
                if (typeIndex == 6) activeDoubleTaps = 0;
                Destroy(timerObj);
                yield break; 
            }

            if (isMenuOpen || Time.timeScale == 0)
            {
                yield return null;
                continue;
            }

            if (timerText != null)
            {
                timerText.text = label + ": " + timeLeft.ToString("F1") + "s";
                if (timeLeft <= 5f)
                    timerText.color = (Mathf.Round(timeLeft * 10f) % 2 == 0) ? Color.red : originalColor;
            }
            
            yield return new WaitForSecondsRealtime(0.1f);
            timeLeft -= 0.1f;
        }

        if (typeIndex == 2) 
        {
            activeShields--;
            if (activeShields <= 0) { activeShields = 0; PlayerMovement.isInvincible = false; }
        }
        
        if (typeIndex == 3) 
        {
            activeWindRunners--;
            if (activeWindRunners <= 0) { activeWindRunners = 0; PlayerMovement.hasInfiniteDash = false; }
        }

        if (typeIndex == 6) 
        {
            activeDoubleTaps--;
            if (activeDoubleTaps <= 0) { activeDoubleTaps = 0; PlayerMovement.isDoubleTapActive = false; }
        }

        if (typeIndex == 5)
        {
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }

        if (timerObj != null) Destroy(timerObj);
    }
}