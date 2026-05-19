using UnityEngine;

/// <summary>
/// Singleton — persists across scenes.
/// Drop your WAV/MP3 clips into the Inspector slots.
/// All SFX are played via PlayOneShot so they never cut each other off.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Background Music")]
    public AudioClip BackgroundMusic;

    [Header("Sound Effects — drop WAV/MP3 files here")]
    public AudioClip CrystalPickupSFX;
    public AudioClip ShootSFX;
    public AudioClip GhostHitSFX;
    public AudioClip WarpDeliverySFX;
    public AudioClip PlayerDamageSFX;
    public AudioClip StageClearSFX;
    public AudioClip JumpSFX;

    [Header("Volume")]
    [Range(0f, 1f)] public float MusicVolume = 0.45f;
    [Range(0f, 1f)] public float SFXVolume   = 0.8f;

    private AudioSource _music;
    private AudioSource _sfx;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _music = gameObject.AddComponent<AudioSource>();
        _music.loop   = true;
        _music.volume = MusicVolume;

        _sfx = gameObject.AddComponent<AudioSource>();
        _sfx.volume = SFXVolume;
    }

    private void Start() => PlayMusic();

    // ── Music ──────────────────────────────────────────────────────────────
    public void PlayMusic()
    {
        if (BackgroundMusic == null) return;
        _music.clip = BackgroundMusic;
        _music.Play();
    }

    public void StopMusic() => _music.Stop();

    // ── SFX helpers ────────────────────────────────────────────────────────
    public void PlayCrystalPickup()  => Play(CrystalPickupSFX);
    public void PlayShoot()          => Play(ShootSFX);
    public void PlayGhostHit()       => Play(GhostHitSFX);
    public void PlayWarpDelivery()   => Play(WarpDeliverySFX);
    public void PlayPlayerDamage()   => Play(PlayerDamageSFX);
    public void PlayStageClear()     => Play(StageClearSFX);
    public void PlayJump()           => Play(JumpSFX);

    private void Play(AudioClip clip)
    {
        if (clip != null) _sfx.PlayOneShot(clip, SFXVolume);
    }
}
