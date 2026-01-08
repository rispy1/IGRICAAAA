using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    // --- POWER-UP SISTEM VARIJABLE ---
    public static bool isInvincible = false;
    public static bool hasInfiniteDash = false;
    public static bool isDoubleTapActive = false; 
    public static int bulletCount = 1; 

    [Header("Kretanje i Fizika")]
    public float moveSpeed = 20f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 mousePos;

    [Header("Dash Settings")]
    public float dashForce = 15f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f; 
    private bool isDashing = false;
    private bool canDash = true;

    [Header("UI")]
    public FloatingStaminaBar staminaBar;

    [Header("Pucanje i Oružja")]
    public InventoryManager invManager; 
    public GameObject bulletPrefab;    
    public GameObject rocketPrefab;    
    public Transform firePoint;
    public float bulletForce = 20f;

    [Header("Cooldowns Oružja")]
    public float fireRateNormal = 0.2f;
    public float fireRateRocket = 1.0f; 
    private float nextFireTime = 0f;

    private Health playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<Health>();

        if (staminaBar != null) staminaBar.UpdateBar(1, 1);
        nextFireTime = 0f; 

        isInvincible = false;
        hasInfiniteDash = false;
        isDoubleTapActive = false;
        Health.hasSecondChance = false; 
        bulletCount = 1; 
    }

    void Update()
{
    mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

    // --- NOVI SISTEM PUCANJA ---
    int aktivanSlot = (invManager != null) ? invManager.ProveriSlot() : 1;

    if (aktivanSlot == 1)
    {
        // Bullet zahteva poseban klik za svaki pucanj
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }
    else
    {
        // Rakete i ostalo možeš da držiš (pucaće tempom koji diktira fireRateRocket)
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
        }
    }
    // ---------------------------

    if (Input.GetKeyDown(KeyCode.LeftShift) && moveInput.magnitude > 0)
    {
        if (canDash || hasInfiniteDash)
        {
            StartCoroutine(PerformDash());
        }
    }

    if (isDashing) return;

    moveInput.x = Input.GetAxisRaw("Horizontal");
    moveInput.y = Input.GetAxisRaw("Vertical");
}

    void FixedUpdate()
    {
        Vector2 lookDir = mousePos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;

        if (isDashing) return;
        rb.AddForce(moveInput.normalized * moveSpeed);
    }

    IEnumerator PerformDash()
    {
        canDash = false;
        isDashing = true;
        rb.linearVelocity = Vector2.zero;

        if (staminaBar != null && !hasInfiniteDash) staminaBar.UpdateBar(0, dashCooldown);

        rb.AddForce(moveInput.normalized * dashForce, ForceMode2D.Impulse);
        yield return new WaitForSecondsRealtime(dashDuration);
        isDashing = false;

        if (hasInfiniteDash)
        {
            if (staminaBar != null) staminaBar.UpdateBar(dashCooldown, dashCooldown);
            canDash = true;
            yield break;
        }

        float timer = 0;
        while (timer < dashCooldown)
        {
            if (hasInfiniteDash) break;
            timer += Time.unscaledDeltaTime; 
            if (staminaBar != null) staminaBar.UpdateBar(timer, dashCooldown);
            yield return null; 
        }

        if (staminaBar != null) staminaBar.UpdateBar(dashCooldown, dashCooldown);
        canDash = true;
    }

    void Shoot()
    {
        ExecuteFullAttack();

        if (isDoubleTapActive)
        {
            Invoke("ExecuteFullAttack", 0.1f);
        }

        int aktivanSlot = (invManager != null) ? invManager.ProveriSlot() : 1;
        float baseDelay = (aktivanSlot == 1) ? fireRateNormal : fireRateRocket;

        // --- BERSERKER RAGE LOGIKA ---
        if (PowerUpManager.hasBerserkerRage && playerHealth != null)
        {
            float healthRatio = (float)playerHealth.GetCurrentHealth() / playerHealth.maxHealth;
            float multiplier = Mathf.Clamp(healthRatio + 0.1f, 0.4f, 1f);
            baseDelay *= multiplier;
        }

        nextFireTime = Time.time + baseDelay;
    }

    void ExecuteFullAttack()
    {
        if (invManager == null || firePoint == null) return;

        int aktivanSlot = invManager.ProveriSlot();
        GameObject projektil = (aktivanSlot == 1) ? bulletPrefab : rocketPrefab;

        if (projektil == null) return;

        // --- CAMERA SHAKE UKLONJEN ODAVDE DA NE TRESE PRI PUCANJU ---

        float spreadAngle = 30f; 

        if (bulletCount > 1)
        {
            for (int i = 0; i < bulletCount; i++)
            {
                float angleStep = spreadAngle / (bulletCount - 1);
                float shotAngle = -(spreadAngle / 2f) + (i * angleStep);
                CreateBullet(projektil, shotAngle);
            }
        }
        else
        {
            CreateBullet(projektil, 0f);
        }
    }

    void CreateBullet(GameObject prefab, float angleOffset)
    {
        Quaternion rotation = firePoint.rotation * Quaternion.Euler(0, 0, angleOffset);
        GameObject noviMetak = Instantiate(prefab, firePoint.position, rotation);
        Rigidbody2D brb = noviMetak.GetComponent<Rigidbody2D>();
        
        if (brb != null)
        {
            brb.AddForce(noviMetak.transform.up * bulletForce, ForceMode2D.Impulse);
            
            // --- FIZIČKI RECOIL UKLONJEN ODAVDE DA BROD NE MRDA UNAZAD ---
            // rb.AddForce(-firePoint.up * (1.5f / bulletCount), ForceMode2D.Impulse);
        }
    }

    public bool IsDashing() => isDashing;
}