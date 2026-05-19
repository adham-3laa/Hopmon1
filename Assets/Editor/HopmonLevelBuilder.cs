#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Hopmon Level Builder — Unity menu: Hopmon ▶ Build Level 1 / Build Level 2
/// Populates the CURRENT open scene with all GameObjects, materials, lighting, and components.
/// Run "Build Level 1" with an empty scene named Level1, then "Build Level 2" with Level2, etc.
/// </summary>
public static class HopmonLevelBuilder
{
    // ── Menu Items ─────────────────────────────────────────────────────────
    [MenuItem("Hopmon/Build Level 1")] static void BuildLevel1() => Build(1);
    [MenuItem("Hopmon/Build Level 2")] static void BuildLevel2() => Build(2);

    // ── Shared palette ─────────────────────────────────────────────────────
    static Color ColFloor    = new Color(0.18f, 0.72f, 0.55f);
    static Color ColWall     = new Color(0.18f, 0.30f, 0.55f);
    static Color ColPlatform = new Color(0.25f, 0.40f, 0.70f);
    static Color ColPlayer   = new Color(1.00f, 0.42f, 0.20f);
    static Color ColCrystal  = new Color(0.00f, 0.95f, 1.00f);
    static Color ColGhost    = new Color(0.90f, 0.90f, 1.00f);
    static Color ColWarp     = new Color(1.00f, 0.85f, 0.10f);
    static Color ColProj     = new Color(1.00f, 0.10f, 0.90f);
    static Color ColSky      = new Color(0.06f, 0.06f, 0.14f);

    // ── Main builder ───────────────────────────────────────────────────────
    static void Build(int level)
    {
        if (!EditorUtility.DisplayDialog("Hopmon Builder",
            $"This will CLEAR the current scene and build Level {level}.\nContinue?", "Build", "Cancel"))
            return;

        var scene = EditorSceneManager.GetActiveScene();

        // Clear scene
        foreach (var go in scene.GetRootGameObjects())
            Object.DestroyImmediate(go);

        SetupLighting();

        // Managers root
        var mgrsRoot = new GameObject("=== MANAGERS ===");
        mgrsRoot.AddComponent<GameManager>().MaxLives = 3;
        mgrsRoot.AddComponent<StageManager>();
        mgrsRoot.AddComponent<AudioManager>();
        mgrsRoot.AddComponent<CrystalManager>();

        var respawn = new GameObject("RespawnManager");
        var rm = respawn.AddComponent<RespawnManager>();

        if (level == 1) BuildLevel1Scene(rm);
        else            BuildLevel2Scene(rm);

        // Camera
        BuildCamera();

        // HUD
        BuildHUD(mgrsRoot);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[HopmonBuilder] Level {level} built successfully!");
    }

    // ── Lighting ───────────────────────────────────────────────────────────
    static void SetupLighting()
    {
        RenderSettings.ambientMode  = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.25f, 0.22f, 0.35f);
        RenderSettings.fogColor     = ColSky;
        RenderSettings.fog          = true;
        RenderSettings.fogMode      = FogMode.Linear;
        RenderSettings.fogStartDistance = 25f;
        RenderSettings.fogEndDistance   = 60f;

        Camera.main?.gameObject.GetComponent<Camera>()?.gameObject.GetComponent<Renderer>();

