using UnityEngine;
using DG.Tweening;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float moveSpeed = 1f;
    [SerializeField, Min(0f)] private float reachDistance = 0.2f;
    [Header("Squash & Stretch")]
    [SerializeField] private bool enableSquashStretch = true;
    [SerializeField, Min(0.01f)] private float minSquashStretchDuration = 0.3f;
    [SerializeField, Min(0.01f)] private float maxSquashStretchDuration = 1f;
    [SerializeField, Min(0.01f)] private float horizontalScaleMultiplier = 0.9f;
    [SerializeField, Min(0.01f)] private float verticalScaleMultiplier = 1.1f;
    [SerializeField] private Ease squashStretchEase = Ease.InOutSine;
    [SerializeField] private ParticleSystem deathEffectPrefab;

    private PlayerHealth playerHealth;
    private Vector3 baseScale;
    private Tween squashStretchTween;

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

        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        StartSquashStretch();
    }

    private void OnDisable()
    {
        StopSquashStretch();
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
        GameAudio.Instance?.PlayEnemyDestroyed(transform.position);
        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    private void StartSquashStretch()
    {
        if (!enableSquashStretch)
        {
            return;
        }

        StopSquashStretch();

        float duration = Random.Range(minSquashStretchDuration, maxSquashStretchDuration);
        Vector3 squashScale = new Vector3(baseScale.x * verticalScaleMultiplier, baseScale.y * horizontalScaleMultiplier, baseScale.z * verticalScaleMultiplier);
        Vector3 stretchScale = new Vector3(baseScale.x * horizontalScaleMultiplier, baseScale.y * verticalScaleMultiplier, baseScale.z * horizontalScaleMultiplier);

        transform.localScale = squashScale;
        squashStretchTween = transform
            .DOScale(stretchScale, duration)
            .SetEase(squashStretchEase)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void StopSquashStretch()
    {
        if (squashStretchTween != null && squashStretchTween.IsActive())
        {
            squashStretchTween.Kill();
            squashStretchTween = null;
        }

        transform.localScale = baseScale;
    }
}
