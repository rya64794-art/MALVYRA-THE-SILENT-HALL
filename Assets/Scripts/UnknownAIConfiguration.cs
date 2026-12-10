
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

    public void ApplyDifficulty(int difficulty)
    {
        switch (difficulty)
        {
            case 0: // Story
                patrolSpeed = 1f;
                chaseSpeed = 2.5f;
                detectionRange = 8f;
                hearingRange = 10f;
                break;

            case 1: // Normal
                patrolSpeed = 1.5f;
                chaseSpeed = 3.5f;
                detectionRange = 12f;
                hearingRange = 15f;
                break;

            case 2: // Hard
                patrolSpeed = 2f;
                chaseSpeed = 4.5f;
                detectionRange = 16f;
                hearingRange = 20f;
                break;

            case 3: // Nightmare
                patrolSpeed = 2.5f;
                chaseSpeed = 5f;
                detectionRange = 20f;
                hearingRange = 25f;
                break;
        }
    }
}
