using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float moveSpeed = 1f;
    [SerializeField, Min(0f)] private float reachDistance = 0.2f;

    public void Initialize(Transform targetTransform, float speed)
    {
        target = targetTransform;
        moveSpeed = Mathf.Max(0f, speed);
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

        Destroy(gameObject);
    }
}
