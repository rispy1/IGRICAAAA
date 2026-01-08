using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public float fireRate = 2f;
    public float bulletSpeed = 10f;

    public GameObject bulletPrefab;
    public Transform firePoint;

    private float nextFire;
    private Rigidbody2D rb;
    private Transform player;
    private Health myHealth;
    private Health playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myHealth = GetComponent<Health>(); 
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) 
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
        }
    }

    // LOGIKA ZA KILLEVE JE SADA ISKLJUČIVO U Health.cs (Die metoda)
    // OnDestroy je uklonjen jer je pravio +9 bag.

    void Update()
    {
        if (Time.timeScale == 0) return;
        if (player == null || (myHealth != null && myHealth.IsDead()) || (playerHealth != null && playerHealth.IsDead())) return;

        if (Time.time > nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }
    }

    void FixedUpdate()
    {
        if (player == null || (myHealth != null && myHealth.IsDead()) || (playerHealth != null && playerHealth.IsDead()))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
        rb.rotation = angle;
    }

    void Shoot()
    {
        if (bulletPrefab && firePoint)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody2D bRb = bullet.GetComponent<Rigidbody2D>();
            if (bRb != null)
            {
                // Napomena: Proveri da li tvoj bulletUp ide u pravom smeru (firePoint.up ili -firePoint.up)
                bRb.linearVelocity = firePoint.up * -bulletSpeed;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health pHealth = collision.gameObject.GetComponent<Health>();
            if (pHealth != null && !pHealth.IsDead()) pHealth.TakeDamage(100);
        }
    }
}