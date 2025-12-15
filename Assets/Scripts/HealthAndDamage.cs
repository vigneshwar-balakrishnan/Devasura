using UnityEngine;
using System.Collections; // Needed for the GameManager restart process

public class HealthAndDamage : MonoBehaviour
{
    public float maxHealth = 100f;
    [HideInInspector] // Hide this in the Inspector, as HealthBarUI handles its display
    public float currentHealth; 
    public Transform opponent; // Reference to the other fighter's Transform

    private Animator animator;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();

        // Find the opponent dynamically if not set in the Inspector
        if (opponent == null)
        {
            // Simple method: look for the other character by Tag/Name
            GameObject[] fighters = GameObject.FindGameObjectsWithTag("Player");
            if (fighters.Length == 2)
            {
                // This logic needs refinement based on your tagging, but serves as a quick placeholder
            }
            // For now, assume it's set in the Inspector on the FighterController!
        }
    }

    public void TakeDamage(float damageAmount)
    {
        // Ignore damage if already dead
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        Debug.Log(gameObject.name + " took " + damageAmount + " damage. Health left: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0; // Ensure health doesn't show negative
            Die();
        }
        else
        {
            // Play the hit animation (Requires a "Hit" Trigger in the Animator)
            if (animator != null)
            {
                animator.SetTrigger("Hit");
            }
        }
    }

    void Die()
    {
        Debug.Log(gameObject.name + " has died!");

        // 1. Stop all character control and physics
        FighterController controller = GetComponent<FighterController>();
        if (controller != null) controller.enabled = false;
        
        CharacterController charController = GetComponent<CharacterController>();
        if (charController != null) charController.enabled = false;
        
        // 2. Play Death Animation
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // 3. Trigger Game Over state in the GameManager (Crucial step)
        // Check for opponent to determine the winner
        if (opponent != null && GameManager.Instance != null)
        {
            // The opponent is the winner
            GameManager.Instance.EndMatch(opponent.gameObject.name);
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.EndMatch("Player 1"); // Default winner if opponent link is missing
        }
    }
}