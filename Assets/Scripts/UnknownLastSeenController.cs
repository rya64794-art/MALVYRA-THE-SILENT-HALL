using UnityEngine;
using UnityEngine.AI;

public class UnknownLastSeenController : MonoBehaviour
{
    public UnknownVisionController vision;
    public NavMeshAgent agent;

    public float memoryDuration = 8f;
    public float searchRadius = 4f;

    private Vector3 lastSeenPosition;
    private float memoryTimer;
    private bool hasSeenPlayer;
    private bool searching;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (vision == null || agent == null)
            return;

        if (HidingController.IsPlayerHidden ||
            SafeRoomController.IsPlayerSafe)
            return;

        if (vision.CanSeePlayer())
        {
            lastSeenPosition =
                vision.transform.position;

            memoryTimer = memoryDuration;
            hasSeenPlayer = true;
            searching = false;
        }
        else if (hasSeenPlayer)
        {
            SearchLastPosition();
        }
    }

    void SearchLastPosition()
    {
        if (!searching)
        {
            agent.SetDestination(lastSeenPosition);
            searching = true;
        }

        memoryTimer -= Time.deltaTime;

        if (memoryTimer <= 0f)
        {
            hasSeenPlayer = false;
            searching = false;
            agent.ResetPath();
        }
    }

    public Vector3 GetLastSeenPosition()
    {
        return lastSeenPosition;
    }
}
