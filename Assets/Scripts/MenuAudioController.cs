using UnityEngine;
using UnityEngine.UI;

public class MenuAudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource backgroundMusic;
    public AudioSource effectsSource;

    [Header("Sound Effects")]
    public AudioClip buttonClick;
    public AudioClip modeSelect;

    [Header("Volume Settings")]
    public Slider musicSlider;
    public Slider effectsSlider;

    private const string MusicKey = "MenuMusicVolume";
    private const string EffectsKey = "MenuEffectsVolume";

    void Start()
    {
        float musicVolume =
            PlayerPrefs.GetFloat(MusicKey, 0.5f);

        float effectsVolume =
            PlayerPrefs.GetFloat(EffectsKey, 0.8f);

        if (musicSlider != null)
        {
            musicSlider.value = musicVolume;
            musicSlider.onValueChanged.AddListener(
                SetMusicVolume
            );
        }

        if (effectsSlider != null)
        {
            effectsSlider.value = effectsVolume;
            effectsSlider.onValueChanged.AddListener(
                SetEffectsVolume
            );
        }

        SetMusicVolume(musicVolume);
        SetEffectsVolume(effectsVolume);

        if (backgroundMusic != null &&
            !backgroundMusic.isPlaying)
        {
            backgroundMusic.loop = true;
            backgroundMusic.Play();
        }
    }

    public void PlayButtonClick()
    {
        PlayEffect(buttonClick);
    }

    public void PlayModeSelect()
    {
        PlayEffect(modeSelect);
    }

    void PlayEffect(AudioClip clip)
    {
        if (effectsSource != null && clip != null)
            effectsSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float volume)
    {
        if (backgroundMusic != null)
            backgroundMusic.volume = volume;

        PlayerPrefs.SetFloat(MusicKey, volume);
        PlayerPrefs.Save();
    }

    public void SetEffectsVolume(float volume)
    {
        if (effectsSource != null)
            effectsSource.volume = volume;

        PlayerPrefs.SetFloat(EffectsKey, volume);
        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(
                SetMusicVolume
            );

        if (effectsSlider != null)
            effectsSlider.onValueChanged.RemoveListener(
                SetEffectsVolume
            );
    }
}
