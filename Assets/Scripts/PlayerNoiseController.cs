
using UnityEngine;

public class PlayerNoiseController : MonoBehaviour
{
    [Header("Noise Settings")]
    [Min(0f)]
    public float walkingNoise = 4f;

    [Min(0f)]
    public float runningNoise = 12f;

    [Min(0f)]
    public float crouchingNoise = 1f;

    [Header("Player State")]
    public bool isRunning;
    public bool isCrouching;

    [Header("AI Connection")]
    public UnknownAIManager aiManager;

    [Header("Sound Interval")]
    [Min(0.1f)]
    public float noiseInterval = 0.5f;

    [Header("Movement Detection")]
    [Min(0f)]
    public float minimumMovement = 0.05f;

    private float noiseTimer;
    private Vector3 lastNoisePosition;

    public float CurrentNoise
    {
        get
        {
            if (isCrouching)
                return crouchingNoise;

            if (isRunning)
                return runningNoise;

            return walkingNoise;
        }
    }

    public Vector3 NoisePosition
    {
        get { return transform.position; }
    }

    private void Start()
    {
        lastNoisePosition = transform.position;
        noiseTimer = 0f;
    }

    private void Update()
    {
        if (HidingController.IsPlayerHidden)
        {
            lastNoisePosition = transform.position;
            return;
        }

        if (aiManager == null)
            return;

        noiseTimer -= Time.deltaTime;

        float movement = Vector3.Distance(
            transform.position,
            lastNoisePosition
        );

        if (movement < minimumMovement ||
            noiseTimer > 0f)
            return;

        float maximumNoise = Mathf.Max(
            0.1f,
            runningNoise,
            walkingNoise,
            crouchingNoise
        );

        float soundStrength = Mathf.Clamp01(
            CurrentNoise / maximumNoise
        );

        aiManager.HearPlayerSound(
            NoisePosition,
            soundStrength
        );

        lastNoisePosition = transform.position;

        noiseTimer = Mathf.Max(
            0.1f,
            noiseInterval
        );
    }
}
