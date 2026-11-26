using UnityEngine;

/// <summary>
/// Attached to multi-ball clones at runtime.
/// Handles self-destruction when the clone goes out of bounds.
/// Maintains constant speed like the main ball.
/// Does NOT score points — only the main ball scores.
/// </summary>
public class MultiBallClone : MonoBehaviour
{
    [Header("Settings")]
    private float speed = 12f;
    private float outOfBoundsX = 14f;
    private float minXComponent = 0.4f;

    private PowerUpManager manager;
    private Rigidbody rb;

    public void Initialize(PowerUpManager powerUpManager)
    {
        manager = powerUpManager;
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        // Enforce constant speed (same logic as BallController)
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        if (velocity.sqrMagnitude < 0.01f) return;

        // Prevent side-stuck
        if (Mathf.Abs(velocity.x) < minXComponent * speed)
        {
            float xSign = velocity.x >= 0f ? 1f : -1f;
            velocity.x = xSign * minXComponent * speed;
        }

        rb.linearVelocity = velocity.normalized * speed;

        // Clamp Y
        Vector3 pos = transform.position;
        if (Mathf.Abs(pos.y - 0.5f) > 0.01f)
        {
            pos.y = 0.5f;
            transform.position = pos;
        }

        // Destroy if out of bounds (no scoring for clones)
        if (Mathf.Abs(transform.position.x) > outOfBoundsX)
        {
            Debug.Log($"[MultiBallClone] {gameObject.name} went out of bounds, destroying.");
            if (manager != null)
                manager.RemoveClone(gameObject);
            else
                Destroy(gameObject);
        }
    }
}
