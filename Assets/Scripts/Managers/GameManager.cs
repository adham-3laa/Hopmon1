using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Singleton — persists across all scenes.
/// Owns global state: lives, current level, game state.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    public int MaxLives = 3;

    public int CurrentLives  { get; private set; }
    public int CurrentLevel  { get; private set; } = 1;

    public enum GameState { Playing, Paused, GameOver, StageComplete }
    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        CurrentLives = MaxLives;
        CurrentState = GameState.Playing;
    }

    // ── Lives ──────────────────────────────────────────────────────────────
    public void LoseLife()
    {
        CurrentLives--;
        if (UIManager.Instance != null) UIManager.Instance.UpdateLivesDisplay();

        if (CurrentLives <= 0)
        {
            CurrentState = GameState.GameOver;
            CurrentLives = MaxLives;
            // Short delay then reload handled by RespawnManager / UIManager
        }
    }

    public void ResetLives()
    {
        CurrentLives = MaxLives;
        CurrentState = GameState.Playing;
    }

    // ── Level flow ─────────────────────────────────────────────────────────
    public void SetLevel(int level) => CurrentLevel = level;

    public void LoadNextLevel()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        CurrentState = GameState.Playing;

        if (next < SceneManager.sceneCountInBuildSettings)
        {
            CurrentLevel++;
            SceneManager.LoadScene(next);
        }
        else
        {
            // All levels done — back to main menu
            CurrentLevel = 1;
            ResetLives();
            SceneManager.LoadScene(0);
        }
    }

    public void ReloadCurrentLevel()
    {
        CurrentState = GameState.Playing;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        CurrentLevel = 1;
        ResetLives();
        SceneManager.LoadScene(0);
    }
}
