using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
    public float damage = 15f;
    private bool canDealDamage = false;
    private Collider weaponCollider;

    void Start()
    {
        weaponCollider = GetComponent<Collider>();
        if (weaponCollider != null)
        {
            weaponCollider.isTrigger = true; 
            weaponCollider.enabled = false; // Starts off inactive
        }
    }

    // This method is called by the Animator Event during the swing!
    public void SetDamageActive(bool active)
    {
        canDealDamage = active;
        if (weaponCollider != null)
        {
             weaponCollider.enabled = active;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (canDealDamage)
        {
            HealthAndDamage healthScript = other.GetComponent<HealthAndDamage>();
            
            // Check: Did we hit the opponent, and not ourselves?
            if (healthScript != null && other.transform.root != transform.root) 
            {
                healthScript.TakeDamage(damage);
                
                // Disable damage immediately after a hit
                SetDamageActive(false); 
            }
        }
    }
}