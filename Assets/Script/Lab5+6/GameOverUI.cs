using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public GameObject gameOverPanel;

    void Start()
    {
        gameOverPanel.SetActive(false);
        playerHealth.OnPlayerDied += ShowGameOver;
    }

    void ShowGameOver()
    {
        Debug.Log("GAME OVER! Player has died.");   // ✅ Log game over

        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        playerHealth.OnPlayerDied -= ShowGameOver;
    }
}
