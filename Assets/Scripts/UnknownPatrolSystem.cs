using UnityEngine;
using UnityEngine.AI;

public class UnknownPatrolSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;

    [Header("Patrol Points")]
    public Transform[] patrolPoints;

    [Header("Settings")]
    public float waitTime = 3f;

    private int currentPoint;
    private float waitTimer;
    private bool waiting;
    private bool patrolling;

    public void StartPatrol()
    {
        if (agent == null ||
            patrolPoints == null ||
            patrolPoints.Length == 0)
            return;

        patrolling = true;
        waiting = false;

        agent.speed = config != null
            ? config.patrolSpeed
            : 1.5f;

        MoveToNextPoint();
    }

    private void Update()
    {
        if (!patrolling || agent == null)
            return;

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
            agent.remainingDistance <= 0.5f)
        {
            waiting = true;
            waitTimer = waitTime;
        }
    }

    private void MoveToNextPoint()
    {
        if (patrolPoints.Length == 0)
            return;

        Transform point = patrolPoints[currentPoint];

        if (point != null)
            agent.SetDestination(point.position);

        currentPoint =
            (currentPoint + 1) % patrolPoints.Length;
    }

    public void StopPatrol()
    {
        patrolling = false;
        waiting = false;

        if (agent != null)
            agent.ResetPath();
    }

    public bool IsPatrolling()
    {
        return patrolling;
    }
}

