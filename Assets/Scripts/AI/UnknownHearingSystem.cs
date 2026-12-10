
using UnityEngine;
using UnityEngine.AI;

public class UnknownHearingSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;
    public UnknownAIManager aiManager;

    [Header("Hearing")]
    [Min(0.1f)]
    public float investigationSpeed = 2.5f;

    [Min(0.1f)]
    public float arrivalDistance = 1f;

    [Min(0.5f)]
    public float sampleRadius = 2f;

    private bool investigating;
    private Vector3 soundPosition;

    public void HearSound(
        Vector3 position,
        float soundStrength)
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        bool hasRuntime =
            aiManager != null &&
            aiManager.Runtime != null;

        if (!hasRuntime && config == null)
            return;

        soundStrength = Mathf.Clamp01(soundStrength);

        float hearingRange = hasRuntime
            ? aiManager.Runtime.hearingRange
            : config.hearingRange;

        float distance = Vector3.Distance(
            transform.position,
            position
        );

        float effectiveRange =
            hearingRange * soundStrength;

        if (soundStrength <= 0f ||
            distance > effectiveRange)
            return;

        if (!NavMesh.SamplePosition(
            position,
            out NavMeshHit hit,
            Mathf.Max(0.5f, sampleRadius),
            NavMesh.AllAreas))
            return;

        soundPosition = hit.position;

        float patrolSpeed = hasRuntime
            ? aiManager.Runtime.patrolSpeed
            : config.patrolSpeed;

        float difficultyScale = 1f;

        if (hasRuntime && config.patrolSpeed > 0.01f)
        {
            difficultyScale =
                patrolSpeed / config.patrolSpeed;
        }

        agent.speed = Mathf.Max(
            0.1f,
            investigationSpeed * difficultyScale
        );

        agent.isStopped = false;

        if (!agent.SetDestination(soundPosition))
        {
            investigating = false;

            Debug.LogWarning(
                "THE UNKNOWN could not reach the sound."
            );

            return;
        }

        investigating = true;

        Debug.Log(
            "THE UNKNOWN is investigating a sound."
        );
    }

    private void Update()
    {
        if (!investigating)
            return;

        if (agent == null || !agent.isOnNavMesh)
        {
            investigating = false;
            return;
        }

        if (agent.pathPending)
            return;

        if (agent.pathStatus ==
            NavMeshPathStatus.PathInvalid)
        {
            investigating = false;
            return;
        }

        if (agent.hasPath &&
            agent.remainingDistance <=
            Mathf.Max(0.1f, arrivalDistance))
        {
            investigating = false;
        }
    }

    public bool IsInvestigating()
    {
        return investigating;
    }

    public void StopInvestigation()
    {
        investigating = false;

        if (agent != null && agent.isOnNavMesh)
            agent.ResetPath();
    }
}
