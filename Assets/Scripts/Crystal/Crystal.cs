using UnityEngine;

/// <summary>
/// Pickup crystal in the world.
/// Floats and spins. On player trigger: collected into carry stack.
/// </summary>
public class Crystal : MonoBehaviour
{
    [Header("Animation")]
    public float FloatSpeed     = 2f;
    public float FloatAmplitude = 0.2f;
    public float SpinSpeed      = 90f;

    [Header("FX")]
    public ParticleSystem PickupParticles;

    private Vector3 _startPos;
    private bool    _collected;

    private void Start()
    {
        _startPos = transform.position;
        // Register self with CrystalManager
        if (CrystalManager.Instance != null)
            CrystalManager.Instance.Register(this);
    }

    private void Update()
    {
        if (_collected) return;
        // Float
        transform.position = _startPos + Vector3.up * Mathf.Sin(Time.time * FloatSpeed) * FloatAmplitude;
        // Spin
        transform.Rotate(0f, SpinSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;
        if (!other.CompareTag("Player")) return;
        Collect(other.gameObject);
    }

    public void Collect(GameObject player)
    {
        _collected = true;

        // Play particle at current position
        if (PickupParticles != null)
        {
            var fx = Instantiate(PickupParticles, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 2f);
        }

        // Add to carry stack
        var stack = player.GetComponent<CrystalCarryStack>();
        if (stack != null) stack.AddCrystal();

        // Audio
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCrystalPickup();

        // Notify manager
        if (CrystalManager.Instance != null) CrystalManager.Instance.OnCrystalCollected(this);

        // Hide self
        gameObject.SetActive(false);
    }
}
