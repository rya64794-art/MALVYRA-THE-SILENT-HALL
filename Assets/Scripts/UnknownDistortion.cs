using UnityEngine;
using System.Collections;

public class UnknownDistortion : MonoBehaviour
{
    public Camera playerCamera;
    public float distortionDuration = 4f;
    public float shakeIntensity = 0.08f;
    public float shakeSpeed = 20f;

    private bool isDistorting = false;
    private Vector3 originalPosition;

    public void StartDistortion()
    {
        if (isDistorting || playerCamera == null)
            return;

        StartCoroutine(DistortionEffect());
    }

    IEnumerator DistortionEffect()
    {
        isDistorting = true;

        originalPosition = playerCamera.transform.localPosition;

        float timer = 0f;

        while (timer < distortionDuration)
        {
            float x = Mathf.Sin(Time.time * shakeSpeed)
                * shakeIntensity;

            float y = Mathf.Cos(Time.time * shakeSpeed)
                * shakeIntensity;

            playerCamera.transform.localPosition =
                originalPosition + new Vector3(x, y, 0);

            timer += Time.deltaTime;

            yield return null;
        }

        playerCamera.transform.localPosition = originalPosition;

        isDistorting = false;
    }
}
