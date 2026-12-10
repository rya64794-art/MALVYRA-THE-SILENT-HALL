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
    public UnknownPatrolSystem patrol;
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

        int difficulty = Mathf.Clamp(
            PlayerPrefs.GetInt("GameDifficulty", 1),
            0,
            3
        );

        config.GetDifficultyValues(
            difficulty,
            out float patrolSpeed,
            out float chaseSpeed,
            out float detectionRange,
            out float hearingRange
        );

        // Apply movement settings.
        if (agent != null)
            agent.speed = patrolSpeed;

        if (patrol != null && patrol.config == config)
        {
            patrol.enabled = true;
        }

        // Apply vision settings.
        if (vision != null)
        {
            vision.enabled = true;
            vision.config = config;
            vision.config.detectionRange = detectionRange;
        }

        // Apply hearing settings.
        if (hearing != null)
        {
            hearing.enabled = true;
            hearing.config = config;
            hearing.investigationSpeed = patrolSpeed;
        }

        Debug.Log(
            "THE UNKNOWN difficulty applied: " +
            difficulty +
            " | Patrol: " + patrolSpeed +
            " | Chase: " + chaseSpeed +
            " | Detection: " + detectionRange +
            " | Hearing: " + hearingRange
        );
    }
}
