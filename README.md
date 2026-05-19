# HOPMON — Unity 2022.3 LTS Setup Guide

## 1. Open in Unity
Open Unity Hub → **Add project from disk** → select this folder.
Use **Unity 2022.3 LTS**, Built-in Render Pipeline.

---

## 2. Create 3 Scenes
In the **Project window**, right-click `Assets/Scenes` → Create → Scene:
- `MainMenu`
- `Level1`
- `Level2`

Add all 3 to **Build Settings** (File → Build Settings → drag scenes in order):
```
0 — MainMenu
1 — Level1
2 — Level2
```

---

## 3. Set Required Tags & Layers
Go to **Edit → Project Settings → Tags and Layers**, add these tags:
- `Player`
- `Ghost`
- `Crystal`
- `WarpZone`
- `Ground`

---

## 4. Run the Auto-Builder
1. Open **Level1** scene (double-click it)
2. From the Unity menu bar: **Hopmon → Build Level 1**
3. Click "Build" in the confirmation dialog
4. The scene is now fully populated and saved

Repeat for **Level2**:
1. Open **Level2** scene
2. **Hopmon → Build Level 2**

---

## 5. Add Audio (Optional)
1. Import your WAV/MP3 files into `Assets/Audio/`
2. In the scene, find the **=== MANAGERS ===** GameObject
3. On the **AudioManager** component, drag your clips into the named slots:
   - `BackgroundMusic` — looping retro BGM
   - `CrystalPickupSFX` — pickup chime
   - `ShootSFX` — pew sound
   - `GhostHitSFX` — ghost death
   - `WarpDeliverySFX` — warp delivery
   - `PlayerDamageSFX` — damage hit
   - `StageClearSFX` — level complete jingle
   - `JumpSFX` — jump sound

---

## 6. Add Particle Systems (Optional Polish)
Create particle systems in the Editor and assign them to:
- **Crystal** component → `PickupParticles` (cyan burst)
- **WarpZone** component → `DeliveryParticles` (gold spiral)
- **GhostHealth** component → `DeathParticles` (white puff)
- **Projectile** component → `HitParticles` (magenta spark)

---

## 7. Build the Main Menu (Manual)
Open `MainMenu` scene and create a simple UI with:
- Title text: **HOPMON**
- Button: **Play** → calls `GameManager.Instance.LoadNextLevel()` 
  (or just `SceneManager.LoadScene(1)` via a simple script)
- Background: dark plane with a rotating crystal (Crystal prefab)

---

## Controls
| Key | Action |
|-----|--------|
| WASD | Move |
| Space | Jump |
| Left Shift | Shoot |

---

## Project Structure
```
Assets/
├── Editor/          ← HopmonLevelBuilder.cs (auto-build tool)
├── Scripts/
│   ├── Camera/      ← CameraFollow.cs
│   ├── Crystal/     ← Crystal.cs, CrystalManager.cs
│   ├── Enemy/       ← GhostAI.cs, GhostHealth.cs
│   ├── Managers/    ← GameManager, StageManager, AudioManager, UIManager
│   ├── Player/      ← PlayerController.cs, CrystalCarryStack.cs
│   ├── Projectile/  ← Projectile.cs
│   ├── Respawn/     ← RespawnManager.cs
│   ├── UI/          ← RetroUIAnimator.cs
│   └── Warp/        ← WarpZone.cs
├── Audio/           ← Drop WAV/MP3 files here
├── Scenes/          ← MainMenu, Level1, Level2
├── Materials/       ← (auto-created by builder at runtime)
├── Prefabs/         ← (save prefabs here as you work)
└── Particles/       ← Particle system assets
```

---

## Known Builder Notes
- The `ProjectilePrefab` is created as an **inactive GameObject** named  
  `ProjectilePrefab_DO_NOT_DELETE` in the scene root. It works as a runtime  
  reference. For a cleaner setup, save it as a proper Prefab asset and re-assign.
- `Torus` primitive may not exist in all Unity versions — the warp ring visual  
  will simply be skipped; the warp zone still functions correctly.
- Ghost body uses the parent tag `"Ghost"` — ensure the tag is created before  
  running the builder.

---

## Level Summary
| | Level 1 | Level 2 |
|---|---|---|
| Crystals | 5 | 8 |
| Ghosts | 1 | 2 |
| Platforms | No | Yes (3) |
| Floor size | 22×22 | 32×32 |
| Difficulty | Easy / Tutorial | Medium |