        var sun = new GameObject("Sun");
        var dl  = sun.AddComponent<Light>();
        dl.type      = LightType.Directional;
        dl.color     = new Color(1f, 0.92f, 0.78f);
        dl.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(45f, 30f, 0f);
    }

    // ─────────────────────── LEVEL 1 ──────────────────────────────────────
    static void BuildLevel1Scene(RespawnManager rm)
    {
        // Floor — centered at Y=-1 so TOP SURFACE is at exactly Y=0
        // Thickness=2 makes the collider robust; player starts at Y=2 above it
        CreateBox("Floor", new Vector3(0f, -1f, 0f), new Vector3(22f, 2f, 22f), ColFloor);

        // Outer walls — base at Y=0, height=4, center at Y=2
        CreateBox("Wall_N",  new Vector3( 0,  2f, 11),  new Vector3(22, 4, 1), ColWall);
        CreateBox("Wall_S",  new Vector3( 0,  2f,-11),  new Vector3(22, 4, 1), ColWall);
        CreateBox("Wall_E",  new Vector3( 11, 2f,  0),  new Vector3( 1, 4,22), ColWall);
        CreateBox("Wall_W",  new Vector3(-11, 2f,  0),  new Vector3( 1, 4,22), ColWall);

        // Inner maze walls
        CreateBox("MazeA", new Vector3(-4,  2f, 2),    new Vector3(1, 4, 9),  ColWall);
        CreateBox("MazeB", new Vector3( 3,  2f,-3),    new Vector3(1, 4, 7),  ColWall);
        CreateBox("MazeC", new Vector3(-1,  2f, 6),    new Vector3(6, 4, 1),  ColWall);
        CreateBox("MazeD", new Vector3( 6,  2f, 3),    new Vector3(9, 4, 1),  ColWall);
        CreateBox("MazeE", new Vector3( 0,  2f,-5),    new Vector3(5, 4, 1),  ColWall);

        // Player — Y=2 puts the capsule bottom at Y=1, well above the floor surface (Y=0)
        Vector3 playerStart = new Vector3(-8f, 2f, -8f);
        var player = BuildPlayer(playerStart);
        rm.DefaultSpawnPoint = player.transform;

        // Crystals  (5)
        Vector3[] crystalPos = {
            new Vector3( 1,  1.5f,  8),
            new Vector3(-7,  1.5f,  4),
            new Vector3( 7,  1.5f, -5),
            new Vector3(-2,  1.5f, -7),
            new Vector3( 5,  1.5f,  7),
        };
        foreach (var p in crystalPos) BuildCrystal(p);

        // Ghost (1)
        BuildGhost(new Vector3(6f, 1.5f, 6f));

        // Warp zone
        BuildWarpZone(new Vector3(8f, 1.2f, -8f));
    }

    // ─────────────────────── LEVEL 2 ──────────────────────────────────────
    static void BuildLevel2Scene(RespawnManager rm)
    {
        // Floor — centered at Y=-1 so TOP SURFACE is at exactly Y=0
        CreateBox("Floor", new Vector3(0f, -1f, 0f), new Vector3(32f, 2f, 32f), ColFloor);

        // Outer walls — base at Y=0
        CreateBox("Wall_N", new Vector3(0,  2f,  16), new Vector3(32, 4, 1), ColWall);
        CreateBox("Wall_S", new Vector3(0,  2f, -16), new Vector3(32, 4, 1), ColWall);
        CreateBox("Wall_E", new Vector3(16, 2f,   0), new Vector3( 1, 4,32), ColWall);
        CreateBox("Wall_W", new Vector3(-16,2f,   0), new Vector3( 1, 4,32), ColWall);

        // Inner maze walls
        CreateBox("MazeA",  new Vector3(-6,  2f,  4),   new Vector3(1, 4,12),  ColWall);
        CreateBox("MazeB",  new Vector3( 5,  2f, -4),   new Vector3(1, 4,10),  ColWall);
        CreateBox("MazeC",  new Vector3(-2,  2f,  8),   new Vector3(8, 4, 1),  ColWall);
        CreateBox("MazeD",  new Vector3( 8,  2f,  3),   new Vector3(12,4, 1),  ColWall);
        CreateBox("MazeE",  new Vector3(-9,  2f, -3),   new Vector3(1, 4, 8),  ColWall);
        CreateBox("MazeF",  new Vector3( 2,  2f,-10),   new Vector3(8, 4, 1),  ColWall);
        CreateBox("MazeG",  new Vector3(11,  2f,  8),   new Vector3(1, 4, 8),  ColWall);
        CreateBox("MazeH",  new Vector3(-3,  2f, -8),   new Vector3(6, 4, 1),  ColWall);

        // Raised platforms — tops at Y=3, Y=5, Y=4
        CreateBox("Plat1", new Vector3(-10, 1.5f,-10), new Vector3(5, 3, 5),  ColPlatform);
        CreateBox("Plat2", new Vector3(  8, 2.5f, 12), new Vector3(4, 5, 4),  ColPlatform);
        CreateBox("Plat3", new Vector3( -8, 2.0f, 12), new Vector3(4, 4, 4),  ColPlatform);

        // Player
        Vector3 playerStart = new Vector3(-13f, 2f, -13f);
        var player = BuildPlayer(playerStart);
        rm.DefaultSpawnPoint = player.transform;

        // Crystals (8) — floor crystals at Y=1 (1 unit above floor surface)
        Vector3[] crystalPos = {
            new Vector3(  1,  1f,  12),
            new Vector3( -9,  1f,   8),
            new Vector3(  9,  1f,  -7),
            new Vector3( -4,  1f, -12),
            new Vector3(  7,  1f,   9),
            new Vector3(-12,  1f,   3),
            new Vector3( -9,  4.5f, -10),  // on platform
            new Vector3(  8,  7.5f,  12),  // on high platform
        };
        foreach (var p in crystalPos) BuildCrystal(p);

        // Ghosts (2)
        BuildGhost(new Vector3( 8f, 1.5f,  5f));
        BuildGhost(new Vector3(-5f, 1.5f, -5f));

        // Warp zone
        BuildWarpZone(new Vector3(13f, 0.2f, 13f));
    }

    // ── Player ─────────────────────────────────────────────────────────────
    static GameObject BuildPlayer(Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = "Player";
        go.tag  = "Player";
        go.transform.position = pos;

        var rb = go.AddComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.drag           = 3f;

        var pc = go.AddComponent<PlayerController>();
        var cs = go.AddComponent<CrystalCarryStack>();
        pc.PlayerRenderer = go.GetComponent<Renderer>();

        // Shoot point
        var sp = new GameObject("ShootPoint");
        sp.transform.SetParent(go.transform);
        sp.transform.localPosition = new Vector3(0f, 0.3f, 0.6f);
        pc.ShootPoint = sp.transform;

        // Projectile prefab created inline (magenta sphere)
        var projPrefab = MakeProjectilePrefab();
        pc.ProjectilePrefab = projPrefab;

        // Material
        SetMat(go, ColPlayer, ColPlayer * 1.5f);

        return go;
    }

    // ── Crystal ────────────────────────────────────────────────────────────
    static void BuildCrystal(Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Crystal";
        go.tag  = "Crystal";
        go.transform.position   = pos;
        go.transform.localScale = Vector3.one * 0.45f;
        go.transform.rotation   = Quaternion.Euler(30f, 45f, 0f);

        // Make trigger
        var col = go.GetComponent<BoxCollider>();
        col.isTrigger = true;

        go.AddComponent<Crystal>();
        SetMat(go, ColCrystal, ColCrystal * 2.5f, 0.55f);
    }

    static void BuildGhost(Vector3 pos)
    {
        var root = new GameObject("Ghost");
        root.tag = "Ghost";
        root.transform.position = pos;

        var rb = root.AddComponent<Rigidbody>();
        rb.useGravity     = false;
        rb.isKinematic    = true;
        rb.freezeRotation = true;

        // Body sphere
        var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = "GhostBody";
        body.tag  = "Ghost";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale    = new Vector3(0.9f, 1.1f, 0.9f);
        Object.DestroyImmediate(body.GetComponent<Collider>()); // Clean up child collider
        SetMat(body, ColGhost, ColGhost * 1.8f, 0.55f);

        // Trigger collider on root — CapsuleCollider captures hits at any height
        var cc = root.AddComponent<CapsuleCollider>();
        cc.isTrigger = true;
        cc.radius    = 0.7f;
        cc.height    = 2.2f;
        cc.center    = new Vector3(0f, 0.3f, 0f);

        root.AddComponent<GhostAI>();
        root.AddComponent<GhostHealth>();
    }

    // ── Warp Zone ──────────────────────────────────────────────────────────
    static void BuildWarpZone(Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "WarpZone";
        go.tag  = "WarpZone";
        go.transform.position   = pos;
        go.transform.localScale = new Vector3(2f, 0.15f, 2f);

        var col = go.GetComponent<CapsuleCollider>();
        col.isTrigger = true;

        var wz = go.AddComponent<WarpZone>();
        wz.WarpRenderer = go.GetComponent<Renderer>();
        SetMat(go, ColWarp, ColWarp * 3f);

        // Warp star decoration — 4 rotated cubes in a cross (Torus doesn't exist in Unity 2022.3)
        var starRoot = new GameObject("WarpStar");
        starRoot.transform.SetParent(go.transform);
        starRoot.transform.localPosition = new Vector3(0f, 10f, 0f); // local Y above flat cylinder
        Vector3[] starOffsets = {
            new Vector3( 1.2f, 0f, 0f),
            new Vector3(-1.2f, 0f, 0f),
            new Vector3(0f, 0f,  1.2f),
            new Vector3(0f, 0f, -1.2f),
        };
        foreach (var off in starOffsets)
        {
            var arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.transform.SetParent(starRoot.transform);
            arm.transform.localPosition = off;
            arm.transform.localScale    = new Vector3(0.25f, 0.25f, 0.8f);
            Object.DestroyImmediate(arm.GetComponent<Collider>());
            SetMat(arm, ColWarp, ColWarp * 4f);
        }

        // Point light
        var lgo = new GameObject("WarpLight");
        lgo.transform.SetParent(go.transform);
        lgo.transform.localPosition = new Vector3(0f, 2f, 0f);
        var light = lgo.AddComponent<Light>();
        light.type      = LightType.Point;
        light.color     = ColWarp;
        light.intensity = 2.5f;
        light.range     = 5f;
    }

    // ── Camera ─────────────────────────────────────────────────────────────
    static void BuildCamera()
    {
        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        var cam  = camGO.AddComponent<Camera>();
        cam.clearFlags       = CameraClearFlags.SolidColor;
        cam.backgroundColor  = ColSky;
        cam.fieldOfView      = 60f;
        cam.farClipPlane     = 80f;
        camGO.AddComponent<AudioListener>();

        var cf = camGO.AddComponent<CameraFollow>();
        cf.Offset      = new Vector3(0f, 10f, -10f);
        cf.FollowSpeed = 7f;
    }

    // ── HUD Canvas ─────────────────────────────────────────────────────────
    static void BuildHUD(GameObject mgrsRoot)
    {
        // Canvas
        var canvasGO = new GameObject("Canvas");
        var canvas   = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // EventSystem
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        // HUD texts
        var crystalTxt  = MakeText(canvasGO, "CrystalText",  new Vector2(0f,  1f), new Vector2(10f,-10f), "CRYSTALS 0 / 0", 20, TextAnchor.UpperLeft);
        var carryTxt    = MakeText(canvasGO, "CarryText",    new Vector2(0f,  1f), new Vector2(10f,-40f), "",               16, TextAnchor.UpperLeft);
        var levelTxt    = MakeText(canvasGO, "LevelText",    new Vector2(1f,  1f), new Vector2(-10f,-10f),"LEVEL 1",        20, TextAnchor.UpperRight);
        var livesTxt    = MakeText(canvasGO, "LivesText",    new Vector2(1f,  1f), new Vector2(-10f,-40f),"LIVES: 3",       18, TextAnchor.UpperRight);

        // Stage Clear Panel
        var clearPanel  = MakePanel(canvasGO, "StageClearPanel",  new Color(0.05f,0.05f,0.15f,0.88f));
        MakeText(clearPanel, "ClearLabel", new Vector2(0.5f,0.5f), new Vector2(0f,20f), "STAGE CLEAR!", 40, TextAnchor.MiddleCenter);
        MakeText(clearPanel, "SubLabel",   new Vector2(0.5f,0.5f), new Vector2(0f,-30f),"Loading next level...",18, TextAnchor.MiddleCenter);
        clearPanel.AddComponent<RetroUIAnimator>();

        // Game Over Panel
        var overPanel   = MakePanel(canvasGO, "GameOverPanel", new Color(0.2f,0.02f,0.02f,0.9f));
        MakeText(overPanel, "OverLabel", new Vector2(0.5f,0.5f), new Vector2(0f,20f), "GAME OVER",    40, TextAnchor.MiddleCenter);
        MakeText(overPanel, "OverSub",  new Vector2(0.5f,0.5f), new Vector2(0f,-30f),"Restarting...", 18, TextAnchor.MiddleCenter);

        // Wire UIManager
        var ui = mgrsRoot.AddComponent<UIManager>();
        ui.CrystalCountText = crystalTxt;
        ui.CarryingText     = carryTxt;
        ui.LevelText        = levelTxt;
        ui.LivesText        = livesTxt;
        ui.StageClearPanel  = clearPanel;
        ui.GameOverPanel    = overPanel;
    }

    // ── Helpers ────────────────────────────────────────────────────────────
    static GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Color col, bool hasCollider = true)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position   = pos;
        go.transform.localScale = scale;
        if (!hasCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        SetMat(go, col, Color.black);
        return go;
    }

    static void SetMat(GameObject go, Color albedo, Color emission, float alpha = 1f)
    {
        var r   = go.GetComponent<Renderer>();
        if (r == null) return;
        var mat = new Material(Shader.Find("Standard"));
        albedo.a = alpha;
        mat.color = albedo;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", emission);
        if (alpha < 1f)
        {
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;
        }
        r.material = mat;
    }

    static GameObject MakeProjectilePrefab()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "ProjectilePrefab_DO_NOT_DELETE";
        go.transform.localScale = Vector3.one * 0.22f;
        go.SetActive(false); // keep inactive in scene as runtime prefab ref

        // Destroy default SphereCollider
        Object.DestroyImmediate(go.GetComponent<Collider>());

        // Add a giant vertical CapsuleCollider (column of death)
        var cc = go.AddComponent<CapsuleCollider>();
        cc.isTrigger = true;
        cc.radius = 1.5f;                       // Super satisfying wide hit area
        cc.height = 20.0f;                      // Extreme vertical column (covers floor to sky)
        cc.center = Vector3.zero;               // Centered on the bullet

        go.AddComponent<Projectile>();
        SetMat(go, ColProj, ColProj * 3f);

        var rb = go.AddComponent<Rigidbody>();
        rb.useGravity  = false;
        rb.isKinematic = false;

        return go;
    }

    // ── UI helpers ─────────────────────────────────────────────────────────
    static Text MakeText(GameObject parent, string name, Vector2 anchor, Vector2 offset, string txt, int size, TextAnchor align)
    {
        var go    = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt    = go.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot     = anchor;
        rt.anchoredPosition = offset;
        rt.sizeDelta = new Vector2(350f, 32f);

        var t = go.AddComponent<Text>();
        t.text      = txt;
        t.fontSize  = size;
        t.color     = Color.white;
        t.alignment = align;
        t.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return t;
    }

    static GameObject MakePanel(GameObject canvas, string name, Color bg)
    {
        var go = new GameObject(name);
        go.transform.SetParent(canvas.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.3f, 0.35f);
        rt.anchorMax        = new Vector2(0.7f, 0.65f);
        rt.offsetMin        = Vector2.zero;
        rt.offsetMax        = Vector2.zero;
        var img = go.AddComponent<Image>();
        img.color = bg;
        go.SetActive(false);
        return go;
    }
}
#endif
