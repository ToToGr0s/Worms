using UnityEngine;

public class TutoManager : MonoBehaviour
{
    [SerializeField] GameObject endPanel;
    public PlayerTuto playerTuto;
    [SerializeField] Target[] specialTargets; 

    int destroyedCount;

    void Start()
    {
        endPanel.SetActive(false);
    }

    public void OnTargetDestroyed()
    {
        destroyedCount++;
        Debug.Log($"{destroyedCount}/3 spéciales détruites");

        if (destroyedCount >= specialTargets.Length)
        {
            endPanel.SetActive(true);
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            playerTuto.mouseSensitivity = 0;
        }

    }
}
