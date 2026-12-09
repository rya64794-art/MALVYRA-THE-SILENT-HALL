
using UnityEngine;
using System.Collections;

public class JumpScareController : MonoBehaviour
{
    public GameObject scareImage;
    public AudioSource scareSound;
    public float scareDuration = 1.5f;

    private bool hasTriggered = false;

    void Start()
    {
        if (scareImage != null)
            scareImage.SetActive(false);
    }

    public void TriggerScare()
    {
        if (hasTriggered) return;

        hasTriggered = true;
        StartCoroutine(ScareSequence());
    }

    IEnumerator ScareSequence()
    {
        if (scareImage != null)
            scareImage.SetActive(true);

        if (scareSound != null)
            scareSound.Play();

        yield return new WaitForSeconds(scareDuration);

        if (scareImage != null)
            scareImage.SetActive(false);
    }
}
