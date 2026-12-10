using UnityEngine;

public class MultiplayerRoomSettings : MonoBehaviour
{
    public const int MinPlayers = 2;
    public const int MaxPlayers = 7;

    [Header("Room Settings")]
    [Range(MinPlayers, MaxPlayers)]
    public int roomCapacity = MaxPlayers;

    public int currentPlayers = 1;

    public bool IsRoomFull()
    {
        return currentPlayers >= roomCapacity;
    }

    public bool CanJoin()
    {
        return currentPlayers < roomCapacity;
    }

    public bool CanStartGame()
    {
        return currentPlayers >= MinPlayers &&
               currentPlayers <= roomCapacity;
    }

    public void SetRoomCapacity(int capacity)
    {
        roomCapacity = Mathf.Clamp(
            capacity, MinPlayers, MaxPlayers
        );

        currentPlayers = Mathf.Clamp(
            currentPlayers, 1, roomCapacity
        );
    }

    public void AddPlayer()
    {
        if (CanJoin())
            currentPlayers++;
    }

    public void RemovePlayer()
    {
        if (currentPlayers > 1)
            currentPlayers--;
    }
}
