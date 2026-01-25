using UnityEngine;
using TMPro;

public class Team_Selector : MonoBehaviour
{
    [SerializeField] int minValue = 2;
    [SerializeField] int maxValue = 4;
    [SerializeField] TMP_Text valueText;
    [SerializeField] Player_Selector playerSelector;

    int currentValue;

    void Awake()
    {
        currentValue = minValue;
        UpdateText();
        NotifyPlayerSelector();
    }

    public void OnPlus()
    {
        int newValue = Mathf.Clamp(currentValue + 1, minValue, maxValue);
        if (newValue == currentValue) return;

        currentValue = newValue;
        UpdateText();
        NotifyPlayerSelector();
    }

    public void OnMinus()
    {
        int newValue = Mathf.Clamp(currentValue - 1, minValue, maxValue);
        if (newValue == currentValue) return;

        currentValue = newValue;
        UpdateText();
        NotifyPlayerSelector();
    }

    void UpdateText()
    {
        if (valueText != null)
            valueText.text = currentValue.ToString();
    }

    void NotifyPlayerSelector()
    {
        if (playerSelector != null)
            playerSelector.RefreshAllPreviewsTeams();
    }

    public int GetTeamCount()
    {
        return currentValue;
    }
}
