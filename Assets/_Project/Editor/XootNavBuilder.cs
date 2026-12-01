using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

// AU: navegación con AI Navigation (NavMesh) en 2D y animales peligrosos que persiguen.
// El NavMesh se construye en el plano del juego: la superficie se gira para que "arriba" mire a la cámara.
public static partial class XootBuilder
{
    private const int WalkableArea = 0;
    private const int NotWalkableArea = 1;
    private const int GroundArea = 3;
    private const float SafeGap = 1.6f;
    private const string EnemyData = Data + "Enemigos/";

    private class Chaser
    {
        public string stats;
        public string[] names;
    }

    [MenuItem("Xoot/50 AU - NavMesh y enemigos que persiguen")]
    public static void BuildNavigation()
    {
        AssetDatabase.Refresh();
        foreach (string frame in new[] { "cascabel_arrastra_0", "cascabel_arrastra_1", "cascabel_arrastra_2", "cascabel_arrastra_3" })
            ImportOaxacaSprite(frame, SpriteAlignment.BottomCenter, false);
        foreach (string frame in new[] { "olvido_0", "olvido_1" })
            ImportOaxacaSprite(frame, SpriteAlignment.Center, false);

        NameGroundArea();
        SmallAgentRadius();
        CreateEnemyStats();
        CreateMistPrefab();

        // Nivel, animales que ahora persiguen y la Niebla del Olvido (posición y patrulla)
        NavigationFor("Nivel1_Queretaro", new Chaser { stats = "Cascabel", names = new[] { "Cascabel 1", "Cascabel 2" } },
            "Niebla_Calma", new Vector2(24f, 13f), new Vector2(-9f, 0f), new Vector2(4f, 2.5f));
        NavigationFor("Nivel2_Guanajuato", new Chaser { stats = "Alacran", names = new[] { "Alacran" } },
            "Niebla_Calma", new Vector2(6f, 24f), new Vector2(0f, 0f), new Vector2(12f, 1.5f));
        NavigationFor("Nivel3_Puebla", new Chaser { stats = "Puma", names = new[] { "Puma" } },
            "Niebla_Brava", new Vector2(26f, 12.5f), new Vector2(-6f, 0.5f), new Vector2(3f, 3.5f));
        NavigationFor("Nivel4_Oaxaca", new Chaser { stats = "MonoArana", names = new[] { "Mono" } },
            "Niebla_Brava", new Vector2(6f, 16.5f), new Vector2(-2f, 0.5f), new Vector2(8f, 2.5f));
        NavigationFor("Nivel5_Yucatan", null,
            "Niebla_Brava", new Vector2(26f, 24f), new Vector2(-8f, 0f), new Vector2(2f, 3f));

        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("AU: NavMesh y enemigos listos.");
    }

