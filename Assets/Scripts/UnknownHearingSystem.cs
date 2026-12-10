
using UnityEngine;
using UnityEngine.AI;

public class UnknownHearingSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;
    public UnknownAIManager aiManager;

    [Header("Hearing")]
    public float investigationSpeed = 2.5f;
    public float arrivalDistance = 1f;

    private bool investigating;

    public void HearSound(
        Vector3 position,
        float soundStrength)
    {
        if (agent == null ||
            config == null ||
            !agent.isOnNavMesh)
            return;

        soundStrength = Mathf.Clamp01(soundStrength);

        float hearingRange =
            aiManager != null &&
            aiManager.Runtime != null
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

        investigating = true;

        agent.speed =
    aiManager != null &&
    aiManager.Runtime != null
        ? aiManager.Runtime.patrolSpeed
        : investigationSpeed;
        agent.isStopped = false;

        if (!agent.SetDestination(position))
        {
            investigating = false;

            Debug.LogWarning(
                "THE UNKNOWN could not find a path to the sound."
            );

            return;
        }

        Debug.Log(
            "THE UNKNOWN is investigating a sound."
        );
    }

    private void Update()
    {
        if (!investigating || agent == null)
            return;

        if (!agent.isOnNavMesh)
        {
            investigating = false;
            return;
        }

        if (!agent.pathPending &&
            (!agent.hasPath ||
             agent.remainingDistance <= arrivalDistance))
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
