using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Postavke Zdravlja")]
    public int maxHealth = 3;
    public bool isGodMode = false; 
    private int currentHealth;
    private bool isDead = false;
    private SpriteRenderer sr;
    
    public static bool hasSecondChance = false;

    [Header("Floating Text")]
    public GameObject damageTextPrefab; 

    [Header("Heal Drop (Samo za Enemy)")]
    public GameObject healPrefab; 

    [Header("VFX (Eksplozija)")]
    public GameObject shardPrefab; 

    private PlayerMovement playerMovement;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = GetComponentInChildren<SpriteRenderer>();

        if (gameObject.CompareTag("Player"))
        {
            playerMovement = GetComponent<PlayerMovement>();
            if (HealthUIManager.instance != null)
                HealthUIManager.instance.UpdateHealthUI(currentHealth);
        }
    }

    public int GetCurrentHealth() { return currentHealth; }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        // --- LOGIKA ZA IGRAČA ---
        if (gameObject.CompareTag("Player"))
        {
            if (isGodMode || PlayerMovement.isInvincible) return; 
            if (playerMovement != null && playerMovement.IsDashing()) return; 

            if (sr != null)
            {
                StopCoroutine("FlashRedEffect");
                StartCoroutine(FlashRedEffect());
            }
            
            StartCoroutine(HitStop(0.07f)); 
        }
        // --- LOGIKA ZA NEPRIJATELJA ---
        else
        {
            if (sr != null) StartCoroutine(FlashColor(Color.red));
        }

        currentHealth -= damage;

        // Prikaz damage teksta
        DamageTextControl dmgControl = GetComponentInChildren<DamageTextControl>(true);
        if (dmgControl != null) dmgControl.ShowDamage(damage);

        if (gameObject.CompareTag("Player") && HealthUIManager.instance != null)
        {
            HealthUIManager.instance.UpdateHealthUI(currentHealth);
        }

        if (currentHealth <= 0)
        {
            if (gameObject.CompareTag("Player") && hasSecondChance) RevivePlayer();
            else Die();
        }
    }

    IEnumerator FlashRedEffect()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    public void FullHeal()
    {
        if (isDead) return;
        currentHealth = maxHealth;
        if (sr != null) StartCoroutine(FlashColor(Color.green));
        if (gameObject.CompareTag("Player") && HealthUIManager.instance != null)
            HealthUIManager.instance.UpdateHealthUI(currentHealth);
    }

    public void AddHealth(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (sr != null) StartCoroutine(FlashColor(Color.green));
        if (gameObject.CompareTag("Player") && HealthUIManager.instance != null)
            HealthUIManager.instance.UpdateHealthUI(currentHealth);
    }

    IEnumerator FlashColor(Color col)
    {
        if (sr == null) yield break;
        sr.color = col;
        yield return new WaitForSeconds(0.15f);
        sr.color = Color.white;
    }

    IEnumerator HitStop(float duration)
    {
        if (Time.timeScale <= 0) yield break;
        float originalTimeScale = 1f; 
        Time.timeScale = 0.05f; 
        yield return new WaitForSecondsRealtime(duration);
        if (Time.timeScale > 0 && !isDead) Time.timeScale = originalTimeScale; 
    }

    void Die()
    {
        if (isDead) return; 
        isDead = true;
        if (gameObject.CompareTag("Player")) HandlePlayerDeath();
        else HandleEnemyDeath();
    }

    void HandlePlayerDeath()
    {
        if (playerMovement != null) playerMovement.enabled = false;
        if (sr != null) sr.enabled = false; 
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        if (rb != null) { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
        SpawnShards(20, Color.cyan);
        StartCoroutine(PlayerDeathSequence());
    }

    void HandleEnemyDeath()
    {
        if (PowerUpManager.instance != null) PowerUpManager.instance.RegisterVampiricKill();
        if (PowerUpManager.hasExplosiveFinish) ExplodeOnDeath();
        DataManager.AddKills(1); 
        if (ScoreManager.instance != null) ScoreManager.instance.AddPoint();
        try { KillCounter.AddKill(); } catch { }
        StatsUI ui = Object.FindFirstObjectByType<StatsUI>();
        if (ui != null) ui.UpdateStats();
        SpawnShards(6, Color.white);
        if (healPrefab != null && Random.Range(0, 100) < 20)
            Instantiate(healPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void RevivePlayer() 
    { 
        hasSecondChance = false; 
        currentHealth = 1; 
        if (HealthUIManager.instance != null) HealthUIManager.instance.UpdateHealthUI(currentHealth); 
        if (sr != null) StartCoroutine(FlashColor(Color.green)); 
        if (PowerUpManager.instance != null) PowerUpManager.instance.StartReviveShieldTimer(5f); 
        else StartCoroutine(TemporaryInvincibility(5f)); 
    }

    IEnumerator TemporaryInvincibility(float duration) 
    { 
        PlayerMovement.isInvincible = true; 
        yield return new WaitForSeconds(duration); 
        PlayerMovement.isInvincible = false; 
    }

    void ExplodeOnDeath() 
    { 
        float radius = 2.5f; 
        int dmg = 1; 
        for (int i = 0; i < 12; i++) 
        { 
            float angle = i * Mathf.PI * 2 / 12; 
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)); 
            GameObject shard = Instantiate(shardPrefab, transform.position, Quaternion.identity); 
            SpriteRenderer shardSr = shard.GetComponent<SpriteRenderer>(); 
            if (shardSr != null) shardSr.color = new Color(1, 0.5f, 0); 
            Rigidbody2D shardRb = shard.GetComponent<Rigidbody2D>(); 
            if (shardRb != null) shardRb.AddForce(dir * 12f, ForceMode2D.Impulse); 
        } 
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, radius); 
        foreach (var hit in hitColliders) 
        { 
            if (hit.CompareTag("Enemy") && hit.gameObject != gameObject) 
            { 
                Health targetHp = hit.GetComponent<Health>(); 
                if (targetHp != null) targetHp.TakeDamage(dmg); 
            } 
        } 
    }

    void SpawnShards(int count, Color color)
    {
        if (shardPrefab == null) return;
        for (int i = 0; i < count; i++)
        {
            GameObject shard = Instantiate(shardPrefab, transform.position, Quaternion.identity);
            SpriteRenderer shardSr = shard.GetComponent<SpriteRenderer>();
            if (shardSr != null && color != Color.white) shardSr.color = color;
            Rigidbody2D shardRb = shard.GetComponent<Rigidbody2D>();
            if (shardRb != null)
            {
                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                shardRb.AddForce(randomDirection * Random.Range(5f, 15f), ForceMode2D.Impulse);
            }
        }
    }

    IEnumerator PlayerDeathSequence()
    {
        Time.timeScale = 0.25f;
        yield return new WaitForSecondsRealtime(1.2f);
        if (ScoreManager.instance != null) ScoreManager.instance.ShowFinalScore();
        GameOverManager gom = Object.FindFirstObjectByType<GameOverManager>();
        if (gom != null) gom.ShowGameOver();
        Time.timeScale = 0f;
    }

    public bool IsDead() { return isDead; }
}