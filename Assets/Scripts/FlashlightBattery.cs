
using UnityEngine;
using UnityEngine.UI;

public class FlashlightBattery : MonoBehaviour
{
    public Light flashlight;
    public Slider batteryBar;

    public float maxBattery = 100f;
    public float drainSpeed = 2f;
    public float rechargeAmount = 35f;

    private float battery;
    private bool flashlightOn = true;

    void Start()
    {
        battery = maxBattery;

        UpdateBatteryUI();

        if (flashlight != null)
            flashlight.enabled = true;
    }

    void Update()
    {
        if (flashlightOn && battery > 0)
        {
            battery -= drainSpeed * Time.deltaTime;

            if (battery <= 0)
            {
                battery = 0;
                flashlightOn = false;

                if (flashlight != null)
                    flashlight.enabled = false;
            }
        }

        UpdateBatteryUI();
    }

    public void ToggleFlashlight()
    {
        if (battery <= 0)
            return;

        flashlightOn = !flashlightOn;

        if (flashlight != null)
            flashlight.enabled = flashlightOn;
    }

    public void RechargeBattery()
    {
        battery += rechargeAmount;
        battery = Mathf.Clamp(battery, 0, maxBattery);

        UpdateBatteryUI();
    }

    void UpdateBatteryUI()
    {
        if (batteryBar != null)
        {
            batteryBar.maxValue = maxBattery;
            batteryBar.value = battery;
        }
    }

    public float GetBatteryPercentage()
    {
        return battery / maxBattery * 100f;
    }
}
