using UnityEngine;

public class Shard : MonoBehaviour
{
    void Start()
    {
        // Nasumična brzina i smer
        Vector2 randomDir = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
        float explosionForce = Random.Range(5f, 10f);
        
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(randomDir * explosionForce, ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-50f, 50f)); // Malo rotacije
        }

        // Uništi delove posle 1 sekunde
        Destroy(gameObject, 1f);
    }

    void Update()
    {
        // Postepeno smanjivanje delova pre nego što nestanu
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * 2f);
    }
}