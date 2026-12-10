
using UnityEngine;
using System;

public class MultiplayerPlayerIdentity : MonoBehaviour
{
    public string playerName;
    public string playerID;

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(playerID))
        {
            playerID = Guid.NewGuid().ToString();
        }

        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "Player_" +
                UnityEngine.Random.Range(1000, 9999);
        }
    }

    public void SetPlayerName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return;

        playerName = newName.Trim();
    }

    public string GetPlayerInfo()
    {
        return playerName + " [" + playerID + "]";
    }
}
