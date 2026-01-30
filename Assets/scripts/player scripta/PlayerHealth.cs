using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public Slider healthBarSlider; 
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        healthBarSlider.maxValue = maxHealth;
        healthBarSlider.value = currentHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        healthBarSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        FindObjectOfType<GameOverManager>().PlayerDied();
        Debug.Log("Player Died!");
        //gameObject.SetActive(false);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
       
        player.GetComponent<playerlook>().enabled = false;
        

    }

}
