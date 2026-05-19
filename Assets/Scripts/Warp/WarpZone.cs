using UnityEngine;
using System.Collections;

/// <summary>
/// The delivery portal.  
/// Spins and glows. When the player enters while carrying crystals:
/// — clears the carry stack with a burst effect  
/// — reports delivery to StageManager  
/// — if all delivered, StageManager fires OnStageComplete
/// </summary>
public class WarpZone : MonoBehaviour
{
    [Header("Animation")]
    public float SpinSpeed      = 60f;
    public float PulseSpeed     = 2f;
    public float PulseAmplitude = 0.15f;

    [Header("FX")]
    public ParticleSystem DeliveryParticles;

    [Header("Visual")]
    public Renderer WarpRenderer;

    private Vector3 _baseScale;
    private Material _mat;
    private bool _active = true;

    private void Start()
    {
        _baseScale = transform.localScale;
        if (WarpRenderer != null)
        {
            _mat = WarpRenderer.material;
            _mat.EnableKeyword("_EMISSION");
        }
    }

    private void Update()
    {
        transform.Rotate(0f, SpinSpeed * Time.deltaTime, 0f);

        float pulse = 1f + Mathf.Sin(Time.time * PulseSpeed) * PulseAmplitude;
        transform.localScale = _baseScale * pulse;

        if (_mat != null)
        {
            float em = 0.8f + Mathf.Sin(Time.time * PulseSpeed * 1.5f) * 0.3f;
            _mat.SetColor("_EmissionColor", new Color(1f, 0.85f, 0f) * em);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_active) return;
        if (!other.CompareTag("Player")) return;

        var carry = other.GetComponent<CrystalCarryStack>();
        if (carry == null || carry.CarriedCount == 0) return;

        int count = carry.CarriedCount;
        carry.ClearStack(true);

        // Delivery burst FX
        if (DeliveryParticles != null)
        {
            var fx = Instantiate(DeliveryParticles, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 2f);
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayWarpDelivery();
        if (StageManager.Instance != null) StageManager.Instance.DeliverCrystals(count);
    }
}
