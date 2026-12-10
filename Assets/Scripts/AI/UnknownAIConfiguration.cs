
using UnityEngine;

[CreateAssetMenu(
    fileName = "UnknownAIConfiguration",
    menuName = "MALVYRA/Unknown AI Configuration"
)]
public class UnknownAIConfiguration : ScriptableObject
{
    [Header("Movement")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3.5f;

    [Header("Detection")]
    public float detectionRange = 12f;
    public float hearingRange = 15f;

    [Header("Search")]
    public float searchDuration = 12f;
    public float memoryDuration = 8f;

    public void GetDifficultyValues(
        int difficulty,
        out float patrol,
        out float chase,
        out float detection,
        out float hearing)
    {
        switch (difficulty)
        {
            case 0:
                patrol = 1f;
                chase = 2.5f;
                detection = 8f;
                hearing = 10f;
                break;

            case 1:
                patrol = 1.5f;
                chase = 3.5f;
                detection = 12f;
                hearing = 15f;
                break;

            case 2:
                patrol = 2f;
                chase = 4.5f;
                detection = 16f;
                hearing = 20f;
                break;

            case 3:
                patrol = 2.5f;
                chase = 5f;
                detection = 20f;
                hearing = 25f;
                break;

            default:
                patrol = 1.5f;
                chase = 3.5f;
                detection = 12f;
                hearing = 15f;
                break;
        }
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
            searchDuration = this.searchDuration,
            memoryDuration = this.memoryDuration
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
