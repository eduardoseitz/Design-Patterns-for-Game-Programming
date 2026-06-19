using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] 
    private TextMeshProUGUI titleText;
    [SerializeField] 
    private TextMeshProUGUI healthText;
    [SerializeField] 
    private Slider healthSlider; 
    [SerializeField]
    private PlayerHealth playerHealth;

    private void OnEnable()
    {
        playerHealth.OnPlayerTookDamage += UpdateHealthBar;
    }
    
    private void OnDisable()
    {
        playerHealth.OnPlayerTookDamage -= UpdateHealthBar;
    }

    private void UpdateHealthBar(float health, float maxHealth)
    {
        healthText.text = $"{health}/{maxHealth}";
        healthSlider.value = health / maxHealth;
        if (health == 0)
            titleText.text = "You Died!";
    }
}
