using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CinematicController : MonoBehaviour
{
    public Camera playerCamera;
    public Transform[] cameraPositions;

    public Text subtitleText;
    public Image fadeImage;

    public float cameraMoveSpeed = 2f;
    public float waitBetweenShots = 2f;

    private bool isPlaying = false;

    public void PlayCinematic()
    {
        if (!isPlaying)
            StartCoroutine(CinematicSequence());
    }

    IEnumerator CinematicSequence()
    {
        isPlaying = true;

        if (subtitleText != null)
            subtitleText.text = "";

        if (fadeImage != null)
            fadeImage.enabled = true;

        yield return new WaitForSeconds(1f);

        if (fadeImage != null)
            fadeImage.enabled = false;

        if (playerCamera != null &&
            cameraPositions != null)
        {
            foreach (Transform point in cameraPositions)
            {
                if (point == null)
                    continue;

                while (Vector3.Distance(
                    playerCamera.transform.position,
                    point.position) > 0.05f)
                {
                    playerCamera.transform.position =
                        Vector3.MoveTowards(
                            playerCamera.transform.position,
                            point.position,
                            cameraMoveSpeed * Time.deltaTime
                        );

                    playerCamera.transform.rotation =
                        Quaternion.Slerp(
                            playerCamera.transform.rotation,
                            point.rotation,
                            Time.deltaTime * cameraMoveSpeed
                        );

                    yield return null;
                }

                yield return new WaitForSeconds(
                    waitBetweenShots
                );
            }
        }

        if (subtitleText != null)
            subtitleText.text = "";

        isPlaying = false;
    }

    public void ShowSubtitle(string message)
    {
        if (subtitleText != null)
            subtitleText.text = message;
    }
}
