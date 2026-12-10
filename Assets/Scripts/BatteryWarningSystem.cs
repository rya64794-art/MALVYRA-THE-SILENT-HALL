
using UnityEngine;
using UnityEngine.UI;

public class BatteryWarningSystem : MonoBehaviour
{
    [Header("References")]
    public FlashlightBattery flashlightBattery;
    public Text warningText;
    public AudioSource warningAudio;

    [Header("Warning Settings")]
    public float lowBatteryLevel = 25f;
    public float criticalBatteryLevel = 10f;

    private bool lowWarningPlayed = false;
    private bool criticalWarningPlayed = false;

    void Start()
    {
        if (warningText != null)
            warningText.text = "";
    }

    void Update()
    {
        if (flashlightBattery == null)
            return;

        float battery =
            flashlightBattery.GetBatteryPercentage();

        if (battery <= criticalBatteryLevel)
        {
            ShowWarning("CRITICAL BATTERY!");

            if (!criticalWarningPlayed)
            {
                PlayWarningSound();
                criticalWarningPlayed = true;
            }
        }
        else if (battery <= lowBatteryLevel)
        {
            ShowWarning("LOW BATTERY!");

            if (!lowWarningPlayed)
            {
                PlayWarningSound();
                lowWarningPlayed = true;
            }
        }
        else
        {
            if (warningText != null)
                warningText.text = "";
        }
    }

    void ShowWarning(string message)
    {
        if (warningText != null)
            warningText.text = message;
    }

    void PlayWarningSound()
    {
        if (warningAudio != null)
            warningAudio.Play();
    }
}
