using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns power-ups on a timer and applies their effects.
/// Attach to a dedicated PowerUpManager GameObject in the scene.
/// 
/// Wire the references in the Inspector:
///   - Ball Controller (the main ball)
///   - Ball Object (the main ball GameObject, for cloning multi-ball)
///   - Paddle1 Transform (player paddle)
///   - Paddle2 Transform (AI paddle)
///   - Score Manager
/// </summary>
public class PowerUpManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("Seconds between power-up spawns")]
    [SerializeField] private float spawnInterval = 8f;
    [Tooltip("Random extra seconds added to interval")]
    [SerializeField] private float spawnRandomness = 4f;
    [SerializeField] private int maxPowerUpsOnField = 2;

    [Header("Spawn Area (XZ bounds on play field)")]
    [SerializeField] private float spawnMinX = -6f;
    [SerializeField] private float spawnMaxX = 6f;
    [SerializeField] private float spawnMinZ = -4f;
    [SerializeField] private float spawnMaxZ = 4f;
    [SerializeField] private float spawnY = 0.8f;

    [Header("Effect Durations")]
    [SerializeField] private float speedBoostDuration = 5f;
    [SerializeField] private float speedBoostMultiplier = 1.5f;
    [SerializeField] private float bigPaddleDuration = 6f;
    [SerializeField] private float bigPaddleScale = 2f;
    [SerializeField] private float shrinkDuration = 6f;
    [SerializeField] private float shrinkScale = 0.5f;
    [SerializeField] private float slowMotionDuration = 4f;
    [SerializeField] private float slowMotionMultiplier = 0.5f;
    [SerializeField] private float ghostBallDuration = 3f;

    [Header("References")]
    [SerializeField] private BallController ballController;
    [SerializeField] private GameObject ballObject;
    [SerializeField] private Transform paddle1Transform;
    [SerializeField] private Transform paddle2Transform;
    [SerializeField] private ScoreManager scoreManager;

    private List<GameObject> activePowerUps = new List<GameObject>();
    private List<GameObject> multiBallClones = new List<GameObject>();
    private float nextSpawnTime;

    private void Start()
    {
        ScheduleNextSpawn();
    }

    private void Update()
    {
        // Don't spawn if game is over
        if (scoreManager != null && scoreManager.IsGameOver) return;

        // Clean up destroyed power-ups from the list
        activePowerUps.RemoveAll(p => p == null);

        if (Time.time >= nextSpawnTime && activePowerUps.Count < maxPowerUpsOnField)
        {
            SpawnRandomPowerUp();
            ScheduleNextSpawn();
        }
    }

    private void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + spawnInterval + Random.Range(0f, spawnRandomness);
    }

    /// <summary>
    /// Creates a power-up pickup at a random position on the play field.
    /// </summary>
    private void SpawnRandomPowerUp()
    {
        // Pick a random effect
        PowerUpEffect[] allEffects = (PowerUpEffect[])System.Enum.GetValues(typeof(PowerUpEffect));
        PowerUpEffect effect = allEffects[Random.Range(0, allEffects.Length)];

        // Random position on the field
        Vector3 position = new Vector3(
            Random.Range(spawnMinX, spawnMaxX),
            spawnY,
            Random.Range(spawnMinZ, spawnMaxZ)
        );

        // Create the pickup object
        GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pickup.name = $"PowerUp_{PowerUpInfo.GetName(effect)}";
        pickup.transform.position = position;
        pickup.transform.localScale = Vector3.one * 0.6f;

        // Configure collider as trigger
        SphereCollider col = pickup.GetComponent<SphereCollider>();
        col.isTrigger = true;

        // Remove default Rigidbody if any, we don't need physics on the pickup
        Rigidbody rb = pickup.GetComponent<Rigidbody>();
        if (rb != null) Destroy(rb);

        // Add the PowerUp script and initialize
        PowerUp powerUp = pickup.AddComponent<PowerUp>();
        powerUp.Initialize(effect, this);

        activePowerUps.Add(pickup);

        Debug.Log($"[PowerUpManager] Spawned {PowerUpInfo.GetName(effect)} at {position}");
    }

    /// <summary>
    /// Called by PowerUp.OnTriggerEnter when the ball collects a power-up.
    /// movingRight = true means ball was heading toward Paddle2 (AI) when collected.
    /// </summary>
    public void ActivatePowerUp(PowerUpEffect effect, bool ballMovingRight)
    {
        Debug.Log($"[PowerUpManager] Activating {PowerUpInfo.GetName(effect)}");

        switch (effect)
        {
            case PowerUpEffect.SpeedBoost:
                StartCoroutine(ApplySpeedBoost());
                break;

            case PowerUpEffect.MultiBall:
                SpawnMultiBalls();
                break;

            case PowerUpEffect.BigPaddle:
                // Benefits the player the ball is moving AWAY from (the one who last hit it)
                Transform bigTarget = ballMovingRight ? paddle1Transform : paddle2Transform;
                StartCoroutine(ApplyPaddleScale(bigTarget, bigPaddleScale, bigPaddleDuration));
                break;

            case PowerUpEffect.ShrinkOpponent:
                // Shrinks the player the ball is moving TOWARD
                Transform shrinkTarget = ballMovingRight ? paddle2Transform : paddle1Transform;
                StartCoroutine(ApplyPaddleScale(shrinkTarget, shrinkScale, shrinkDuration));
                break;

            case PowerUpEffect.SlowMotion:
                StartCoroutine(ApplySlowMotion());
                break;

            case PowerUpEffect.GhostBall:
                StartCoroutine(ApplyGhostBall());
                break;
        }
    }

    // ── EFFECT IMPLEMENTATIONS ─────────────────────────────────

    /// <summary>
    /// Speed Boost: Temporarily increases ball speed.
    /// </summary>
    private IEnumerator ApplySpeedBoost()
    {
        if (ballController == null) yield break;

        // Increase current speed via repeated OnPaddleHit calls
        float originalMax = 20f; // matches BallController maxSpeed
        for (int i = 0; i < 8; i++)
            ballController.OnPaddleHit(); // Each adds speedIncreasePerHit

        Debug.Log("[PowerUp] Speed Boost ACTIVE");

        yield return new WaitForSeconds(speedBoostDuration);

        // Speed resets naturally on next ball reset, or we just let it ride
        Debug.Log("[PowerUp] Speed Boost ENDED");
    }

    /// <summary>
    /// Multi-Ball: Spawns 2 extra balls traveling in different directions.
    /// Clones are destroyed when they go out of bounds.
    /// </summary>
    private void SpawnMultiBalls()
    {
        if (ballObject == null) return;

        // Clean up any old clones
        CleanupMultiBalls();

        for (int i = 0; i < 2; i++)
        {
            GameObject clone = Instantiate(ballObject, ballObject.transform.position, Quaternion.identity);
            clone.name = $"Ball_Clone_{i}";
            clone.tag = "Ball";

            // Remove BallController from clone — it's just a physics ball
            BallController cloneBC = clone.GetComponent<BallController>();
            if (cloneBC != null) Destroy(cloneBC);

            // Add the multi-ball cleanup script
            MultiBallClone mbClone = clone.AddComponent<MultiBallClone>();
            mbClone.Initialize(this);

            // Configure rigidbody
            Rigidbody rb = clone.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = false;
                rb.linearDamping = 0f;
                rb.angularDamping = 0f;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
                rb.constraints = RigidbodyConstraints.FreezePositionY
                               | RigidbodyConstraints.FreezeRotation;

                // Launch in a random direction, different from main ball
                float xDir = (i == 0) ? 1f : -1f;
                float zDir = Random.Range(0.3f, 0.8f) * (Random.value > 0.5f ? 1f : -1f);
                Vector3 direction = new Vector3(xDir, 0f, zDir).normalized;
                rb.linearVelocity = direction * 12f;
            }

            multiBallClones.Add(clone);
        }

        Debug.Log("[PowerUp] Multi-Ball SPAWNED 2 clones");
    }

    /// <summary>
    /// Big Paddle / Shrink: Temporarily scales a paddle's Z axis.
    /// </summary>
    private IEnumerator ApplyPaddleScale(Transform paddle, float scaleMultiplier, float duration)
    {
        if (paddle == null) yield break;

        Vector3 originalScale = paddle.localScale;
        Vector3 newScale = originalScale;
        newScale.z *= scaleMultiplier;
        paddle.localScale = newScale;

        string effectName = scaleMultiplier > 1f ? "Big Paddle" : "Shrink";
        Debug.Log($"[PowerUp] {effectName} ACTIVE on {paddle.name}");

        yield return new WaitForSeconds(duration);

        paddle.localScale = originalScale;
        Debug.Log($"[PowerUp] {effectName} ENDED on {paddle.name}");
    }

    /// <summary>
    /// Slow Motion: Temporarily reduces ball speed.
    /// </summary>
    private IEnumerator ApplySlowMotion()
    {
        if (ballObject == null) yield break;

        Rigidbody rb = ballObject.GetComponent<Rigidbody>();
        if (rb == null) yield break;

        // Halve the current velocity
        rb.linearVelocity *= slowMotionMultiplier;

        Debug.Log("[PowerUp] Slow Motion ACTIVE");

        // The BallController's EnforceConstantSpeed will restore speed next FixedUpdate,
        // so we temporarily override by reducing velocity each frame for the duration
        float elapsed = 0f;
        while (elapsed < slowMotionDuration)
        {
            if (rb != null && ballController != null && ballController.IsLaunched)
            {
                Vector3 vel = rb.linearVelocity;
                vel.y = 0f;
                if (vel.sqrMagnitude > 0.01f)
                {
                    // Force a slower speed, overriding EnforceConstantSpeed
                    rb.linearVelocity = vel.normalized * (12f * slowMotionMultiplier);
                }
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        Debug.Log("[PowerUp] Slow Motion ENDED");
    }

    /// <summary>
    /// Ghost Ball: Makes the ball invisible for a short duration.
    /// </summary>
    private IEnumerator ApplyGhostBall()
    {
        if (ballObject == null) yield break;

        MeshRenderer renderer = ballObject.GetComponent<MeshRenderer>();
        if (renderer == null) yield break;

        renderer.enabled = false;
        Debug.Log("[PowerUp] Ghost Ball ACTIVE (invisible)");

        yield return new WaitForSeconds(ghostBallDuration);

        // Re-enable (check it still exists)
        if (renderer != null)
            renderer.enabled = true;

        Debug.Log("[PowerUp] Ghost Ball ENDED (visible again)");
    }

    // ── MULTI-BALL MANAGEMENT ──────────────────────────────────

    /// <summary>
    /// Called by MultiBallClone when a clone goes out of bounds.
    /// </summary>
    public void RemoveClone(GameObject clone)
    {
        multiBallClones.Remove(clone);
        Destroy(clone);
    }

    /// <summary>
    /// Destroys all active multi-ball clones.
    /// Called when main ball resets.
    /// </summary>
    public void CleanupMultiBalls()
    {
        foreach (GameObject clone in multiBallClones)
        {
            if (clone != null)
                Destroy(clone);
        }
        multiBallClones.Clear();
    }

    /// <summary>
    /// Destroys all power-up pickups and clones. Called on game restart.
    /// </summary>
    public void CleanupAll()
    {
        CleanupMultiBalls();

        foreach (GameObject pickup in activePowerUps)
        {
            if (pickup != null)
                Destroy(pickup);
        }
        activePowerUps.Clear();

        StopAllCoroutines();

        // Reset paddle scales
        if (paddle1Transform != null)
            paddle1Transform.localScale = new Vector3(0.5f, 1.5f, 3f);
        if (paddle2Transform != null)
            paddle2Transform.localScale = new Vector3(0.5f, 1.5f, 3f);

        // Re-show ball
        if (ballObject != null)
        {
            MeshRenderer renderer = ballObject.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.enabled = true;
        }

        ScheduleNextSpawn();
    }
}
