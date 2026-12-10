
using UnityEngine;

[CreateAssetMenu(
    fileName = "UnknownAIConfiguration",
    menuName = "MALVYRA/Unknown AI Configuration"
)]
public class UnknownAIConfiguration : ScriptableObject
{
    [Header("Movement")]
    [Min(0.1f)]
    public float patrolSpeed = 1.5f;

    [Min(0.1f)]
    public float chaseSpeed = 3.5f;

    [Header("Detection")]
    [Min(0.1f)]
    public float detectionRange = 12f;

    [Min(0.1f)]
    public float hearingRange = 15f;

    [Header("Search")]
    [Min(0.1f)]
    public float searchDuration = 12f;

    [Min(0.1f)]
    public float memoryDuration = 8f;

    public void GetDifficultyValues(
        int difficulty,
        out float patrol,
        out float chase,
        out float detection,
        out float hearing)
    {
        float patrolMultiplier = 1f;
        float chaseMultiplier = 1f;
        float detectionMultiplier = 1f;
        float hearingMultiplier = 1f;

        switch (difficulty)
        {
            case 0:
                patrolMultiplier = 0.75f;
                chaseMultiplier = 0.75f;
                detectionMultiplier = 0.65f;
                hearingMultiplier = 0.65f;
                break;

            case 1:
                break;

            case 2:
                patrolMultiplier = 1.25f;
                chaseMultiplier = 1.25f;
                detectionMultiplier = 1.3f;
                hearingMultiplier = 1.35f;
                break;

            case 3:
                patrolMultiplier = 1.5f;
                chaseMultiplier = 1.5f;
                detectionMultiplier = 1.6f;
                hearingMultiplier = 1.7f;
                break;
        }

        patrol = patrolSpeed * patrolMultiplier;
        chase = chaseSpeed * chaseMultiplier;
        detection = detectionRange * detectionMultiplier;
        hearing = hearingRange * hearingMultiplier;
    }

    public UnknownAIRuntime CreateRuntime(int difficulty)
    {
        GetDifficultyValues(
            difficulty,
            out float patrol,
            out float chase,
            out float detection,
            out float hearing
        );

        return new UnknownAIRuntime
        {
            patrolSpeed = patrol,
            chaseSpeed = chase,
            detectionRange = detection,
            hearingRange = hearing,
            searchDuration = Mathf.Max(0.1f, searchDuration),
            memoryDuration = Mathf.Max(0.1f, memoryDuration)
        };
    }
}

public class UnknownAIRuntime
{
    public float patrolSpeed;
    public float chaseSpeed;
    public float detectionRange;
    public float hearingRange;
    public float searchDuration;
    public float memoryDuration;
}
