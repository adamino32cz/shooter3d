#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class ShooterSceneSetup
{
    const string ScenePath = "Assets/Scenes/Shooter3D.unity";

    [MenuItem("Tools/Shooter 3D/Vytvořit scénu")]
    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EnsureFolders();

        var matPlayer = Lit("MatPlayer", new Color(0.35f, 0.7f, 1f), 0.15f);
        var matEnemy = Lit("MatEnemy", new Color(0.95f, 0.35f, 0.25f), 0.1f);
        var matEnemy2 = Lit("MatEnemyAlt", new Color(1f, 0.7f, 0.2f), 0.1f);
        var matMeteor = Lit("MatMeteor", new Color(0.45f, 0.4f, 0.38f), 0f);
        var matLaser = Unlit("MatLaser", new Color(0.4f, 0.9f, 1.4f));
        var matLaserRed = Unlit("MatLaserRed", new Color(1.4f, 0.35f, 0.25f));
        var matStar = Unlit("MatStar", Color.white);
        var matFloor = Lit("MatFloor", new Color(0.10f, 0.09f, 0.18f), 0f);
        var matShield = Unlit("MatShield", new Color(0.3f, 1f, 0.55f, 0.28f));

        var playerBullet = MakeBulletPrefab("PlayerBullet", matLaser, true);
        var enemyBullet = MakeBulletPrefab("EnemyBullet", matLaserRed, false);

        var matBurst = Unlit("MatBurst", new Color(1.6f, 0.7f, 0.25f));
        var matFlash = Unlit("MatFlash", new Color(1.5f, 1.4f, 0.8f));
        var matTrail = Unlit("MatTrail", new Color(0.35f, 0.85f, 1.4f, 0.7f));
        var matNebula = Unlit("MatNebula", new Color(0.18f, 0.08f, 0.32f, 0.55f));

        var playerPf = MakeCraftPrefab("craft_speederA", "PlayerShip", 2.0f, true, matPlayer, playerBullet, matShield, matTrail);
        var gruntPf = MakeCraftPrefab("craft_speederB", "EnemyGrunt", 1.8f, false, matEnemy, enemyBullet, null, null);
        var zigPf = MakeCraftPrefab("craft_speederC", "EnemyZig", 1.8f, false, matEnemy2, enemyBullet, null, null);
        var tankPf = MakeCraftPrefab("craft_cargoA", "EnemyTank", 2.2f, false, matEnemy, enemyBullet, null, null);
        var shootPf = MakeCraftPrefab("craft_miner", "EnemyShooter", 2.0f, false, matEnemy, enemyBullet, null, null);
        var divePf = MakeCraftPrefab("craft_racer", "EnemyDive", 1.7f, false, matEnemy2, enemyBullet, null, null);
        var metPf = MakeCraftPrefab("meteor_detailed", "EnemyMeteor", 2.0f, false, matMeteor, null, null, null);
        var ufoPf = MakeCraftPrefab("craft_speederD", "EnemyUfo", 2.6f, false, matEnemy, enemyBullet, null, null);
        var strafePf = MakeCraftPrefab("craft_racer", "EnemyStrafe", 1.6f, false, matEnemy, enemyBullet, null, null);
        var swarmPf = MakeCraftPrefab("meteor", "EnemySwarm", 0.9f, false, matMeteor, null, null, null);

        // Environment
        var lightGo = new GameObject("Sun");
        var sun = lightGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.7f;
        sun.color = new Color(0.95f, 0.95f, 1f);
        sun.shadows = LightShadows.Soft;
        lightGo.transform.rotation = Quaternion.Euler(42f, -25f, 0f);
        var fillGo = new GameObject("Fill");
        var fill = fillGo.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.55f;
        fill.color = new Color(0.5f, 0.4f, 0.8f);
        fill.shadows = LightShadows.None;
        fillGo.transform.rotation = Quaternion.Euler(20f, 140f, 0f);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.20f, 0.18f, 0.32f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.04f, 0.03f, 0.08f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.005f;

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0f, -6f, 12f);
        floor.transform.localScale = new Vector3(12f, 1f, 18f);
        floor.GetComponent<Renderer>().sharedMaterial = matFloor;
        Object.DestroyImmediate(floor.GetComponent<Collider>());

        MakeStars(matStar);
        MakeBackdrop(matNebula);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.03f, 0.025f, 0.07f);
        cam.fieldOfView = 50f;
        cam.nearClipPlane = 0.2f;
        cam.farClipPlane = 180f;
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 11f, -13f);
        camGo.transform.LookAt(new Vector3(0f, 0.4f, 7f));
        var chase = camGo.AddComponent<ChaseCamera>();

        var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPf);
        player.name = "Player";
        player.transform.position = Vector3.zero;
        var ship = player.GetComponent<PlayerShip>();
        chase.target = player.transform;

        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gm.player = ship;
        gm.playerBullet = playerBullet;
        gm.enemyBullet = enemyBullet;
        gm.enemyPrefabs = new[] { gruntPf, zigPf, tankPf, shootPf, divePf, metPf, ufoPf, strafePf, swarmPf };
        var fx = gmGo.AddComponent<Fx>();
        fx.burstMat = matBurst;
        fx.flashMat = matFlash;
        var demo = gmGo.AddComponent<AutoDemo>();
        demo.player = ship;

        BuildUi(gm);

        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("[Shooter3D] Scéna uložena: " + ScenePath);
    }

    static void EnsureFolders()
    {
        foreach (var d in new[] { "Assets/Materials", "Assets/Prefabs", "Assets/Scenes" })
        {
            if (!AssetDatabase.IsValidFolder(d))
            {
                var parts = d.Split('/');
                var parent = parts[0];
                for (int i = 1; i < parts.Length; i++)
                {
                    var next = parent + "/" + parts[i];
                    if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(parent, parts[i]);
                    parent = next;
                }
            }
        }
    }

    static Material Lit(string name, Color c, float emission)
    {
        var path = "Assets/Materials/" + name + ".mat";
        var sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("Standard");
        var m = new Material(sh);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (emission > 0f)
        {
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * emission);
        }
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static Material Unlit(string name, Color c)
    {
        var path = "Assets/Materials/" + name + ".mat";
        var sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Universal Render Pipeline/Lit");
        var m = new Material(sh);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (c.a < 1f)
        {
            m.SetFloat("_Surface", 1f);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = 3000;
        }
        if (c.maxColorComponent > 1f || name.Contains("Laser"))
        {
            m.EnableKeyword("_EMISSION");
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c);
        }
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    static GameObject MakeBulletPrefab(string name, Material mat, bool fromPlayer)
    {
        var go = new GameObject(name);
        var col = go.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.22f;
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        var pr = go.AddComponent<Projectile>();
        pr.fromPlayer = fromPlayer;
        // Mesh is a child stretched along +Z so LookRotation(velocity) keeps the bolt flying straight.
        var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mesh.name = "Bolt";
        mesh.transform.SetParent(go.transform, false);
        mesh.transform.localPosition = Vector3.zero;
        mesh.transform.localRotation = Quaternion.identity;
        mesh.transform.localScale = new Vector3(0.09f, 0.09f, 0.85f);
        Object.DestroyImmediate(mesh.GetComponent<Collider>());
        mesh.GetComponent<Renderer>().sharedMaterial = mat;
        var path = "Assets/Prefabs/" + name + ".prefab";
        var pf = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return pf;
    }

    static Bounds WorldBounds(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        var bounds = new Bounds(go.transform.position, Vector3.zero);
        bool any = false;
        foreach (var r in rends)
        {
            if (!any) { bounds = r.bounds; any = true; }
            else bounds.Encapsulate(r.bounds);
        }
        return bounds;
    }

    static GameObject MakeCraftPrefab(string model, string prefabName, float size, bool player, Material tint, GameObject bullet, Material shieldMat, Material trailMat)
    {
        var modelPath = "Assets/Models/KenneySpaceKit/" + model + ".fbx";
        var src = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        var root = new GameObject(prefabName);
        if (src != null)
        {
            var vis = (GameObject)PrefabUtility.InstantiatePrefab(src);
            vis.name = "Model";
            vis.transform.SetParent(root.transform, false);
            vis.transform.localRotation = Quaternion.identity;
            var bounds = WorldBounds(vis);
            float m = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
            if (m > 0.01f) vis.transform.localScale = vis.transform.localScale * (size / m);
            // Center the mesh on the root so the nose sits on +Z and guns line up with the muzzle.
            bounds = WorldBounds(vis);
            vis.transform.localPosition -= new Vector3(bounds.center.x, bounds.center.y, bounds.center.z);
            if (tint != null)
            {
                foreach (var r in vis.GetComponentsInChildren<Renderer>())
                    r.sharedMaterial = tint;
            }
        }
        else
        {
            var fallback = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fallback.name = "Model";
            fallback.transform.SetParent(root.transform, false);
            fallback.transform.localScale = new Vector3(size * 0.5f, size * 0.25f, size);
            fallback.GetComponent<Renderer>().sharedMaterial = tint;
            Object.DestroyImmediate(fallback.GetComponent<Collider>());
            Debug.LogWarning("[Shooter3D] Chybí model " + modelPath + ", použito kostka.");
        }

        var box = root.AddComponent<BoxCollider>();
        box.isTrigger = true;
        RecalcBox(root, box);
        var rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        var fitted = WorldBounds(root);
        var muz = new GameObject("Muzzle");
        muz.transform.SetParent(root.transform, false);
        // A bit past the actual nose so the bolt clears the mesh.
        muz.transform.localPosition = new Vector3(0f, fitted.center.y * 0.15f, fitted.max.z + 0.08f);

        var gunL = new GameObject("GunL");
        gunL.transform.SetParent(root.transform, false);
        gunL.transform.localPosition = new Vector3(-Mathf.Max(0.18f, fitted.size.x * 0.22f), muz.transform.localPosition.y, muz.transform.localPosition.z);
        var gunR = new GameObject("GunR");
        gunR.transform.SetParent(root.transform, false);
        gunR.transform.localPosition = new Vector3(Mathf.Max(0.18f, fitted.size.x * 0.22f), muz.transform.localPosition.y, muz.transform.localPosition.z);

        if (player)
        {
            var ps = root.AddComponent<PlayerShip>();
            ps.bulletPrefab = bullet;
            ps.muzzle = muz.transform;
            ps.guns = new[] { gunL.transform, gunR.transform };
            var visT = root.transform.Find("Model");
            if (visT) ps.visual = visT;
            if (shieldMat != null)
            {
                var sh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sh.name = "Shield";
                sh.transform.SetParent(root.transform, false);
                sh.transform.localScale = Vector3.one * (size * 1.15f);
                Object.DestroyImmediate(sh.GetComponent<Collider>());
                sh.GetComponent<Renderer>().sharedMaterial = shieldMat;
                sh.SetActive(false);
                ps.shieldFx = sh;
            }
            var eng = new GameObject("Engine");
            eng.transform.SetParent(root.transform, false);
            eng.transform.localPosition = new Vector3(0f, fitted.center.y * 0.1f, fitted.min.z - 0.05f);
            var tr = eng.AddComponent<TrailRenderer>();
            tr.time = 0.28f;
            tr.startWidth = 0.28f;
            tr.endWidth = 0.01f;
            tr.minVertexDistance = 0.05f;
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tr.receiveShadows = false;
            if (trailMat != null)
            {
                tr.sharedMaterial = trailMat;
                tr.startColor = new Color(0.45f, 0.95f, 1.4f, 0.9f);
                tr.endColor = new Color(0.2f, 0.4f, 1f, 0f);
            }
            var glow = eng.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.range = 3.2f;
            glow.intensity = 1.1f;
            glow.color = new Color(0.4f, 0.8f, 1.3f);
        }
        else
        {
            var es = root.AddComponent<EnemyShip>();
            es.bulletPrefab = bullet;
            es.muzzle = muz.transform;
            var visT = root.transform.Find("Model");
            if (visT) es.visual = visT;
        }

        var path = "Assets/Prefabs/" + prefabName + ".prefab";
        var pf = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return pf;
    }

    static void RecalcBox(GameObject root, BoxCollider box)
    {
        var rends = root.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0)
        {
            box.center = Vector3.zero;
            box.size = Vector3.one;
            return;
        }
        var b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        box.center = root.transform.InverseTransformPoint(b.center);
        var s = b.size;
        // convert world size to local (root has scale 1)
        box.size = s * 0.85f;
    }

    static void MakeStars(Material mat)
    {
        var root = new GameObject("Stars");
        root.AddComponent<Starfield>();
        var rng = new System.Random(42);
        for (int i = 0; i < 280; i++)
        {
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = "star";
            s.transform.SetParent(root.transform, false);
            float x = (float)(rng.NextDouble() * 84 - 42);
            float y = (float)(rng.NextDouble() * 36 - 6);
            float z = (float)(rng.NextDouble() * 120 - 30);
            s.transform.position = new Vector3(x, y, z);
            float sc = (float)(0.03 + rng.NextDouble() * 0.14);
            if (i % 17 == 0) sc *= 1.8f;
            s.transform.localScale = Vector3.one * sc;
            s.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(s.GetComponent<Collider>());
        }
    }

    static void MakeBackdrop(Material mat)
    {
        // Soft nebula planes far behind the playfield.
        var root = new GameObject("Nebula");
        for (int i = 0; i < 3; i++)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "cloud";
            q.transform.SetParent(root.transform, false);
            q.transform.position = new Vector3(i * 18f - 18f, 8f + i * 3f, 70f + i * 8f);
            q.transform.localScale = new Vector3(40f + i * 10f, 22f + i * 6f, 1f);
            q.transform.rotation = Quaternion.Euler(-8f, 12f * (i - 1), 8f * i);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.GetComponent<Renderer>().sharedMaterial = mat;
        }
        var floor = GameObject.Find("Floor");
        if (floor)
        {
            // Keep a faint playfield but push it darker so space reads behind it.
            var r = floor.GetComponent<Renderer>();
            if (r && r.sharedMaterial)
            {
                var c = new Color(0.06f, 0.05f, 0.12f);
                if (r.sharedMaterial.HasProperty("_BaseColor")) r.sharedMaterial.SetColor("_BaseColor", c);
            }
        }
    }

    static Font UiFont()
    {
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    static Text Label(Transform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, int size, Color color, TextAnchor align, FontStyle style = FontStyle.Bold)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(420f, 48f);
        var t = go.AddComponent<Text>();
        t.font = UiFont();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.fontStyle = style;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        var outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.7f);
        outline.effectDistance = new Vector2(1f, -1f);
        return t;
    }

    static Button MakeButton(Transform parent, string name, string caption, Vector2 pos, Vector2 size, Color bg)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.color = bg;
        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = Color.Lerp(bg, Color.white, 0.25f);
        btn.colors = colors;
        var tg = new GameObject("Text");
        tg.transform.SetParent(go.transform, false);
        var trt = tg.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        var t = tg.AddComponent<Text>();
        t.font = UiFont();
        t.text = caption;
        t.fontSize = 22;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.black;
        t.fontStyle = FontStyle.Bold;
        return btn;
    }

    static GameObject Panel(Transform parent, string name, Vector2 size, Color bg)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.color = bg;
        return go;
    }

    static void BuildUi(GameManager gm)
    {
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();

        var gold = new Color(1f, 0.84f, 0.42f);
        var hud = new GameObject("HUD");
        hud.transform.SetParent(canvasGo.transform, false);
        var hudRt = hud.AddComponent<RectTransform>();
        hudRt.anchorMin = Vector2.zero;
        hudRt.anchorMax = Vector2.one;
        hudRt.offsetMin = hudRt.offsetMax = Vector2.zero;
        gm.hudRoot = hud;
        gm.scoreText = Label(hud.transform, "Score", "Skóre  0", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -16), 26, Color.white, TextAnchor.UpperLeft);
        gm.coinsText = Label(hud.transform, "Coins", "Mince  0", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -52), 26, gold, TextAnchor.UpperLeft);
        gm.waveText = Label(hud.transform, "Wave", "Vlna  1", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -16), 28, gold, TextAnchor.UpperCenter);
        gm.livesText = Label(hud.transform, "Lives", "Životy  3", new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -16), 26, Color.white, TextAnchor.UpperRight);
        gm.bannerText = Label(hud.transform, "Banner", "Vlna 1", new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), Vector2.zero, 48, Color.white, TextAnchor.MiddleCenter);
        gm.bannerText.gameObject.SetActive(false);
        hud.SetActive(false);

        var cyan = new Color(0.28f, 0.78f, 1f, 0.92f);
        var panelBg = new Color(0.04f, 0.05f, 0.12f, 0.92f);

        var menu = Panel(canvasGo.transform, "Menu", new Vector2(640, 420), panelBg);
        Label(menu.transform, "Title", "Vesmírná střílečka 3D", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 140), 36, Color.white, TextAnchor.MiddleCenter);
        Label(menu.transform, "Sub", "Sestřel vlny lodí, sbírej mince a vylepšuj si loď mezi vlnami.\nŠipky nebo WASD · mezerník střelba", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 55), 18, new Color(0.8f, 0.8f, 0.9f), TextAnchor.MiddleCenter, FontStyle.Normal);
        gm.highText = Label(menu.transform, "High", "", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), 18, gold, TextAnchor.MiddleCenter);
        gm.btnPlay = MakeButton(menu.transform, "BtnPlay", "Hrát", new Vector2(0, -80), new Vector2(240, 56), cyan);
        gm.menuPanel = menu;

        var shop = Panel(canvasGo.transform, "Shop", new Vector2(640, 520), panelBg);
        Label(shop.transform, "Title", "Obchod", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 210), 36, Color.white, TextAnchor.MiddleCenter);
        gm.shopCoins = Label(shop.transform, "Coins", "Máš 0 mincí.", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 160), 18, gold, TextAnchor.MiddleCenter, FontStyle.Normal);
        gm.btnSpread = MakeButton(shop.transform, "BtnSpread", "Širší palba", new Vector2(0, 90), new Vector2(480, 44), new Color(0.75f, 0.85f, 1f));
        gm.btnRate = MakeButton(shop.transform, "BtnRate", "Rychlejší palba", new Vector2(0, 38), new Vector2(480, 44), new Color(0.75f, 0.85f, 1f));
        gm.btnShield = MakeButton(shop.transform, "BtnShield", "Štít", new Vector2(0, -14), new Vector2(480, 44), new Color(0.75f, 0.85f, 1f));
        gm.btnLife = MakeButton(shop.transform, "BtnLife", "Extra život", new Vector2(0, -66), new Vector2(480, 44), new Color(0.75f, 0.85f, 1f));
        gm.btnNext = MakeButton(shop.transform, "BtnNext", "Další vlna", new Vector2(0, -150), new Vector2(240, 52), cyan);
        shop.SetActive(false);
        gm.shopPanel = shop;

        var over = Panel(canvasGo.transform, "GameOver", new Vector2(640, 360), panelBg);
        Label(over.transform, "Title", "Konec hry", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 110), 36, Color.white, TextAnchor.MiddleCenter);
        gm.overStats = Label(over.transform, "Stats", "", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 30), 20, gold, TextAnchor.MiddleCenter, FontStyle.Normal);
        gm.btnAgain = MakeButton(over.transform, "BtnAgain", "Znovu", new Vector2(0, -80), new Vector2(240, 52), cyan);
        over.SetActive(false);
        gm.overPanel = over;
    }
}
#endif
