
using UnityEngine;

public class UnknownDifficultyConnector : MonoBehaviour
{
    [Header("References")]
    public UnknownAIManager aiManager;

    public void ApplyCurrentDifficulty()
    {
        if (aiManager == null)
        {
            Debug.LogWarning(
                "Unknown AI Manager is missing."
            );
            return;
        }

        int difficulty;

        if (DifficultyManager.Instance != null)
        {
            difficulty = (int)
                DifficultyManager.Instance.currentDifficulty;
        }
        else
        {
            difficulty = PlayerPrefs.GetInt(
                "GameDifficulty",
                1
            );
        }

        difficulty = Mathf.Clamp(
            difficulty,
            0,
            3
        );

        aiManager.ApplyDifficulty(difficulty);

        Debug.Log(
            "THE UNKNOWN difficulty applied: " +
            difficulty
        );
    }
}
