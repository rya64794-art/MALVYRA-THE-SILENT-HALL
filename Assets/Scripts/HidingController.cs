
using UnityEngine;

public class HidingController : MonoBehaviour
{
    public Transform player;
    public Transform hidingPoint;
    public GameObject hidingPanel;

    public static bool IsPlayerHidden = false;

    private Vector3 previousPosition;
    private Quaternion previousRotation;

    private CharacterController characterController;
    private PlayerController playerController;

    void Start()
    {
        if (player != null)
        {
            characterController =
                player.GetComponent<CharacterController>();

            playerController =
                player.GetComponent<PlayerController>();
        }

        if (hidingPanel != null)
            hidingPanel.SetActive(false);
    }

    public void EnterHide()
    {
        if (player == null || hidingPoint == null)
            return;

        if (IsPlayerHidden)
            return;

        previousPosition = player.position;
        previousRotation = player.rotation;

        if (characterController != null)
            characterController.enabled = false;

        player.position = hidingPoint.position;
        player.rotation = hidingPoint.rotation;

        if (playerController != null)
            playerController.enabled = false;

        IsPlayerHidden = true;

        if (hidingPanel != null)
            hidingPanel.SetActive(true);
    }

    public void ExitHide()
    {
        if (player == null || !IsPlayerHidden)
            return;

        player.position = previousPosition;
        player.rotation = previousRotation;

        if (characterController != null)
            characterController.enabled = true;

        if (playerController != null)
            playerController.enabled = true;

        IsPlayerHidden = false;

        if (hidingPanel != null)
            hidingPanel.SetActive(false);
    }
}
