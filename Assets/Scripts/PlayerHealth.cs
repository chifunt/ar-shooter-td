using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 5;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private GameOverUI gameOverUI;

    private int currentHealth;
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        UpdateHpText();

        if (gameOverUI == null)
        {
            gameOverUI = FindFirstObjectByType<GameOverUI>();
        }
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || currentHealth <= 0 || isDead)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - amount);
        UpdateHpText();
        GameAudio.Instance?.PlayPlayerDamaged(transform.position);

        if (currentHealth == 0)
        {
            isDead = true;
            GameAudio.Instance?.PlayPlayerDeath(transform.position);
            if (gameOverUI != null)
            {
                gameOverUI.Show();
            }
            else
            {
                Debug.LogWarning("PlayerHealth: GameOverUI not assigned.");
            }
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        UpdateHpText();
    }

    private void UpdateHpText()
    {
        if (hpText != null)
        {
            hpText.text = $"HP: {currentHealth}";
        }
    }
}
