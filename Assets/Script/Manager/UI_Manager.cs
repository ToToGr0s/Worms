
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Manager : MonoBehaviour
{
    [SerializeField] GameObject panelMain;
    [SerializeField] GameObject panelSolo;

    [SerializeField] GameObject panelOptions;



    void ShowPanel(GameObject target)
    {
        panelMain.SetActive(false);
        panelSolo.SetActive(false);

        panelOptions.SetActive(false);


        if (target != null)
            target.SetActive(true);
    }

    public void OnClickMain()
    {
        ShowPanel(panelMain);
    }

    public void OnClickSolo()
    {
        ShowPanel(panelSolo);
    }
    public void OnClickQuitter()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void OnClickTuto()
    {
        SceneManager.LoadScene("Scene_Tuto");
        Time.timeScale = 1.0f;
    }

    public void OnClickOption()
    {
        ShowPanel(panelOptions);
    }
}
