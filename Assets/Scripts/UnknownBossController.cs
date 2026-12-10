using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
using System.Collections;

public class UnknownBossController : MonoBehaviour
{
    public int maxBossHealth = 100;
    public Slider bossHealthBar;

    public GameObject bossHealthPanel;
    public GameObject bossObject;

    public NavMeshAgent bossAgent;
    public Transform player;

    public float bossSpeed = 2.5f;
    public float detectionRange = 15f;

    private int currentBossHealth;
    private bool bossActive = false;
    private bool bossDefeated = false;

    void Start()
    {
        currentBossHealth = maxBossHealth;

        if (bossHealthPanel != null)
            bossHealthPanel.SetActive(false);

        if (bossObject != null)
            bossObject.SetActive(false);

        if (bossAgent != null)
            bossAgent.speed = bossSpeed;
    }

    public void StartBossFight()
    {
        if (bossActive || bossDefeated)
            return;

        bossActive = true;

        if (bossObject != null)
            bossObject.SetActive(true);

        if (bossHealthPanel != null)
            bossHealthPanel.SetActive(true);

        UpdateHealthBar();
    }

    void Update()
    {
        if (!bossActive || bossDefeated ||
            player == null || bossAgent == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            bossAgent.SetDestination(player.position);
        }
    }

    public void TakeBossDamage(int damage)
    {
        if (!bossActive || bossDefeated)
            return;

        currentBossHealth -= damage;
        currentBossHealth = Mathf.Clamp(
            currentBossHealth, 0, maxBossHealth
        );

        UpdateHealthBar();

        if (currentBossHealth <= 0)
            DefeatBoss();
    }

    void UpdateHealthBar()
    {
        if (bossHealthBar != null)
        {
            bossHealthBar.maxValue = maxBossHealth;
            bossHealthBar.value = currentBossHealth;
        }
    }

    void DefeatBoss()
    {
        bossDefeated = true;
        bossActive = false;

        if (bossObject != null)
            bossObject.SetActive(false);

        if (bossHealthPanel != null)
            bossHealthPanel.SetActive(false);

        Debug.Log("THE UNKNOWN HAS BEEN DEFEATED!");

        PlayerPrefs.SetInt("UnknownDefeated", 1);
        PlayerPrefs.Save();
    }
}

