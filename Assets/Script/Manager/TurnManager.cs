using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;
using System;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }


    [SerializeField] float endTurnDelay = 1.0f;

    List<Player> players = new List<Player>();
    int currentIndex = 0;
    bool waitingEnd;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Setup(List<Player> playerList)
    {
        players = playerList;

        if (players == null || players.Count == 0)
        {
            return;
        }

        for (int i = 0; i < players.Count; i++)
            players[i].EndTurn();

        currentIndex = 0;
        players[currentIndex].StartTurn();
    }

    public void NextPlayer()
    {

        if (waitingEnd) return;
        if (players == null || players.Count == 0) return;

        waitingEnd = true;
        StartCoroutine(NextPlayerAfterDelay());
    }

    IEnumerator NextPlayerAfterDelay()
    {
        yield return new WaitForSeconds(endTurnDelay);

        players[currentIndex].EndTurn();
        currentIndex++;
        if (currentIndex >= players.Count) currentIndex = 0;

        waitingEnd = false;
        players[currentIndex].StartTurn();
    }


    public Transform GetCurrentCameraTarget()
    {
        if (players == null || players.Count == 0) return null;
        return players[currentIndex].cameraRoot;
    }

    public Player CurrentPlayer
    {
        get
        {
            if (players == null || players.Count == 0) return null;
            return players[currentIndex];
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
