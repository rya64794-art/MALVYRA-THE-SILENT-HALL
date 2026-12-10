using UnityEngine;

public class PlayerBreathingSystem : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform monster;
    public AudioSource breathingAudio;

    [Header("Breathing Sounds")]
    public AudioClip normalBreathing;
    public AudioClip fastBreathing;
    public AudioClip heavyBreathing;

    [Header("Monster Distance")]
    public float dangerDistance = 15f;
    public float criticalDistance = 6f;

    [Header("Movement Settings")]
    public float movementThreshold = 0.02f;

    [Header("Audio Timing")]
    public float normalInterval = 4f;
    public float fastInterval = 2f;
    public float heavyInterval = 1f;

    private Vector3 lastPosition;
    private float breathingTimer;
    private bool isMoving;

    void Start()
    {
        if (player == null)
            player = transform;

        lastPosition = player.position;
        breathingTimer = 0f;
    }

    void Update()
    {
        if (player == null || breathingAudio == null)
            return;

        CheckMovement();
        UpdateBreathing();
    }

    void CheckMovement()
    {
        float distanceMoved =
            Vector3.Distance(player.position, lastPosition);

        isMoving = distanceMoved >
            movementThreshold * Time.deltaTime;

        lastPosition = player.position;
    }

    void UpdateBreathing()
    {
        float monsterDistance = Mathf.Infinity;

        if (monster != null)
        {
            monsterDistance = Vector3.Distance(
                player.position,
                monster.position
            );
        }

        AudioClip selectedClip = normalBreathing;
        float selectedInterval = normalInterval;

        if (monsterDistance <= criticalDistance)
        {
            selectedClip = heavyBreathing;
            selectedInterval = heavyInterval;
        }
        else if (monsterDistance <= dangerDistance)
        {
            selectedClip = fastBreathing;
            selectedInterval = fastInterval;
        }
        else if (isMoving)
        {
            selectedClip = fastBreathing;
            selectedInterval = fastInterval;
        }

        breathingTimer -= Time.deltaTime;

        if (breathingTimer <= 0f)
        {
            if (selectedClip != null)
            {
                breathingAudio.PlayOneShot(selectedClip);
            }

            breathingTimer = selectedInterval;
        }
    }
}
