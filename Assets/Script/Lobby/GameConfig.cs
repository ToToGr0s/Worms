using System.Collections.Generic;
using UnityEngine;

public class GameConfig : MonoBehaviour
{
    public static GameConfig Instance { get; private set; }

    public List<PlayerData> players = new List<PlayerData>();
    public Dictionary<PlayerData, int> playerTeams = new Dictionary<PlayerData, int>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetConfig(List<PlayerData> playersList, Dictionary<PlayerData, int> teams)
    {
        players = new List<PlayerData>(playersList);
        playerTeams = new Dictionary<PlayerData, int>(teams);
    }
}
