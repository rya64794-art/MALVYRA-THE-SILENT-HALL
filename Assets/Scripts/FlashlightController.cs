
using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("Flashlight Reference")]
    public Light flashlight;

    [Header("Settings")]
    public bool startOn = true;

    public bool IsOn { get; private set; }

    private void Start()
    {
        if (flashlight == null)
        {
            Debug.LogWarning(
                "Flashlight Light component is missing."
            );

            IsOn = false;
            return;
        }

        SetFlashlight(startOn);
    }

    public void ToggleFlashlight()
    {
        SetFlashlight(!IsOn);
    }

    public void TurnOn()
    {
        SetFlashlight(true);
    }

    public void TurnOff()
    {
        SetFlashlight(false);
    }

    public void SetFlashlight(bool state)
    {
        if (flashlight == null)
        {
            IsOn = false;
            return;
        }

        IsOn = state;
        flashlight.enabled = IsOn;
    }
}
