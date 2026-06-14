using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [Header("Настройки UI")]
    public GameObject victoryPanel;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что финишировал именно игрок
        if (other.CompareTag("Player"))
        {
            Debug.Log("🏁 Финиш пересечен!");
            OnVictory();
        }
    }

    private void OnVictory()
    {
        // 1. Включаем скрытое окно победы на экране
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        // 2. Ставим игру на паузу, чтобы машина больше не ехала
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        // Возвращаем время в нормальное состояние перед перезапуском!
        Time.timeScale = 1f;

        // Перезапускаем текущую открытую сцену с нуля
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}
