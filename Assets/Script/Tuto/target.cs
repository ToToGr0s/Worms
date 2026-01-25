using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] float maxHealth = 1;
    float currentHealth;

    TutoManager gameManager;

    void Awake()
    {
        currentHealth = maxHealth;
        gameManager = FindObjectOfType<TutoManager>();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            gameManager?.OnTargetDestroyed();
            Destroy(gameObject);
        }
    }
}
