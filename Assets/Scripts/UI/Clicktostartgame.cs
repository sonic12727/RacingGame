using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clicktostartgame : MonoBehaviour
{
    public GameObject panelC; // Панель, которая будет использоваться в игре
    public Text countdownText; // Текстовый компонент для отображения обратного отсчета
    public float countdownTime = 10f; // Время обратного отсчета (устанавливается в секундах)

    private bool isGameStarted = false; // Флаг, указывающий, началась ли игра

    private void Start()
    {
        PauseGame(); // При запуске игры вызываем функцию для паузы
    }

    private void Update()
    {
        // ИЗМЕНЕНИЕ: Теперь игра реагирует строго на нажатие Enter (Return)
        if (Input.GetKeyDown(KeyCode.Return) && !isGameStarted)
        {
            StartGame(); // Вызываем функцию для начала игры
        }
    }

    private void PauseGame()
    {
        Time.timeScale = 0f; // Останавливаем время в игре
        panelC.SetActive(true); // Активируем панель

        // ИЗМЕНЕНИЕ: Вместо пустой строки пишем подсказку для игрока
        SetCountdownText("Нажмите Enter");
    }

    private void StartGame()
    {
        isGameStarted = true; // Устанавливаем флаг, что игра началась
        panelC.SetActive(false); // Деактивируем панель
        StartCoroutine(CountdownRoutine()); // Запускаем корутину для обратного отсчета
    }

    private IEnumerator CountdownRoutine()
    {
        // Цикл по очереди выведет: 3, потом 2, потом 1
        for (int i = 3; i >= 1; i--)
        {
            SetCountdownText(i.ToString()); // Устанавливаем цифру
            yield return new WaitForSecondsRealtime(0.5f); // Ждем полсекунды
            SetCountdownText(""); // Кратковременно очищаем
            yield return new WaitForSecondsRealtime(0.5f); // Ждем еще полсекунды
        }

        SetCountdownText("Go!"); // Устанавливаем текст "Go!"
        yield return new WaitForSecondsRealtime(0.5f); // Ждем полсекунды
        SetCountdownText(""); // Очищаем текст
        ResumeGame(); // Возобновляем игру
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f; // Возобновляем время
    }

    private void SetCountdownText(string text)
    {
        if (countdownText != null)
        {
            countdownText.text = text;
        }
    }
}
