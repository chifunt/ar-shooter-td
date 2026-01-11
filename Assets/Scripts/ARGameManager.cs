using UnityEngine;

public class ARGameManager : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Camera arCamera;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private ProjectileThrower projectileThrower;

    private void Awake()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }

    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        if (arCamera == null)
        {
            Debug.LogWarning("ARGameManager: Missing AR camera reference.");
            return;
        }

        GameScore.Reset();

        if (enemySpawner != null)
        {
            enemySpawner.SetTarget(arCamera.transform);
            enemySpawner.BeginSpawning();
        }

        if (projectileThrower != null)
        {
            projectileThrower.SetOrigin(arCamera.transform);
        }
    }

}
