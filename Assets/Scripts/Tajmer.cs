using UnityEngine;
using UnityEngine.UI; // Obavezno za Legacy Text

public class Tajmer : MonoBehaviour
{
    public Text tekstZaVreme; // Ovde prevuci VremeTekst iz Hierarchy
    private float protekloVreme = 0f;

    void Update()
    {
        // Vreme teče od 0 na gore
        protekloVreme += Time.deltaTime;

        // Računamo minute i sekunde
        int minuti = Mathf.FloorToInt(protekloVreme / 60);
        int sekunde = Mathf.FloorToInt(protekloVreme % 60);

        // Ispisujemo u formatu 00:00
        // {0:00} znači: uzmi prvi broj i uvek prikaži dve cifre
        tekstZaVreme.text = string.Format("{0:00}:{1:00}", minuti, sekunde);
    }
}