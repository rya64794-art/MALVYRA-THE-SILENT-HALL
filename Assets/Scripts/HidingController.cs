
using UnityEngine;

public class HidingController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform hidingPoint;
    public GameObject hidingPanel;

    public static bool IsPlayerHidden { get; private set; }

    private Vector3 previousPosition;
    private Quaternion previousRotation;

    private CharacterController characterController;
    private PlayerController playerController;
    private PlayerNoiseController noiseController;
    private StaminaController staminaController;

    private bool characterWasEnabled;
    private bool playerControllerWasEnabled;
    private bool noiseWasEnabled;
    private bool staminaWasEnabled;

    private bool hiding;

    private void Start()
    {
        if (player != null)
        {
            characterController =
                player.GetComponent<CharacterController>();

            playerController =
                player.GetComponent<PlayerController>();

            noiseController =
                player.GetComponent<PlayerNoiseController>();

            staminaController =
                player.GetComponent<StaminaController>();
        }

        if (hidingPanel != null)
            hidingPanel.SetActive(false);
    }

    public void EnterHide()
    {
        if (player == null ||
            hidingPoint == null ||
            hiding ||
            IsPlayerHidden)
            return;

        previousPosition = player.position;
        previousRotation = player.rotation;

        if (characterController != null)
        {
            characterWasEnabled = characterController.enabled;
            characterController.enabled = false;
        }

        if (playerController != null)
        {
            playerControllerWasEnabled = playerController.enabled;

            playerController.sprintButtonHeld = false;
            playerController.crouchButtonHeld = false;

            playerController.enabled = false;
        }

        if (noiseController != null)
        {
            noiseWasEnabled = noiseController.enabled;

            noiseController.isRunning = false;
            noiseController.isCrouching = false;

            noiseController.enabled = false;
        }

        if (staminaController != null)
        {
            staminaWasEnabled = staminaController.enabled;
            staminaController.enabled = false;
        }

        player.position = hidingPoint.position;
        player.rotation = hidingPoint.rotation;

        hiding = true;
        IsPlayerHidden = true;

        if (hidingPanel != null)
            hidingPanel.SetActive(true);
    }

    public void ExitHide()
    {
        if (player == null || !hiding)
            return;

        if (characterController != null)
            characterController.enabled = false;

        player.position = previousPosition;
        player.rotation = previousRotation;

        if (characterController != null)
            characterController.enabled = characterWasEnabled;

        if (playerController != null)
            playerController.enabled = playerControllerWasEnabled;

        if (noiseController != null)
            noiseController.enabled = noiseWasEnabled;

        if (staminaController != null)
            staminaController.enabled = staminaWasEnabled;

        hiding = false;
        IsPlayerHidden = false;

        if (hidingPanel != null)
            hidingPanel.SetActive(false);
    }

    private void OnDisable()
    {
        if (hiding)
            ExitHide();
    }

    private void OnDestroy()
    {
        if (hiding)
            ExitHide();
    }
}
