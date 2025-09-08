using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private float gameSpeed = 5f;
    private float speedIncrease = 0.15f;
    [SerializeField] private TextMeshProUGUI scoreText;
    private float score = 0;
    [SerializeField] private GameObject scoreTextObject;
    [SerializeField] private GameObject gameStartMess;
    [SerializeField] private GameObject gameOverMess;
    [SerializeField] private TextMeshProUGUI highScoreText; // Text hiển thị High Score (kéo thả trong Inspector)
    private const string HIGH_SCORE_KEY = "HighScore";
    private int highScore = 0;

    private bool isGameover = false;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    public float GetGameSpeed()
    {
        return gameSpeed;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateGameSpeed();
        if (!isGameover)
        {
            HandleStartGameInput();
            UpdateScore();
        }
    }
    private void UpdateGameSpeed()
    {
        gameSpeed += Time.deltaTime * speedIncrease;
    }
    private void UpdateScore()
    {
        score += Time.deltaTime * 10;
        int current = Mathf.FloorToInt(score);
        scoreText.text = "Score: " + current;

        // Cập nhật hiển thị Best theo thời gian thực (không ghi PlayerPrefs ở đây)
        if (current > highScore)
        {
            highScore = current;
            if (highScoreText != null)
                highScoreText.text = "Best: " + highScore;
        }
    }

    private void StartGame()
    {
        Time.timeScale = 0;
        scoreTextObject.SetActive(false);
        gameStartMess.SetActive(true);
        gameOverMess.SetActive(false);

        // Load high score đã lưu (mặc định 0 nếu chưa có)
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);
        if (highScoreText != null)
            highScoreText.text = "Best: " + highScore;
    }
    private void HandleStartGameInput()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Time.timeScale = 1;
            scoreTextObject.SetActive(true);
            gameStartMess.SetActive(false);
        }
    }
    public void GameOver()
    {
        isGameover = true;

        int finalScore = Mathf.FloorToInt(score);
        if (finalScore > highScore)
            highScore = finalScore;

        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);
        PlayerPrefs.Save();

        gameOverMess.SetActive(true);
        Time.timeScale = 0;
        StartCoroutine(ReLoadScene());
    }

    private IEnumerator ReLoadScene()
    {
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
