using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetimeSeconds = 8f;

    private void OnEnable()
    {
        if (lifetimeSeconds > 0f)
        {
            Destroy(gameObject, lifetimeSeconds);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryHitEnemy(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryHitEnemy(other);
    }

    private void TryHitEnemy(Collider collider)
    {
        Enemy enemy = collider.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.HandleHitByProjectile(this);
        }
    }
}
