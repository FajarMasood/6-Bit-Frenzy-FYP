using UnityEngine;
using UnityEngine.UI;

public class GoalManager : MonoBehaviour
{
    [Header("Score Settings")]
    public int playerScore = 0;
    public int aiScore = 0;
    public int maxScore = 3;

    [Header("UI")]
    public Text playerScoreText;
    public Text aiScoreText;

    [Header("Panels")]
    public GameObject winPanel;
    public GameObject gameOverPanel;

    [Header("Objects")]
    public Transform player;
    public Transform aiPlayer;
    public Transform puck;

    [Header("Start Positions")]
    private Vector3 playerStartPos;
    private Vector3 aiStartPos;
    private Vector3 puckStartPos;

    void Start()
    {
        // Save starting positions
        playerStartPos = player.position;
        aiStartPos = aiPlayer.position;
        puckStartPos = puck.position;

        UpdateScoreUI();
    }

    public void PlayerScored()
    {
        playerScore++;
        UpdateScoreUI();

        if (playerScore >= maxScore)
        {
            ShowWinPanel();
        }
        else
        {
            ResetPositions();
        }
    }

    public void AIScored()
    {
        aiScore++;
        UpdateScoreUI();

        if (aiScore >= maxScore)
        {
            ShowGameOverPanel();
        }
        else
        {
            ResetPositions();
        }
    }

    void UpdateScoreUI()
    {
        playerScoreText.text = playerScore.ToString();
        aiScoreText.text = aiScore.ToString();
    }

    void ResetPositions()
    {
        // Reset positions
        player.position = playerStartPos;
        aiPlayer.position = aiStartPos;
        puck.position = puckStartPos;

        // Stop all movement
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        aiPlayer.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        puck.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
    }

    void ShowWinPanel()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f; // Pause game
    }

    void ShowGameOverPanel()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // Pause game
    }
}
