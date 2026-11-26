using UnityEngine;

/// <summary>
/// Attach to the Ball. Plays spatial audio on every physics collision.
/// Assign clips in Inspector — drag in any AudioClip (MP3/WAV/OGG).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BounceAudioManager : MonoBehaviour
{
    [Header("Assign these in the Inspector")]
    public AudioClip paddleHitClip;      // ball hits a paddle
    public AudioClip wallHitClip;        // ball hits top/bottom wall
    public AudioClip scoreClip;          // ball enters goal
    public AudioClip tableHitClip;       // optional: ball skims table surface

    [Header("Volume Settings")]
    [Range(0f, 1f)] public float paddleVolume = 0.9f;
    [Range(0f, 1f)] public float wallVolume   = 0.6f;
    [Range(0f, 1f)] public float scoreVolume  = 1.0f;

    [Header("Pitch Variance (keeps it from sounding robotic)")]
    public float pitchMin = 0.92f;
    public float pitchMax = 1.08f;

    private AudioSource _src;

    void Awake()
    {
        _src = GetComponent<AudioSource>();
        _src.spatialBlend = 0f;      // 2D sound — better for TV/couch play
        _src.playOnAwake  = false;
    }

    void OnCollisionEnter(Collision col)
    {
        _src.pitch = Random.Range(pitchMin, pitchMax);

        if (col.gameObject.CompareTag("Paddle"))
            PlayClip(paddleHitClip, paddleVolume);
        else if (col.gameObject.CompareTag("Wall"))
            PlayClip(wallHitClip, wallVolume);
        else if (col.gameObject.CompareTag("Goal"))
            PlayClip(scoreClip, scoreVolume);
        else if (col.gameObject.CompareTag("Table"))
            PlayClip(tableHitClip, wallVolume * 0.5f);
    }

    void PlayClip(AudioClip clip, float vol)
    {
        if (clip == null) return;
        _src.PlayOneShot(clip, vol);
    }
}
