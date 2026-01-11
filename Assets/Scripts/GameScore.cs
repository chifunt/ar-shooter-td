using UnityEngine;
using System;

public static class GameScore
{
    private const string HighScoreKey = "HighScore";

    public static int CurrentScore { get; private set; }

    public static int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);

    public static event Action<int> ScoreChanged;

    public static void Reset()
    {
        CurrentScore = 0;
        ScoreChanged?.Invoke(CurrentScore);
    }

    public static void AddScore(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        CurrentScore += amount;
        ScoreChanged?.Invoke(CurrentScore);
        if (CurrentScore > HighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, CurrentScore);
        }
    }
}
