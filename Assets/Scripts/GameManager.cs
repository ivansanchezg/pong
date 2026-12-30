using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour {
    [SerializeField] private Ball ball;
    [SerializeField] private TMP_Text leftScoreText;
    [SerializeField] private TMP_Text rightScoreText;
    [SerializeField] private int winningScore = 11;
    [SerializeField] private Paddle leftPaddle;
    [SerializeField] private Paddle rightPaddle;
    [SerializeField] private GameObject titleScreen;
    [SerializeField] private Button firstButton;


    private int leftScore;
    private int rightScore;

    private void Start() {
        ShowTitleScreen();
    }

    private void ShowTitleScreen() {
        SetPaddlesEnabled(false);
        titleScreen.SetActive(true);
        firstButton.Select();
    }

    public void StartGame(bool twoPlayers) {
        SetPaddlesEnabled(true);

        leftPaddle.ResetPosition();
        rightPaddle.ResetPosition();

        rightPaddle.isCpu = !twoPlayers;

        leftScore = 0;
        rightScore = 0;
        UpdateScoreTexts();

        titleScreen.SetActive(false);
        ball.ServeTowards(Random.value < 0.5f ? -1f : 1f);
    }

    public void ScorePoint(bool enteredLeftGoal) {
        if (enteredLeftGoal) {
            rightScore++;
        } else {
            leftScore++;
        }

        UpdateScoreTexts();
        ball.ResetBall();

        if (leftScore >= winningScore || rightScore >= winningScore) {
            Debug.Log("Game over");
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
}