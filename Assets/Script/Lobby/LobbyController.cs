using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyController : MonoBehaviour
{
    [SerializeField] Player_Selector playerSelector;
    [SerializeField] TeamManager teamManager;
    [SerializeField] Team_Selector teamSelector;
    [SerializeField] TeamViewManager teamViewManager;

    public void OnClickRefreshTeamsView()
    {
        if (playerSelector == null || teamViewManager == null) return;
        List<PlayerData> players = playerSelector.GetPlayers();
        teamViewManager.RefreshTeamsView(players);
    }

    public void OnClickStartGame()
    {
        if (playerSelector == null || teamManager == null) return;

        List<PlayerData> players = playerSelector.GetPlayers();

        foreach (PlayerData player in players)
        {
            int teamIndex = teamManager.GetPlayerTeam(player);
            if (teamIndex < 0)
            {
                Debug.LogWarning("Un joueur n'a pas d'équipe : " + player.playerName);
                return;
            }
        }

        Dictionary<PlayerData, int> teams = teamManager.GetTeams();
        Debug.Log($"Lobby -> StartGame : players = {players.Count}, teams = {teams.Count}");

        if (GameConfig.Instance == null)
        {
            Debug.LogError("GameConfig.Instance est null dans le lobby !");
            return;
        }

        GameConfig.Instance.SetConfig(players, teams);
        SceneManager.LoadScene("Map01");
    }

}
