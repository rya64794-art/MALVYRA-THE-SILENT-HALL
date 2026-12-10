
using UnityEngine;
using UnityEngine.AI;

public class UnknownDifficultyConnector : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;

    [Header("AI Components")]
    public UnknownVisionSystem vision;
    public UnknownHearingSystem hearing;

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

        int difficulty = PlayerPrefs.GetInt(
            "GameDifficulty", 1
        );

        difficulty = Mathf.Clamp(difficulty, 0, 3);

        config.ApplyDifficulty(difficulty);

        if (agent != null)
        {
            agent.speed = config.patrolSpeed;
        }

        Debug.Log(
            "THE UNKNOWN difficulty applied: " +
            difficulty
        );
    }
}
