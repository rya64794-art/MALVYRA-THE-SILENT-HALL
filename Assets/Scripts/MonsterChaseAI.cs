using UnityEngine;
using UnityEngine.AI;

public class MonsterChaseAI : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;
    public float detectionRange = 12f;
    public float stopDistance = 1.8f;
    public AudioSource chaseSound;

    private bool isChasing = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent != null)
            agent.stoppingDistance = stopDistance;
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            agent.SetDestination(player.position);

            if (!isChasing)
            {
                isChasing = true;

                if (chaseSound != null)
                    chaseSound.Play();
            }
        }
        else
        {
            agent.ResetPath();
            isChasing = false;

            if (chaseSound != null)
                chaseSound.Stop();
        }
    }
}
