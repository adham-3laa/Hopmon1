using UnityEngine;

/// <summary>
/// Player-fired projectile.
/// Moves forward, destroys on Ghost hit or after lifetime.
/// Killed ghost triggers GhostHealth.TakeDamage().
/// </summary>
public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public float Speed    = 14f;
    public float Lifetime = 3f;

    [Header("FX")]
    public ParticleSystem HitParticles;

    private Rigidbody _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        if (_rb != null)
        {
            _rb.isKinematic = false;
            _rb.useGravity = false;
            _rb.velocity = transform.forward * Speed;
        }
        Destroy(gameObject, Lifetime);
    }

    private void Update()
    {
        // Physics engine handles movement via velocity set in Start
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Hit a ghost — check by component to be 100% tag-independent
        var health = other.GetComponentInParent<GhostHealth>();
        if (health != null)
        {
            health.TakeDamage();
            SpawnHitFX();
            Destroy(gameObject);
            return;
        }

        // 2. Hit a Wall/Obstacle — only explode the bullet if it hits a real wall
        string nameLower = other.gameObject.name.ToLower();
        if (nameLower.Contains("wall") || nameLower.Contains("maze") || nameLower.Contains("plat"))
        {
            SpawnHitFX();
            Destroy(gameObject);
        }
    }

    private void SpawnHitFX()
    {
        if (HitParticles != null)
        {
            var fx = Instantiate(HitParticles, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 2f);
        }
    }
}
