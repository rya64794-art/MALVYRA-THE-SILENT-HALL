
using UnityEngine;

public class UnknownDifficultyConnector : MonoBehaviour
{
    [Header("References")]
    public UnknownAIConfiguration config;
    public UnknownAIManager aiManager;

    private void Start()
    {
        ApplyCurrentDifficulty();
    }

    public void ApplyCurrentDifficulty()
    {
        if (config == null)
        {
            Debug.LogWarning(
                "Unknown AI Configuration is missing."
            );
            return;
        }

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
            "THE UNKNOWN difficulty requested: " +
            difficulty
        );
    }
}
