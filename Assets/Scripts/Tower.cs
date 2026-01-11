using System.Collections;
using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private float fireInterval = 1.5f;
    [SerializeField] private TowerProjectile projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private LayerMask enemyLayers = ~0;

    private readonly Collider[] overlapResults = new Collider[32];
    private Coroutine fireRoutine;

    private void OnValidate()
    {
        detectionRadius = Mathf.Max(0f, detectionRadius);
        fireInterval = Mathf.Max(0.05f, fireInterval);
    }

    private void OnEnable()
    {
        fireRoutine = StartCoroutine(FireLoop());
    }

    private void OnDisable()
    {
        if (fireRoutine != null)
        {
            StopCoroutine(fireRoutine);
            fireRoutine = null;
        }
    }

    private IEnumerator FireLoop()
    {
        var wait = new WaitForSeconds(fireInterval);
        while (true)
        {
            TryFire();
            yield return wait;
        }
    }

    private void TryFire()
    {
        Enemy target = FindClosestEnemy();
        if (target == null || projectilePrefab == null)
        {
            return;
        }

        Transform spawnPoint = muzzle != null ? muzzle : transform;
        Vector3 direction = (target.transform.position - spawnPoint.position).normalized;
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);

        TowerProjectile projectile = Instantiate(projectilePrefab, spawnPoint.position, rotation);
        projectile.Launch(direction);
        GameAudio.Instance?.PlayTowerShoot(spawnPoint.position);
    }

    private Enemy FindClosestEnemy()
    {
        if (detectionRadius <= 0f)
        {
            return null;
        }

        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, detectionRadius, overlapResults, enemyLayers, QueryTriggerInteraction.Ignore);
        if (hitCount == 0)
        {
            return null;
        }

        Enemy closest = null;
        float closestDistanceSqr = detectionRadius * detectionRadius;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = overlapResults[i];
            if (hit == null)
            {
                continue;
            }

            Enemy enemy = hit.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                continue;
            }

            float sqrDistance = (enemy.transform.position - transform.position).sqrMagnitude;
            if (sqrDistance <= closestDistanceSqr)
            {
                closest = enemy;
                closestDistanceSqr = sqrDistance;
            }
        }

        return closest;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
