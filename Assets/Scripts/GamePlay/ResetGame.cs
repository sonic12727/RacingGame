using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResetGame : MonoBehaviour
{
    public GameObject gameOverPanel;
    public Text gameOverText;
    public Button restartButton;
    public CarController carController;

    public Slider dangerSlider;
    public int maxCollisions = 3;
    private int currentCollisions = 0;

    private bool isGameOver = false;
    private bool isDelayingCollision = false;
    public float collisionDelay = 2f;
    private float collisionTimer = 0f;

    private void Update()
    {
        if (isDelayingCollision)
        {
            collisionTimer += Time.deltaTime;
            if (collisionTimer >= collisionDelay)
            {
                isDelayingCollision = false;
                collisionTimer = 0f;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Danger") && !isGameOver)
        {
            if (!isDelayingCollision)
            {
                currentCollisions++;
                if (dangerSlider != null) dangerSlider.value = (float)currentCollisions / maxCollisions;

                if (currentCollisions >= maxCollisions) GameOver();
                else isDelayingCollision = true;
            }
        }

        if (collision.gameObject.CompareTag("Dan") && !isGameOver)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        if (carController != null) carController.enabled = false;

        if (gameOverText != null) gameOverText.text = "Вы разбились!";
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartScene);
            restartButton.gameObject.SetActive(true);
        }
    }

    public void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
