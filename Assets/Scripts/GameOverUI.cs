using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private ProjectileThrower projectileThrower;
    [SerializeField] private TowerPlacement towerPlacement;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private bool hideOnStart = true;

    private void Awake()
    {
        ResolveReferences();
    }

    private void Start()
    {
        if (hideOnStart)
        {
            SetVisible(false);
        }
        else
        {
            UpdateScoreText();
        }
    }

    public void Show()
    {
        UpdateScoreText();
        SetVisible(true);
        StopGameplay();
        DestroyActiveEnemiesAndProjectiles();
    }

    public void Retry()
    {
        SetVisible(false);
        GameScore.Reset();
        DestroyActiveEnemiesAndProjectiles();
        DestroyPlacedTowers();
        if (playerHealth != null)
        {
            playerHealth.ResetHealth();
        }

        if (enemySpawner != null)
        {
            enemySpawner.BeginSpawning();
        }

        if (projectileThrower != null)
        {
            projectileThrower.enabled = true;
        }

        if (towerPlacement != null)
        {
            towerPlacement.enabled = true;
        }
    }

    private void ResolveReferences()
    {
        if (root == null)
        {
            root = gameObject;
        }

        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        if (projectileThrower == null)
        {
            projectileThrower = FindFirstObjectByType<ProjectileThrower>();
        }

        if (towerPlacement == null)
        {
            towerPlacement = FindFirstObjectByType<TowerPlacement>();
        }

        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {GameScore.CurrentScore}";
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"High Score: {GameScore.HighScore}";
        }
    }

    private void SetVisible(bool visible)
    {
        if (root != null)
        {
            root.SetActive(visible);
        }
    }

    private void StopGameplay()
    {
        if (enemySpawner != null)
        {
            enemySpawner.StopSpawning();
        }

        if (projectileThrower != null)
        {
            projectileThrower.enabled = false;
        }

        if (towerPlacement != null)
        {
            towerPlacement.enabled = false;
        }
    }

    private void DestroyActiveEnemiesAndProjectiles()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }

        Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsSortMode.None);
        foreach (Projectile projectile in projectiles)
        {
            if (projectile != null)
            {
                Destroy(projectile.gameObject);
            }
        }

        TowerProjectile[] towerProjectiles = FindObjectsByType<TowerProjectile>(FindObjectsSortMode.None);
        foreach (TowerProjectile towerProjectile in towerProjectiles)
        {
            if (towerProjectile != null)
            {
                Destroy(towerProjectile.gameObject);
            }
        }
    }

    private void DestroyPlacedTowers()
    {
        Tower[] towers = FindObjectsByType<Tower>(FindObjectsSortMode.None);
        foreach (Tower tower in towers)
        {
            if (tower != null)
            {
                Destroy(tower.gameObject);
            }
        }
    }
}
