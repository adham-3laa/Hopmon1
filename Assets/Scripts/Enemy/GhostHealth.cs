using UnityEngine;
using System.Collections;

/// <summary>
/// Ghost takes one hit to die.
/// Death sequence: play particles → fade material alpha to 0 → disable → respawn after delay.
/// </summary>
public class GhostHealth : MonoBehaviour
{
    [Header("Respawn")]
    public float RespawnDelay = 5f;

    [Header("Fade")]
    public float FadeSpeed = 2.5f;

    [Header("FX")]
    public ParticleSystem DeathParticles;

    private GhostAI    _ai;
    private Renderer[] _renderers;
    private bool       _dead;

    private void Awake()
    {
        _ai        = GetComponent<GhostAI>();
        _renderers = GetComponentsInChildren<Renderer>();
    }

    // ── Public API ─────────────────────────────────────────────────────────
    public void TakeDamage()
    {
        if (_dead) return;
        _dead = true;
        StartCoroutine(DeathSequence());
    }

    // ── Death / Respawn ────────────────────────────────────────────────────
    private IEnumerator DeathSequence()
    {
        if (_ai != null) _ai.Freeze();

        // Play death FX
        if (DeathParticles != null)
        {
            var fx = Instantiate(DeathParticles, transform.position, Quaternion.identity);
            fx.Play();
            Destroy(fx.gameObject, 2f);
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayGhostHit();

        // Fade out
        float alpha = 1f;
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * FadeSpeed;
            SetAlpha(Mathf.Max(0f, alpha));
            yield return null;
        }

        // Disable ghost visuals/colliders
        SetGhostVisible(false);

        // Wait
        yield return new WaitForSeconds(RespawnDelay);

        // Respawn
        if (_ai != null) _ai.ResetToSpawn();
        SetAlpha(1f);
        SetGhostVisible(true);
        _dead = false;
        if (_ai != null) _ai.Unfreeze();
    }

    private void SetAlpha(float a)
    {
        foreach (var r in _renderers)
        {
            if (r == null) continue;
            Color c = r.material.color;
            c.a = a;
            r.material.color = c;
        }
    }

    private void SetGhostVisible(bool visible)
    {
        foreach (var r in _renderers)
            if (r != null) r.enabled = visible;

        var cols = GetComponentsInChildren<Collider>();
        foreach (var col in cols)
            col.enabled = visible;
    }
}
