
using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    public static Vector3 lastCheckpoint;
    public static bool hasCheckpoint = false;

    public void SaveCheckpoint()
    {
        lastCheckpoint = transform.position;
        hasCheckpoint = true;

        Debug.Log("CHECKPOINT TERSIMPAN");
    }

    public static void RespawnPlayer(GameObject player)
    {
        if (player == null || !hasCheckpoint)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.position = lastCheckpoint;

        if (controller != null)
            controller.enabled = true;
    }
}
