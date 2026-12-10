
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MultiplayerLobbyUIController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject lobbyPanel;
    public GameObject multiplayerPanel;

    [Header("Room UI")]
    public TMP_InputField roomCodeInput;
    public TMP_Text roomCodeText;
    public TMP_Text playerCountText;
    public TMP_Text statusText;

    private const int MaxPlayers = 7;
    private int currentPlayers = 1;
    private string currentRoomCode = "";

    public void CreateRoom()
    {
        currentRoomCode = Random.Range(100000, 999999).ToString();

        currentPlayers = 1;
        roomCodeText.text = "ROOM: " + currentRoomCode;
        UpdatePlayerCount();

        statusText.text =
            "Room lokal dibuat. Koneksi online belum aktif.";

        multiplayerPanel.SetActive(false);
        lobbyPanel.SetActive(true);
    }

    public void JoinRoom()
    {
        string code = roomCodeInput.text.Trim();

        if (string.IsNullOrEmpty(code))
        {
            statusText.text = "Masukkan kode room!";
            return;
        }

        statusText.text =
            "Kode diterima: " + code +
            ". Sistem online belum terhubung.";
    }

    public void UpdatePlayerCount()
    {
        currentPlayers = Mathf.Clamp(currentPlayers, 1, MaxPlayers);

        playerCountText.text =
            "Players: " + currentPlayers + "/" + MaxPlayers;
    }

    public void BackToMultiplayer()
    {
        lobbyPanel.SetActive(false);
        multiplayerPanel.SetActive(true);
    }
}
