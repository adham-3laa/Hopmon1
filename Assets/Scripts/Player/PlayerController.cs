using UnityEngine;

/// <summary>
/// Rigidbody-based player controller.
/// WASD = move | Space = jump | Left Shift = shoot
/// Auto-rotates toward movement direction.
/// Speed decreases as crystals are carried.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float BaseSpeed              = 8f;
    public float SpeedPenaltyPerCrystal = 0.5f;
    public float JumpForce              = 7f;
    public float RotationSpeed          = 14f;
    public float GroundCheckDist        = 0.65f;

    [Header("Shooting")]
    public GameObject ProjectilePrefab;
    public Transform  ShootPoint;
    public float      ShootCooldown = 0.35f;

    [Header("Damage")]
    public float InvincibilityDuration = 2f;

    [Header("Visual")]
    public Renderer PlayerRenderer;

    // ── Internals ──────────────────────────────────────────────────────────
    private Rigidbody        _rb;
    private CrystalCarryStack _carry;
    private bool  _grounded;
    private bool  _invincible;
    private float _shootTimer;
    private float _invincTimer;

    public bool IsAlive { get; private set; } = true;

    private void Awake()
    {
        _rb              = GetComponent<Rigidbody>();
        _rb.freezeRotation = true;
        _rb.drag           = 3f;
        _carry           = GetComponent<CrystalCarryStack>();
    }

    private void Update()
    {
        if (!IsAlive) return;

        _shootTimer -= Time.deltaTime;
        CheckGround();
        HandleJump();
        HandleShoot();
        HandleInvincibilityFlash();
    }

    private void FixedUpdate()
    {
        if (!IsAlive) return;
        HandleMovement();
    }

    // ── Ground check ───────────────────────────────────────────────────────
    private void CheckGround()
    {
        _grounded = Physics.Raycast(transform.position, Vector3.down, GroundCheckDist);
    }

    // ── Movement ───────────────────────────────────────────────────────────
    private void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0f, v).normalized;

        if (dir.magnitude < 0.1f) return;

        int   carried = _carry != null ? _carry.CarriedCount : 0;
        float speed   = Mathf.Max(2.5f, BaseSpeed - carried * SpeedPenaltyPerCrystal);

        // Apply velocity directly for snappy retro feel
        Vector3 desired = dir * speed;
        Vector3 delta   = desired - new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);
        _rb.AddForce(delta, ForceMode.VelocityChange);

        // Rotate toward movement
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.LookRotation(dir),
            Time.fixedDeltaTime * RotationSpeed
        );
    }

    // ── Jump ───────────────────────────────────────────────────────────────
    private void HandleJump()
    {
        if (!Input.GetKeyDown(KeyCode.Space) || !_grounded) return;
        _rb.velocity = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z);
        _rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
    }

    // ── Shoot ──────────────────────────────────────────────────────────────
    private void HandleShoot()
    {
        if (!Input.GetKeyDown(KeyCode.LeftShift) || _shootTimer > 0f) return;
        _shootTimer = ShootCooldown;

        if (ProjectilePrefab == null) return;
        Vector3 origin = ShootPoint != null
            ? ShootPoint.position
            : transform.position + transform.forward + Vector3.up * 0.5f;

        GameObject proj = Instantiate(ProjectilePrefab, origin, transform.rotation);
        proj.SetActive(true);
        Rigidbody projRb = proj.GetComponent<Rigidbody>();
        if (projRb != null)
        {
            projRb.isKinematic = false;
            projRb.useGravity = false;
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlayShoot();
    }

    // ── Damage ─────────────────────────────────────────────────────────────
    public void TakeDamage()
    {
        if (_invincible || !IsAlive) return;

        _invincible  = true;
        _invincTimer = InvincibilityDuration;

        if (_carry != null && _carry.CarriedCount > 0)
        {
            _carry.DropAllCrystals(transform.position);
        }
        else
        {
            if (GameManager.Instance != null) GameManager.Instance.LoseLife();
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameManager.GameState.GameOver)
            {
                if (UIManager.Instance != null) UIManager.Instance.ShowGameOver();
            }
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayPlayerDamage();
    }

    // ── Invincibility Flash ────────────────────────────────────────────────
    private void HandleInvincibilityFlash()
    {
        if (!_invincible) return;

        _invincTimer -= Time.deltaTime;
        if (PlayerRenderer != null)
            PlayerRenderer.enabled = Mathf.Sin(Time.time * 18f) > 0f;

        if (_invincTimer <= 0f)
        {
            _invincible = false;
            if (PlayerRenderer != null) PlayerRenderer.enabled = true;
        }
    }
}
