using UnityEngine;
using TMPro;

/// <summary>
/// Singleton that manages scores and updates the UI.
/// Attach to a dedicated ScoreManager GameObject in the scene.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public enum Player
    {
        Player1,
        Player2
    }

    // ── Singleton ──────────────────────────────────────────────
    public static ScoreManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[ScoreManager] Duplicate instance destroyed.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // ── UI References ──────────────────────────────────────────
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI player1ScoreText;
    [SerializeField] private TextMeshProUGUI player2ScoreText;

    [Header("Win Condition")]
    [SerializeField] private int scoreToWin = 5;
    [SerializeField] private TextMeshProUGUI winText;

    // ── State ──────────────────────────────────────────────────
    private int player1Score;
    private int player2Score;
    private bool gameOver;

    private void Start()
    {
        ResetScores();
        if (winText != null)
            winText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Adds a point to the specified player and updates UI.
    /// </summary>
    public void AddScore(Player player)
    {
        if (gameOver) return;

        if (player == Player.Player1)
            player1Score++;
        else
            player2Score++;

        UpdateUI();
        CheckWinCondition();
    }

    /// <summary>
    /// Updates the TextMeshPro score displays.
    /// </summary>
    private void UpdateUI()
    {
        if (player1ScoreText != null)
            player1ScoreText.text = player1Score.ToString();

        if (player2ScoreText != null)
            player2ScoreText.text = player2Score.ToString();
    }

    /// <summary>
    /// Checks if either player has reached the win score.
    /// </summary>
    private void CheckWinCondition()
    {
        if (player1Score >= scoreToWin)
        {
            EndGame("Player 1 Wins!");
        }
        else if (player2Score >= scoreToWin)
        {
            EndGame("Player 2 Wins!");
        }
    }

    /// <summary>
    /// Ends the game and displays the winner.
    /// </summary>
    private void EndGame(string message)
    {
        gameOver = true;

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = message;
        }

        Debug.Log($"[ScoreManager] {message}");
    }

    /// <summary>
    /// Resets all scores to zero.
    /// </summary>
    public void ResetScores()
    {
        player1Score = 0;
        player2Score = 0;
        gameOver = false;
        UpdateUI();

        if (winText != null)
            winText.gameObject.SetActive(false);
    }

    public int Player1Score => player1Score;
    public int Player2Score => player2Score;
    public bool IsGameOver => gameOver;
}
