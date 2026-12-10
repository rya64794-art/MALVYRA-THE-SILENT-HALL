using UnityEngine;

public class UnknownFootstepController : MonoBehaviour
{
    public AudioSource footstepAudio;

    public float slowInterval = 1.2f;
    public float fastInterval = 0.55f;

    public float normalSpeed = 2f;
    public float chaseSpeed = 4f;

    private float footstepTimer = 0f;

    void Update()
    {
        if (footstepAudio == null)
            return;

        float interval = slowInterval;

        if (IsMovingFast())
            interval = fastInterval;

        footstepTimer += Time.deltaTime;

        if (footstepTimer >= interval)
        {
            footstepAudio.Play();
            footstepTimer = 0f;
        }
    }

    bool IsMovingFast()
    {
        return GetComponent<UnityEngine.AI.NavMeshAgent>()
            != null &&
            GetComponent<UnityEngine.AI.NavMeshAgent>().velocity
            .magnitude > normalSpeed + 0.5f;
    }
}
