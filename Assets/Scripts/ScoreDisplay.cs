using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private string prefix = "Score: ";

    private void Awake()
    {
        if (scoreText == null)
        {
            scoreText = GetComponent<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        GameScore.ScoreChanged += HandleScoreChanged;
        HandleScoreChanged(GameScore.CurrentScore);
    }

    private void OnDisable()
    {
        GameScore.ScoreChanged -= HandleScoreChanged;
    }

    private void HandleScoreChanged(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = $"{prefix}{score}";
        }
    }
}
