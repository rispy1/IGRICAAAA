using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // PROMENA: Niz prefaba umesto jednog
    [Header("Modeli Neprijatelja")]
    public GameObject[] enemyPrefabs; 
    
    [Header("Postavke Spawnovanja")]
    public float initialSpawnRate = 3.0f; 
    public float minSpawnRate = 0.8f;     
    public int maxEnemiesAtOnce = 20;     
    
    [Header("Težina")]
    public float difficultyIncreaseInterval = 10f; 
    public float spawnRateDecrease = 0.2f;         
    
    private float nextSpawnTime;
    private float currentSpawnRate;
    private float difficultyTimer;

    void Start()
    {
        currentSpawnRate = initialSpawnRate;
        difficultyTimer = difficultyIncreaseInterval;
        nextSpawnTime = Time.time + 2f;
    }

    void Update()
    {
        difficultyTimer -= Time.deltaTime;
        if (difficultyTimer <= 0)
        {
            if (currentSpawnRate > minSpawnRate)
            {
                currentSpawnRate -= spawnRateDecrease;
                Debug.Log("Težina povećana! Novi Spawn Rate: " + currentSpawnRate);
            }
            difficultyTimer = difficultyIncreaseInterval;
        }

        if (Time.time >= nextSpawnTime)
        {
            int currentEnemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
            
            if (currentEnemyCount < maxEnemiesAtOnce)
            {
                SpawnEnemy();
            }

            nextSpawnTime = Time.time + currentSpawnRate;
        }
    }

    void SpawnEnemy()
    {
        // Provera da li si uopšte ubacio prefabe u listu da ne bi pukla igra
        if (enemyPrefabs.Length == 0) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        float spawnDistance = 12f; 
        Vector3 spawnPos = player.transform.position + (Vector3)(randomDir * spawnDistance);

        // KLJUČNA IZMENA: Bira nasumičan broj između 0 i broja neprijatelja u listi
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        
        // Stvara nasumično izabranog neprijatelja
        Instantiate(enemyPrefabs[randomIndex], spawnPos, Quaternion.identity);
    }
}