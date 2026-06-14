using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public GameObject carObject;
    public GameObject finishObject;
    public Text timerText;
    public Text stoppedTimeText;

    private bool timerRunning = true;
    private float startTime;
    private float stoppedTime;

    private void Start()
    {
        startTime = Time.time;
    }

    private void Update()
    {
        if (timerRunning)
        {
            float elapsedTime = Time.time - startTime;
            string minutes = ((int)elapsedTime / 60).ToString("00");
            string seconds = (elapsedTime % 60).ToString("00");
            string timerFormatted = string.Format("{0}:{1}", minutes, seconds);
            timerText.text = timerFormatted;
        }
    }

    public void StopTimer()
    {
        timerRunning = false;
        stoppedTime = Time.time - startTime;
        string stoppedMinutes = ((int)stoppedTime / 60).ToString("00");
        string stoppedSeconds = (stoppedTime % 60).ToString("00");
        string stoppedTimeFormatted = string.Format("{0}:{1}", stoppedMinutes, stoppedSeconds);

        if (stoppedTimeText != null)
        {
            stoppedTimeText.text = " " + stoppedTimeFormatted;
        }
    }
}
