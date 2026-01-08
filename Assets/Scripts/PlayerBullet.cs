using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public static bool isPierceActive = false;
    private Transform player;
    public float maxDistance = 50f; 

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player != null && Vector3.Distance(transform.position, player.position) > maxDistance)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Ako udari Enemy - nanosi štetu
        if (other.CompareTag("Enemy"))
        {
            Health h = other.GetComponent<Health>();
            if (h != null) h.TakeDamage(1);

            if (!isPierceActive) Destroy(gameObject);
        }
        // 2. PROLAZAK: Ako udari u protivnički metak, samo prođe kroz njega
        else if (other.CompareTag("EnemyBullet"))
        {
            return; // Ovo omogućava prolazak bez zaustavljanja
        }
        // 3. Zidovi i prepreke (Sve što nije Player i nije drugi Trigger)
        else if (!other.CompareTag("Player") && !other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}