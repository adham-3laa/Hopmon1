using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Singleton — discovers all Crystal objects in the scene at startup,
/// initialises StageManager with the total count, and tracks pickups.
/// </summary>
public class CrystalManager : MonoBehaviour
{
    public static CrystalManager Instance { get; private set; }

    private readonly List<Crystal> _crystals = new List<Crystal>();
    private int _remaining;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // Auto-discover any crystals already in scene (placed before Start fires)
        Crystal[] found = FindObjectsByType<Crystal>(FindObjectsSortMode.None);
        foreach (var c in found)
            if (!_crystals.Contains(c)) _crystals.Add(c);

        _remaining = _crystals.Count;

        if (StageManager.Instance != null)
            StageManager.Instance.SetTotalCrystals(_remaining);

        if (UIManager.Instance != null)
            UIManager.Instance.UpdateCrystalDisplay(0, _remaining);
    }

    // Called by Crystal.Start() for late-registered crystals
    public void Register(Crystal c)
    {
        if (!_crystals.Contains(c)) _crystals.Add(c);
    }

    public void OnCrystalCollected(Crystal c)
    {
        _remaining = Mathf.Max(0, _remaining - 1);
    }

    public int RemainingInWorld => _remaining;
    public int TotalCrystals   => _crystals.Count;
}
