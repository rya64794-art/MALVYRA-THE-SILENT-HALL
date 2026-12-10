
using UnityEngine;
using UnityEngine.AI;

public class UnknownSearchSystem : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public UnknownAIConfiguration config;
    public UnknownVisionSystem vision;
    public UnknownAIManager aiManager;

    [Header("Search Settings")]
    public float searchRadius = 5f;
    public float searchInterval = 2f;
    public float arrivalDistance = 1f;

    private Vector3 searchCenter;
    private float searchTimer;
    private float intervalTimer;
    private bool searching;

    public void StartSearch(Vector3 lastKnownPosition)
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        bool hasRuntime =
            aiManager != null &&
            aiManager.Runtime != null;

        if (!hasRuntime && config == null)
            return;

        searchCenter = lastKnownPosition;

        float duration = hasRuntime
            ? aiManager.Runtime.searchDuration
            : config.searchDuration;

        float patrolSpeed = hasRuntime
            ? aiManager.Runtime.patrolSpeed
            : config.patrolSpeed;

        searchTimer = Mathf.Max(0.1f, duration);
        intervalTimer = 0f;
        searching = true;

        agent.isStopped = false;
        agent.speed = patrolSpeed;

        PickSearchPosition();
    }

    private void Update()
    {
        if (!searching)
            return;

        if (agent == null || !agent.isOnNavMesh)
        {
            StopSearch();
            return;
        }

        if (vision != null && vision.CanSeePlayer)
        {
            StopSearch();
            return;
        }

        searchTimer -= Time.deltaTime;
        intervalTimer -= Time.deltaTime;

        if (searchTimer <= 0f)
        {
            StopSearch();
            return;
        }

        if (intervalTimer <= 0f &&
            !agent.pathPending &&
            (!agent.hasPath ||
             agent.remainingDistance <= arrivalDistance))
        {
            PickSearchPosition();
        }
    }

    private void PickSearchPosition()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        for (int i = 0; i < 10; i++)
        {
            Vector2 randomPoint =
                Random.insideUnitCircle *
                Mathf.Max(0.5f, searchRadius);

            Vector3 target = searchCenter +
                new Vector3(
                    randomPoint.x,
                    0f,
                    randomPoint.y
                );

            if (NavMesh.SamplePosition(
                target,
                out NavMeshHit hit,
                Mathf.Max(1f, searchRadius),
                NavMesh.AllAreas))
            {
                if (agent.SetDestination(hit.position))
                {
                    intervalTimer =
                        Mathf.Max(0.2f, searchInterval);

                    return;
                }
            }
        }

        intervalTimer =
            Mathf.Max(0.2f, searchInterval);
    }

    public void StopSearch()
    {
        searching = false;

        if (agent != null && agent.isOnNavMesh)
            agent.ResetPath();
    }

    public bool IsSearching()
    {
        return searching;
    }
}
