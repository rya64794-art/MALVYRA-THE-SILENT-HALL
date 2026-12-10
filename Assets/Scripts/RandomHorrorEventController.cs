
using UnityEngine;
using System.Collections;

public class RandomHorrorEventController : MonoBehaviour
{
    public GameObject[] horrorEvents;
    public AudioClip[] eventSounds;
    public AudioSource audioSource;

    public float minInterval = 10f;
    public float maxInterval = 25f;
    public float eventDuration = 3f;

    private void Start()
    {
        if (horrorEvents != null)
        {
            foreach (GameObject horrorEvent in horrorEvents)
            {
                if (horrorEvent != null)
                    horrorEvent.SetActive(false);
            }
        }

        StartCoroutine(EventLoop());
    }

    IEnumerator EventLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(
                minInterval,
                maxInterval
            );

            yield return new WaitForSeconds(waitTime);

            if (horrorEvents == null ||
                horrorEvents.Length == 0)
                continue;

            int randomIndex = Random.Range(
                0,
                horrorEvents.Length
            );

            GameObject selectedEvent =
                horrorEvents[randomIndex];

            if (selectedEvent == null)
                continue;

            selectedEvent.SetActive(true);

            if (eventSounds != null &&
                eventSounds.Length > 0 &&
                audioSource != null)
            {
                int soundIndex = Random.Range(
                    0,
                    eventSounds.Length
                );

                AudioClip selectedSound =
                    eventSounds[soundIndex];

                if (selectedSound != null)
                    audioSource.PlayOneShot(selectedSound);
            }

            yield return new WaitForSeconds(eventDuration);

            selectedEvent.SetActive(false);
        }
    }
}
