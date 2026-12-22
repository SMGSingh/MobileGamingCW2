using UnityEngine;
using TMPro;

public class StopwatchController : MonoBehaviour
{
    public static StopwatchController instance;

    public TMP_Text m_stopwatchText;

    float m_elapsedTime = 0f;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        m_elapsedTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(m_elapsedTime / 60);
        int seconds = Mathf.FloorToInt(m_elapsedTime % 60);

        m_stopwatchText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");
    }

    public string GetSurvivalTime()
    {
        int minutes = Mathf.FloorToInt(m_elapsedTime / 60);
        int seconds = Mathf.FloorToInt(m_elapsedTime % 60);

        return minutes.ToString("00") + ":" +
               seconds.ToString("00");
    }
}

