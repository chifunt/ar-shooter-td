using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float moveSpeed = 1f;
    [SerializeField, Min(0f)] private float reachDistance = 0.2f;

    private PlayerHealth playerHealth;

    public void Initialize(Transform targetTransform, float speed, PlayerHealth health)
    {
        target = targetTransform;
        moveSpeed = Mathf.Max(0f, speed);
        playerHealth = health;
    }

    private void Awake()
    {
        if (target == null && Camera.main != null)
        {
            target = Camera.main.transform;
        }
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        if (Vector3.Distance(transform.position, target.position) <= reachDistance)
        {
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }

            Destroy(gameObject);
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    public void HandleHitByProjectile(Component projectile)
    {
        if (projectile != null)
        {
            Destroy(projectile.gameObject);
        }

        GameScore.AddScore(1);
        Destroy(gameObject);
    }
}
