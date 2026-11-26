using UnityEngine;

/// <summary>
/// A collectible power-up that sits on the play field.
/// The BALL collides with it (trigger) to activate the effect.
/// 
/// Created at runtime by PowerUpManager — do NOT place manually in scene.
/// 
/// Setup (done automatically by PowerUpManager.SpawnPowerUp):
///   - GameObject with SphereCollider (IsTrigger = true)
///   - MeshRenderer with colored material
///   - This script
/// </summary>
public class PowerUp : MonoBehaviour
{
    [Header("Visual Settings")]
    [SerializeField] private float rotateSpeed = 90f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.3f;

    private PowerUpEffect effect;
    private PowerUpManager manager;
    private Vector3 basePosition;
    private float spawnTime;

    [Header("Lifetime")]
    [SerializeField] private float lifetime = 10f;

    /// <summary>
    /// Called by PowerUpManager after instantiation.
    /// </summary>
    public void Initialize(PowerUpEffect effectType, PowerUpManager powerUpManager)
    {
        effect = effectType;
        manager = powerUpManager;
        basePosition = transform.position;
        spawnTime = Time.time;

        // Color the power-up
        var renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            // Create a new material instance so we don't modify shared materials
            Material mat = new Material(renderer.material);
            Color color = PowerUpInfo.GetColor(effectType);
            mat.color = color;

            // Make it emissive / glowing
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2f);

            renderer.material = mat;
        }
    }

    private void Update()
    {
        // Rotate
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

        // Bob up and down
        Vector3 pos = basePosition;
        pos.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = pos;

        // Auto-destroy after lifetime
        if (Time.time - spawnTime > lifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only the ball can pick up power-ups
        if (!other.CompareTag("Ball")) return;

        Debug.Log($"[PowerUp] {PowerUpInfo.GetName(effect)} collected!");

        if (manager != null)
        {
            // Figure out which "side" collected it based on ball direction
            Rigidbody ballRb = other.attachedRigidbody;
            bool movingRight = ballRb != null && ballRb.linearVelocity.x > 0f;

            manager.ActivatePowerUp(effect, movingRight);
        }

        Destroy(gameObject);
    }

    public PowerUpEffect Effect => effect;
}
