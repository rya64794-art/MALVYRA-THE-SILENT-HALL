
using UnityEngine;

public class UnknownVisionSystem : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public UnknownAIConfiguration config;
    public UnknownAIManager aiManager;

    [Header("Vision Settings")]
    [Range(10f, 180f)]
    public float fieldOfView = 100f;

    public float eyeHeight = 1.6f;
    public float minimumDistance = 0.5f;

    [Header("Detection")]
    public LayerMask obstacleMask;

    public Vector3 LastSeenPosition { get; private set; }
    public bool CanSeePlayer { get; private set; }

    private void Update()
    {
        CheckPlayerVision();
    }

    private void CheckPlayerVision()
    {
        CanSeePlayer = false;

        if (player == null ||
            !player.gameObject.activeInHierarchy)
            return;

        if (HidingController.IsPlayerHidden)
            return;

        if ((aiManager == null ||
             aiManager.Runtime == null) &&
            config == null)
            return;

        Vector3 origin =
            transform.position + Vector3.up * eyeHeight;

        Vector3 target =
            player.position + Vector3.up;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        float detectionRange =
            aiManager != null &&
            aiManager.Runtime != null
                ? aiManager.Runtime.detectionRange
                : config.detectionRange;

        if (distance < minimumDistance ||
            distance > detectionRange)
            return;

        float angle = Vector3.Angle(
            transform.forward,
            direction
        );

        if (angle > fieldOfView * 0.5f)
            return;

        if (Physics.Raycast(
            origin,
            direction.normalized,
            distance,
            obstacleMask,
            QueryTriggerInteraction.Ignore))
            return;

        CanSeePlayer = true;
        LastSeenPosition = player.position;
    }

    public Vector3 GetLastSeenPosition()
    {
        return LastSeenPosition;
    }
}
