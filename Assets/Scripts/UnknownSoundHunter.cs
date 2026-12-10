
using UnityEngine;
using UnityEngine.AI;

public class UnknownSoundHunter : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public PlayerNoiseController noiseController;

    public float hearingRange = 15f;
    public float investigationTime = 5f;

    private float timer;
    private bool investigating;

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

        float distance = Vector3.Distance(
            transform.position,
            noiseController.NoisePosition
        );

        if (distance <= hearingRange &&
            noiseController.CurrentNoise >= 8f)
        {
            agent.SetDestination(
                noiseController.NoisePosition
            );

            investigating = true;
            timer = investigationTime;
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
