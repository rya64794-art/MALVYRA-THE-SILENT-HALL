
using UnityEngine;
using System.Collections;

public class UnknownAudioController : MonoBehaviour
{
    public AudioSource whisperSound;
    public AudioSource ambientSound;
    public AudioSource appearanceSound;

    public float ambientVolume = 0.3f;
    public float whisperDelay = 5f;

    private bool isActive = false;
    private Coroutine whisperRoutine;

    public void ActivateUnknownSound()
    {
        if (isActive)
            return;

        isActive = true;

        if (ambientSound != null)
        {
            ambientSound.loop = true;
            ambientSound.volume = ambientVolume;
            ambientSound.Play();
        }

        if (appearanceSound != null)
            appearanceSound.Play();

        whisperRoutine = StartCoroutine(WhisperLoop());
    }

    IEnumerator WhisperLoop()
    {
        while (isActive)
        {
            yield return new WaitForSeconds(whisperDelay);

            if (whisperSound != null && isActive)
                whisperSound.Play();
        }
    }

    public void StopUnknownSound()
    {
        isActive = false;

        if (whisperRoutine != null)
            StopCoroutine(whisperRoutine);

        if (ambientSound != null)
            ambientSound.Stop();

        if (whisperSound != null)
            whisperSound.Stop();

        if (appearanceSound != null)
            appearanceSound.Stop();
    }
}
