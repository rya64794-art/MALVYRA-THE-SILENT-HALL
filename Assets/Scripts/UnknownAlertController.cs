using UnityEngine;
using UnityEngine.UI;

public class UnknownAlertController : MonoBehaviour
{
    public Slider alertBar;
    public Image alertFill;

    public float maxAlert = 100f;
    public float increaseSpeed = 20f;
    public float decreaseSpeed = 10f;

    private float currentAlert = 0f;

    public bool IsFullyAlerted
    {
        get { return currentAlert >= maxAlert; }
    }

    void Start()
    {
        currentAlert = 0f;
        UpdateAlertUI();
    }

    void Update()
    {
        if (!IsPlayerMakingNoise())
        {
            currentAlert -=
                decreaseSpeed * Time.deltaTime;
        }

        currentAlert = Mathf.Clamp(
            currentAlert, 0f, maxAlert
        );

        UpdateAlertUI();
    }

    public void IncreaseAlert(float amount)
    {
        currentAlert += amount;

        currentAlert = Mathf.Clamp(
            currentAlert, 0f, maxAlert
        );

        UpdateAlertUI();
    }

    bool IsPlayerMakingNoise()
    {
        return false;
    }

    void UpdateAlertUI()
    {
        if (alertBar != null)
        {
            alertBar.maxValue = maxAlert;
            alertBar.value = currentAlert;
        }

        if (alertFill != null)
        {
            alertFill.enabled = currentAlert > 0f;
        }
    }

    public float GetAlertPercentage()
    {
        return currentAlert / maxAlert * 100f;
    }
}
