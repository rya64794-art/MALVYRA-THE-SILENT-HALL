
using UnityEngine;

public class UnknownAwarenessSystem : MonoBehaviour
{
    [Header("Awareness Settings")]
    [Range(0f, 100f)]
    public float awareness = 0f;

    public float soundIncrease = 15f;
    public float visionIncrease = 25f;
    public float recoveryRate = 5f;

    [Header("Thresholds")]
    public float investigateThreshold = 25f;
    public float chaseThreshold = 70f;

    private void Update()
    {
        awareness = Mathf.MoveTowards(
            awareness,
            0f,
            recoveryRate * Time.deltaTime
        );
    }

    public void HearPlayerSound(float strength)
    {
        awareness += soundIncrease * strength;
        ClampAwareness();
    }

    public void SeePlayer()
    {
        awareness += visionIncrease;
        ClampAwareness();
    }

    private void ClampAwareness()
    {
        awareness = Mathf.Clamp(awareness, 0f, 100f);
    }

    public bool ShouldInvestigate()
    {
        return awareness >= investigateThreshold;
    }

    public bool ShouldChase()
    {
        return awareness >= chaseThreshold;
    }

    public float GetAwareness()
    {
        return awareness;
    }

    public void ResetAwareness()
    {
        awareness = 0f;
    }
}
