
using UnityEngine;
using UnityEngine.UI;

public class PlayerSanitySystem : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform monster;
    public Slider sanityBar;
    public CanvasGroup distortionOverlay;
    public AudioSource hallucinationAudio;

    [Header("Sanity Settings")]
    public float maxSanity = 100f;
    public float currentSanity = 100f;

    [Header("Monster Distance")]
    public float dangerDistance = 15f;
    public float criticalDistance = 6f;

    [Header("Sanity Speed")]
    public float decreaseSpeed = 8f;
    public float recoverySpeed = 4f;

    [Header("Visual Effects")]
    public float distortionStart = 40f;
    public float maxDistortionAlpha = 0.5f;

    [Header("Audio Effects")]
    public float audioStart = 30f;
    public float maxAudioVolume = 0.6f;

    private float originalAudioVolume;

    void Start()
    {
        if (player == null)
            player = transform;

        maxSanity = Mathf.Max(1f, maxSanity);

        currentSanity = Mathf.Clamp(
            currentSanity, 0f, maxSanity
        );

        if (hallucinationAudio != null)
        {
            originalAudioVolume =
                hallucinationAudio.volume;

            hallucinationAudio.loop = true;
            hallucinationAudio.playOnAwake = false;
        }

        UpdateSanityUI();
        UpdateEffects();
    }

    void Update()
    {
        if (player == null || monster == null)
            return;

        UpdateSanity();
        UpdateSanityUI();
        UpdateEffects();
    }

    void UpdateSanity()
    {
        float distance = Vector3.Distance(
            player.position,
            monster.position
        );

        if (distance <= criticalDistance)
        {
            currentSanity -=
                decreaseSpeed * Time.deltaTime;
        }
        else if (distance <= dangerDistance)
        {
            currentSanity -=
                decreaseSpeed * 0.5f *
                Time.deltaTime;
        }
        else
        {
            currentSanity +=
                recoverySpeed * Time.deltaTime;
        }

        currentSanity = Mathf.Clamp(
            currentSanity, 0f, maxSanity
        );
    }

    void UpdateSanityUI()
    {
        if (sanityBar != null)
        {
            sanityBar.maxValue = maxSanity;
            sanityBar.value = currentSanity;
        }
    }

    void UpdateEffects()
    {
        float sanityPercent =
            currentSanity / maxSanity * 100f;

        if (distortionOverlay != null)
        {
            float distortion = Mathf.InverseLerp(
                100f,
                distortionStart,
                sanityPercent
            );

            distortionOverlay.alpha =
                distortion * maxDistortionAlpha;
        }

        if (hallucinationAudio != null)
        {
            float audioAmount = Mathf.InverseLerp(
                100f,
                audioStart,
                sanityPercent
            );

            hallucinationAudio.volume =
                originalAudioVolume *
                audioAmount *
                maxAudioVolume;

            if (audioAmount > 0.01f)
            {
                if (!hallucinationAudio.isPlaying)
                    hallucinationAudio.Play();
            }
            else if (hallucinationAudio.isPlaying)
            {
                hallucinationAudio.Stop();
            }
        }
    }

    public float GetSanityPercentage()
    {
        return currentSanity / maxSanity * 100f;
    }

    public bool IsSanityCritical()
    {
        return currentSanity <= 20f;
    }

    public void RestoreSanity(float amount)
    {
        currentSanity = Mathf.Clamp(
            currentSanity + amount,
            0f,
            maxSanity
        );
    }
}