    private static void NameGroundArea()
    {
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
        settings.FindProperty("areas").GetArrayElementAtIndex(GroundArea).FindPropertyRelative("name").stringValue = "Suelo de animales";
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    // El margen contra obstáculos lo ponen los propios volúmenes; el radio del agente se deja pequeño
    // porque Unity también agranda los obstáculos con él y taparía las franjas de suelo
    private static void SmallAgentRadius()
    {
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset")[0]);
        settings.FindProperty("m_Settings").GetArrayElementAtIndex(0).FindPropertyRelative("agentRadius").floatValue = 0.1f;
        settings.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
    }

    private static void CreateEnemyStats()
    {
        if (!AssetDatabase.IsValidFolder(EnemyData.TrimEnd('/'))) AssetDatabase.CreateFolder(Data.TrimEnd('/'), "Enemigos");

        Stats("Cascabel", "Víbora de cascabel", false, 0.6f, 1.25f, 3.2f, 3.2f, 2.5f, 0f);
        Stats("Alacran", "Alacrán", false, 1f, 1.7f, 3.2f, 3f, 2.2f, 0f);
        Stats("MonoArana", "Mono araña", false, 1.4f, 2.4f, 4f, 3f, 2f, 1f);
        Stats("Puma", "Puma", false, 1.2f, 2.3f, 5f, 2.1f, 1.8f, 0f, 2.4f);
        Stats("Niebla_Calma", "Niebla del Olvido (niveles fáciles)", true, 0.9f, 1.4f, 4f, 6.5f, 3.5f, 0f);
        Stats("Niebla_Brava", "Niebla del Olvido (niveles difíciles)", true, 1.3f, 2.1f, 5f, 7.5f, 3f, 0f);
        AssetDatabase.SaveAssets();
    }

    private static void Stats(string asset, string displayName, bool flies, float patrol, float chase, float detect,
        float leash, float rest, float hop, float pounce = 0f)
    {
        CreateData<NavEnemyStats>(EnemyData + asset + ".asset", stats =>
        {
            Set(stats, "displayName", displayName);
            Set(stats, "flies", flies);
            Set(stats, "patrolSpeed", patrol);
            Set(stats, "chaseSpeed", chase);
            Set(stats, "detectRadius", detect);
            Set(stats, "leash", leash);
            Set(stats, "restSeconds", rest);
            Set(stats, "hopHeight", hop);
            Set(stats, "pounceDistance", pounce);
        });
    }

    private static void CreateMistPrefab()
    {
        if (PrefabExists("NieblaDelOlvido")) return;

        var mist = new GameObject("NieblaDelOlvido");
        var body = mist.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        var circle = mist.AddComponent<CircleCollider2D>();
        circle.radius = 0.32f;
        circle.offset = new Vector2(0.12f, 0f);
        circle.isTrigger = true;
        var visual = new GameObject("Visual");
        visual.transform.SetParent(mist.transform, false);
        var picture = visual.AddComponent<SpriteRenderer>();
        picture.sprite = S("olvido_0");
        picture.sortingOrder = 12;
        picture.color = new Color(1f, 1f, 1f, 0.93f);
        mist.AddComponent<Hazard>();

        var flip = mist.AddComponent<SpriteFlipbook>();
        Set(flip, "spriteRenderer", picture);
        Set(flip, "frames", new[] { S("olvido_0"), S("olvido_1") });
        Set(flip, "framesPerSecond", 3f);

        var agent = mist.AddComponent<NavMeshAgent>();
        SetUpAgent(agent, 1 << WalkableArea);
        var chaser = mist.AddComponent<NavChaser>();
        Set(chaser, "spriteRenderer", picture);
        Set(chaser, "walkAnimation", flip);
        SavePrefab(mist, "NieblaDelOlvido");
    }

    private static void SetUpAgent(NavMeshAgent agent, int areas)
    {
        agent.enabled = false; // NavChaser lo enciende cuando el NavMesh ya está cargado
        agent.radius = 0.1f;
        agent.height = 0.4f;
        agent.acceleration = 30f;
        agent.angularSpeed = 0f;
        agent.stoppingDistance = 0f;
        agent.autoBraking = true;
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        agent.areaMask = areas;
    }

    private static void NavigationFor(string sceneName, Chaser ground, string mistStats, Vector2 mistHome, Vector2 patrolA, Vector2 patrolB)
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + sceneName + ".unity");
        if (GameObject.Find("Navegacion 2D") != null)
        {
            Debug.Log(sceneName + " ya tiene navegación.");
            return;
        }

        Physics2D.SyncTransforms();
        var map = GameObject.Find("Mapa").transform;
        var player = Object.FindAnyObjectByType<PlayerController2D>().transform;
        var manager = Object.FindAnyObjectByType<LevelManager>();
        var cue = CueSource();
        var solids = SolidPlatforms(map);

        float top = 0f;
        foreach (var solid in solids) top = Mathf.Max(top, solid.max.y);

        // 1. Superficie girada: el "piso" del NavMesh es el plano del juego
        var root = new GameObject("Navegacion 2D");
        root.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        var surface = root.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.overrideVoxelSize = true;
        surface.voxelSize = 0.08f;
        surface.minRegionArea = 0.1f;

        var plane = Child(root.transform, "Plano de vuelo", new Vector3(16f, (top + 3f) / 2f - 1f, 0.05f));
        plane.AddComponent<BoxCollider>().size = new Vector3(32f, top + 3f, 0.1f);

