using UnityEngine;
using UnityEngine.UI; // Neophodno za Slider

public class PlayerDash : MonoBehaviour
{
    public Slider dashSlider; 
    public float dashCooldown = 3f;
    private float dashTimer;
    private bool canDash = true;

    void Start()
    {
        // Na početku isključujemo slider da se ne vidi dok je dash spreman
        if (dashSlider != null)
        {
            dashSlider.gameObject.SetActive(false);
            dashSlider.value = 1;
        }
    }

    void Update()
    {
        if (!canDash)
        {
            dashTimer += Time.deltaTime;
            
            if (dashSlider != null)
                dashSlider.value = dashTimer / dashCooldown;

            if (dashTimer >= dashCooldown)
            {
                canDash = true;
                // Kada se napuni, ponovo sakrijemo slider
                if (dashSlider != null)
                    dashSlider.gameObject.SetActive(false);
            }
        }

        // Provera za Shift (Levi ili Desni)
        if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && canDash)
        {
            PerformDash();
        }
    }

    void PerformDash()
    {
        canDash = false;
        dashTimer = 0f;

        if (dashSlider != null)
        {
            dashSlider.value = 0;
            dashSlider.gameObject.SetActive(true); // Uključi slider čim krene cooldown
        }

        // Ovde dodaj svoju silu za kretanje
        Debug.Log("Dash aktiviran!");
    }
}