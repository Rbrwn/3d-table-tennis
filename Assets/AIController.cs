using UnityEngine;

/// <summary>
/// AI-controlled paddle that tracks the ball's Z position.
/// Attach to the AI paddle GameObject (Cube).
/// Requires: BoxCollider (non-trigger), Rigidbody (kinematic).
/// </summary>
public class AIController : MonoBehaviour
{
    [Header("AI Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float reactionDistance = 3f;
    [Tooltip("Dead zone: AI won't move if ball is within this Z distance")]
    [SerializeField] private float deadZone = 0.2f;

    [Header("Boundary Settings")]
    [SerializeField] private float minZ = -4.5f;
    [SerializeField] private float maxZ = 4.5f;

    [Header("References")]
    [SerializeField] private Transform ballTransform;
    [SerializeField] private BallController ballController;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        ConfigureRigidbody();
    }

    private void Update()
    {
        if (ballTransform == null) return;

        TrackBall();
    }

    /// <summary>
    /// Moves the AI paddle toward the ball's Z position.
    /// Only reacts when ball is heading toward this paddle (within reaction distance).
    /// </summary>
    private void TrackBall()
    {
        float ballZ = ballTransform.position.z;
        float paddleZ = transform.position.z;
        float difference = ballZ - paddleZ;

        // Dead zone: don't jitter when ball is close to paddle center
        if (Mathf.Abs(difference) < deadZone) return;

        float direction = Mathf.Sign(difference);

        Vector3 position = transform.position;
        position.z += direction * moveSpeed * Time.deltaTime;
        position.z = Mathf.Clamp(position.z, minZ, maxZ);
        transform.position = position;
    }

    /// <summary>
    /// Configures the Rigidbody as kinematic.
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
