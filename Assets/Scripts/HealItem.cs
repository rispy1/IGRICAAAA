using UnityEngine;
using System.Collections; // Obavezno dodaj ovo zbog Coroutine!

public class HealItem : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        // Pokrećemo proces tajmera i nestajanja čim se srce stvori
        StartCoroutine(LifeTimer());
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            
            if (playerHealth != null)
            {
                playerHealth.FullHeal();
                Destroy(gameObject); 
            }
        }
    }

    // Posebna funkcija koja kontroliše vreme i bljeskanje
    IEnumerator LifeTimer()
    {
        // 1. Čekaj 5 sekundi dok srce miruje
        yield return new WaitForSeconds(5f);

        // 2. Sledećih 5 sekundi bljeskaj (ukupno 10 sekundi života)
        float timer = 0;
        float totalBlinkTime = 5f;

        while (timer < totalBlinkTime)
        {
            // Isključi/uključi vidljivost (bljeskanje)
            spriteRenderer.enabled = !spriteRenderer.enabled;

            // Brzina bljeskanja se ubrzava kako vreme ističe
            float blinkSpeed = (timer < 3f) ? 0.2f : 0.1f; 
            
            yield return new WaitForSeconds(blinkSpeed);
            timer += blinkSpeed;
        }

        // 3. Na kraju uništi srce
        Destroy(gameObject);
    }
}