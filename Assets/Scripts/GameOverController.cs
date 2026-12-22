using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{
    public static GameOverController instance;

    public GameObject m_gameOverPanel;
    public TMP_Text m_survivalTimeText;

    void Awake()
    {
        instance = this;
        m_gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        m_survivalTimeText.text =
            "Survival Time: " +
            StopwatchController.instance.GetSurvivalTime();

        m_gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}