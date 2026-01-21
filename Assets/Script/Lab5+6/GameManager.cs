using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject gameOverPanel;

    void Start()
    {
        // Tắt GameOver lúc đầu
        gameOverPanel.SetActive(false);

        // Lắng nghe sự kiện chết
        playerHealth.OnPlayerDied += ShowGameOver;
    }

    void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // dừng game
    }
}
