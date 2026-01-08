using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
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
        // 1. Ako udari Igrača
        if (other.CompareTag("Player"))
        {
            Health h = other.GetComponent<Health>();
            if (h != null) h.TakeDamage(1);
            Destroy(gameObject);
        }
        // 2. PROLAZAK: Ako udari u igračev metak, prođe kroz njega
        else if (other.CompareTag("Bullet"))
        {
            return; // Ovo omogućava prolazak
        }
        // 3. Prolazi i kroz druge neprijatelje da ne smetaju jedan drugom
        else if (other.CompareTag("Enemy"))
        {
            return;
        }
        // 4. Udari u zid
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}