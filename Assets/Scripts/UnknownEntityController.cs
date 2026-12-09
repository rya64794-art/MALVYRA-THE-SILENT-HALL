
using UnityEngine;
using System.Collections;

public class UnknownEntityController : MonoBehaviour
{
    public GameObject unknownEntity;
    public float appearDuration = 4f;
    public float disappearDelay = 2f;

    private bool hasAppeared = false;

    void Start()
    {
        if (unknownEntity != null)
            unknownEntity.SetActive(false);
    }

    public void RevealUnknown()
    {
        if (hasAppeared || unknownEntity == null)
            return;

        hasAppeared = true;
        StartCoroutine(RevealSequence());
    }

    IEnumerator RevealSequence()
    {
        unknownEntity.SetActive(true);

        yield return new WaitForSeconds(appearDuration);

        yield return new WaitForSeconds(disappearDelay);

        unknownEntity.SetActive(false);
    }
}
