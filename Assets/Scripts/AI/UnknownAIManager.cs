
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

    public AIState CurrentState { get; private set; }
    public UnknownAIRuntime Runtime { get; private set; }

    private Vector3 lastKnownPosition;
    private bool initialized;
    private bool hasState;

    private void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent == null || !agent.isOnNavMesh)
        {
            Debug.LogError(
                "THE UNKNOWN requires a NavMeshAgent on a NavMesh."
            );
            enabled = false;
            return;
        }

        int difficulty = DifficultyManager.Instance != null
            ? (int)DifficultyManager.Instance.currentDifficulty
            : PlayerPrefs.GetInt("GameDifficulty", 1);

        ApplyDifficulty(difficulty);

        if (Runtime == null)
        {
            Debug.LogError(
                "THE UNKNOWN configuration is missing."
            );
            enabled = false;
            return;
        }

        initialized = true;
        ChangeState(AIState.Patrol);
    }

    public void ApplyDifficulty(int difficulty)
    {
        if (config == null)
        {
            Debug.LogWarning(
                "Unknown AI Configuration is missing."
            );
            return;
        }

        difficulty = Mathf.Clamp(difficulty, 0, 3);
        Runtime = config.CreateRuntime(difficulty);

        if (agent != null)
        {
            agent.speed = CurrentState == AIState.Chase
                ? Runtime.chaseSpeed
                : Runtime.patrolSpeed;
        }

        Debug.Log(
            "THE UNKNOWN difficulty applied: " + difficulty
        );
    }

    private void Update()
    {
        if (!initialized)
            return;

        if (vision != null && vision.CanSeePlayer)
        {
            lastKnownPosition = vision.GetLastSeenPosition();

            if (CurrentState != AIState.Chase)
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
        if (!initialized ||
            (hasState && CurrentState == newState))
            return;

        StopAllMovementSystems();

        CurrentState = newState;
        hasState = true;

        if (agent == null || !agent.isOnNavMesh)
            return;

        agent.isStopped = false;

        switch (newState)
        {
            case AIState.Patrol:
                if (patrol != null)
                    patrol.StartPatrol();
                break;

            case AIState.Chase:
                agent.speed = Runtime != null
                    ? Runtime.chaseSpeed
                    : 3.5f;
                break;

            case AIState.Search:
                if (search != null)
                    search.StartSearch(lastKnownPosition);
                break;

            case AIState.Investigate:
                break;
        }
    }

    private void StopAllMovementSystems()
    {
        if (patrol != null)
            patrol.StopPatrol();

        if (search != null)
            search.StopSearch();

        if (hearing != null)
            hearing.StopInvestigation();
    }

    private void UpdateChase()
    {
        if (vision != null &&
            vision.CanSeePlayer &&
            vision.player != null)
        {
            lastKnownPosition = vision.player.position;

            if (agent != null && agent.isOnNavMesh)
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
        if (!initialized ||
            hearing == null ||
            agent == null ||
            !agent.isOnNavMesh ||
            CurrentState == AIState.Chase)
            return;

        strength = Mathf.Clamp01(strength);

        float hearingRange = Runtime != null
            ? Runtime.hearingRange
            : (config != null ? config.hearingRange : 0f);

        float distance = Vector3.Distance(
            hearing.transform.position,
            position
        );

        if (strength <= 0f ||
            distance > hearingRange * strength)
            return;

        lastKnownPosition = position;

        if (CurrentState != AIState.Investigate)
            ChangeState(AIState.Investigate);

        hearing.HearSound(position, strength);

        if (!hearing.IsInvestigating())
            ChangeState(AIState.Patrol);
    }
}
