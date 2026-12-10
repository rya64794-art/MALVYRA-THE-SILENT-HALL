
using UnityEngine;

public class UnknownDetection : MonoBehaviour
{
    public Transform player;

    public float detectionDistance = 8f;

    public UnknownEntityController entityController;
    public UnknownAudioController audioController;
    public UnknownDistortion distortion;

    private bool hasDetectedPlayer = false;

    void Update()
    {
        if (player == null || hasDetectedPlayer)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionDistance)
        {
            DetectPlayer();
        }
    }

    void DetectPlayer()
    {
        hasDetectedPlayer = true;

        if (entityController != null)
            entityController.RevealUnknown();

        if (audioController != null)
            audioController.ActivateUnknownSound();

        if (distortion != null)
            distortion.StartDistortion();

        Debug.Log("THE UNKNOWN HAS FOUND YOU...");
    }
}
