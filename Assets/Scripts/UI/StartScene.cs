using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StartScene : MonoBehaviour
{
    public Text startText; // Ссылка на текстовый компонент для отображения обращения к игроку
    public Text countdownText; // Ссылка на текстовый компонент для отображения отсчета
    public GameObject panel; // Ссылка на игровой объект панели
    private bool isPaused = true;
    private bool isCounting = false;
    private int countdownValue = 3;
    private float countdownDuration = 0.8f; // Продолжительность показа каждой цифры
    private float countdownTimer = 0f;

    private void Start()
    {
        Time.timeScale = 0f; // Замораживаем время в начале игры
        panel.SetActive(true); // Включаем панель
    }

    private void Update()
    {
        if (isPaused)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                StartCountdown();
            }
        }

        if (!isPaused && Input.anyKeyDown)
        {
            panel.SetActive(false); // Скрываем панель после нажатия любой клавиши
        }
    }

    private void StartCountdown()
    {
        isPaused = false;
        isCounting = true;
        startText.enabled = false; // Скрываем обращение к игроку
        countdownText.enabled = true;

        StartCoroutine(CountdownCoroutine());
    }

    private IEnumerator CountdownCoroutine()
    {
        while (countdownValue > 0)
        {
            countdownText.text = countdownValue.ToString();
            countdownValue--;
            yield return new WaitForSecondsRealtime(countdownDuration);
        }

        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1f);

        countdownText.text = "Go!";
        yield return new WaitForSecondsRealtime(countdownDuration);

        isCounting = false;
        countdownText.enabled = false;
        Time.timeScale = 0.8f; // Размораживаем время после окончания отсчета
    }
}