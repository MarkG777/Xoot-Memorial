using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Puebla con más trampas y contenido. Solo agrega: las plataformas fijas que se cambian por
// otras que se mueven o se caen no se borran, quedan apagadas.
public static partial class XootBuilder
{
    [MenuItem("Xoot/35 Puebla - mas trampas y contenido")]
    public static void AddPueblaContent()
    {
        foreach (string file in new[] { "fumarola_base", "fumarola_chorro_0", "fumarola_chorro_1", "azulejo_talavera" })
            ImportPixel(Pixel + file + ".png", file == "azulejo_talavera" ? new Vector2(0.5f, 0.5f) : new Vector2(0.5f, 0f));

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel3_Puebla.unity");
        var map = GameObject.Find("Mapa").transform;
        if (map.Find("Contenido extra") != null)
        {
            Debug.Log("Puebla ya tiene el contenido extra.");
            return;
        }

        var extra = new GameObject("Contenido extra").transform;
        extra.SetParent(map, false);

        var player = Object.FindAnyObjectByType<PlayerController2D>().transform;
        var level = new LevelContext
        {
            map = extra,
            player = player.gameObject,
            manager = Object.FindAnyObjectByType<LevelManager>(),
            hud = Object.FindAnyObjectByType<HUDController>()
        };
        var cue = CueSource();

        // 1. Plataformas que se mueven (en lugar de tres fijas)
        Moving(extra, TurnOff(map, "Plataforma", 12.5f, 17.6f), 12.5f, 17.6f, 2.8f, new Vector2(1.2f, 0f), 5.5f, 0f);
        Moving(extra, TurnOff(map, "Plataforma", 23.5f, 20.2f), 23.5f, 20.2f, 2.8f, new Vector2(1.2f, 0f), 5f, 0.5f);
        Moving(extra, TurnOff(map, "Plataforma", 8.5f, 27.2f), 8.5f, 27.2f, 2.8f, new Vector2(1.1f, 0f), 5f, 0.25f);

        // 2. Otra plataforma que se cae
        TurnOff(map, "Plataforma", 20f, 9.2f);
        Spawn("PlataformaQueCae", new Vector2(20f, 9.2f), extra);

        // 3. Fumarolas del volcán, con aviso antes de salir
        Vent(extra, level, cue, 18f, 1f, 0f);
        Vent(extra, level, cue, 26.4f, 1f, 2.2f);
        Vent(extra, level, cue, 16f, 10.4f, 1.1f);

        // 4. Nubes de ceniza al subir hacia las cúpulas y lluvia lenta de rocas en lo alto
        var clouds = Bats(level, new Vector2(24f, 17.1f), 4.6f, 2.6f, 8f, new Vector2(-0.1f, 0.2f));
        clouds.name = "Ceniza de las cupulas";
        Set(clouds, "batPrefab", PrefabAsset("NubeDeCeniza").GetComponent<Bat>());
        Set(clouds, "cueSource", cue);
        Set(clouds, "cueClip", Clip("aviso_ceniza"));
        Set(clouds, "player", player);
        Activator(extra, "Zona de ceniza", player, clouds, null, 15.4f, 18.4f);

        var rain = Rocks(level, cue, 11.8f, 16.4f, 31f, 25.8f, 3.2f);
        rain.name = "Lluvia de rocas de las cupulas";
        Activator(extra, "Zona de rocas", player, null, rain, 25.2f, 27f);

        // 5. Seis azulejos de talavera para juntar
        var tiles = new GameObject("AzulejosDeTalavera").transform;
        tiles.SetParent(extra, false);
        var score = Object.FindAnyObjectByType<ScoreManager>();
        foreach (var position in new[]
        {
            new Vector2(14.2f, 2.3f), new Vector2(22f, 11.6f), new Vector2(1.2f, 17f),
            new Vector2(30.4f, 23.8f), new Vector2(11.2f, 28.4f), new Vector2(22.2f, 33.4f)
        })
        {
            var tile = new GameObject("Azulejo");
            tile.transform.SetParent(tiles, false);
            tile.transform.position = position;
            var renderer = Renderer(tile, "Visual", S("azulejo_talavera"), 10);
            renderer.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
            var circle = tile.AddComponent<CircleCollider2D>();
            circle.radius = 0.42f;
            circle.isTrigger = true;
            var script = tile.AddComponent<TalaveraTile>();
            Set(script, "scoreManager", score);
            Set(script, "hud", level.hud);
            Set(script, "pickClip", Clip("llave"));
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Puebla: contenido extra agregado.");
    }

    private static void ImportPixel(string path, Vector2 pivot)
    {
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32f;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    // Apaga (no borra) el objeto del mapa que está en esa posición y lo devuelve
    private static GameObject TurnOff(Transform map, string prefix, float x, float y)
    {
        foreach (Transform child in map)
        {
            if (!child.name.StartsWith(prefix)) continue;
            if (Mathf.Abs(child.position.x - x) > 0.05f || Mathf.Abs(child.position.y - y) > 0.05f) continue;

            child.gameObject.SetActive(false);
            return child.gameObject;
        }

        throw new System.Exception("No se encontró " + prefix + " en " + x + ", " + y);
    }

    private static void Moving(Transform parent, GameObject original, float x, float y, float width, Vector2 distance, float period, float phase)
    {
        var platform = Platform(parent, x, y, width);
        platform.name = "Plataforma que se mueve";
        platform.layer = original.layer;
        // Un tono dorado la distingue de las plataformas fijas
        platform.transform.Find("Visual").GetComponent<SpriteRenderer>().color = new Color(1f, 0.85f, 0.45f);
        var body = platform.GetComponent<Rigidbody2D>();
        if (body == null) body = platform.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        var moving = platform.AddComponent<MovingPlatform>();
        Set(moving, "distance", distance);
        Set(moving, "period", period);
        Set(moving, "startPhase", phase);
    }

    private static void Vent(Transform parent, LevelContext level, AudioSource cue, float x, float floorY, float offset)
    {
        var vent = new GameObject("Fumarola");
        vent.transform.SetParent(parent, false);
        vent.transform.position = new Vector3(x, floorY, 0f);
        Renderer(vent, "Boca", S("fumarola_base"), 3);

        var jet = Renderer(vent, "Chorro", S("fumarola_chorro_0"), 11);
        jet.transform.localPosition = new Vector3(0f, 0.16f, 0f);

        var area = new GameObject("ZonaDeDano");
        area.transform.SetParent(vent.transform, false);
        var box = area.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.5f, 1.7f);
        box.offset = new Vector2(0f, 1.05f);
        area.AddComponent<Hazard>();

        var script = vent.AddComponent<SteamVent>();
        Set(script, "jet", jet);
        Set(script, "damageArea", box);
        Set(script, "levelManager", level.manager);
        Set(script, "player", level.player.transform);
        Set(script, "startOffset", offset);
        Set(script, "cueSource", cue);
        Set(script, "cueClip", Clip("aviso_ceniza"));
        Set(script, "jetFrames", new[] { S("fumarola_chorro_0"), S("fumarola_chorro_1") });
    }

    private static void Activator(Transform parent, string name, Transform player, BatSpawner clouds, TearSpawner rocks, float min, float max)
    {
        var zone = new GameObject(name).AddComponent<HeightActivator>();
        zone.transform.SetParent(parent, false);
        Set(zone, "player", player);
        Set(zone, "clouds", clouds);
        Set(zone, "rocks", rocks);
        Set(zone, "minHeight", min);
        Set(zone, "maxHeight", max);
    }
}
