using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DamageTextControl : MonoBehaviour
{
    private Text myText;
    private Vector3 originalPos;

    void Awake()
    {
        myText = GetComponent<Text>();
        originalPos = transform.localPosition;
    }

    public void ShowDamage(int amount)
    {
        StopAllCoroutines(); // Resetuj ako je već bio pokrenut
        transform.localPosition = originalPos; // Vrati na početnu poziciju
        
        myText.text = "-" + amount.ToString();
        myText.color = (amount >= 4) ? Color.red : Color.yellow;
        
        gameObject.SetActive(true);
        StartCoroutine(HideAfterTime());
    }

    IEnumerator HideAfterTime()
    {
        float timer = 0;
        while (timer < 1f)
        {
            // Neka tekst malo "lebdi" nagore dok nestaje
            transform.localPosition += new Vector3(0, 0.5f * Time.deltaTime, 0);
            timer += Time.deltaTime;
            yield return null;
        }
        gameObject.SetActive(false);
    }
}