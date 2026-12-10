
using UnityEngine;
using UnityEngine.UI;

public class DynamicFearController : MonoBehaviour
{
    public Transform player;
    public Transform threat;

    public Text warningText;
    public AudioSource heartbeatSound;

    public float detectionDistance = 15f;
    public float criticalDistance = 5f;

    void Start()
    {
        if (warningText != null)
            warningText.enabled = false;

        if (heartbeatSound != null)
        {
            heartbeatSound.loop = true;
            heartbeatSound.volume = 0f;
        }
    }

    void Update()
    {
        if (player == null || threat == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            threat.position
        );

        if (distance <= detectionDistance)
        {
            UpdateFear(distance);
        }
        else
        {
            ResetFear();
        }
    }

    void UpdateFear(float distance)
    {
        float fear = 1f - Mathf.Clamp01(
            distance / detectionDistance
        );

        if (warningText != null)
        {
            warningText.enabled = true;

            if (distance <= criticalDistance)
            {
                warningText.text =
                    "LARI! DIA ADA DI DEKATMU!";
            }
            else
            {
                warningText.text =
                    "ADA SESUATU DI DEKATMU...";
            }
        }

        if (heartbeatSound != null)
        {
            heartbeatSound.volume = fear;

            if (!heartbeatSound.isPlaying)
                heartbeatSound.Play();
        }
    }

    void ResetFear()
    {
        if (warningText != null)
            warningText.enabled = false;

        if (heartbeatSound != null)
        {
            heartbeatSound.Stop();
            heartbeatSound.volume = 0f;
        }
    }
}
