using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] TMP_Text finalScoreText;
    [SerializeField] string gameSceneName = "Game";      // change if your game scene has a different name
    [SerializeField] string mainMenuSceneName = "MainMenu";

    void Start()
    {
        int score = PlayerPrefs.GetInt("FinalScore", 0);
        if (finalScoreText) finalScoreText.text = $"Your Score: {score}";
    }

    public void Restart()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
