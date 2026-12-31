using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour {
    [Header("Game elements")]
    [SerializeField] private Ball ball;
    [SerializeField] private TMP_Text leftScoreText;
    [SerializeField] private TMP_Text rightScoreText;
    [SerializeField] private int winningScore = 11;
    [SerializeField] private Paddle leftPaddle;
    [SerializeField] private Paddle rightPaddle;

    [Header("Title screen")]
    [SerializeField] private GameObject titleScreen;
    [SerializeField] private Button firstButton;

    [Header("Pause menu")]
    [SerializeField] private InputAction pauseAction;
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private Button resumeButton;
    [SerializeField] private TMP_Text soundText;

    [Header("Game Over screen")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private Button playAgainButton;

    [Header("Audio")]
    [SerializeField] private AudioClip scoreSound;

    private int leftScore;
    private int rightScore;
    private bool isPlaying;
    private bool isPaused;

    private AudioSource audioSource;

    private void Awake() {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable() {
        pauseAction.Enable();
    }

    private void OnDisable() {
        pauseAction.Disable();
    }

    private void Start() {
        ShowTitleScreen();
    }

    private void ShowTitleScreen() {
        SetPaddlesEnabled(false);
        titleScreen.SetActive(true);
        gameOverScreen.SetActive(false);
        firstButton.Select();
    }

    public void StartGame(bool twoPlayers) {
        isPlaying = true;
        SetPaddlesEnabled(true);

        leftPaddle.ResetPosition();
        rightPaddle.ResetPosition();

        rightPaddle.isCpu = !twoPlayers;

        leftScore = 0;
        rightScore = 0;
        UpdateScoreTexts();

        titleScreen.SetActive(false);
        gameOverScreen.SetActive(false);
        ball.ServeTowards(Random.value < 0.5f ? -1f : 1f);
    }

    public void ScorePoint(bool enteredLeftGoal) {
        audioSource.PlayOneShot(scoreSound);

        if (enteredLeftGoal) {
            rightScore++;
        } else {
            leftScore++;
        }

        UpdateScoreTexts();
        ball.ResetBall();

        if (leftScore >= winningScore || rightScore >= winningScore) {
            ShowWinScreen();
            return;
        }

        ball.ServeTowards(enteredLeftGoal ? -1f : 1f);
    }

    private void UpdateScoreTexts() {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }

    private void SetPaddlesEnabled(bool value) {
        leftPaddle.enabled = value;
        rightPaddle.enabled = value;
    }

    private void Update() {
        if (!isPlaying || !pauseAction.WasPressedThisFrame()) {
            return;
        }

        if (isPaused) {
            Resume();
        } else {
            Pause();
        }
    }

    private void Pause() {
        isPaused = true;
        Time.timeScale = 0f;
        SetPaddlesEnabled(false);
        pauseScreen.SetActive(true);
        resumeButton.Select();
    }

    public void Resume() {
        isPaused = false;
        Time.timeScale = 1f;
        SetPaddlesEnabled(true);
        pauseScreen.SetActive(false);
    }

    public void ToggleSound() {
        bool isMuted = AudioListener.volume > 0f;
        AudioListener.volume = isMuted ? 0f : 1f;
        soundText.text = isMuted ? "Sound: Off" : "Sound: On";
    }

    public void QuitToMenu() {
        Resume();
        isPlaying = false;
        ball.ResetBall();
        ShowTitleScreen();
    }

    private void ShowWinScreen() {
        isPlaying = false;
        SetPaddlesEnabled(false);

        if (leftScore > rightScore) {
            winnerText.text = rightPaddle.isCpu ? "You Win" : "Player 1 Wins";
        } else {
            winnerText.text = rightPaddle.isCpu ? "CPU Wins" : "Player 2 Wins";
        }

        gameOverScreen.SetActive(true);
        playAgainButton.Select();
    }

    public void PlayAgain() {
        StartGame(!rightPaddle.isCpu);
    }
}