using UnityEngine;
using UnityEngine.AI;

public class UnknownStateController : MonoBehaviour
{
    public enum MonsterState
    {
        Patrol,
        Investigate,
        Chase,
        Search
    }

    public MonsterState currentState =
        MonsterState.Patrol;

    public NavMeshAgent agent;
    public Transform player;

    public float patrolSpeed = 2f;
    public float investigateSpeed = 2.5f;
    public float chaseSpeed = 4f;
    public float searchSpeed = 2f;

    private Vector3 targetPosition;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        ChangeState(MonsterState.Patrol);
    }

    void Update()
    {
        if (agent == null)
            return;

        switch (currentState)
        {
            case MonsterState.Patrol:
                agent.speed = patrolSpeed;
                break;

            case MonsterState.Investigate:
                agent.speed = investigateSpeed;
                agent.SetDestination(targetPosition);
                break;

            case MonsterState.Chase:
                if (player != null)
                {
                    agent.speed = chaseSpeed;
                    agent.SetDestination(player.position);
                }
                break;

            case MonsterState.Search:
                agent.speed = searchSpeed;
                agent.SetDestination(targetPosition);
                break;
        }
    }

    public void ChangeState(MonsterState newState)
    {
        currentState = newState;

        if (newState == MonsterState.Patrol)
            agent.speed = patrolSpeed;

        if (newState == MonsterState.Investigate)
            agent.speed = investigateSpeed;

        if (newState == MonsterState.Chase)
            agent.speed = chaseSpeed;

        if (newState == MonsterState.Search)
            agent.speed = searchSpeed;
    }

    public void SetInvestigationTarget(Vector3 position)
    {
        targetPosition = position;
        ChangeState(MonsterState.Investigate);
    }

    public void SetSearchTarget(Vector3 position)
    {
        targetPosition = position;
        ChangeState(MonsterState.Search);
    }
}
