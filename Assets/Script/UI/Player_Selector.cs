using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player_Selector : MonoBehaviour
{
    [SerializeField] int minValue = 1;
    [SerializeField] int maxValue = 8;
    [SerializeField] TMP_Text valueText;
    [SerializeField] GameObject playerPreviewPrefab;
    [SerializeField] Transform iconsParent;
    [SerializeField] Team_Selector teamSelector;
    [SerializeField] TeamManager teamManager;

    int currentValue = 1;

    List<PlayerData> players = new List<PlayerData>();
    List<PlayerPreviewUI> previews = new List<PlayerPreviewUI>();

    void Start()
    {
        currentValue = Mathf.Clamp(currentValue, minValue, maxValue);
        UpdateText();

        for (int i = 0; i < currentValue; i++)
        {
            AddPlayer();
        }
    }

    public void OnPlus()
    {
        int newValue = Mathf.Clamp(currentValue + 1, minValue, maxValue);
        if (newValue == currentValue) return;

        currentValue = newValue;
        UpdateText();
        AddPlayer();
    }

    public void OnMinus()
    {
        int newValue = Mathf.Clamp(currentValue - 1, minValue, maxValue);
        if (newValue == currentValue) return;

        currentValue = newValue;
        UpdateText();
        RemovePlayer();
    }

    void UpdateText()
    {
        if (valueText != null)
            valueText.text = currentValue.ToString();
    }

    void AddPlayer()
    {
        if (playerPreviewPrefab == null || iconsParent == null) return;

        PlayerData data = new PlayerData();
        data.playerId = "Player_" + players.Count;
        data.playerName = "Player " + (players.Count + 1);
        data.avatar = null;

        players.Add(data);

        GameObject previewObj = Instantiate(playerPreviewPrefab, iconsParent);
        PlayerPreviewUI previewUI = previewObj.GetComponent<PlayerPreviewUI>();
        previews.Add(previewUI);

        int teamCount = teamSelector != null ? teamSelector.GetTeamCount() : 2;
        previewUI.Init(data, teamManager, teamCount);
    }

    void RemovePlayer()
    {
        if (iconsParent == null) return;
        int childCount = iconsParent.childCount;
        if (childCount <= 0) return;

        Destroy(iconsParent.GetChild(childCount - 1).gameObject);

        if (players.Count > 0)
            players.RemoveAt(players.Count - 1);

        if (previews.Count > 0)
            previews.RemoveAt(previews.Count - 1);
    }

    public List<PlayerData> GetPlayers()
    {
        return players;
    }

    public void RefreshAllPreviewsTeams()
    {
        int teamCount = teamSelector != null ? teamSelector.GetTeamCount() : 2;

        foreach (PlayerPreviewUI preview in previews)
        {
            if (preview != null)
                preview.UpdateTeams(teamCount);
        }
    }

}