        // 2. Las plataformas son obstáculos: se dejan sin NavMesh, con margen para el cuerpo del enemigo
        var obstacles = Child(root.transform, "Obstaculos", Vector3.zero);
        foreach (var solid in solids)
        {
            float bottom = solid.min.y - 0.35f;
            float ceiling = solid.max.y - 0.05f;
            Volume(obstacles.transform, "Obstaculo", new Vector3(solid.center.x, (bottom + ceiling) / 2f, 0f),
                new Vector3(solid.size.x + 0.6f, ceiling - bottom, 1f), NotWalkableArea);
        }

        // 3. Franjas de suelo para los animales que caminan
        var lanes = Child(root.transform, "Suelo de animales", Vector3.zero);
        var hunters = new List<(GameObject animal, float min, float max)>();
        if (ground != null)
        {
            foreach (var animal in FindAnimals(map, ground.names))
            {
                Vector3 position = animal.transform.position;
                float min, max;
                if (!PlatformSpan(solids, position, out min, out max))
                {
                    Debug.LogError(sceneName + ": sin piso para " + animal.name + " en " + position);
                    continue;
                }

                Volume(lanes.transform, "Franja de " + animal.name, new Vector3((min + max) / 2f, position.y + NavChaser.GroundLane, 0f),
                    new Vector3(max - min, 0.42f, 1f), GroundArea);
                hunters.Add((animal, min + 0.45f, max - 0.45f));
            }
        }

        surface.BuildNavMesh();
        SaveNavMesh(surface, sceneName);

        foreach (var hunter in hunters)
        {
            // Ningún animal llega a un punto seguro: así no se pierde una vida justo al reaparecer
            float min = hunter.min, max = hunter.max;
            Vector3 spot = hunter.animal.transform.position;
            foreach (var safe in Object.FindObjectsByType<Checkpoint>(FindObjectsInactive.Exclude))
            {
                Vector3 point = safe.transform.position;
                if (Mathf.Abs(point.y - spot.y) > 0.6f) continue;
                if (point.x < spot.x) min = Mathf.Max(min, point.x + SafeGap);
                else max = Mathf.Min(max, point.x - SafeGap);
            }

            MakeChaser(hunter.animal, ground.stats, min, max, manager, player, cue);
        }

