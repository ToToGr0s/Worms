using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TeamViewManager : MonoBehaviour
{
    [SerializeField] private Transform[] teamLists;
    [SerializeField] private GameObject playerNameEntryPrefab;
    [SerializeField] private TeamManager teamManager;

    List<GameObject> spawnedEntries = new List<GameObject>();

    public void RefreshTeamsView(List<PlayerData> players)
    {
        ClearView();

        if (teamManager == null || playerNameEntryPrefab == null)
            return;

        foreach (PlayerData player in players)
        {
            int teamIndex = teamManager.GetPlayerTeam(player);
            if (teamIndex < 0 || teamIndex >= teamLists.Length)
                continue;

            Transform parent = teamLists[teamIndex];
            if (parent == null) continue;

            GameObject entry = Instantiate(playerNameEntryPrefab, parent);
            spawnedEntries.Add(entry);

            TMP_Text text = entry.GetComponentInChildren<TMP_Text>();
            if (text != null)
                text.text = player.playerName;
        }
    }

    void ClearView()
    {
        foreach (GameObject go in spawnedEntries)
        {
            if (go != null)
                Destroy(go);
        }
        spawnedEntries.Clear();

        foreach (Transform t in teamLists)
        {
            if (t == null) continue;

            for (int i = t.childCount - 1; i >= 0; i--)
            {
                Destroy(t.GetChild(i).gameObject);
            }
        }
    }
}
