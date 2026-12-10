
using UnityEngine;

public class PlayerHeartbeatSystem : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform monster;
    public AudioSource heartbeatAudio;

    [Header("Distance Settings")]
    public float dangerDistance = 15f;
    public float criticalDistance = 6f;

    [Header("Heartbeat Intervals")]
    public float normalInterval = 1.2f;
    public float fastInterval = 0.7f;
    public float criticalInterval = 0.35f;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    public float normalVolume = 0.25f;

    [Range(0f, 1f)]
    public float dangerVolume = 0.55f;

    [Range(0f, 1f)]
    public float criticalVolume = 1f;

    private float timer;

    void Start()
    {
        if (player == null)
            player = transform;

        timer = 0f;

        if (heartbeatAudio != null)
            heartbeatAudio.playOnAwake = false;
    }

    void Update()
    {
        if (player == null ||
            monster == null ||
            heartbeatAudio == null)
            return;

        UpdateHeartbeat();
    }

    void UpdateHeartbeat()
    {
        float distance = Vector3.Distance(
            player.position,
            monster.position
        );

        float interval = normalInterval;
        float volume = normalVolume;

        if (distance <= criticalDistance)
        {
            interval = criticalInterval;
            volume = criticalVolume;
        }
        else if (distance <= dangerDistance)
        {
            interval = fastInterval;
            volume = dangerVolume;
        }

        heartbeatAudio.volume = volume;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            heartbeatAudio.Play();
            timer = interval;
        }
    }
}
