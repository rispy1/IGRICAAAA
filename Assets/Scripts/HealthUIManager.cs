using UnityEngine;
using UnityEngine.UI;

public class HealthUIManager : MonoBehaviour
{
    public static HealthUIManager instance;
    public Image healthImage; 

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void UpdateHealthUI(int currentHealth)
    {
        if (healthImage == null) return;

        if (currentHealth == 3)
        {
            // 3 HP: Puna Zelena
            healthImage.color = new Color(0f, 1f, 0f, 1f); 
        }
        else if (currentHealth == 2)
        {
            // 2 HP: Puna Žuta
            healthImage.color = new Color(1f, 1f, 0f, 1f); 
        }
        else if (currentHealth == 1)
        {
            // 1 HP: Crvena i 50% providna (Alpha = 0.5)
            healthImage.color = new Color(1f, 0f, 0f, 0.5f); 
        }
        else
        {
            // 0 HP: Potpuno nevidljivo
            healthImage.color = new Color(0f, 0f, 0f, 0f); 
        }
    }
}