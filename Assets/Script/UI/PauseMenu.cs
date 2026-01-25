using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenuPanel;
    [SerializeField] GameObject optionsPanel;

    public static bool GameIsPaused { get; private set; } = false;

    PlayerInput playerInput;
    InputAction pauseAction;
    Timer timer;

    void Awake()
    {
        playerInput = FindObjectOfType<PlayerInput>();

        if (playerInput != null)
        {
            pauseAction = playerInput.actions["Pause"];
        }
    }

    void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed += OnPausePerformed;
            pauseAction.Enable();
        }
    }

    void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
        }
    }

    void Start()
    {
        pauseMenuPanel.SetActive(false);
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        timer = FindFirstObjectByType<Timer>();
    }

    void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (optionsPanel != null && optionsPanel.activeSelf)
        {
            CloseOptions();
        }
        else
        {
            if (GameIsPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (pauseMenuPanel == null) return;

        pauseMenuPanel.SetActive(true);
        pauseMenuPanel.transform.SetAsLastSibling();

        if (playerInput != null)
        {
            var playerMap = playerInput.actions.FindActionMap("Player");
            if (playerMap != null)
            {
                playerMap.Disable();
            }
        }

        if (timer != null)
        {
            timer.PauseTimer();
        }

        GameIsPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        if (playerInput != null)
        {
            var playerMap = playerInput.actions.FindActionMap("Player");
            if (playerMap != null)
            {
                playerMap.Enable();
            }
        }

        if (timer != null)
        {
            timer.ResumeTimer();
        }

        GameIsPaused = false;
        pauseMenuPanel.SetActive(false);
        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenOptions()
    {
        pauseMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
    }

    public void GoToMenu()
    {
        if (playerInput != null)
        {
            var playerMap = playerInput.actions.FindActionMap("Player");
            if (playerMap != null)
            {
                playerMap.Enable();
            }
        }

        if (timer != null)
        {
            timer.ResumeTimer();
        }

        GameIsPaused = false;
        SceneManager.LoadScene("Main Menu");
    }
}
