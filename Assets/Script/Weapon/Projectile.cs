using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float damage = 1f;
    public float speed = 10f;
    private Vector3 velocity;
    Player shooter;

    public void Launch(Vector3 startPosition, Vector3 initialVelocity)
    {
        transform.position = startPosition;
        velocity = initialVelocity;
    }

    void Update()
    {
        transform.position += velocity * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Collision détectée avec : {other.gameObject.name}");

        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Debug.Log("Player touché");
            player.TakeDamage(damage);
            if (shooter != null)
            {
                Debug.Log("Appel OnProjectileHit");
                shooter.OnProjectileHit();
            }
            Destroy(gameObject);
            return;
        }

        Target target = other.GetComponent<Target>();
        if (target != null)
        {
            Debug.Log("Target touché");
            target.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        Cible cible = other.GetComponent<Cible>();
        if (cible != null)
        {
            Debug.Log("Cible touché");
            cible.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        Props prop = other.GetComponent<Props>();
        if (prop != null)
        {
            Debug.Log("Prop touché");
            prop.TakeDamage(damage);
            if (shooter != null)
            {
                Debug.Log("Appel OnProjectileHit");
                shooter.OnProjectileHit();
            }
            Destroy(gameObject);
            return;
        }

        Destroy(gameObject);
    }

    public void SetShooter(Player player)
    {
        shooter = player;
    }
}
