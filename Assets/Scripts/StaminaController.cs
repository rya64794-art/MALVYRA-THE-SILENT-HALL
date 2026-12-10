
using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    [Header("References")]
    public PlayerController player;
    public Slider staminaBar;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float drainSpeed = 25f;
    public float recoverySpeed = 15f;

    private float stamina;

    public float CurrentStamina
    {
        get { return stamina; }
    }

    private void Start()
    {
        stamina = maxStamina;

        if (player != null)
            player.CanSprint = true;

        UpdateBar();
    }

    private void Update()
    {
        if (player == null)
            return;

        if (player.IsRunning)
        {
            stamina -= drainSpeed * Time.deltaTime;
        }
        else
        {
            stamina += recoverySpeed * Time.deltaTime;
        }

        stamina = Mathf.Clamp(
            stamina,
            0f,
            maxStamina
        );

        player.CanSprint = stamina > 0f;

        UpdateBar();
    }

    public void StartSprint()
    {
        if (player != null && stamina > 0f)
            player.sprintButtonHeld = true;
    }

    public void StopSprint()
    {
        if (player != null)
            player.sprintButtonHeld = false;
    }

    private void UpdateBar()
    {
        if (staminaBar == null)
            return;

        staminaBar.maxValue = maxStamina;
        staminaBar.value = stamina;
    }
}
