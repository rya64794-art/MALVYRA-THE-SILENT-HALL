
using UnityEngine;
using UnityEngine.AI;

public class UnknownHearingSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;

    [Header("Hearing")]
    public float investigationSpeed = 2.5f;

    private Vector3 soundPosition;
    private bool investigating;

    public void HearSound(
        Vector3 position,
        float soundStrength)
    {
        if (agent == null || config == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            position
        );

        float effectiveRange =
            config.hearingRange * soundStrength;

        if (distance > effectiveRange)
            return;

        soundPosition = position;
        investigating = true;

        agent.speed = investigationSpeed;
        agent.SetDestination(soundPosition);

        Debug.Log("THE UNKNOWN is investigating a sound.");
    }

    private void Update()
    {
        if (!investigating || agent == null)
            return;

        if (!agent.pathPending &&
            agent.remainingDistance <= 1f)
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

        if (agent != null)
            agent.ResetPath();
    }
}
