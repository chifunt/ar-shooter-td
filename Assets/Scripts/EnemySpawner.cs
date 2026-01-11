using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform target;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Spawn Tuning")]
    [SerializeField, Min(0f)] private float enemyMoveSpeed = 1.5f;
    [SerializeField, Min(0.1f)] private float spawnRadius = 3.5f;
    [SerializeField, Min(0.1f)] private float spawnInterval = 2f;
    [SerializeField] private bool autoStart = true;
    [SerializeField, Min(0.1f)] private float minScaleMultiplier = 0.9f;
    [SerializeField, Min(0.1f)] private float maxScaleMultiplier = 1.1f;

    private Coroutine spawnRoutine;

    private void Awake()
    {
        if (target == null && Camera.main != null)
        {
            target = Camera.main.transform;
        }

        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }
    }

    private void OnEnable()
    {
        if (autoStart)
        {
            BeginSpawning();
        }
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    public void SetTarget(Transform targetTransform)
    {
        target = targetTransform;
    }

    public void BeginSpawning()
    {
        if (!CanSpawn())
        {
            Debug.LogWarning("EnemySpawner: Missing target or enemy prefab.");
            return;
        }

        spawnRoutine ??= StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        var wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            SpawnEnemy();
            yield return wait;
        }
    }

    private void SpawnEnemy()
    {
        if (!CanSpawn())
        {
            return;
        }

        Vector2 direction2D = Random.insideUnitCircle.normalized;
        if (direction2D == Vector2.zero)
        {
            direction2D = Vector2.right;
        }

        Vector3 spawnPosition = target.position + new Vector3(direction2D.x, 0f, direction2D.y) * spawnRadius;
        Quaternion lookRotation = Quaternion.LookRotation((target.position - spawnPosition).normalized, Vector3.up);

        GameObject enemyObject = Instantiate(enemyPrefab, spawnPosition, lookRotation);
        float scaleMultiplier = Random.Range(minScaleMultiplier, maxScaleMultiplier);
        enemyObject.transform.localScale *= scaleMultiplier;
        if (enemyObject.TryGetComponent(out Enemy enemy))
        {
            enemy.Initialize(target, enemyMoveSpeed, playerHealth);
        }
    }

    private bool CanSpawn()
    {
        return enemyPrefab != null && target != null;
    }
}
