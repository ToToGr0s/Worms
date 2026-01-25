using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Panel : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] InputActionReference pauseAction;

    void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.Enable();
            pauseAction.action.performed += OnPausePerformed;
        }
    }

    void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed -= OnPausePerformed;
            pauseAction.action.Disable();
        }
    }

    void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (pausePanel.activeSelf)
            Continue();
        else
            OnPaused();
    }

    public void Reload()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Scene_Tuto");
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    public void OnPaused()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continue()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1.0f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
