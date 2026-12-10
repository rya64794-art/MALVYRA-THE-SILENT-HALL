
using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    [Header("References")]
    public PlayerController player;
    public Slider staminaBar;

    [Header("Stamina Settings")]
    [Min(1f)]
    public float maxStamina = 100f;

    [Min(0f)]
    public float drainSpeed = 25f;

    [Min(0f)]
    public float recoverySpeed = 15f;

    [Header("Recovery Delay")]
    [Min(0f)]
    public float recoveryDelay = 1.5f;

    private float stamina;
    private float recoveryTimer;

    public float CurrentStamina
    {
        get { return stamina; }
    }

    public float StaminaPercentage
    {
        get
        {
            return maxStamina > 0f
                ? stamina / maxStamina
                : 0f;
        }
    }

    private void Start()
    {
        maxStamina = Mathf.Max(1f, maxStamina);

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

            recoveryTimer = recoveryDelay;
        }
        else
        {
            recoveryTimer -= Time.deltaTime;

            if (recoveryTimer <= 0f)
            {
                stamina += recoverySpeed * Time.deltaTime;
            }
        }

        stamina = Mathf.Clamp(
            stamina,
            0f,
            maxStamina
        );

        player.CanSprint = stamina > 0.01f;

        UpdateBar();
    }

    public void StartSprint()
    {
        if (player != null &&
            stamina > 0.01f &&
            player.CanSprint)
        {
            player.SetSprintHeld(true);
        }
    }

    public void StopSprint()
    {
        if (player != null)
            player.SetSprintHeld(false);
    }

    public void RestoreStamina(float amount)
    {
        stamina = Mathf.Clamp(
            stamina + Mathf.Max(0f, amount),
            0f,
            maxStamina
        );

        UpdateBar();
    }

    private void UpdateBar()
    {
        if (staminaBar == null)
            return;

        staminaBar.maxValue = maxStamina;
        staminaBar.value = stamina;
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.SetSprintHeld(false);
            player.CanSprint = true;
        }
    }
}
