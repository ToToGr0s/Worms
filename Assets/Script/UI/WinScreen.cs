using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class WinScreen : MonoBehaviour
{
    [SerializeField] GameObject panelRoot;
    [SerializeField] TMP_Text winnerText;

    void Awake()
    {
        panelRoot.SetActive(false);
    }

    public void ShowWin(int winningTeamId)
    {
        panelRoot.SetActive(true);
        Time.timeScale = 0f;

        if (winnerText != null)
        {
            if (winningTeamId >= 0)
                winnerText.text = $"L'équipe {winningTeamId + 1} a gagné !";
            else
                winnerText.text = "Victoire !";
        }
    }

    public void OnRestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnQuitToMenuButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }
}
