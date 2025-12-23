using UnityEngine;
using Ilumisoft.HealthSystem;
using Ilumisoft.HealthSystem.UI;

public class EnemyHealth : MonoBehaviour
{
    private Animator animator;
    public bool isDead = false;

    [SerializeField] private Health healthComponent;  // Ilumisoft.HealthSystem.Health
    [SerializeField] private Healthbar healthbar;     // Ilumisoft.HealthSystem.UI.Healthbar

    void Start()
    {
        animator = GetComponent<Animator>();

        // Make sure both components are assigned automatically if possible
        if (healthComponent == null)
            healthComponent = GetComponent<Health>();

        if (healthbar == null)
            healthbar = GetComponentInChildren<Healthbar>();

        // Link the healthbar to this health component if not set manually
        if (healthbar != null && healthbar.Health == null)
            healthbar.Health = healthComponent;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        if (healthComponent != null)
        {
            healthComponent.ApplyDamage(amount);
            Debug.Log("Enemy health: " + healthComponent.CurrentHealth);
        }

        if (healthComponent.CurrentHealth <= 0 && !isDead)
        {
            isDead = true;
            animator.SetTrigger("death");
            Debug.Log("Enemy defeated!");
        }
        else
        {
            animator.SetTrigger("take_damage");
        }
    }
}
