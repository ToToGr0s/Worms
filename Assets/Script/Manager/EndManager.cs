using UnityEngine;
using System.Collections.Generic;

public class EndManager : MonoBehaviour
{
    public static EndManager Instance;

    [SerializeField] GameObject endPanel; 

    List<Player> players = new List<Player>();

    void Awake()
    {
        Instance = this;
    }

    public void RegisterPlayer(Player p)
    {
        if (!players.Contains(p))
            players.Add(p);
    }

    public void OnPlayerDied(Player p)
    {
        CheckWinCondition();
    }

    void CheckWinCondition()
    {
        int alivePlayers = 0;
        HashSet<int> aliveTeams = new HashSet<int>();
        int lastTeam = -1;

        foreach (var p in players)
        {
            if (!p.IsAlive) continue;

            alivePlayers++;
            aliveTeams.Add(p.TeamId);
            lastTeam = p.TeamId;
        }

        if (alivePlayers == 1 || aliveTeams.Count == 1)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
          
            endPanel.SetActive(true);
        }
    }
}
