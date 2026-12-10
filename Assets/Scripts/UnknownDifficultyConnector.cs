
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

        config.GetDifficultyValues(
            difficulty,
            out float patrolSpeed,
            out float chaseSpeed,
            out float detectionRange,
            out float hearingRange
        );

        if (agent != null)
        {
            agent.speed = patrolSpeed;
        }

        if (vision != null)
        {
            vision.enabled = true;
        }

        if (hearing != null)
        {
            hearing.enabled = true;
            hearing.investigationSpeed = patrolSpeed;
        }

        Debug.Log(
            "THE UNKNOWN difficulty applied: " +
            difficulty +
            " | Chase Speed: " + chaseSpeed +
            " | Detection: " + detectionRange +
            " | Hearing: " + hearingRange
        );
    }
}
