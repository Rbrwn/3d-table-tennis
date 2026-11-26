using UnityEngine;

/// <summary>
/// Attach to Main Camera. Press R in the Editor or call ResetToGameView()
/// to snap back to the ideal pong viewing angle.
/// Tweak the constants below to match your table scale.
/// </summary>
public class CameraReset : MonoBehaviour
{
    [Header("Ideal camera transform for pong overhead-angle view")]
    public Vector3 targetPosition = new Vector3(0f, 5.5f, -5.8f);
    public Vector3 targetEuler    = new Vector3(42f, 0f, 0f);
    public float   snapSpeed      = 8f;   // smooth-damp speed (0 = instant)

    private bool _snapping = false;

    void Update()
    {
        // Press R any time to recover the camera
        if (Input.GetKeyDown(KeyCode.R))
            _snapping = true;

        if (_snapping)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * snapSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation,
                                  Quaternion.Euler(targetEuler), Time.deltaTime * snapSpeed);
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
                _snapping = false;
        }
    }

    // Call from a UI button or GameManager on round start
    public void ResetToGameView()
    {
        transform.position = targetPosition;
        transform.rotation = Quaternion.Euler(targetEuler);
    }
}
