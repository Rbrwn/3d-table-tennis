using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player paddle movement via the new Input System.
/// Attach to the player's paddle GameObject (Cube).
/// Requires: BoxCollider (non-trigger), Rigidbody (kinematic).
/// </summary>
public class PaddleController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;

    [Header("Boundary Settings")]
    [SerializeField] private float minZ = -4.5f;
    [SerializeField] private float maxZ = 4.5f;

    [Header("References")]
    [SerializeField] private BallController ballController;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ConfigureRigidbody();
    }

    private void Update()
    {
        float input = 0f;
        var keyboard = Keyboard.current;

        if (keyboard == null) return;

        if (keyboard.wKey.isPressed)
            input = 1f;
        else if (keyboard.sKey.isPressed)
            input = -1f;

        MovePaddle(input);
    }

    /// <summary>
    /// Moves the paddle along the Z-axis, clamped within boundaries.
    /// </summary>
    private void MovePaddle(float input)
    {
        if (Mathf.Approximately(input, 0f)) return;

        Vector3 position = transform.position;
        position.z += input * moveSpeed * Time.deltaTime;
        position.z = Mathf.Clamp(position.z, minZ, maxZ);
        transform.position = position;
    }

    /// <summary>
    /// Configures the Rigidbody as kinematic (paddle is not physics-driven).
    /// </summary>
    private void ConfigureRigidbody()
    {
        if (rb == null) return;
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    /// <summary>
    /// When the ball hits this paddle, deflect it and increase speed.
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        if (ballController == null) return;

        if (collision.gameObject.CompareTag("Ball"))
        {
            float paddleHeight = transform.localScale.z;
            ballController.DeflectBall(transform.position, paddleHeight);
            ballController.OnPaddleHit();
        }
    }
}
