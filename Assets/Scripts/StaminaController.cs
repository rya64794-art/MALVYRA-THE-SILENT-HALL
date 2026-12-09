
using UnityEngine;
using UnityEngine.UI;

public class StaminaController : MonoBehaviour
{
    public PlayerController player;

    public Slider staminaBar;

    public float maxStamina = 100f;
    public float drainSpeed = 25f;
    public float recoverySpeed = 15f;
    public float sprintSpeed = 5f;

    private float stamina;
    private float normalSpeed;
    private bool isSprinting;

    void Start()
    {
        stamina = maxStamina;

        if (player != null)
            normalSpeed = player.moveSpeed;

        UpdateBar();
    }

    void Update()
    {
        if (isSprinting && stamina > 0)
        {
            stamina -= drainSpeed * Time.deltaTime;
        }
        else
        {
            stamina += recoverySpeed * Time.deltaTime;
        }

        stamina = Mathf.Clamp(stamina, 0, maxStamina);

        if (player != null)
        {
            player.moveSpeed =
                isSprinting && stamina > 0
                ? sprintSpeed
                : normalSpeed;
        }

        UpdateBar();
    }

    public void StartSprint()
    {
        if (stamina > 0)
            isSprinting = true;
    }

    public void StopSprint()
    {
        isSprinting = false;
    }

    void UpdateBar()
    {
        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = stamina;
        }
    }
}
