using UnityEngine;
using System.Collections;

/// <summary>
/// Coroutine-based UI panel animator — no DOTween required.
/// Attach to any panel GameObject and call BounceIn() from UIManager.
/// </summary>
public class RetroUIAnimator : MonoBehaviour
{
    [Header("Animation")]
    public float BounceInDuration = 0.35f;
    public AnimationCurve BounceCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    // Call this to pop the panel in with a retro scale bounce
    public void BounceIn()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(DoBounceIn());
    }

    public void BounceOut(System.Action onDone = null)
    {
        StopAllCoroutines();
        StartCoroutine(DoBounceOut(onDone));
    }

    private IEnumerator DoBounceIn()
    {
        float t = 0f;
        transform.localScale = Vector3.zero;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / BounceInDuration;
            float scale = BounceCurve.Evaluate(Mathf.Clamp01(t));
            // Overshoot: punch past 1 then settle
            float punch = 1f + Mathf.Sin(t * Mathf.PI) * 0.12f;
            transform.localScale = Vector3.one * scale * punch;
            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    private IEnumerator DoBounceOut(System.Action onDone)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / BounceInDuration;
            float scale = 1f - BounceCurve.Evaluate(Mathf.Clamp01(t));
            transform.localScale = Vector3.one * scale;
            yield return null;
        }
        transform.localScale = Vector3.zero;
        gameObject.SetActive(false);
        onDone?.Invoke();
    }
}
