using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InventoryManager : MonoBehaviour
{
    [Header("UI Elementi")]
    public RectTransform selector; 
    public RectTransform slot1;    
    public RectTransform slot2;    

    [Header("Ikonice za oružja")]
    public Image ikona1; 
    public Image ikona2; 

    [Header("Weapon Switch Pop-out")]
    public Text switchText;         // Ubaci Text UI ovde
    public CanvasGroup textGroup;  // Dodaj CanvasGroup na taj Text i ubaci ga ovde
    public string imeOruzja1 = "PRIMARY"; // Možeš promeniti imena
    public string imeOruzja2 = "SECONDARY";

    [Header("Podešavanja")]
    public int trenutniSlot = 1; 
    private float sledecaPromenaTime = 0f; 
    public float cooldownPromene = 3f;     

    private Coroutine fadeCoroutine;

    void Start()
    {
        trenutniSlot = 1;
        if (selector != null && slot1 != null)
        {
            selector.position = slot1.position;
        }

        // Sakrij tekst na početku
        if (textGroup != null) textGroup.alpha = 0f;
    }

    void Update()
    {
        // --- LOGIKA ZA VIZUELNO ODBROJAVANJE ---
        if (Time.time < sledecaPromenaTime)
        {
            float protekloVreme = (sledecaPromenaTime - Time.time) / cooldownPromene;
            float fillVrednost = 1f - protekloVreme;

            if (trenutniSlot == 1)
            {
                ikona2.fillAmount = fillVrednost;
                ikona2.color = new Color(1, 1, 1, 0.4f);
                ikona1.fillAmount = 1f;
                ikona1.color = Color.white;
            }
            else
            {
                ikona1.fillAmount = fillVrednost;
                ikona1.color = new Color(1, 1, 1, 0.4f);
                ikona2.fillAmount = 1f;
                ikona2.color = Color.white;
            }
        }
        else
        {
            ikona1.fillAmount = 1f;
            ikona2.fillAmount = 1f;
            ikona1.color = Color.white;
            ikona2.color = Color.white;
        }

        // --- PROMENA SLOTA ---
        if (Input.GetMouseButtonDown(1)) 
        {
            if (Time.time >= sledecaPromenaTime)
            {
                PromeniSlot();
                sledecaPromenaTime = Time.time + cooldownPromene;
            }
        }
    }

    void PromeniSlot()
    {
        string aktivnoIme = "";

        if (trenutniSlot == 1)
        {
            trenutniSlot = 2;
            if (selector != null) selector.position = slot2.position;
            aktivnoIme = imeOruzja2;
        }
        else
        {
            trenutniSlot = 1;
            if (selector != null) selector.position = slot1.position;
            aktivnoIme = imeOruzja1;
        }

        // POKRENI EFEKAT
        if (switchText != null && textGroup != null)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeWeaponText(aktivnoIme));
        }
    }

    IEnumerator FadeWeaponText(string tekst)
{
    // Ovde dodajemo "Weapon : " ispred imena oružja
    switchText.text = "Weapon : " + tekst;
    
    switchText.gameObject.SetActive(true);

    // 1. POPOUT (Brzo povećanje i Alpha na 1)
    float t = 0;
    while (t < 1)
    {
        t += Time.deltaTime * 6f; 
        textGroup.alpha = t;
        switchText.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.1f, t);
        yield return null;
    }

    // 2. PAUZA
    yield return new WaitForSeconds(0.6f);

    // 3. FADE OUT
    while (t > 0)
    {
        t -= Time.deltaTime * 2.5f;
        textGroup.alpha = t;
        yield return null;
    }

    switchText.gameObject.SetActive(false);
}

    public int ProveriSlot() => trenutniSlot;
}