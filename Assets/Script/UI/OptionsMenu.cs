using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsMenu : MonoBehaviour
{
    [SerializeField] Scrollbar[] teamSensitivityScrollbars;
    [SerializeField] TextMeshProUGUI[] teamValueTexts;
    [SerializeField] TeamSettings[] teamSettings;

    [SerializeField] float minSensitivity = 5f;
    [SerializeField] float maxSensitivity = 100f;

    void Start()
    {
        for (int i = 0; i < teamSensitivityScrollbars.Length; i++)
        {
            int teamIndex = i;
            teamSensitivityScrollbars[i].onValueChanged.AddListener(value => OnSensitivityChanged(teamIndex, value));
        }

        LoadAllSettings();
    }

    void OnSensitivityChanged(int teamIndex, float scrollValue)
    {
        if (teamIndex >= teamSettings.Length) return;

        teamSettings[teamIndex].mouseSensitivity = Mathf.Lerp(minSensitivity, maxSensitivity, scrollValue);
        teamValueTexts[teamIndex].text = teamSettings[teamIndex].mouseSensitivity.ToString("F0");

        ApplySensitivityToTeam(teamIndex);
    }

    void ApplySensitivityToTeam(int teamId)
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsSortMode.None);

        foreach (Player player in players)
        {
            if (player.teamId == teamId)
            {
                player.UpdateSensitivity(teamSettings[teamId].mouseSensitivity);
            }
        }
    }


    void LoadAllSettings()
    {
        for (int i = 0; i < teamSettings.Length; i++)
        {
            teamSensitivityScrollbars[i].value = Mathf.InverseLerp(minSensitivity, maxSensitivity, teamSettings[i].mouseSensitivity);
            teamValueTexts[i].text = teamSettings[i].mouseSensitivity.ToString("F0");
        }
    }
}
