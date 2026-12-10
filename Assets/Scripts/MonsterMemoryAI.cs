
using UnityEngine;
using UnityEngine.AI;

public class MonsterMemoryAI : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;

    public float detectionRange = 12f;
    public float memoryDuration = 8f;
    public float searchRadius = 4f;

    private Vector3 lastKnownPosition;
    private float memoryTimer;
    private bool playerDetected;
    private bool searching;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (HidingController.IsPlayerHidden ||
            SafeRoomController.IsPlayerSafe)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            RememberPlayer();
        }
        else if (playerDetected)
        {
            SearchLastPosition();
        }
    }

    void RememberPlayer()
    {
        lastKnownPosition = player.position;
        memoryTimer = memoryDuration;
        playerDetected = true;
        searching = false;

        agent.SetDestination(lastKnownPosition);
    }

    void SearchLastPosition()
    {
        if (memoryTimer > 0)
        {
            memoryTimer -= Time.deltaTime;

            if (!searching)
            {
                agent.SetDestination(lastKnownPosition);
                searching = true;
            }
        }
        else
        {
            playerDetected = false;
            searching = false;
            agent.ResetPath();
        }
    }

    public Vector3 GetLastKnownPosition()
    {
        return lastKnownPosition;
    }
}
