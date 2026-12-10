using UnityEngine;
using UnityEngine.AI;

public class UnknownNoiseDetection : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public PlayerNoiseController noiseController;

    public float hearingRange = 18f;
    public float hearingThreshold = 8f;
    public float investigateDuration = 6f;

    private float timer;
    private bool investigating;
    private Vector3 lastNoisePosition;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null ||
            agent == null ||
            noiseController == null)
            return;

        if (HidingController.IsPlayerHidden ||
            SafeRoomController.IsPlayerSafe)
            return;

        float distance = Vector3.Distance(
            transform.position,
            noiseController.NoisePosition
        );

        if (distance <= hearingRange &&
            noiseController.CurrentNoise >= hearingThreshold)
        {
            lastNoisePosition =
                noiseController.NoisePosition;

            agent.SetDestination(lastNoisePosition);

            investigating = true;
            timer = investigateDuration;
        }

        if (investigating)
        {
            timer -= Time.deltaTime;

            if (timer <= 0f)
            {
                investigating = false;
                agent.ResetPath();
            }
        }
    }
}
