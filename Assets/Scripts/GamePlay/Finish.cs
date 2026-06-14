using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    public GameObject player;
    public GameObject winPanel;
    public GameObject losePanel;
    public CarController playerController;
    public Timer timer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            if (timer != null) timer.StopTimer();
            if (playerController != null) playerController.enabled = false;
            if (winPanel != null) winPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
