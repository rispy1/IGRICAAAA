using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RankNotification : MonoBehaviour
{
    public static RankNotification instance;

    [Header("UI Reference")]
    public Text rankText;           
    public CanvasGroup canvasGroup; 

    [Header("Podešavanja")]
    public float fadeSpeed = 2f;    
    public float displayDuration = 2f; 

    void Awake()
    {
        if (instance == null) instance = this;
        // Opciono: DontDestroyOnLoad(gameObject); // Ako želiš da notifikacija preživi promenu scena
        
        if (canvasGroup != null) canvasGroup.alpha = 0;
    }

    public void ShowRankUp(string newRankName)
    {
        if (rankText == null || canvasGroup == null) return;

        StopAllCoroutines();
        rankText.text = "NEW RANK: " + newRankName;
        StartCoroutine(FadeInAndOut());
    }

    IEnumerator FadeInAndOut()
    {
        // 1. FADE IN - koristi unscaledDeltaTime (ne zavisi od pauze)
        while (canvasGroup.alpha < 1)
        {
            canvasGroup.alpha += Time.unscaledDeltaTime * fadeSpeed;
            yield return null;
        }

        // 2. ČEKAJ - koristi Realtime (ne zavisi od pauze)
        yield return new WaitForSecondsRealtime(displayDuration);

        // 3. FADE OUT - koristi unscaledDeltaTime
        while (canvasGroup.alpha > 0)
        {
            canvasGroup.alpha -= Time.unscaledDeltaTime * fadeSpeed;
            yield return null;
        }
        
        canvasGroup.alpha = 0;
    }
}