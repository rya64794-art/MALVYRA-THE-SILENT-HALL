
using UnityEngine;
using UnityEngine.AI;

public class UnknownPatrolSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;
    public UnknownAIManager aiManager;

    [Header("Patrol Points")]
    public Transform[] patrolPoints;

    [Header("Settings")]
    public float waitTime = 3f;
    public float arrivalDistance = 0.5f;

    private int currentPoint;
    private float waitTimer;
    private bool waiting;
    private bool patrolling;

    public void StartPatrol()
    {
        if (agent == null ||
            !agent.isOnNavMesh ||
            patrolPoints == null ||
            patrolPoints.Length == 0)
        {
            Debug.LogWarning(
                "THE UNKNOWN cannot start patrol. Check its references and patrol points."
            );
            return;
        }

        patrolling = true;
        waiting = false;

        agent.isStopped = false;

        agent.speed =
            aiManager != null &&
            aiManager.Runtime != null
                ? aiManager.Runtime.patrolSpeed
                : (config != null ? config.patrolSpeed : 1.5f);

        MoveToNextPoint();
    }

    private void Update()
    {
        if (!patrolling || agent == null)
            return;

        if (!agent.isOnNavMesh)
        {
            StopPatrol();
            return;
        }

        if (waiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                waiting = false;
                MoveToNextPoint();
            }

            return;
        }

        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= arrivalDistance)
        {
            waiting = true;
            waitTimer = Mathf.Max(0f, waitTime);
        }
        else if (!agent.pathPending &&
                 !agent.hasPath)
        {
            MoveToNextPoint();
        }
    }

    private void MoveToNextPoint()
    {
        if (patrolPoints == null ||
            patrolPoints.Length == 0 ||
            agent == null ||
            !agent.isOnNavMesh)
            return;

        int checkedPoints = 0;

        while (checkedPoints < patrolPoints.Length)
        {
            Transform point = patrolPoints[currentPoint];

            currentPoint =
                (currentPoint + 1) % patrolPoints.Length;

            checkedPoints++;

            if (point == null)
                continue;

            if (agent.SetDestination(point.position))
                return;
        }

        Debug.LogWarning(
            "THE UNKNOWN has no valid patrol destination."
        );

        StopPatrol();
    }

    public void StopPatrol()
    {
        patrolling = false;
        waiting = false;

        if (agent != null && agent.isOnNavMesh)
            agent.ResetPath();
    }

    public bool IsPatrolling()
    {
        return patrolling;
    }
}