        // 4. La Niebla del Olvido: vuela y rodea las plataformas
        var extra = new GameObject("Enemigos que navegan").transform;
        extra.SetParent(map, false);
        var mist = Spawn("NieblaDelOlvido", mistHome, extra);
        Link<NavChaser>(mist, ("stats", AssetDatabase.LoadAssetAtPath<NavEnemyStats>(EnemyData + mistStats + ".asset")),
            ("levelManager", manager), ("player", player), ("patrolA", patrolA), ("patrolB", patrolB),
            ("cueSource", cue), ("cueClip", Clip("aviso_sombra")));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log(sceneName + ": navegación lista, " + hunters.Count + " animales persiguen.");
    }

    private static GameObject Child(Transform parent, string name, Vector3 worldPosition)
    {
        var child = new GameObject(name);
        child.transform.position = worldPosition;
        child.transform.rotation = Quaternion.identity;
        child.transform.SetParent(parent, true);
        return child;
    }

    private static void Volume(Transform parent, string name, Vector3 center, Vector3 size, int area)
    {
        var volume = Child(parent, name, center).AddComponent<NavMeshModifierVolume>();
        volume.center = Vector3.zero;
        volume.size = size;
        volume.area = area;
    }

    private static void SaveNavMesh(NavMeshSurface surface, string sceneName)
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project/NavMesh")) AssetDatabase.CreateFolder("Assets/_Project", "NavMesh");
        string path = "Assets/_Project/NavMesh/NavMesh_" + sceneName + ".asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(surface.navMeshData, path);
        EditorUtility.SetDirty(surface);
    }

    // Plataformas y bloques fijos (no cuentan las que se mueven, los empujadores, las rejas ni los muros)
    private static List<Bounds> SolidPlatforms(Transform map)
    {
        var result = new List<Bounds>();
        foreach (var box in map.GetComponentsInChildren<BoxCollider2D>(false))
        {
            if (box.isTrigger || !box.enabled) continue;
            if (box.GetComponentInParent<MovingPlatform>() != null || box.GetComponentInParent<PushBlock>() != null) continue;
            if (box.GetComponentInParent<TimedGate>() != null || box.name.StartsWith("Muro")) continue;
            result.Add(box.bounds);
        }

        return result;
    }

    // Tramo continuo de piso, a la misma altura, donde está parado el animal
    private static bool PlatformSpan(List<Bounds> solids, Vector3 position, out float min, out float max)
    {
        min = float.MaxValue;
        max = float.MinValue;
        var level = new List<Bounds>();
        foreach (var solid in solids)
            if (Mathf.Abs(solid.max.y - position.y) < 0.12f) level.Add(solid);

        foreach (var solid in level)
        {
            if (position.x < solid.min.x - 0.1f || position.x > solid.max.x + 0.1f) continue;
            min = solid.min.x;
            max = solid.max.x;
        }

        if (min > max) return false;

        bool grew = true;
        while (grew)
        {
            grew = false;
            foreach (var solid in level)
            {
                if (solid.min.x > max + 0.05f || solid.max.x < min - 0.05f) continue;
                if (solid.min.x < min - 0.01f) { min = solid.min.x; grew = true; }
                if (solid.max.x > max + 0.01f) { max = solid.max.x; grew = true; }
            }
        }

        return true;
    }

    // Animales activos cuyo nombre empieza igual que alguno de la lista
    private static List<GameObject> FindAnimals(Transform map, string[] names)
    {
        var result = new List<GameObject>();
        foreach (var hazard in map.GetComponentsInChildren<Hazard>(false))
        {
            if (hazard.GetComponent<AnimalInfo>() == null) continue;
            foreach (string name in names)
                if (hazard.name.StartsWith(name)) { result.Add(hazard.gameObject); break; }
        }

        return result;
    }

    // El animal que ya estaba cambia su patrulla simple por la navegación (la anterior queda apagada)
    private static void MakeChaser(GameObject animal, string statsName, float min, float max, LevelManager manager,
        Transform player, AudioSource cue)
    {
        var picture = animal.GetComponentInChildren<SpriteRenderer>();
        var flip = animal.GetComponent<SpriteFlipbook>();
        float left = 2f, right = 2f;

        var patrol = animal.GetComponent<Patroller>();
        if (patrol != null)
        {
            var old = new SerializedObject(patrol);
            left = old.FindProperty("leftDistance").floatValue;
            right = old.FindProperty("rightDistance").floatValue;
            patrol.enabled = false;
        }

        var pouncer = animal.GetComponent<Pouncer>();
        if (pouncer != null)
        {
            var old = new SerializedObject(pouncer);
            left = old.FindProperty("leftDistance").floatValue;
            right = old.FindProperty("rightDistance").floatValue;
            pouncer.enabled = false;
        }

        var agent = animal.AddComponent<NavMeshAgent>();
        SetUpAgent(agent, 1 << GroundArea);
        var chaser = animal.AddComponent<NavChaser>();
        Set(chaser, "stats", AssetDatabase.LoadAssetAtPath<NavEnemyStats>(EnemyData + statsName + ".asset"));
        Set(chaser, "spriteRenderer", picture);
        Set(chaser, "walkAnimation", flip);
        Set(chaser, "levelManager", manager);
        Set(chaser, "player", player);
        Set(chaser, "patrolA", new Vector2(-left, 0f));
        Set(chaser, "patrolB", new Vector2(right, 0f));
        Set(chaser, "minX", min);
        Set(chaser, "maxX", max);

        if (statsName == "Cascabel")
        {
            // La víbora se arrastra al moverse y se queda en guardia al detenerse
            Set(chaser, "stillSprite", S("cascabel_0"));
            Set(flip, "frames", new[] { S("cascabel_arrastra_0"), S("cascabel_arrastra_1"), S("cascabel_arrastra_2"), S("cascabel_arrastra_3") });
            Set(flip, "framesPerSecond", 7f);
        }
        else if (statsName == "Puma")
        {
            Set(chaser, "stillSprite", S("puma_0"));
            Set(chaser, "crouchSprite", S("puma_agazapado"));
            Set(chaser, "leapSprite", S("puma_salto"));
            Set(chaser, "cueSource", cue);
            Set(chaser, "cueClip", Clip("aviso_puma"));
        }
    }
}
