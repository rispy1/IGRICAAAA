using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f; 
    public int damage = 1;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Proveravamo da li je udario u neprijatelja
        if (other.CompareTag("Enemy"))
        {
            Health enemyHealth = other.GetComponent<Health>();
            
            if (enemyHealth != null)
            {
                // Šaljemo štetu - ovo će pokrenuti FlashColor u Health skripti
                enemyHealth.TakeDamage(damage);
            }

            Destroy(gameObject); // Metak nestaje nakon pogotka
        }
        else if (!other.CompareTag("Player")) 
        {
            // Ako udari u bilo šta drugo što nije igrač, uništi metak
            Destroy(gameObject);
        }
    }
}