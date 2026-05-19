using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Drives all HUD elements. Uses legacy UI.Text for zero-setup compatibility.
/// Wire up references in the Inspector (auto-done by HopmonLevelBuilder).
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD Text")]
    public Text CrystalCountText;
    public Text CarryingText;
    public Text LevelText;
    public Text LivesText;

    [Header("Panels")]
    public GameObject StageClearPanel;
    public GameObject GameOverPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        HidePanels();
        UpdateLevelDisplay();
        UpdateLivesDisplay();
        UpdateCrystalDisplay(0, 0);
        UpdateCarryingDisplay(0);

        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnCrystalDelivered += (d, t) => UpdateCrystalDisplay(d, t);
            StageManager.Instance.OnStageComplete     += OnStageComplete;
        }
    }

    // ── HUD Updates ────────────────────────────────────────────────────────
    public void UpdateCrystalDisplay(int delivered, int total)
    {
        if (CrystalCountText != null)
            CrystalCountText.text = $"CRYSTALS  {delivered} / {total}";
    }

    public void UpdateCarryingDisplay(int count)
    {
        if (CarryingText != null)
            CarryingText.text = count > 0 ? $"Carrying: {count}" : string.Empty;
    }

    public void UpdateLevelDisplay()
    {
        if (LevelText != null && GameManager.Instance != null)
            LevelText.text = $"LEVEL {GameManager.Instance.CurrentLevel}";
    }

    public void UpdateLivesDisplay()
    {
        if (LivesText == null || GameManager.Instance == null) return;
        LivesText.text = "LIVES: " + GameManager.Instance.CurrentLives;
    }

    // ── Panels ─────────────────────────────────────────────────────────────
    private void HidePanels()
    {
        if (StageClearPanel != null) StageClearPanel.SetActive(false);
        if (GameOverPanel   != null) GameOverPanel.SetActive(false);
    }

    private void OnStageComplete()
    {
        ShowStageClear();
    }

    public void ShowStageClear()
    {
        if (StageClearPanel != null)
        {
            StageClearPanel.SetActive(true);
            var anim = StageClearPanel.GetComponent<RetroUIAnimator>();
            if (anim != null) anim.BounceIn();
        }

        if (AudioManager.Instance != null) AudioManager.Instance.PlayStageClear();
        Invoke(nameof(LoadNext), 3f);
    }

    public void ShowGameOver()
    {
        if (GameOverPanel != null) GameOverPanel.SetActive(true);
        Invoke(nameof(ReloadLevel), 3f);
    }

    private void LoadNext()
    {
        if (GameManager.Instance != null) GameManager.Instance.LoadNextLevel();
    }

    private void ReloadLevel()
    {
        if (GameManager.Instance != null) GameManager.Instance.ReloadCurrentLevel();
    }
}
