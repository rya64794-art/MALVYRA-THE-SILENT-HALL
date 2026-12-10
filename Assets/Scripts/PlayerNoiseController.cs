
using UnityEngine;

public class PlayerNoiseController : MonoBehaviour
{
    [Header("Noise Settings")]
    public float walkingNoise = 4f;
    public float runningNoise = 12f;
    public float crouchingNoise = 1f;

    [Header("Player State")]
    public bool isRunning = false;
    public bool isCrouching = false;

    [Header("AI Connection")]
    public UnknownAIManager aiManager;

    [Header("Sound Interval")]
    public float noiseInterval = 0.5f;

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
    }

    private void Update()
    {
        noiseTimer -= Time.deltaTime;

        if (aiManager == null)
            return;

        float movement =
            Vector3.Distance(transform.position, lastNoisePosition);

        if (movement < 0.05f || noiseTimer > 0f)
            return;

        float maximumNoise = Mathf.Max(
            0.1f,
            runningNoise
        );

        float soundStrength = Mathf.Clamp01(
            CurrentNoise / maximumNoise
        );

        aiManager.HearPlayerSound(
            NoisePosition,
            soundStrength
        );

        lastNoisePosition = transform.position;
        noiseTimer = Mathf.Max(0.1f, noiseInterval);
    }
}
