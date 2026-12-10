
using UnityEngine;
using UnityEngine.AI;

public class UnknownSearchPatrol : MonoBehaviour
{
    public Transform[] patrolPoints;
    public NavMeshAgent agent;

    public float waitTime = 3f;
    public float searchRadius = 5f;

    private int currentPoint = 0;
    private float waitTimer = 0f;
    private bool waiting = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        MoveToNextPoint();
    }

    void Update()
    {
        if (agent == null ||
            patrolPoints == null ||
            patrolPoints.Length == 0)
            return;

        if (waiting)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                waiting = false;
                MoveToNextPoint();
            }

            return;
        }

        if (!agent.pathPending &&
            agent.remainingDistance <=
            agent.stoppingDistance + 0.2f)
        {
            waiting = true;
            waitTimer = 0f;
        }
    }

    void MoveToNextPoint()
    {
        if (patrolPoints == null ||
            patrolPoints.Length == 0 ||
            agent == null)
            return;

        Transform target = patrolPoints[currentPoint];

        if (target != null)
            agent.SetDestination(target.position);

        currentPoint =
            (currentPoint + 1) % patrolPoints.Length;
    }
}
