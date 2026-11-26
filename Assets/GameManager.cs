using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Central game orchestrator. Handles restarts and game state.
/// Attach to a dedicated GameManager GameObject in the scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BallController ballController;
    [SerializeField] private ScoreManager scoreManager;

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    /// <summary>
    /// Resets scores and ball to start a fresh game.
    /// </summary>
    public void RestartGame()
    {
        if (scoreManager != null)
            scoreManager.ResetScores();

        if (ballController != null)
        {
            ballController.CancelInvoke();
            ballController.ResetBall();
        }

        Debug.Log("[GameManager] Game restarted.");
    }
}
