
using UnityEngine;
using System.Collections.Generic;

public class MultiplayerTeamStatus : MonoBehaviour
{
    public enum PlayerStatus
    {
        Active,
        NeedsHelp,
        Rescued,
        Disconnected
    }

    [System.Serializable]
    public class TeamMember
    {
        public string playerName;
        public PlayerStatus status;
    }

    public List<TeamMember> teamMembers =
        new List<TeamMember>();

    public void RegisterPlayer(string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
            return;

        foreach (TeamMember member in teamMembers)
        {
            if (member.playerName == playerName)
                return;
        }

        if (teamMembers.Count >= 7)
            return;

        teamMembers.Add(new TeamMember
        {
            playerName = playerName,
            status = PlayerStatus.Active
        });
    }

    public void SetPlayerStatus(
        string playerName,
        PlayerStatus newStatus)
    {
        foreach (TeamMember member in teamMembers)
        {
            if (member.playerName == playerName)
            {
                member.status = newStatus;
                return;
            }
        }
    }

    public int GetActivePlayers()
    {
        int count = 0;

        foreach (TeamMember member in teamMembers)
        {
            if (member.status == PlayerStatus.Active)
                count++;
        }

        return count;
    }

    public bool HasActivePlayers()
    {
        return GetActivePlayers() > 0;
    }
}
