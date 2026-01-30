using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 50f;
    public Animator zombieAnimator;  
    public string deathAnimationTrigger = "Die";  // death trigger

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            
            Die();
        }
    }

    void Die()
    {
        if (zombieAnimator != null)
        {
            zombieAnimator.SetTrigger(deathAnimationTrigger);
        }

        // Disable components that interfere
        GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;
        GetComponent<Collider>().enabled = false;

        // Disable this script to stop taking more damage
        this.enabled = false;
        
        // Destroy krnn delay ekk ynw
        Destroy(gameObject, 4f);
        FindObjectOfType<GameOverManager>().AddKill();
    }

}
