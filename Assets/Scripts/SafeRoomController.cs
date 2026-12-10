
using UnityEngine;

public class SafeRoomController : MonoBehaviour
{
    public Transform player;
    public Transform safePosition;

    public GameObject safeRoomPanel;
    public PlayerController playerController;

    public int currentChapter = 1;
    public int playerHealth = 100;

    public static bool IsPlayerSafe = false;

    private Vector3 previousPosition;
    private bool isInside = false;

    void Start()
    {
        if (safeRoomPanel != null)
            safeRoomPanel.SetActive(false);
    }

    public void EnterSafeRoom()
    {
        if (isInside || player == null ||
            safePosition == null)
            return;

        previousPosition = player.position;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.position = safePosition.position;
        player.rotation = safePosition.rotation;

        if (controller != null)
            controller.enabled = true;

        if (playerController != null)
            playerController.enabled = false;

        isInside = true;
        IsPlayerSafe = true;

        if (safeRoomPanel != null)
            safeRoomPanel.SetActive(true);

        Debug.Log("PEMAIN MEMASUKI SAFE ROOM");
    }

    public void ExitSafeRoom()
    {
        if (!isInside || player == null)
            return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.position = previousPosition;

        if (controller != null)
            controller.enabled = true;

        if (playerController != null)
            playerController.enabled = true;

        isInside = false;
        IsPlayerSafe = false;

        if (safeRoomPanel != null)
            safeRoomPanel.SetActive(false);
    }

    public void SaveProgress()
    {
        SaveSystem.SaveGame(
            currentChapter,
            playerHealth,
            player.position
        );

        Debug.Log("PROGRES BERHASIL DISIMPAN!");
    }

    private void OnDisable()
    {
        IsPlayerSafe = false;
    }
}
