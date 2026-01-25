using TMPro;
using UnityEngine;

public class PlayerTeamUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI teamText;
    TurnManager turnManager;

    void Start()
    {
        turnManager = FindFirstObjectByType<TurnManager>();

        InvokeRepeating(nameof(UpdateTeamDisplay), 0f, 0.1f);
    }

    void UpdateTeamDisplay()
    {
        if (turnManager == null)
        {
            Debug.LogError("TurnManager est null");
            return;
        }

        if (teamText == null)
        {
            Debug.LogError("TeamText est null - Assigne le dans l'Inspector !");
            return;
        }

        Player current = turnManager.CurrentPlayer;

        if (current == null) return;

        int displayTeamId = current.teamId + 1;
        Debug.Log($"Affichage Team {displayTeamId}");
        teamText.text = $"Team {displayTeamId}";
        teamText.color = GetTeamColor(current.teamId);
    }

    Color32 GetTeamColor(int teamId)
    {
        return teamId switch
        {
            0 => new Color32(0, 150, 255, 255),
            1 => new Color32(255, 50, 50, 255),
            2 => new Color32(255, 255, 0, 255),
            3 => new Color32(0, 255, 100, 255),
            _ => new Color32(255, 255, 255, 255),
        };
    }
}
