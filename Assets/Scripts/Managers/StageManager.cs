using UnityEngine;
using System;

/// <summary>
/// Tracks delivery progress for the current stage.
/// Fires events consumed by UIManager and others.
/// </summary>
public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }

    public int TotalCrystals    { get; private set; }
    public int DeliveredCrystals { get; private set; }

    public event Action<int, int> OnCrystalDelivered; // (delivered, total)
    public event Action OnStageComplete;

    private bool _stageComplete;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ── Setup ──────────────────────────────────────────────────────────────
    /// <summary>Called by CrystalManager once crystals are counted in the scene.</summary>
    public void SetTotalCrystals(int total)
    {
        TotalCrystals    = total;
        DeliveredCrystals = 0;
        _stageComplete    = false;
        OnCrystalDelivered?.Invoke(0, total);
    }

    // ── Delivery ───────────────────────────────────────────────────────────
    public void DeliverCrystals(int count)
    {
        if (_stageComplete) return;

        DeliveredCrystals = Mathf.Min(DeliveredCrystals + count, TotalCrystals);
        OnCrystalDelivered?.Invoke(DeliveredCrystals, TotalCrystals);

        if (DeliveredCrystals >= TotalCrystals)
        {
            _stageComplete = true;
            OnStageComplete?.Invoke();
        }
    }

    public float Progress => TotalCrystals > 0 ? (float)DeliveredCrystals / TotalCrystals : 0f;
}
