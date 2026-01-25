using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerPreviewUI : MonoBehaviour
{
    [SerializeField] private Image avatarImage;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private ToggleGroup teamToggleGroup;
    [SerializeField] private Toggle[] teamToggles;

    private PlayerData currentPlayerData;
    private TeamManager currentTeamManager;

    public void Init(PlayerData data, TeamManager teamManager, int teamCount)
    {
        currentPlayerData = data;
        currentTeamManager = teamManager;

        if (avatarImage != null)
            avatarImage.sprite = data.avatar;

        if (playerNameText != null)
            playerNameText.text = data.playerName;

        UpdateTeams(teamCount);
    }

    public void UpdateTeams(int teamCount)
    {
        for (int i = 0; i < teamToggles.Length; i++)
        {
            bool active = i < teamCount;
            teamToggles[i].gameObject.SetActive(active);

            if (!active) continue;

            int teamIndex = i;
            teamToggles[i].onValueChanged.RemoveAllListeners();
            teamToggles[i].group = teamToggleGroup;
            teamToggles[i].onValueChanged.AddListener(isOn => OnTeamToggleChanged(teamIndex, isOn));
        }

        if (teamToggleGroup != null)
        {
            teamToggleGroup.SetAllTogglesOff();
        }
    }

    private void OnTeamToggleChanged(int teamIndex, bool isOn)
    {
        if (!isOn) return;
        if (currentTeamManager == null || currentPlayerData == null) return;

        currentTeamManager.SetPlayerTeam(currentPlayerData, teamIndex);
    }
}
