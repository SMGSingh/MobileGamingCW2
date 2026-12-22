using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public static GameOverController instance;

    public GameObject m_gameOverPanel;

    void Awake()
    {
        instance = this;
        m_gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        m_gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}