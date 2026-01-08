using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TextJuicer : MonoBehaviour
{
    // Instance omogućava KillCounter-u da lako pronađe ovu skriptu
    public static TextJuicer instance;

    private RectTransform rectTransform;
    private Text textComponent;
    private Vector3 originalScale;
    private Vector3 originalPosition;

    [Header("Postavke Efekta")]
    public float scaleMultiplier = 1.4f; // Koliko se tekst poveća (1.4 = 140%)
    public float duration = 0.1f;        // Brzina pulsa
    public float shakeIntensity = 8f;    // Koliko se jako trese levo-desno

    void Awake()
    {
        instance = this;
        rectTransform = GetComponent<RectTransform>();
        textComponent = GetComponent<Text>();
        originalScale = rectTransform.localScale;
        originalPosition = rectTransform.localPosition;
    }

    public void Juice()
    {
        // Zaustavljamo prethodnu animaciju ako ubiješ više neprijatelja zaredom
        StopAllCoroutines();
        StartCoroutine(AnimateText());
    }

    IEnumerator AnimateText()
    {
        // 1. FAZA: POVEĆANJE (Puls)
        float elapsed = 0;
        Vector3 targetScale = originalScale * scaleMultiplier;

        while (elapsed < duration)
        {
            rectTransform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 2. FAZA: TREŠENJE (Shake) i VRANJANJE
        elapsed = 0;
        while (elapsed < duration)
        {
            // Nasumično pomeranje za shake efekat
            float offsetX = Random.Range(-1f, 1f) * shakeIntensity;
            float offsetY = Random.Range(-1f, 1f) * shakeIntensity;
            rectTransform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0);

            // Postepeno vraćanje skale
            rectTransform.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / duration);
            
            elapsed += Time.deltaTime;
            yield return null;
        }

        // RESET: Vraćanje na tačne originalne vrednosti
        rectTransform.localScale = originalScale;
        rectTransform.localPosition = originalPosition;
    }
}