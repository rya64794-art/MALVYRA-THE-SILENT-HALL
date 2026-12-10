using UnityEngine;
using System.Collections.Generic;

public class MultiplayerPlayerSlot : MonoBehaviour
{
    public int maxPlayers = 7;

    private List<string> playerNames = new List<string>();

    public int PlayerCount => playerNames.Count;

    public bool AddPlayer(string playerName)
    {
        if (playerNames.Count >= maxPlayers)
            return false;

        if (string.IsNullOrWhiteSpace(playerName))
            return false;

        if (playerNames.Contains(playerName))
            return false;

        playerNames.Add(playerName);

        Debug.Log(playerName + " joined the room.");

        return true;
    }

    public void RemovePlayer(string playerName)
    {
        if (playerNames.Remove(playerName))
        {
            Debug.Log(playerName + " left the room.");
        }
    }

    public string GetPlayerStatus()
    {
        return "Players: " + PlayerCount + "/" + maxPlayers;
    }

    public bool CanStartGame()
    {
        return PlayerCount >= 2;
    }

    public void ClearRoom()
    {
        playerNames.Clear();
    }
}
