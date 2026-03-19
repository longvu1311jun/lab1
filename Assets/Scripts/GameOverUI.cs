using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text levelText;

    public string playSceneName = "SampleScene";

    void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        int finalLevel = PlayerPrefs.GetInt("FinalLevel", 1);

        if (scoreText != null)
            scoreText.text = "Score: " + finalScore;

        if (levelText != null)
            levelText.text = "Level: " + finalLevel;
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(playSceneName);
    }
}