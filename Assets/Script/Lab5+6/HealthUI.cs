using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Text healthText; // hoặc TMP_Text

    void Start()
    {
        playerHealth.OnHealthChanged += UpdateHealthUI;
    }

    void UpdateHealthUI(int currentHealth)
    {
        healthText.text = "Health: " + currentHealth;
    }

    void OnDestroy()
    {
        playerHealth.OnHealthChanged -= UpdateHealthUI;
    }
}
