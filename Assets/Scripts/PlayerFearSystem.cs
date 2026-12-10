
using UnityEngine;
using UnityEngine.UI;

public class PlayerFearSystem : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform monster;
    public Slider fearBar;

    [Header("Fear Settings")]
    public float maxFear = 100f;
    public float currentFear = 0f;

    [Header("Monster Distance")]
    public float dangerDistance = 15f;
    public float criticalDistance = 6f;

    [Header("Fear Speed")]
    public float fearIncreaseSpeed = 12f;
    public float fearDecreaseSpeed = 5f;

    void Start()
    {
        if (player == null)
            player = transform;

        currentFear = Mathf.Clamp(
            currentFear, 0f, maxFear
        );

        UpdateFearUI();
    }

    void Update()
    {
        if (player == null || monster == null)
            return;

        UpdateFear();
        UpdateFearUI();
    }

    void UpdateFear()
    {
        float distance = Vector3.Distance(
            player.position,
            monster.position
        );

        if (distance <= criticalDistance)
        {
            currentFear +=
                fearIncreaseSpeed * Time.deltaTime;
        }
        else if (distance <= dangerDistance)
        {
            currentFear +=
                (fearIncreaseSpeed * 0.5f) *
                Time.deltaTime;
        }
        else
        {
            currentFear -=
                fearDecreaseSpeed * Time.deltaTime;
        }

        currentFear = Mathf.Clamp(
            currentFear, 0f, maxFear
        );
    }

    void UpdateFearUI()
    {
        if (fearBar != null)
        {
            fearBar.maxValue = maxFear;
            fearBar.value = currentFear;
        }
    }

    public float GetFearPercentage()
    {
        return currentFear / maxFear * 100f;
    }

    public bool IsFearCritical()
    {
        return currentFear >= 80f;
    }
}
