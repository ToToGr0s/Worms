using System.Collections.Generic;
using UnityEngine;

public class TeamManager : MonoBehaviour
{
    Dictionary<PlayerData, int> playerTeams = new Dictionary<PlayerData, int>();

    public void SetPlayerTeam(PlayerData player, int teamIndex)
    {
        if (player == null) return;
        playerTeams[player] = teamIndex;
    }

    public int GetPlayerTeam(PlayerData player)
    {
        if (player != null && playerTeams.TryGetValue(player, out int teamIndex))
            return teamIndex;
        return -1;
    }

    public Dictionary<PlayerData, int> GetTeams()
    {
        return new Dictionary<PlayerData, int>(playerTeams);
    }
}
