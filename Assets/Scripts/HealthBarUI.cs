using UnityEngine;
using UnityEngine.UI; // Needed for Slider and Image

public class HealthBarUI : MonoBehaviour
{
    public Slider healthBarSlider;
    public HealthAndDamage targetHealth; // Reference to the character's health script

    void Start()
    {
        // Ensure the components are linked
        if (healthBarSlider == null)
        {
            healthBarSlider = GetComponent<Slider>();
        }
        // Set max value on start
        if (targetHealth != null)
        {
            healthBarSlider.maxValue = targetHealth.maxHealth;
        }
    }

    void Update()
    {
        if (targetHealth != null && healthBarSlider != null)
        {
            // Update the slider's value to the current health
            healthBarSlider.value = targetHealth.currentHealth;
        }
    }
}