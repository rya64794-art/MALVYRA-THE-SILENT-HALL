
using UnityEngine;

public class GhostAmbush : MonoBehaviour
{
    public Transform player;
    public Transform ghostSpawnPoint;
    public GameObject ghost;
    public float disappearAfter = 3f;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag("Player"))
            return;

        triggered = true;

        if (ghost != null && ghostSpawnPoint != null)
        {
            ghost.transform.position = ghostSpawnPoint.position;
            ghost.transform.rotation = ghostSpawnPoint.rotation;
            ghost.SetActive(true);

            Invoke(nameof(HideGhost), disappearAfter);
        }
    }

    void HideGhost()
    {
        if (ghost != null)
            ghost.SetActive(false);
    }
}
