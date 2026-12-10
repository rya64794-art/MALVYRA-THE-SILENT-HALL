
using UnityEngine;

public class FlashlightSoundEffect : MonoBehaviour
{
    [Header("References")]
    public FlashlightBattery flashlightBattery;
    public Light flashlight;

    [Header("Audio Sources")]
    public AudioSource switchAudio;
    public AudioSource cracklingAudio;

    [Header("Audio Clips")]
    public AudioClip switchOnSound;
    public AudioClip switchOffSound;
    public AudioClip lowBatterySound;

    [Header("Settings")]
    public float criticalBatteryLevel = 10f;

    private bool previousState;
    private bool lowBatteryPlayed;

    void Start()
    {
        if (flashlight != null)
            previousState = flashlight.enabled;

        if (cracklingAudio != null)
            cracklingAudio.Stop();
    }

    void Update()
    {
        if (flashlight == null ||
            flashlightBattery == null)
            return;

        CheckSwitchSound();
        CheckBatterySound();
    }

    void CheckSwitchSound()
    {
        bool currentState = flashlight.enabled;

        if (currentState != previousState)
        {
            if (switchAudio != null)
            {
                AudioClip clip = currentState
                    ? switchOnSound
                    : switchOffSound;

                if (clip != null)
                    switchAudio.PlayOneShot(clip);
            }

            previousState = currentState;
        }
    }

    void CheckBatterySound()
    {
        float battery =
            flashlightBattery.GetBatteryPercentage();

        bool critical =
            battery > 0 &&
            battery <= criticalBatteryLevel &&
            flashlight.enabled;

        if (critical)
        {
            if (cracklingAudio != null &&
                !cracklingAudio.isPlaying)
            {
                cracklingAudio.Play();
            }

            if (!lowBatteryPlayed)
            {
                if (switchAudio != null &&
                    lowBatterySound != null)
                {
                    switchAudio.PlayOneShot(lowBatterySound);
                }

                lowBatteryPlayed = true;
            }
        }
        else
        {
            if (cracklingAudio != null &&
                cracklingAudio.isPlaying)
            {
                cracklingAudio.Stop();
            }

            if (battery > criticalBatteryLevel)
                lowBatteryPlayed = false;
        }
    }

    void OnDisable()
    {
        if (cracklingAudio != null)
            cracklingAudio.Stop();
    }
}
