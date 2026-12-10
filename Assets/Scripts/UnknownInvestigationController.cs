using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class UnknownInvestigationController : MonoBehaviour
{
    public NavMeshAgent agent;

    public float investigationTime = 8f;
    public float searchRadius = 4f;

    private Vector3 soundPosition;
    private bool isInvestigating = false;
    private Coroutine investigationRoutine;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    public void HearSound(Vector3 position)
    {
        if (agent == null)
            return;

        soundPosition = position;

        if (investigationRoutine != null)
            StopCoroutine(investigationRoutine);

        investigationRoutine =
            StartCoroutine(InvestigateArea());
    }

    IEnumerator InvestigateArea()
    {
        isInvestigating = true;

        agent.isStopped = false;
        agent.SetDestination(soundPosition);

        while (agent.pathPending)
            yield return null;

        while (agent.remainingDistance >
               agent.stoppingDistance + 0.2f)
        {
            yield return null;
        }

        agent.ResetPath();

        float timer = 0f;

        while (timer < investigationTime)
        {
            timer += Time.deltaTime;

            Vector3 randomPosition =
                soundPosition + Random.insideUnitSphere
                * searchRadius;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                randomPosition,
                out hit,
                searchRadius,
                NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }

            yield return new WaitForSeconds(2f);
        }

        agent.ResetPath();

        isInvestigating = false;
        investigationRoutine = null;
    }

    public bool IsInvestigating()
    {
        return isInvestigating;
    }
}
