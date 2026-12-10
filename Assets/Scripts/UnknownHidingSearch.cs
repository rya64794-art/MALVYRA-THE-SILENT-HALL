
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class UnknownHidingSearch : MonoBehaviour
{
    public Transform player;
    public NavMeshAgent agent;

    public float searchRange = 5f;
    public float searchDuration = 4f;

    private bool isChecking = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null || agent == null ||
            isChecking)
            return;

        if (!HidingController.IsPlayerHidden)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= searchRange)
        {
            StartCoroutine(CheckHidingPlace());
        }
    }

    IEnumerator CheckHidingPlace()
    {
        isChecking = true;

        agent.isStopped = true;

        Debug.Log("THE UNKNOWN SEDANG MEMERIKSA TEMPAT PERSEMBUNYIAN...");

        yield return new WaitForSeconds(searchDuration);

        agent.isStopped = false;

        isChecking = false;
    }
}
