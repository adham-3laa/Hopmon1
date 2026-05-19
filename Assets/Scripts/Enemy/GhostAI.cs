using UnityEngine;

/// <summary>
/// Simple two-state ghost AI: Wander → Chase.
/// No NavMesh needed — uses Vector3.MoveTowards + Rigidbody.MovePosition.
/// Floats above ground with a sine wave.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class GhostAI : MonoBehaviour
{
    // ── Detection ──────────────────────────────────────────────────────────
    [Header("Detection")]
    public float DetectionRadius = 8f;
    public float LoseRadius      = 12f;

    // ── Movement ───────────────────────────────────────────────────────────
    [Header("Movement")]
    public float WanderSpeed = 2.5f;
    public float ChaseSpeed  = 5f;
    public float WanderRadius = 7f;
    public float WaypointReachDist = 0.6f;

    // ── Float ──────────────────────────────────────────────────────────────
    [Header("Float")]
    public float FloatHeight    = 0.6f;
    public float FloatSpeed     = 1.8f;
    public float FloatAmplitude = 0.2f;

    // ── State ──────────────────────────────────────────────────────────────
    private enum State { Wander, Chase }
    private State _state = State.Wander;

    private Rigidbody _rb;
    private Transform _player;
    private Vector3   _wanderTarget;
    private Vector3   _spawnPos;

    public bool IsActive { get; set; } = true;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.useGravity    = false;
        _rb.freezeRotation = true;
        _rb.isKinematic   = true; // We drive position manually
    }

    private void Start()
    {
        _spawnPos = transform.position;
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;
        PickNewWanderTarget();
    }

    private bool IsPathBlocked(Vector3 dir, float distance)
    {
        // Cast ray from center of ghost body in movement direction
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        RaycastHit hit;
        if (Physics.Raycast(origin, dir, out hit, distance))
        {
            GameObject hitObj = hit.collider.gameObject;
            // If hit object is NOT the player, a ghost, a crystal, or warp zone, it's a wall/obstacle
            if (!hitObj.CompareTag("Player") && 
                !hitObj.CompareTag("Ghost") && 
                !hitObj.CompareTag("Crystal") && 
                !hitObj.CompareTag("WarpZone"))
            {
                return true;
            }
        }
        return false;
    }

    private void Update()
    {
        if (!IsActive || _player == null) return;

        float distToPlayer = Vector3.Distance(transform.position, _player.position);

        // State transitions
        if (_state == State.Wander && distToPlayer < DetectionRadius)
            _state = State.Chase;
        else if (_state == State.Chase && distToPlayer > LoseRadius)
        {
            _state = State.Wander;
            PickNewWanderTarget();
        }

        // Float Y
        float floatY = FloatHeight + Mathf.Sin(Time.time * FloatSpeed) * FloatAmplitude;

        Vector3 move;
        if (_state == State.Chase)
        {
            // Chase player on XZ plane, float on Y
            Vector3 target = new Vector3(_player.position.x, 0f, _player.position.z);
            Vector3 cur    = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 dir = (target - cur).normalized;

            if (IsPathBlocked(dir, 0.9f))
            {
                // Stopped by wall, keep floating
                move = new Vector3(transform.position.x, _spawnPos.y + floatY, transform.position.z);
            }
            else
            {
                move = Vector3.MoveTowards(cur, target, ChaseSpeed * Time.deltaTime);
                move.y = _spawnPos.y + floatY;
            }
        }
        else
        {
            // Wander toward target
            Vector3 target = new Vector3(_wanderTarget.x, 0f, _wanderTarget.z);
            Vector3 cur    = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 dir = (target - cur).normalized;

            if (IsPathBlocked(dir, 0.9f))
            {
                PickNewWanderTarget();
                move = new Vector3(transform.position.x, _spawnPos.y + floatY, transform.position.z);
            }
            else
            {
                move = Vector3.MoveTowards(cur, target, WanderSpeed * Time.deltaTime);
                move.y = _spawnPos.y + floatY;

                if (Vector3.Distance(new Vector3(transform.position.x, 0f, transform.position.z),
                                     new Vector3(_wanderTarget.x, 0f, _wanderTarget.z)) < WaypointReachDist)
                    PickNewWanderTarget();
            }
        }

        // Face movement direction
        Vector3 faceDir = move - new Vector3(transform.position.x, move.y, transform.position.z);
        if (faceDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(new Vector3(faceDir.x, 0f, faceDir.z));
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * 6f);
        }

        transform.position = move;
    }

    private void OnCollisionEnter(Collision col)
    {
        if (!IsActive) return;
        if (col.gameObject.CompareTag("Player"))
        {
            var pc = col.gameObject.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsActive) return;
        if (other.CompareTag("Player"))
        {
            var pc = other.GetComponent<PlayerController>();
            if (pc != null) pc.TakeDamage();
        }
    }

    private void PickNewWanderTarget()
    {
        Vector2 rand = Random.insideUnitCircle * WanderRadius;
        _wanderTarget = _spawnPos + new Vector3(rand.x, 0f, rand.y);
    }

    // Called by GhostHealth to freeze movement during death
    public void Freeze() => IsActive = false;
    public void Unfreeze() => IsActive = true;
    public void ResetToSpawn()
    {
        transform.position = _spawnPos;
        _state = State.Wander;
        PickNewWanderTarget();
    }
}
