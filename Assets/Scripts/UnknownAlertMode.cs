using UnityEngine;
using UnityEngine.AI;

public class UnknownAlertMode : MonoBehaviour
{
    public UnknownAlertController alertController;
    public NavMeshAgent agent;

    public float normalSpeed = 2f;
    public float alertSpeed = 3.5f;

    private bool alertMode = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent != null)
            agent.speed = normalSpeed;
    }

    void Update()
    {
        if (alertController == null || agent == null)
            return;

        bool shouldBeAlert =
            alertController.IsFullyAlerted;

        if (shouldBeAlert == alertMode)
            return;

        alertMode = shouldBeAlert;

        if (alertMode)
        {
            agent.speed = alertSpeed;
            Debug.Log("THE UNKNOWN MEMASUKI MODE WASPADA!");
        }
        else
        {
            agent.speed = normalSpeed;
            Debug.Log("THE UNKNOWN KEMBALI TENANG...");
        }
    }
}
