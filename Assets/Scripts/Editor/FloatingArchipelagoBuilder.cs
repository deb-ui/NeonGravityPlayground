using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using WebXR;
using WebXR.Interactions;

public static class FloatingArchipelagoBuilder
{
    private const string ScenePath = "Assets/Scenes/MainPlayground.unity";
    private const string AssetFolder = "Assets/Archipelago";
    private static Mesh cone;
    private static Mesh rock;
    private static Material stone;
    private static Material grass;
    private static Material bark;
    private static Material foliage;
    private static Material energy;
    private static Material dormant;
    private static Material violet;
    private static Material gold;

    [MenuItem("Neon Gravity/Build Floating Archipelago")]
    public static void Build()
    {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Stop Play mode before authoring the archipelago.");
        if (SceneManager.GetActiveScene().path != ScenePath)
            throw new InvalidOperationException("Open MainPlayground before authoring the archipelago.");

        EnsureFolder(AssetFolder);
        cone = CreateMesh("FacetedCone", false);
        rock = CreateMesh("FacetedRock", true);
        stone = Material("ArchipelagoStone", new Color(0.16f, 0.2f, 0.28f), 0f);
        grass = Material("ArchipelagoGrass", new Color(0.2f, 0.43f, 0.37f), 0f);
        bark = Material("ArchipelagoBark", new Color(0.22f, 0.13f, 0.2f), 0f);
        foliage = Material("ArchipelagoFoliage", new Color(0.14f, 0.6f, 0.4f), 0f);
        energy = Material("ArchipelagoEnergy", new Color(0.05f, 0.8f, 1f), 3f);
        dormant = Material("ArchipelagoDormant", new Color(0.12f, 0.2f, 0.35f), 0.3f);
        violet = Material("ArchipelagoViolet", new Color(0.65f, 0.22f, 1f), 2f);
        gold = Material("ArchipelagoGold", new Color(1f, 0.6f, 0.15f), 2f);

        string[] replaced = { "Main Camera", "Arena", "GravityCore", "GameManager",
            "Floating Archipelago", "WebXRCameraSet" };
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (replaced.Contains(root.name))
                UnityEngine.Object.DestroyImmediate(root);
        }
        Transform world = new GameObject("Floating Archipelago").transform;
        Transform central = Island(world, "Central Island", Vector3.zero, 80f, grass);
        Transform crystal = Island(world, "Crystal Spire", new Vector3(68f, 0f, 0f), 26f, stone);
        Transform forest = Island(world, "Forest Grove", new Vector3(-68f, 0f, 0f), 26f, grass);
        Transform observatory = Island(world, "Observatory", new Vector3(0f, 0f, 68f), 26f, stone);
        Bridge(world, "Crystal Energy Bridge", new Vector3(47.5f, 0f, 0f), true);
        Bridge(world, "Forest Energy Bridge", new Vector3(-47.5f, 0f, 0f), true);
        Bridge(world, "Observatory Energy Bridge", new Vector3(0f, 0f, 47.5f), false);

