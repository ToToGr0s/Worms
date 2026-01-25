using System.Collections.Generic;
using UnityEngine;

public class GameSetup : MonoBehaviour
{
    [SerializeField] GameObject playerPrefab;
    [SerializeField] Transform[] teamSpawnPoints;
    [SerializeField] TeamSettings[] teamSettingsArray;

    int maxTeams = 4;
    int maxPlayersPerTeam = 0;

    void Start()
    {
        BuildPlayersAndStartTurns();
    }

    public void BuildPlayersAndStartTurns()
    {
        Debug.Log("GameSetup.BuildPlayersAndStartTurns");

        if (GameConfig.Instance == null)
        {
            Debug.LogError("GameConfig instance is null");
            return;
        }

        var config = GameConfig.Instance;

        List<PlayerData> playersData = config.players;
        Dictionary<PlayerData, int> teams = config.playerTeams;

        Debug.Log("GameSetup : playersData count = " + (playersData != null ? playersData.Count : -1));
        Debug.Log("GameSetup : teams count = " + (teams != null ? teams.Count : -1));

        if (playersData == null || playersData.Count == 0)
        {
            Debug.LogError("Pas de PlayerData dans GameConfig");
            return;
        }

        Dictionary<int, List<PlayerData>> playersByTeam = InitializeTeam(playersData, teams);
        List<Player> turnOrder = InitializePlayers(playersByTeam);

        TurnManager.Instance.Setup(turnOrder);
    }

    private List<Player> InitializePlayers(Dictionary<int, List<PlayerData>> playersByTeam)
    {
        List<Player> turnOrder = new List<Player>();

        for (int t = 0; t < maxTeams; t++)
        {
            if (playersByTeam.ContainsKey(t))
            {
                int count = playersByTeam[t].Count;
                if (count > maxPlayersPerTeam)
                    maxPlayersPerTeam = count;
            }
        }

        for (int pIndex = 0; pIndex < maxPlayersPerTeam; pIndex++)
        {
            for (int teamIndex = 0; teamIndex < maxTeams; teamIndex++)
            {
                if (!playersByTeam.ContainsKey(teamIndex)) continue;
                var list = playersByTeam[teamIndex];
                if (pIndex >= list.Count) continue;

                PlayerData data = list[pIndex];

                Transform spawn = teamSpawnPoints != null && teamIndex < teamSpawnPoints.Length
                    ? teamSpawnPoints[teamIndex]
                    : null;

                Vector3 pos = spawn != null ? spawn.position : Vector3.zero;
                Quaternion rot = spawn != null ? spawn.rotation : Quaternion.identity;

                GameObject playerObj = Instantiate(playerPrefab, pos, rot);
                Debug.Log($"Spawn player {data.playerName} team {teamIndex} at {pos}");

                Player player = playerObj.GetComponent<Player>();
                if (player == null)
                {
                    Debug.LogError("Le prefab assigné à GameSetup n'a pas de script Player !");
                    continue;
                }

                player.teamId = teamIndex;
                player.name = data.playerName;

                if (teamIndex < teamSettingsArray.Length && teamSettingsArray[teamIndex] != null)
                {
                    player.SetTeamSettings(teamSettingsArray[teamIndex]);
                }

                Debug.Log($"SET {player.name} teamId={player.teamId}");

                turnOrder.Add(player);
            }
        }

        return turnOrder;
    }

    private static Dictionary<int, List<PlayerData>> InitializeTeam(List<PlayerData> playersData, Dictionary<PlayerData, int> teams)
    {
        Dictionary<int, List<PlayerData>> playersByTeam = new Dictionary<int, List<PlayerData>>();

        foreach (PlayerData data in playersData)
        {
            if (!teams.TryGetValue(data, out int teamIndex))
                continue;

            if (!playersByTeam.ContainsKey(teamIndex))
                playersByTeam[teamIndex] = new List<PlayerData>();

            playersByTeam[teamIndex].Add(data);
        }

        return playersByTeam;
    }
}
