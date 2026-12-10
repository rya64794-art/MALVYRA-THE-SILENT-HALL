
using UnityEngine;
using System.Collections;

public class UnknownHallwayAppearance : MonoBehaviour
{
    public Transform player;
    public Transform[] appearancePoints;
    public GameObject unknownEntity;

    public float minimumDistance = 8f;
    public float maximumDistance = 20f;

    public float visibleDuration = 4f;
    public float cooldown = 15f;

    private bool eventActive = false;

    void Start()
    {
        if (unknownEntity != null)
            unknownEntity.SetActive(false);
    }

    public void TriggerAppearance()
    {
        if (!eventActive)
            StartCoroutine(AppearanceSequence());
    }

    IEnumerator AppearanceSequence()
    {
        if (player == null ||
            unknownEntity == null ||
            appearancePoints == null ||
            appearancePoints.Length == 0)
            yield break;

        eventActive = true;

        Transform selectedPoint = null;

        foreach (Transform point in appearancePoints)
        {
            if (point == null)
                continue;

            float distance = Vector3.Distance(
                player.position,
                point.position
            );

            if (distance >= minimumDistance &&
                distance <= maximumDistance)
            {
                selectedPoint = point;
                break;
            }
        }

        if (selectedPoint != null)
        {
            unknownEntity.transform.position =
                selectedPoint.position;

            unknownEntity.transform.rotation =
                selectedPoint.rotation;

            unknownEntity.SetActive(true);

            yield return new WaitForSeconds(
                visibleDuration
            );

            unknownEntity.SetActive(false);
        }

        yield return new WaitForSeconds(cooldown);

        eventActive = false;
    }
}
