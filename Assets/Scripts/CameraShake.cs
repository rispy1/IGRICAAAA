using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;
    private Vector3 originalPos;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void OnEnable()
    {
        originalPos = transform.localPosition;
    }

    // Ova funkcija sada precizno koristi duration i magnitude koji joj se pošalju
    public void Shake(float duration, float magnitude, bool canShake)
    {
        if (canShake)
        {
            StopAllCoroutines();
            StartCoroutine(PerformShake(duration, magnitude));
        }
    }

    IEnumerator PerformShake(float duration, float magnitude)
    {
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.unscaledDeltaTime; // Koristimo unscaled da shake radi i tokom HitStop-a

            yield return null;
        }

        transform.localPosition = originalPos;
    }
}