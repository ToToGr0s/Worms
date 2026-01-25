using UnityEngine;
using System;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TMPro.TextMeshProUGUI timerText;
    [SerializeField] public InfoNiveau infoNiveau;

    private bool timerActive = false;


    void Update()
    {
        if (timerActive)
        {
            if(infoNiveau.time > 0)
            {
                infoNiveau.time -= Time.deltaTime;
            }
            else
            {
                infoNiveau.time = 0;
                timerActive = false;
            }
        }
        if (timerActive)
        {
            ShowTimer();
        }
    }
    public void ActivateTimer()
    {
        infoNiveau.time = infoNiveau.initialTime;
        timerActive = true;
    }

    public void ShowTimer()
    {
        float time = infoNiveau.time;
        
        if (time < 0)
        {
            time = 0;
        }

        TimeSpan timeSpan = TimeSpan.FromSeconds(time);

        timerText.text = string.Format("{0:D1}:{1:D1}", timeSpan.Seconds, timeSpan.Milliseconds/100);

    }
    public void PauseTimer()
    {
        enabled = false;
    }

    public void ResumeTimer()
    {
        enabled = true;
    }


}
