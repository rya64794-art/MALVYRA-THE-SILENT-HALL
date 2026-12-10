
using UnityEngine;
using UnityEngine.AI;

public class UnknownHearingSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;

    [Header("Hearing")]
    public float investigationSpeed = 2.5f;
    public float arrivalDistance = 1f;

    private Vector3 soundPosition;
    private bool investigating;

    public void HearSound(
        Vector3 position,
        float soundStrength)
    {
        if (agent == null || config == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        soundStrength = Mathf.Clamp(
            soundStrength, 0f, 1f
        );

        float distance = Vector3.Distance(
            transform.position,
            position
        );

        float effectiveRange =
            config.hearingRange * soundStrength;

        if (soundStrength <= 0f ||
            distance > effectiveRange)
            return;

        soundPosition = position;
        investigating = true;

        agent.speed = investigationSpeed;
        agent.isStopped = false;

        bool pathFound = agent.SetDestination(
            soundPosition
        );

        if (!pathFound)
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

        if (!agent.isOnNavMesh || !agent.hasPath &&
            !agent.pathPending)
        {
            investigating = false;
            return;
        }

        if (!agent.pathPending &&
            agent.remainingDistance <= arrivalDistance)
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
        {
            agent.ResetPath();
        }
    }
}
