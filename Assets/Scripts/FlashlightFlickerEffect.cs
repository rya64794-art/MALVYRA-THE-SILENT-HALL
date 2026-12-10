
using UnityEngine;

public class FlashlightFlickerEffect : MonoBehaviour
{
    [Header("References")]
    public Light flashlight;
    public FlashlightBattery flashlightBattery;

    [Header("Flicker Settings")]
    public float flickerBelowPercent = 10f;
    public float minIntensityMultiplier = 0.15f;
    public float maxIntensityMultiplier = 0.65f;

    [Header("Timing")]
    public float minFlickerInterval = 0.05f;
    public float maxFlickerInterval = 0.18f;

    private float originalIntensity;
    private float timer;
    private bool flickering;

    void Start()
    {
        if (flashlight != null)
        {
            originalIntensity = flashlight.intensity;
        }

        timer = Random.Range(
            minFlickerInterval,
            maxFlickerInterval
        );
    }

    void Update()
    {
        if (flashlight == null ||
            flashlightBattery == null)
            return;

        float battery =
            flashlightBattery.GetBatteryPercentage();

        bool shouldFlicker =
            battery > 0 &&
            battery <= flickerBelowPercent &&
            flashlight.enabled;

        if (shouldFlicker)
        {
            Flicker();
        }
        else
        {
            RestoreLight();
        }
    }

    void Flicker()
    {
        flickering = true;

        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            float multiplier = Random.Range(
                minIntensityMultiplier,
                maxIntensityMultiplier
            );

            flashlight.intensity =
                originalIntensity * multiplier;

            timer = Random.Range(
                minFlickerInterval,
                maxFlickerInterval
            );
        }
    }

    void RestoreLight()
    {
        if (flickering)
        {
            flashlight.intensity = originalIntensity;
            flickering = false;
        }
    }

    void OnDisable()
    {
        if (flashlight != null)
            flashlight.intensity = originalIntensity;
    }
}
