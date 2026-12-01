using UnityEngine;

// Keeps a long floor piece (seabed plane, lane line) under the player after the finish line,
// so the endless part of the run never reaches the edge of the track.
// The piece does not move until the player is within lookAhead of its far end, so the
// first 1,200 m look exactly as before. It then jumps forward in steps that are whole
// texture tiles long, so the texture does not visibly slide. Fog ends at 95 m, so the jump
// happens out of sight. No allocations: one comparison per frame.
[RequireComponent(typeof(Renderer))]
public class TrackFollower : MonoBehaviour
{
    [Tooltip("Keep at least this much floor in front of the player (fog ends at 95 m).")]
    [SerializeField] float lookAhead = 150f;
    [Tooltip("Jump size in metres. 0 = about 100 m, rounded to whole texture tiles.")]
    [SerializeField] float step = 0f;

    float _farEnd; // world z of the piece's far edge

    void Start()
    {
        var r = GetComponent<Renderer>();
        float length = r.bounds.size.z;
        _farEnd = r.bounds.max.z;
        if (step <= 0f) step = AutoStep(r.sharedMaterial, length);
        if (step <= 0f || step >= length - lookAhead)
        {
            Debug.LogWarning("[TrackFollower] piece too short to follow: " + name);
            enabled = false;
        }
    }

    // ~100 m, as a whole number of texture repeats along z
    static float AutoStep(Material m, float length)
    {
        float repeats = m && m.mainTexture ? Mathf.Abs(m.mainTextureScale.y) : 0f;
        if (repeats <= 0f) return 100f;            // untextured: any step is seamless
        float tile = length / repeats;
        return tile * Mathf.Max(1f, Mathf.Round(100f / tile));
    }

    void LateUpdate()
    {
        var player = PlayerCollision.Active;
        if (player == null) return;
        float need = player.position.z + lookAhead;
        if (need <= _farEnd) return;
        float jumps = Mathf.Ceil((need - _farEnd) / step);
        float dz = jumps * step;
        transform.position += new Vector3(0f, 0f, dz);
        _farEnd += dz;
    }
}
