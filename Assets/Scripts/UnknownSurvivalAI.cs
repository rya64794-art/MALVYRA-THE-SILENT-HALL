using UnityEngine;
using UnityEngine.AI;

public class UnknownSurvivalAI : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;

    public float detectionRange = 12f;
    public float searchDuration = 6f;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;

    private Vector3 lastKnownPosition;
    private float searchTimer;
    private bool isSearching;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent != null)
            agent.speed = patrolSpeed;
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (HidingController.IsPlayerHidden ||
            SafeRoomController.IsPlayerSafe)
        {
            if (agent.speed != patrolSpeed)
                agent.speed = patrolSpeed;

            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            ChasePlayer();
        }
        else if (isSearching)
        {
            SearchLastPosition();
        }
    }

    void ChasePlayer()
    {
        lastKnownPosition = player.position;
        isSearching = true;
        searchTimer = searchDuration;

        agent.speed = chaseSpeed;
        agent.SetDestination(lastKnownPosition);
    }

    void SearchLastPosition()
    {
        agent.speed = patrolSpeed;
        searchTimer -= Time.deltaTime;

        if (searchTimer <= 0f)
        {
            isSearching = false;
            agent.ResetPath();
        }
        else if (!agent.pathPending &&
                 agent.remainingDistance <=
                 agent.stoppingDistance + 0.2f)
        {
            agent.ResetPath();
        }
    }
}
