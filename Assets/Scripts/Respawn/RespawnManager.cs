using UnityEngine;

/// <summary>
/// Manages player respawn position.
/// A single checkpoint per level — the player's start position.
/// Extended checkpoints can be added by placing extra RespawnCheckpoint objects.
/// </summary>
public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance { get; private set; }

    [Header("Respawn")]
    public Transform DefaultSpawnPoint;
    public float     RespawnDelay = 1.2f;

    private Vector3 _currentSpawn;
    private bool    _respawning;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        _currentSpawn = DefaultSpawnPoint != null
            ? DefaultSpawnPoint.position
            : Vector3.up;
    }

    // ── API ────────────────────────────────────────────────────────────────
    public void SetCheckpoint(Vector3 pos) => _currentSpawn = pos;

    public void RespawnPlayer()
    {
        if (_respawning) return;
        _respawning = true;
        Invoke(nameof(DoRespawn), RespawnDelay);
    }

    private void DoRespawn()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null) rb.velocity = Vector3.zero;
            player.transform.position = _currentSpawn;
        }
        _respawning = false;
    }
}
