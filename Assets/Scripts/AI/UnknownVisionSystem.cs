
using UnityEngine;

public class UnknownVisionSystem : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public UnknownAIConfiguration config;
    public UnknownAIManager aiManager;

    [Tooltip("Sistem persembunyian pemain yang baru.")]
    public PlayerHidingSystem playerHidingSystem;

    [Header("Vision Settings")]
    [Range(10f, 180f)]
    public float fieldOfView = 100f;

    [Min(0f)]
    public float eyeHeight = 1.6f;

    [Min(0f)]
    public float minimumDistance = 0.5f;

    [Min(0f)]
    public float playerTargetHeight = 1f;

    [Header("Detection")]
    public LayerMask obstacleMask;

    public Vector3 LastSeenPosition { get; private set; }

    public bool CanSeePlayer { get; private set; }

    public bool HasLastSeenPosition { get; private set; }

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

        // Periksa sistem persembunyian baru.
        bool hiddenByNewSystem =
            playerHidingSystem != null &&
            playerHidingSystem.IsHiding;

        // Tetap dukung sistem persembunyian lama.
        bool hiddenByOldSystem =
            HidingController.IsPlayerHidden;

        if (hiddenByNewSystem || hiddenByOldSystem)
            return;

        // Ambil konfigurasi AI.
        bool hasRuntime =
            aiManager != null &&
            aiManager.Runtime != null;

        if (!hasRuntime && config == null)
            return;

        float detectionRange = hasRuntime
            ? aiManager.Runtime.detectionRange
            : config.detectionRange;

        if (detectionRange <= 0f)
            return;

        // Posisi mata monster.
        Vector3 origin =
            transform.position +
            Vector3.up * eyeHeight;

        // Titik yang dilihat pada pemain.
        Vector3 target =
            player.position +
            Vector3.up * playerTargetHeight;

        Vector3 direction = target - origin;
        float distance = direction.magnitude;

        if (distance < minimumDistance ||
            distance > detectionRange)
            return;

        // Periksa sudut pandang horizontal.
        Vector3 flatDirection =
            new Vector3(direction.x, 0f, direction.z);

        if (flatDirection.sqrMagnitude < 0.001f)
            return;

        float angle = Vector3.Angle(
            transform.forward,
            flatDirection
        );

        if (angle > fieldOfView * 0.5f)
            return;

        // Periksa apakah ada penghalang.
        if (Physics.Raycast(
            origin,
            direction.normalized,
            distance,
            obstacleMask,
            QueryTriggerInteraction.Ignore))
            return;

        // Pemain berhasil terlihat.
        CanSeePlayer = true;

        LastSeenPosition = player.position;
        HasLastSeenPosition = true;
    }

    public Vector3 GetLastSeenPosition()
    {
        return LastSeenPosition;
    }

    public bool HasSeenPlayer()
    {
        return HasLastSeenPosition;
    }
}