        var random = new System.Random(2026);
        Decorate(central, random, 80f, 28, true);
        Decorate(crystal, random, 26f, 12, false);
        Decorate(forest, random, 26f, 18, true);
        Decorate(observatory, random, 26f, 10, false);
        Shape(crystal, "Crystal Spire Landmark", new Vector3(5f, 0f, 3f),
            new Vector3(5f, 16f, 5f), cone, violet, true);
        for (int i = 0; i < 5; i++)
        {
            float angle = i * Mathf.PI * 2f / 5f;
            Shape(crystal, "Crystal Shard " + i, new Vector3(5f + Mathf.Cos(angle) * 5f, 0f,
                3f + Mathf.Sin(angle) * 5f), new Vector3(1.5f, 4f + i, 1.5f), cone, violet, true);
        }
        Tree(forest, new Vector3(-5f, 0f, 4f), 8f);
        Observatory(observatory);
        ArchipelagoLocomotion player = Player();
        Beacon(crystal, new Vector3(-7f, 0f, 0f), player, violet);
        Beacon(forest, new Vector3(7f, 0f, 0f), player, energy);
        Beacon(observatory, new Vector3(0f, 0f, -7f), player, gold);
        Sign(central, "FLOATING ARCHIPELAGO",
            "Left stick: move | Right stick: 45-degree turn\nDesktop: WASD | Hold right mouse: look\nCross each bridge and awaken the three beacons",
            new Vector3(0f, 2.8f, -4f));
        Sign(crystal, "CRYSTAL SPIRE", "Approach the energy beacon", new Vector3(-8f, 2.5f, 4f), 90f);
        Sign(forest, "FOREST GROVE", "Approach the energy beacon", new Vector3(8f, 2.5f, -4f), -90f);
        Sign(observatory, "OBSERVATORY", "Approach the energy beacon", new Vector3(0f, 2.5f, -4f));
        Lighting();

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.bundleVersion = "0.2";
        PlayerSettings.WebGL.template = "PROJECT:WebXR2020";
        // Fallback decompresses in the browser because Pages cannot set Content-Encoding.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
        Validate();
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }

    private static Material Material(string name, Color color, float emission)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new InvalidOperationException("URP Lit shader is unavailable.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.15f);
        material.SetColor("_EmissionColor", color * emission);
        if (emission > 0f)
            material.EnableKeyword("_EMISSION");
        else
            material.DisableKeyword("_EMISSION");
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Mesh CreateMesh(string name, bool doubleEnded)
    {
        string path = AssetFolder + "/" + name + ".asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
            return existing;
        var vertices = new List<Vector3>();
        const int sides = 8;
        for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides;
            float b = (i + 1) * Mathf.PI * 2f / sides;
            Vector3 p = new Vector3(Mathf.Cos(a) * 0.5f, doubleEnded ? 0.5f : 0f, Mathf.Sin(a) * 0.5f);
            Vector3 q = new Vector3(Mathf.Cos(b) * 0.5f, doubleEnded ? 0.5f : 0f, Mathf.Sin(b) * 0.5f);
            vertices.Add(p);
            vertices.Add(Vector3.up);
            vertices.Add(q);
            vertices.Add(q);
            vertices.Add(Vector3.zero);
            vertices.Add(p);
        }
        Mesh mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(Enumerable.Range(0, vertices.Count).ToArray(), 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static GameObject Box(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        go.isStatic = true;
        return go;
    }

    private static GameObject Shape(Transform parent, string name, Vector3 position,
        Vector3 scale, Mesh mesh, Material material, bool collider)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = material;
        if (collider)
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        go.isStatic = true;
        return go;
    }

    private static Transform Island(Transform world, string name, Vector3 position, float width, Material top)
    {
        Transform island = new GameObject(name).transform;
        island.SetParent(world, false);
        island.localPosition = position;
        Box(island, "Walkable Surface", new Vector3(0f, -1f, 0f), new Vector3(width, 2f, width), top);
        GameObject underside = Shape(island, "Floating Faceted Bedrock", new Vector3(0f, -2f, 0f),
            new Vector3(width * 1.35f, width * 0.45f, width * 1.35f), cone, stone, false);
        underside.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
        Particles(island, width);
        return island;
    }

    private static void Bridge(Transform world, string name, Vector3 center, bool eastWest)
    {
        Transform bridge = new GameObject(name).transform;
        bridge.SetParent(world, false);
        bridge.localPosition = center;
        if (eastWest)
            bridge.localRotation = Quaternion.Euler(0f, 90f, 0f);
        Box(bridge, "Walkable Energy Deck", new Vector3(0f, -0.15f, 0f),
            new Vector3(5f, 0.3f, 15.5f), energy);
        for (int side = -1; side <= 1; side += 2)
        {
            Box(bridge, "Energy Guardrail", new Vector3(side * 2.5f, 0.6f, 0f),
                new Vector3(0.2f, 1.2f, 15.5f), energy);
            for (int i = 0; i < 4; i++)
                Box(bridge, "Bridge Pylon", new Vector3(side * 2.5f, 0.65f, -6f + i * 4f),
                    new Vector3(0.35f, 1.3f, 0.35f), stone);
        }
    }

    private static void Decorate(Transform island, System.Random random, float width, int count, bool trees)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 p = new Vector3(((float)random.NextDouble() - 0.5f) * (width - 6f), 0f,
                ((float)random.NextDouble() - 0.5f) * (width - 6f));
            // Keep the bridge exits, beacon routes, and central spawn clear.
            if (Mathf.Abs(p.x) < 4f || Mathf.Abs(p.z) < 4f || (width > 30f && p.magnitude < 15f))
                continue;
            float size = 1.5f + (float)random.NextDouble() * 2.5f;
            if (trees && i % 2 == 0)
                Tree(island, p, size * 2f);
            else
                Shape(island, "Low Poly Rock " + i, p, new Vector3(size, size * 0.8f, size), rock, stone, true);
        }
    }

    private static void Tree(Transform island, Vector3 position, float height)
    {
        Transform tree = new GameObject("Low Poly Tree").transform;
        tree.SetParent(island, false);
        tree.localPosition = position;
        Box(tree, "Trunk", new Vector3(0f, height * 0.25f, 0f),
            new Vector3(0.6f, height * 0.5f, 0.6f), bark);
        Shape(tree, "Faceted Canopy", Vector3.up * height * 0.3f,
            new Vector3(height * 0.65f, height * 0.7f, height * 0.65f), cone, foliage, false);
    }

    private static void Observatory(Transform island)
    {
        Transform landmark = new GameObject("Observatory Landmark").transform;
        landmark.SetParent(island, false);
        landmark.localPosition = new Vector3(0f, 0f, 5f);
        Box(landmark, "Telescope Pedestal", Vector3.up * 1.5f, new Vector3(2f, 3f, 2f), stone);
        GameObject scope = Box(landmark, "Telescope", new Vector3(0f, 3.5f, 0f), new Vector3(1.5f, 1.5f, 6f), gold);
        scope.transform.localRotation = Quaternion.Euler(-30f, 25f, 0f);
        for (int i = 0; i < 16; i++)
        {
            float angle = i * 360f / 16;
            GameObject ring = Box(landmark, "Star Ring Segment", new Vector3(Mathf.Sin(angle * Mathf.Deg2Rad) * 6f,
                0.15f, Mathf.Cos(angle * Mathf.Deg2Rad) * 6f), new Vector3(2.4f, 0.3f, 0.3f), gold);
            ring.transform.localRotation = Quaternion.Euler(0f, angle, 0f);
        }
    }

    private static void Particles(Transform island, float width)
    {
        GameObject go = new GameObject("Floating Energy Particles");
        go.transform.SetParent(island, false);
        go.transform.localPosition = Vector3.up * 2f;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.startLifetime = 10f;
        main.startSpeed = 0.25f;
        main.startSize = 0.12f;
        main.maxParticles = 24;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.prewarm = true;
        var emission = ps.emission;
        emission.rateOverTime = 2f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(width - 4f, 3f, width - 4f);
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.y = 0.25f;
        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.mesh = rock;
        renderer.sharedMaterial = energy;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        ps.Play();
    }

    private static ArchipelagoLocomotion Player()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Packages/com.de-panther.webxr-interactions/Runtime/Prefabs/WebXRCameraSet.prefab");
        if (prefab == null)
            throw new InvalidOperationException("De-Panther WebXRCameraSet prefab is unavailable.");
        GameObject rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        PrefabUtility.UnpackPrefabInstance(rig, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        rig.name = "WebXRCameraSet";
        rig.transform.position = new Vector3(0f, 0.1f, -12f);
        foreach (ControllerInteraction interaction in rig.GetComponentsInChildren<ControllerInteraction>(true))
            UnityEngine.Object.DestroyImmediate(interaction);
        foreach (FixedJoint joint in rig.GetComponentsInChildren<FixedJoint>(true))
            UnityEngine.Object.DestroyImmediate(joint);
        foreach (WebXRController controller in rig.GetComponentsInChildren<WebXRController>(true))
        {
            foreach (Transform child in controller.transform.Cast<Transform>().ToArray())
                UnityEngine.Object.DestroyImmediate(child.gameObject);
        }
        Camera camera = rig.GetComponentInChildren<Camera>();
        camera.transform.localPosition = Vector3.up * 1.65f;
        camera.nearClipPlane = 0.05f;
        camera.farClipPlane = 250f;
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
        var cameraSettings = camera.GetComponent<WebXRCameraSettings>();
        cameraSettings.NormalClearFlags = CameraClearFlags.SolidColor;
        cameraSettings.VRClearFlags = CameraClearFlags.SolidColor;
        cameraSettings.NormalBackgroundColor = new Color(0.035f, 0.055f, 0.12f);
        cameraSettings.VRBackgroundColor = cameraSettings.NormalBackgroundColor;
        CharacterController body = rig.AddComponent<CharacterController>();
        body.height = 1.65f;
        body.radius = 0.25f;
        body.center = new Vector3(0f, 0.875f, 0f);
        body.skinWidth = 0.05f;
        body.stepOffset = 0.25f;
        ArchipelagoLocomotion locomotion = rig.AddComponent<ArchipelagoLocomotion>();
        WebXRController left = rig.GetComponentsInChildren<WebXRController>().Single(c => c.hand == WebXRControllerHand.LEFT);
        WebXRController right = rig.GetComponentsInChildren<WebXRController>().Single(c => c.hand == WebXRControllerHand.RIGHT);
        GameObject leftVisual = Box(left.transform, "Left Energy Hand", Vector3.zero, new Vector3(0.08f, 0.08f, 0.16f), energy);
        GameObject rightVisual = Box(right.transform, "Right Energy Hand", Vector3.zero, new Vector3(0.08f, 0.08f, 0.16f), violet);
        foreach (GameObject visual in new[] { leftVisual, rightVisual })
        {
            visual.isStatic = false;
            UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.SetActive(false);
        }
        SetReferences(locomotion, ("playerCamera", camera), ("leftController", left), ("rightController", right),
            ("leftVisual", leftVisual), ("rightVisual", rightVisual));
        return locomotion;
    }

    private static void Beacon(Transform island, Vector3 position, ArchipelagoLocomotion player, Material lit)
    {
        Transform beacon = new GameObject("Energy Beacon").transform;
        beacon.SetParent(island, false);
        beacon.localPosition = position;
        Box(beacon, "Beacon Plinth", Vector3.up * 0.3f, new Vector3(1.4f, 0.6f, 1.4f), stone);
        GameObject core = Shape(beacon, "Beacon Crystal", Vector3.up * 0.6f,
            new Vector3(0.8f, 1.8f, 0.8f), rock, dormant, false);
        Light light = beacon.gameObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = lit.GetColor("_BaseColor");
        light.range = 8f;
        light.intensity = 3f;
        light.shadows = LightShadows.None;
        light.enabled = false;
        AudioSource audio = beacon.gameObject.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.spatialBlend = 1f;
        audio.minDistance = 2f;
        audio.maxDistance = 20f;
        EnergyBeacon behaviour = beacon.gameObject.AddComponent<EnergyBeacon>();
        SetReferences(behaviour, ("player", player), ("crystal", core.GetComponent<Renderer>()),
            ("beaconLight", light), ("chime", audio), ("activatedMaterial", lit));
    }

    private static void SetReferences(UnityEngine.Object target, params (string name, UnityEngine.Object value)[] references)
    {
        SerializedObject serialized = new SerializedObject(target);
        foreach (var reference in references)
            serialized.FindProperty(reference.name).objectReferenceValue = reference.value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Sign(Transform parent, string title, string instructions, Vector3 position, float yaw = 0f)
    {
        GameObject go = new GameObject(title + " Sign");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        TextMesh text = go.AddComponent<TextMesh>();
        text.text = title + "\n" + instructions;
        text.characterSize = 0.05f;
        text.fontSize = 48;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = new Color(0.65f, 0.95f, 1f);
    }

    private static void Lighting()
    {
        Light sun = GameObject.Find("Directional Light").GetComponent<Light>();
        sun.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
        sun.color = new Color(1f, 0.82f, 0.65f);
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.35f, 0.42f, 0.6f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.035f, 0.055f, 0.12f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 100f;
        RenderSettings.fogEndDistance = 240f;
    }

    [MenuItem("Neon Gravity/Validate Floating Archipelago")]
    public static void Validate()
    {
        Physics.SyncTransforms();
        if (!EditorBuildSettings.scenes.Any(s => s.enabled && s.path == ScenePath))
            throw new InvalidOperationException("MainPlayground is not enabled in build settings.");
        GameObject world = GameObject.Find("Floating Archipelago");
        if (world == null || world.transform.childCount != 7)
            throw new InvalidOperationException("Expected four islands and three energy bridges.");
        Bounds central = GameObject.Find("Floating Archipelago/Central Island/Walkable Surface").GetComponent<Collider>().bounds;
        if (Mathf.Abs(central.size.x - 80f) > 0.01f || Mathf.Abs(central.size.z - 80f) > 0.01f)
            throw new InvalidOperationException("Central island must measure 80 x 80 meters.");
        ArchipelagoLocomotion player = UnityEngine.Object.FindFirstObjectByType<ArchipelagoLocomotion>();
        if (player == null || !player.enabled || player.PlayerCamera == null ||
            player.LeftController == null || player.RightController == null ||
            !player.GetComponent<CharacterController>().enabled ||
            player.LeftController.hand != WebXRControllerHand.LEFT ||
            player.RightController.hand != WebXRControllerHand.RIGHT)
            throw new InvalidOperationException("WebXR rig or locomotion references are missing.");
        if (world.GetComponentsInChildren<EnergyBeacon>().Length != 3)
            throw new InvalidOperationException("Expected exactly three energy beacons.");
        foreach (EnergyBeacon beacon in world.GetComponentsInChildren<EnergyBeacon>())
        {
            SerializedObject serialized = new SerializedObject(beacon);
            foreach (string field in new[] { "player", "crystal", "beaconLight", "chime", "activatedMaterial" })
                if (serialized.FindProperty(field).objectReferenceValue == null)
                    throw new InvalidOperationException("Beacon is missing " + field);
        }
        foreach (Transform islandOrBridge in world.transform)
            if (!islandOrBridge.GetComponentsInChildren<Collider>().Any(c => c.enabled && !c.isTrigger))
                throw new InvalidOperationException(islandOrBridge.name + " has no active walkable collider.");
        if (!GameObject.Find("Directional Light").GetComponent<Light>().enabled)
            throw new InvalidOperationException("Directional lighting is disabled.");
        Debug.Log("Floating Archipelago validated: 80x80m central island, 3 satellite islands, 3 bridges, 3 wired beacons, active WebXR rig and lighting.");
    }
}
