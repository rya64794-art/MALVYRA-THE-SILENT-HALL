
using UnityEngine;

public class HorrorAudio : MonoBehaviour
{
    public AudioSource backgroundMusic;
    public AudioSource ambientSound;

    void Start()
    {
        if (backgroundMusic != null)
        {
            backgroundMusic.loop = true;
            backgroundMusic.volume = 0.35f;
            backgroundMusic.Play();
        }

        if (ambientSound != null)
        {
            ambientSound.loop = true;
            ambientSound.volume = 0.55f;
            ambientSound.Play();
        }
    }

    public void PlayEffect(AudioClip clip)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}
