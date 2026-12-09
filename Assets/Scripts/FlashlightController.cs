using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    public Light flashlight;
    private bool isOn = true;

    void Start()
    {
        if (flashlight != null)
            flashlight.enabled = isOn;
    }

    public void ToggleFlashlight()
    {
        isOn = !isOn;

        if (flashlight != null)
            flashlight.enabled = isOn;
    }
}
