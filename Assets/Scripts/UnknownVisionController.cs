
using UnityEngine;
using UnityEngine.AI;

public class UnknownVisionController : MonoBehaviour
{
    public Transform player;
    public Transform eyePoint;
    public NavMeshAgent agent;

    public float viewDistance = 14f;
    public float viewAngle = 100f;
    public float chaseSpeed = 4f;
    public float normalSpeed = 2f;

    public LayerMask obstacleMask;

    private bool playerVisible = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent != null)
            agent.speed = normalSpeed;
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (HidingController.IsPlayerHidden ||
            SafeRoomController.IsPlayerSafe)
        {
            playerVisible = false;
            agent.speed = normalSpeed;
            return;
        }

        CheckVision();

        if (playerVisible)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.speed = normalSpeed;
        }
    }

    void CheckVision()
    {
        Vector3 origin = eyePoint != null
            ? eyePoint.position
            : transform.position + Vector3.up;

        Vector3 direction =
            player.position - origin;

        float distance = direction.magnitude;

        if (distance > viewDistance)
        {
            playerVisible = false;
            return;
        }

        float angle = Vector3.Angle(
            transform.forward,
            direction
        );

        if (angle > viewAngle / 2f)
        {
            playerVisible = false;
            return;
        }

        if (Physics.Raycast(
            origin,
            direction.normalized,
            distance,
            obstacleMask))
        {
            playerVisible = false;
            return;
        }

        playerVisible = true;
    }

    public bool CanSeePlayer()
    {
        return playerVisible;
    }
}
