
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

        int difficulty = Mathf.Clamp(
            PlayerPrefs.GetInt("GameDifficulty", 1),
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
