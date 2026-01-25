using System.Threading.Tasks;
using UnityEngine;

public class Cible : MonoBehaviour
{
    [SerializeField] float maxHealth = 1;
    float currentHealth;
    [SerializeField] GameObject[] fences;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void OnTriggerEnter(Collider other)
    {
        Cible cible = other.GetComponent<Cible>();
        if (cible != null)
        {

            cible.TakeDamage(1);

            Destroy(gameObject);
        }
    }

    public async Task TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            foreach (GameObject fence in fences)
            {
                if (fence != null) fence.SetActive(false);
            }
            
            Destroy(gameObject);
        }
    }

}
