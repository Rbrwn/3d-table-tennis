using UnityEngine;

/// <summary>
/// Controls ball movement, launching, resetting, and speed maintenance.
/// Attach to the Ball GameObject (Sphere).
/// Requires: Rigidbody (3D), SphereCollider, PhysicMaterial (full bounce).
/// </summary>
public class BallController : MonoBehaviour
{
    [Header("Speed Settings")]
    [SerializeField] private float initialSpeed = 12f;
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private float speedIncreasePerHit = 0.5f;

    [Header("Launch Settings")]
    [SerializeField] private float launchDelay = 1.5f;

    [Header("References")]
    [SerializeField] private Rigidbody rb;

    private Vector3 startPosition;
    private float currentSpeed;
    private bool isLaunched;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        startPosition = transform.position;
        currentSpeed = initialSpeed;
    }

    private void Start()
    {
        ConfigureRigidbody();
        Invoke(nameof(LaunchBall), launchDelay);
    }

    private void FixedUpdate()
    {
        if (!isLaunched) return;

        EnforceConstantSpeed();
        ClampYPosition();
    }

    /// <summary>
    /// Ensures the ball never slows down or speeds up beyond limits.
    /// Normalizes velocity and applies current speed every physics frame.
    /// </summary>
    private void EnforceConstantSpeed()
    {
        Vector3 velocity = rb.linearVelocity;

        if (velocity.sqrMagnitude < 0.1f) return;

        // Keep ball on the XZ plane only
        velocity.y = 0f;

        rb.linearVelocity = velocity.normalized * currentSpeed;
    }

    /// <summary>
    /// Clamps Y position to floor level to prevent floating.
    /// </summary>
    private void ClampYPosition()
    {
        Vector3 pos = transform.position;
        if (Mathf.Abs(pos.y - startPosition.y) > 0.01f)
        {
            pos.y = startPosition.y;
            transform.position = pos;
        }
    }

    /// <summary>
    /// Configures the Rigidbody for 3D Pong gameplay.
    /// </summary>
    private void ConfigureRigidbody()
    {
        rb.useGravity = false;
        rb.mass = 1f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezePositionY
                       | RigidbodyConstraints.FreezeRotation;
    }

    /// <summary>
    /// Launches the ball in a random diagonal direction on the XZ plane.
    /// </summary>
    public void LaunchBall()
    {
        isLaunched = true;

        // Random direction: left or right
        float xDirection = Random.value > 0.5f ? 1f : -1f;

        // Random Z angle to prevent purely horizontal launches
        float zDirection = Random.Range(-0.6f, 0.6f);

        // Ensure minimum Z component so ball doesn't go straight horizontal
        if (Mathf.Abs(zDirection) < 0.2f)
            zDirection = 0.2f * Mathf.Sign(zDirection == 0f ? 1f : zDirection);

        Vector3 direction = new Vector3(xDirection, 0f, zDirection).normalized;
        rb.linearVelocity = direction * currentSpeed;
    }

    /// <summary>
    /// Resets ball to center and relaunches after delay.
    /// Called by Goal.cs when a point is scored.
    /// </summary>
    public void ResetBall()
    {
        isLaunched = false;
        currentSpeed = initialSpeed;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPosition;

        Invoke(nameof(LaunchBall), launchDelay);
    }

    /// <summary>
    /// Called when ball hits a paddle — slightly increase speed.
    /// </summary>
    public void OnPaddleHit()
    {
        currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerHit, maxSpeed);
    }

    /// <summary>
    /// Adds angle variation when hitting a paddle based on where the ball hit.
    /// Call from OnCollisionEnter on paddles if desired.
    /// </summary>
    public void DeflectBall(Vector3 paddlePosition, float paddleHeight)
    {
        if (!isLaunched) return;

        float hitPoint = (transform.position.z - paddlePosition.z) / paddleHeight;
        float angle = hitPoint * 0.75f; // Max ~42 degree deflection

        Vector3 velocity = rb.linearVelocity;
        float xDirection = Mathf.Sign(velocity.x);

        Vector3 newDirection = new Vector3(xDirection, 0f, angle).normalized;
        rb.linearVelocity = newDirection * currentSpeed;
    }

    public bool IsLaunched => isLaunched;
}
