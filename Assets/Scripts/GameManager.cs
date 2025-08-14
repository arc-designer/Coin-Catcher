using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    [Header("Timer (seconds)")]
    [SerializeField] float startTime = 60f;
    float timeLeft;

    [Header("UI")]
    [SerializeField] TMP_Text scoreText;   // Drag ScoreText here (auto-found if null)
    [SerializeField] TMP_Text timerText;   // Drag TimerText here (auto-found if null)

    [Header("Scenes")]
    [SerializeField] string gameOverSceneName = "GameOver";

    int score = 0;
    bool isGameOver = false;

    void Awake()
    {
        if (I == null) I = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        // Auto-find TMP fields if not assigned
        if (!scoreText)
        {
            var go = GameObject.Find("ScoreText");
            if (go) scoreText = go.GetComponent<TMP_Text>();
        }
        if (!timerText)
        {
            var go = GameObject.Find("TimerText");
            if (go) timerText = go.GetComponent<TMP_Text>();
        }

        timeLeft = startTime;
        UpdateScoreUI();
        UpdateTimerUI();
    }

    void Update()
    {
        if (isGameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft < 0f) timeLeft = 0f;
        UpdateTimerUI();

        if (timeLeft <= 0f)
        {
            TriggerGameOver();
        }
    }

    // ---- Public API ----
    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreUI();
    }

    public void DeductTime(float seconds)
    {
        if (isGameOver) return;
        timeLeft = Mathf.Max(0, timeLeft - Mathf.Abs(seconds));
        UpdateTimerUI();
        if (timeLeft <= 0f) TriggerGameOver();
    }

    /// <summary>Call this from Bomb.cs when it hits the basket.</summary>
    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        PlayerPrefs.SetInt("FinalScore", score);
        // Debug.Log($"GAME OVER | Final Score = {score}");

        // Make sure the GameOver scene is added to Build Settings
        SceneManager.LoadScene(gameOverSceneName);
    }

    // ---- UI helpers ----
    void UpdateScoreUI()
    {
        if (scoreText) scoreText.text = $"Score: {score}";
    }

    void UpdateTimerUI()
    {
        if (timerText) timerText.text = Mathf.CeilToInt(timeLeft).ToString();
    }

    // ---- Added (for BasketController) ----
    public bool IsGameOver()
    {
        return isGameOver;
    }
}
