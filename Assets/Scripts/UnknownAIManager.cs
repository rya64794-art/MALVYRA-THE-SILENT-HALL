
using UnityEngine;
using UnityEngine.AI;

public class UnknownAIManager : MonoBehaviour
{
    public enum AIState
    {
        Patrol,
        Investigate,
        Chase,
        Search
    }

    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;
    public UnknownVisionSystem vision;
    public UnknownHearingSystem hearing;
    public UnknownSearchSystem search;
    public UnknownPatrolSystem patrol;

    [Header("Settings")]
    public float chaseSpeed = 3.5f;

    public AIState CurrentState { get; private set; }

    private Vector3 lastKnownPosition;

    private void Start()
    {
        ChangeState(AIState.Patrol);
    }

    private void Update()
    {
        if (agent == null || vision == null)
            return;

        if (vision.CanSeePlayer)
        {
            lastKnownPosition = vision.GetLastSeenPosition();
            ChangeState(AIState.Chase);
        }

        switch (CurrentState)
        {
            case AIState.Chase:
                UpdateChase();
                break;

            case AIState.Search:
                UpdateSearch();
                break;

            case AIState.Investigate:
                UpdateInvestigate();
                break;
        }
    }

    public void ChangeState(AIState newState)
    {
        if (CurrentState == newState)
            return;

        if (patrol != null)
            patrol.StopPatrol();

        if (search != null)
            search.StopSearch();

        if (hearing != null)
            hearing.StopInvestigation();

        CurrentState = newState;

        switch (newState)
        {
            case AIState.Patrol:
                if (patrol != null)
                    patrol.StartPatrol();
                break;

            case AIState.Chase:
                if (agent != null)
                    agent.speed = config != null
                        ? config.chaseSpeed
                        : chaseSpeed;
                break;

            case AIState.Search:
                if (search != null)
                    search.StartSearch(lastKnownPosition);
                break;
        }
    }

    private void UpdateChase()
    {
        if (vision.CanSeePlayer && vision.player != null)
        {
            lastKnownPosition = vision.player.position;
            agent.SetDestination(lastKnownPosition);
        }
        else
        {
            ChangeState(AIState.Search);
        }
    }

    private void UpdateSearch()
    {
        if (search == null || !search.IsSearching())
            ChangeState(AIState.Patrol);
    }

    private void UpdateInvestigate()
    {
        if (hearing == null || !hearing.IsInvestigating())
            ChangeState(AIState.Patrol);
    }

    public void HearPlayerSound(
        Vector3 position,
        float strength)
    {
        if (hearing == null ||
            CurrentState == AIState.Chase)
            return;

        hearing.HearSound(position, strength);

        if (hearing.IsInvestigating())
        {
            lastKnownPosition = position;
            ChangeState(AIState.Investigate);
        }
    }
}
