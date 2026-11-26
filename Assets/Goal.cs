using UnityEngine;

/// <summary>
/// Detects when the ball enters the goal trigger zone.
/// Attach to GoalLeft and GoalRight GameObjects.
/// Requires: BoxCollider (IsTrigger = true).
/// </summary>
public class Goal : MonoBehaviour
{
    public enum GoalSide
    {
        Left,  // Player 1's goal (behind paddle1) — scoring here gives point to Player 2
        Right  // Player 2's goal (behind paddle2) — scoring here gives point to Player 1
    }

    [Header("Goal Settings")]
    [SerializeField] private GoalSide side;

    [Header("References")]
    [SerializeField] private BallController ballController;
    [SerializeField] private ScoreManager scoreManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        HandleGoalScored();
    }

    /// <summary>
    /// Awards a point to the opposing player and resets the ball.
    /// </summary>
    private void HandleGoalScored()
    {
        if (scoreManager == null)
        {
            Debug.LogError($"[Goal] ScoreManager reference is null on {gameObject.name}!");
            return;
        }

        if (ballController == null)
        {
            Debug.LogError($"[Goal] BallController reference is null on {gameObject.name}!");
            return;
        }

        // Ball entered LEFT goal → Player 2 scores
        // Ball entered RIGHT goal → Player 1 scores
        if (side == GoalSide.Left)
        {
            scoreManager.AddScore(ScoreManager.Player.Player2);
        }
        else
        {
            scoreManager.AddScore(ScoreManager.Player.Player1);
        }

        ballController.ResetBall();
    }
}
