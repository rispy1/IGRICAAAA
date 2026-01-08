using UnityEngine;
using UnityEngine.UI;

public class FloatingStaminaBar : MonoBehaviour
{
    private Slider slider;
    private Canvas canvas;

    void Awake()
    {
        slider = GetComponent<Slider>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void UpdateBar(float current, float max)
    {
        // Ako je stamina puna, ugasi bar
        if (current >= max)
        {
            canvas.enabled = false;
        }
        else
        {
            // Ako se puni, upali bar i osveži vrednost
            canvas.enabled = true;
            slider.maxValue = max;
            slider.value = current;
        }
    }
}