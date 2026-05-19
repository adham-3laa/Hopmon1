using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the stack of visually-carried crystals above the player's head.
/// Each crystal floats and spins. Stack grows upward.
/// On damage: scatter crystals. On delivery: clear stack cleanly.
/// </summary>
public class CrystalCarryStack : MonoBehaviour
{
    [Header("Stack Layout")]
    public float HeadHeight    = 1.6f;
    public float StackSpacing  = 0.5f;
    public float LerpSpeed     = 10f;

    [Header("Float Animation")]
    public float FloatSpeed     = 2.5f;
    public float FloatAmplitude = 0.06f;

    [Header("Visuals")]
    public GameObject CarriedCrystalPrefab; // Leave null → auto-created primitive

    // ── State ──────────────────────────────────────────────────────────────
    private readonly List<GameObject> _stack = new List<GameObject>();
    public int CarriedCount => _stack.Count;

    private void Update()
    {
        float floatY = Mathf.Sin(Time.time * FloatSpeed) * FloatAmplitude;
        for (int i = 0; i < _stack.Count; i++)
        {
            if (_stack[i] == null) continue;
            Vector3 target = transform.position + Vector3.up * (HeadHeight + i * StackSpacing + floatY);
            _stack[i].transform.position = Vector3.Lerp(_stack[i].transform.position, target, Time.deltaTime * LerpSpeed);
            _stack[i].transform.Rotate(0f, 120f * Time.deltaTime, 0f);
        }
    }

    // ── Public API ─────────────────────────────────────────────────────────
    public void AddCrystal()
    {
        GameObject obj = SpawnCarriedCrystal(
            transform.position + Vector3.up * (HeadHeight + _stack.Count * StackSpacing)
        );
        _stack.Add(obj);
        if (UIManager.Instance != null) UIManager.Instance.UpdateCarryingDisplay(CarriedCount);
    }

    public void ClearStack(bool playEffect = false)
    {
        foreach (var obj in _stack)
            if (obj != null) Destroy(obj);
        _stack.Clear();
        if (UIManager.Instance != null) UIManager.Instance.UpdateCarryingDisplay(0);
    }

    public void DropAllCrystals(Vector3 origin)
    {
        foreach (var obj in _stack)
        {
            if (obj == null) continue;
            Vector3 scatter = new Vector3(Random.Range(-2.5f, 2.5f), 0.8f, Random.Range(-2.5f, 2.5f));
            obj.transform.position = origin + scatter;
            Destroy(obj, 0.8f);
        }
        _stack.Clear();
        if (UIManager.Instance != null) UIManager.Instance.UpdateCarryingDisplay(0);
    }

    // ── Internal ───────────────────────────────────────────────────────────
    private GameObject SpawnCarriedCrystal(Vector3 position)
    {
        if (CarriedCrystalPrefab != null)
            return Instantiate(CarriedCrystalPrefab, position, Quaternion.identity);

        // Auto-fallback: glowing cyan cube
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "CarriedCrystal";
        go.transform.position   = position;
        go.transform.localScale = Vector3.one * 0.28f;
        Destroy(go.GetComponent<Collider>());

        var mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.1f, 0.95f, 0.95f, 0.85f);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(0f, 0.6f, 0.8f) * 1.8f);
        mat.SetFloat("_Mode", 3); // Transparent
        mat.renderQueue = 3000;
        go.GetComponent<Renderer>().material = mat;
        return go;
    }
}
