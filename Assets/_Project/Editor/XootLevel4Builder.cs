using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Herramienta de editor: contenido y escena del Nivel 4 (Oaxaca). Solo agrega.
public static partial class XootBuilder
{
    // ---------------------------------------------------------------- arte, datos y prefabs
    [MenuItem("Xoot/37 Nivel 4 - crear contenido de Oaxaca")]
    public static void CreateLevel4Content()
    {
        ImportOaxacaArt();
        ImportPhoto("fondo_oaxaca_ciudad.png", 1720f / 30f);
        ImportPhoto("foto_liebre.jpg", 100f);
        CreatePlaceFacts();

        FolderlessPuzzle("Q10_Ofrenda", p =>
        {
            Set(p, "type", (int)PuzzleData.PuzzleType.Choice);
            Set(p, "title", "La repisa de la ofrenda");
            Set(p, "question", "En la ofrenda las cosas siguen un orden que se repite. ¿Qué va en el cuadro con la pregunta?");
            Set(p, "options", new[] { "Flor de cempasúchil", "Vela", "Pan de muerto" });
            Set(p, "correctChoice", 0);
            Set(p, "picture", S("ofrenda_patron"));
            Set(p, "optionPictures", new[] { S("ofrenda_0"), S("ofrenda_1"), S("ofrenda_2") });
        });
        FolderlessPuzzle("Q11_Anio", p =>
        {
            Set(p, "type", (int)PuzzleData.PuzzleType.Code);
            Set(p, "title", "La caja de barro negro");
            Set(p, "question", "Pide un año de 4 números. ¿Qué año estaba escrito detrás de la fotografía?");
            Set(p, "code", "1806");
        });
        FolderlessPuzzle("Q12_Nahual", p =>
        {
            Set(p, "type", (int)PuzzleData.PuzzleType.Order);
            Set(p, "title", "El relato revuelto");
            Set(p, "question", "Las hojas del relato se revolvieron. Ponlas en orden.");
            Set(p, "options", new[] { "Cae la noche", "Toma forma de animal", "Al amanecer vuelve a ser persona" });
            Set(p, "displayOrder", new[] { 1, 2, 0 });
        });

        CreateData<LegendData>(Data + "Leyendas/Nahual.asset", legend =>
        {
            Set(legend, "legendName", "El Nahual");
            Set(legend, "regionName", "Oaxaca");
            Set(legend, "letterText", "«Para quien quiera recordar:\n\nEn Oaxaca se cuenta que hay quienes cambian de forma por la noche: los nahuales. En unos relatos asustan y en otros cuidan a su gente.\n\nEl olvido lo confundió y ya no sabe quién es. Escucha su historia completa para que vuelva a ser él.»");
            Set(legend, "menuText", "En Oaxaca y en otras partes de México se habla del nahual: una persona que puede tomar la forma de un animal. También se cuenta que cada quien tiene un animal compañero, la tona.\n\nLos relatos cambian mucho de un pueblo a otro: en unos el nahual da miedo y en otros protege a su comunidad.");
            Set(legend, "picture", S("nahual_0"));
        });

        CreateData<LevelData>(Data + "Nivel4_Oaxaca.asset", level =>
        {
            Set(level, "levelName", "Nivel 4");
            Set(level, "regionName", "Oaxaca");
            Set(level, "introText", "«Mi amigo decía que las ofrendas se ponen para no olvidar.»\n\nAquí vive la liebre de Tehuantepec: brinca de repente, no la pises. Las plumas del Nahual brillan en el suelo antes de caer.");
            Set(level, "requiredKeys", 3);
            Set(level, "memoryFragmentText", "Entre velas y flores naranjas, alguien acomoda una fotografía...");
            Set(level, "memoryText", "Por primera vez ves con claridad a tu amigo. Acomoda flores en una ofrenda y esconde algo debajo.\n\n«¿Fuiste tú quien dejó escondidos estos recuerdos?»");
            Set(level, "completedText", "El Nahual vuelve a ser él mismo y ya recuperaste cuatro recuerdos de tu amigo.\n\nContinuará: el viaje sigue hacia Yucatán.");
            Set(level, "nextSceneName", "Cierre");
        });
        SetLevelLegend("Nivel4_Oaxaca", "Nahual");

        CreateData<AnimalData>(Data + "Animal_Liebre.asset", animal =>
        {
            Set(animal, "commonName", "Liebre de Tehuantepec");
            Set(animal, "species", "Lepus flavigularis");
            Set(animal, "facts", "Solo vive en una pequeña zona del Istmo de Tehuantepec, en Oaxaca. Está en peligro de extinción: hay que cuidarla. ¡No la pises! Brinca de repente.");
            Set(animal, "picture", S("liebre_0"));
        });
        SetCardPhoto("Animal_Liebre", "foto_liebre.jpg");

        CreateLevel4Prefabs();
        AssetDatabase.SaveAssets();
        Debug.Log("Contenido de Oaxaca listo.");
    }

    private static void ImportOaxacaArt()
    {
        AssetDatabase.Refresh();
        foreach (string name in new[] { "oax_top", "oax_fill", "oax_platform", "oax_platform_cracked", "bg_oaxaca" })
            ImportOaxacaSprite(name, SpriteAlignment.Center, true);
        foreach (string name in new[] { "oax_chest_closed", "oax_chest_open", "oax_door_closed", "oax_door_open", "liebre_0", "liebre_1" })
            ImportOaxacaSprite(name, SpriteAlignment.BottomCenter, false);
        foreach (string name in new[] { "nahual_0", "nahual_1", "nahual_2", "sombra_0", "sombra_1", "pluma", "pluma_aviso",
            "flor_cempasuchil", "ofrenda_0", "ofrenda_1", "ofrenda_2", "ofrenda_patron" })
            ImportOaxacaSprite(name, SpriteAlignment.Center, false);
    }

    private static void ImportOaxacaSprite(string name, SpriteAlignment alignment, bool tiled)
    {
        string path = Pixel + name + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.wrapMode = tiled ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = tiled ? SpriteMeshType.FullRect : SpriteMeshType.Tight;
        settings.spriteAlignment = (int)alignment;
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    private static void CreateLevel4Prefabs()
    {
        if (!PrefabExists("Liebre"))
        {
            var hare = new GameObject("Liebre");
            var body = hare.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            Box(hare, new Vector2(0.62f, 0.5f), new Vector2(0.03f, 0.3f), true);
            var visual = Renderer(hare, "Visual", S("liebre_0"), 9);
            hare.AddComponent<Hazard>();
            var flip = hare.AddComponent<SpriteFlipbook>();
            Set(flip, "spriteRenderer", visual);
            Set(flip, "frames", new[] { S("liebre_0"), S("liebre_1") });
            Set(flip, "framesPerSecond", 3.5f);
            var patrol = hare.AddComponent<Patroller>();
            Set(patrol, "spriteRenderer", visual);
            Set(patrol, "walkAnimation", flip);

            var label = new GameObject("Especie");
            label.transform.SetParent(hare.transform, false);
            label.transform.localPosition = new Vector3(0f, 1.45f, 0f);
            var text = label.AddComponent<TextMeshPro>();
            text.fontSize = 3.2f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(1f, 0.9f, 0.55f);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.rectTransform.sizeDelta = new Vector2(7f, 0.6f);
            text.GetComponent<MeshRenderer>().sortingOrder = 14;
            var info = hare.AddComponent<AnimalInfo>();
            Set(info, "animal", AssetDatabase.LoadAssetAtPath<AnimalData>(Data + "Animal_Liebre.asset"));
            Set(info, "speciesLabel", text);
            SavePrefab(hare, "Liebre");
        }

        if (!PrefabExists("PlumaNahual"))
        {
            var feather = new GameObject("PlumaNahual");
            var body = feather.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var circle = feather.AddComponent<CircleCollider2D>();
            circle.radius = 0.22f;
            circle.isTrigger = true;
            var drop = Renderer(feather, "Visual", S("pluma"), 11);
            var mark = Renderer(feather, "Aviso", S("pluma_aviso"), 8);
            feather.AddComponent<Hazard>();
            var script = feather.AddComponent<TearDrop>();
            Set(script, "dropRenderer", drop);
            Set(script, "warningMark", mark);
            Set(script, "dropCollider", circle);
            SavePrefab(feather, "PlumaNahual");
        }

        if (!PrefabExists("LanzaPlumas"))
        {
            var spawner = new GameObject("LanzaPlumas");
            var script = spawner.AddComponent<TearSpawner>();
            Set(script, "tearPrefab", PrefabAsset("PlumaNahual").GetComponent<TearDrop>());
            SavePrefab(spawner, "LanzaPlumas");
        }

        if (!PrefabExists("SombraNahual"))
        {
            var shadow = new GameObject("SombraNahual");
            var body = shadow.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var circle = shadow.AddComponent<CircleCollider2D>();
            circle.radius = 0.28f;
            circle.isTrigger = true;
            var visual = Renderer(shadow, "Visual", S("sombra_0"), 11);
            shadow.AddComponent<Hazard>();
            var bat = shadow.AddComponent<Bat>();
            Set(bat, "spriteRenderer", visual);
            Set(bat, "waveAmplitude", 0.06f);
            var flip = shadow.AddComponent<SpriteFlipbook>();
            Set(flip, "spriteRenderer", visual);
            Set(flip, "frames", new[] { S("sombra_0"), S("sombra_1") });
            Set(flip, "framesPerSecond", 7f);
            SavePrefab(shadow, "SombraNahual");
        }
    }

    private static void Hare(LevelContext level, AnimalGuide guide, string name, float x, float floorY, float reach, bool startLeft, float rest)
    {
        var hare = Spawn("Liebre", new Vector2(x, floorY), level.map, name);
        Link<Patroller>(hare, ("leftDistance", reach), ("rightDistance", reach), ("speed", 1.1f), ("pauseTime", 1.2f),
            ("startToTheLeft", startLeft), ("hopHeight", 0.9f), ("hopSeconds", 0.55f), ("restBetweenHops", rest));
        Link<AnimalInfo>(hare, ("guide", guide), ("player", level.player.transform));
    }

    private static TearSpawner Feathers(LevelContext level, AudioSource cue, float minX, float maxX, float startY, float floorY, float interval)
    {
        var spawner = Spawn("LanzaPlumas", new Vector2((minX + maxX) / 2f, startY), level.map);
        return Link<TearSpawner>(spawner, ("levelManager", level.manager), ("player", level.player.transform),
            ("minX", minX), ("maxX", maxX), ("startY", startY), ("floorY", floorY), ("interval", interval), ("warningTime", 1.05f),
            ("fallSpeed", 5.2f), ("aimAtPlayerChance", 0.35f), ("cueSource", cue), ("cueClip", Clip("aviso_pluma")));
    }

    private static BatSpawner Shadows(LevelContext level, AudioSource cue, string name, Vector2 position, float interval, float speed, float life)
    {
        var spawner = Bats(level, position, interval, speed, life, new Vector2(-0.05f, 0.1f));
        spawner.name = name;
        Set(spawner, "batPrefab", PrefabAsset("SombraNahual").GetComponent<Bat>());
        Set(spawner, "cueSource", cue);
        Set(spawner, "cueClip", Clip("aviso_sombra"));
        Set(spawner, "player", level.player.transform);
        return spawner;
    }

    // ---------------------------------------------------------------- escena
    [MenuItem("Xoot/38 Nivel 4 - construir Oaxaca")]
    public static void BuildLevel4()
    {
        const string name = "Nivel4_Oaxaca";
        if (!CanBuild(name)) return;

        var level = BeginLevel(name, new Vector2(2f, 1.05f), 32f, 42f, "musica_oaxaca", Color.white,
            Pixel + "bg_oaxaca.png", "bg_oaxaca");
        var map = level.map;
        var cue = CueSource();

        var guide = new GameObject("GuiaDeFauna").AddComponent<AnimalGuide>();
        Set(guide, "hud", level.hud);
        Set(guide, "levelManager", level.manager);

        // Zona 1: la plaza, con dos fosas y tres liebres
        Ground(map, 0f, 9f, 1f, 3f);
        Ground(map, 9f, 11.4f, -0.4f, 1.6f);
        Spikes(map, 10.2f, -0.4f, 2.4f);
        Ground(map, 11.4f, 20f, 1f, 3f);
        Ground(map, 20f, 22.4f, -0.4f, 1.6f);
        Spikes(map, 21.2f, -0.4f, 2.4f);
        Ground(map, 22.4f, 32f, 1f, 3f);
        Hare(level, guide, "Liebre 1", 6f, 1f, 1.2f, false, 1.3f);
        Hare(level, guide, "Liebre 2", 15.8f, 1f, 2f, true, 0.9f);
        Hare(level, guide, "Liebre 3", 26f, 1f, 1.8f, false, 1f);

        Platform(map, 29f, 2.8f, 4f);
        Platform(map, 24.8f, 4.4f, 3f);
        Spawn("PlataformaQueCae", new Vector2(20.8f, 5.8f), map);
        Platform(map, 16f, 7f, 6f);
        SafePoint(level, 17.6f, 7f);
        Moving(map, map.gameObject, 11f, 8.4f, 2.8f, new Vector2(1.2f, 0f), 5f, 0f);
        Platform(map, 5f, 9.8f, 6f);
        Chest(level, 3.2f, 9.8f, "Q10_Ofrenda", "Pista 1: la fotografía",
            "En el cofre hay una foto de dos amigos junto a una estatua. Atrás dice: «Aquí nació, en 1806, alguien tan terco como tú».", "Cofre 1 (barro negro)");
        SafePoint(level, 6.4f, 9.8f);

        // Zona 2: las terrazas
        Platform(map, 9.5f, 11.4f, 3f);
        Moving(map, map.gameObject, 14f, 12.8f, 2.4f, new Vector2(0f, 1f), 5.5f, 0.75f);
        Platform(map, 19f, 14.4f, 3f);
        Platform(map, 25f, 15.8f, 6f);
        SafePoint(level, 23f, 15.8f);
        Gate(level, 25.2f, 15.8f, 0.5f);
        Chest(level, 27.2f, 15.8f, "Q11_Anio", "Pista 2: la libreta",
            "En la caja hay una libreta: «En la ofrenda pondré tu foto. Mientras alguien se acuerde, nadie se va del todo».", "Cofre 2 (terraza)");
        Platform(map, 20.5f, 17.4f, 2.5f);
        Spawn("PlataformaQueCae", new Vector2(16.8f, 18.8f), map);
        Platform(map, 12f, 20.2f, 6f);
        Hare(level, guide, "Liebre 4", 11.6f, 20.2f, 1.4f, true, 0.9f);
        Platform(map, 6.5f, 21.6f, 3f);
        Platform(map, 2.6f, 23f, 4.5f);
        SafePoint(level, 3.8f, 23f);

        // Zona 3: las ofrendas altas
        Platform(map, 7.8f, 24.4f, 3f);
        Moving(map, map.gameObject, 13f, 25.6f, 2.8f, new Vector2(1.2f, 0f), 4.8f, 0.5f);
        Platform(map, 18.5f, 27f, 5f);
        SafePoint(level, 17f, 27f);
        Spikes(map, 19.6f, 27f, 1f);
        Spawn("PlataformaQueCae", new Vector2(23.5f, 28.2f), map);
        Platform(map, 28.5f, 29.4f, 5f);
        SafePoint(level, 27.2f, 29.4f);
        Chest(level, 30.2f, 29.4f, "Q12_Nahual", "Pista 3: la grabación",
            "En el cofre hay una cinta: «Aunque me veas distinto, no te fíes de la forma. Acuérdate de lo que vivimos».", "Cofre 3 (ofrenda)");

        // Tramo del jefe: de derecha a izquierda
        var bossObject = new GameObject("El Nahual");
        level.boss = bossObject.AddComponent<BossController>();
        var bossSprite = Decoration(bossObject.transform, "Silueta", S("nahual_0"), new Vector3(13f, 36f, 0f), new Vector3(1.7f, 1.7f, 1f), 4, new Color(1f, 1f, 1f, 0.95f));
        var forms = bossSprite.gameObject.AddComponent<SpriteFlipbook>();
        Set(forms, "spriteRenderer", bossSprite);
        Set(forms, "frames", new[] { S("nahual_0"), S("nahual_1"), S("nahual_2") });
        Set(forms, "framesPerSecond", 0.55f);
        Set(forms, "floatAmplitude", 0.25f);

        Platform(map, 24.8f, 30.6f, 2f);
        Platform(map, 19.5f, 31.8f, 7f);
        SafePoint(level, 22f, 31.8f);
        Platform(map, 11f, 31.8f, 6f);
        SafePoint(level, 13f, 31.8f);
        SafePoint(level, 9f, 31.8f);
        Spawn("PlataformaQueCae", new Vector2(6.2f, 32.6f), map);
        Platform(map, 2.5f, 33.4f, 3.5f);

        var firstFeathers = Feathers(level, cue, 16.4f, 21f, 37.2f, 31.8f, 1.35f);
        var jaguars = Shadows(level, cue, "Sombras del jaguar", new Vector2(6.5f, 32.35f), 2.7f, 3.6f, 3.4f);
        Set(jaguars, "direction", 1f);
        var lastFeathers = Feathers(level, cue, 3.2f, 7.4f, 38.4f, 31.8f, 2.1f);

        Zone(level, 21.2f, 31.8f, 0, false);
        Zone(level, 16.8f, 31.8f, 0, true);
        Zone(level, 12.2f, 31.8f, 1, false);
        Zone(level, 8.8f, 31.8f, 1, true);
        Zone(level, 8.2f, 31.8f, 2, false);
        Zone(level, 3.8f, 33.4f, 2, true);

        var door = Spawn("PuertaSalida", new Vector2(1.5f, 33.4f), map);
        Link<ExitDoor>(door, ("progress", level.progress), ("levelManager", level.manager), ("hud", level.hud), ("boss", level.boss));

        Set(level.boss, "bossName", "El Nahual");
        Set(level.boss, "introText", "Algo cambia de forma entre las ofrendas: jaguar, tecolote, coyote. Es el Nahual, y el olvido enredó su historia.\n\nNo hay que pelear: mira por dónde viene y esquívalo.");
        Set(level.boss, "calmedText", "Al escuchar su historia completa, el Nahual se tranquiliza y vuelve a saber quién es.");
        Set(level.boss, "progress", level.progress);
        Set(level.boss, "hud", level.hud);
        Set(level.boss, "bossSprite", bossSprite);
        Set(level.boss, "bossAppearedEvent", Ev("JefeAparece"));
        Set(level.boss, "phaseClearedEvent", Ev("FaseSuperada"));

        var so = new SerializedObject(level.boss);
        var phases = so.FindProperty("phases");
        phases.arraySize = 3;
        Phase(phases, 0, "las plumas del tecolote", "En pueblos de Oaxaca se cuenta que hay personas capaces de tomar la forma de un animal: son los nahuales.", new BatSpawner[0]);
        Phase(phases, 1, "las sombras del jaguar", "También se cuenta que cada persona tiene un animal compañero, la tona.", new[] { jaguars });
        Phase(phases, 2, "el vuelo final", "Los relatos cambian de pueblo en pueblo, y siguen vivos porque alguien los sigue contando.", new BatSpawner[0]);
        PhaseTears(phases, 0, firstFeathers);
        PhaseTears(phases, 2, lastFeathers);
        so.ApplyModifiedPropertiesWithoutUndo();

        // Sombras que cruzan las terrazas, solo mientras Aketzali está a esa altura
        var terraces = Shadows(level, cue, "Sombras de las terrazas", new Vector2(24f, 20.75f), 4.4f, 3.1f, 7.5f);
        Activator(map, "Zona de sombras", level.player.transform, terraces, null, 19.9f, 21.4f);
        var highFeathers = Feathers(level, cue, 16.4f, 21f, 32.2f, 27f, 3f);
        highFeathers.name = "Plumas de las ofrendas altas";
        Activator(map, "Zona de plumas", level.player.transform, null, highFeathers, 26.5f, 28f);

        // Seis flores de cempasúchil para juntar
        var flowers = new GameObject("FloresDeCempasuchil").transform;
        flowers.SetParent(map, false);
        foreach (var position in new[]
        {
            new Vector2(10.2f, 2.5f), new Vector2(21.2f, 2.5f), new Vector2(1.2f, 12.2f),
            new Vector2(29.6f, 18.4f), new Vector2(9.2f, 22.6f), new Vector2(28f, 33f)
        })
        {
            var item = new GameObject("Flor");
            item.transform.SetParent(flowers, false);
            item.transform.position = position;
            Renderer(item, "Visual", S("flor_cempasuchil"), 10).transform.localScale = new Vector3(1.15f, 1.15f, 1f);
            var circle = item.AddComponent<CircleCollider2D>();
            circle.radius = 0.42f;
            circle.isTrigger = true;
            var script = item.AddComponent<TalaveraTile>();
            Set(script, "scoreManager", level.score);
            Set(script, "hud", level.hud);
            Set(script, "pickClip", Clip("llave"));
            Set(script, "itemName", "Flor de cempasúchil");
            Set(script, "groupName", "flores de cempasúchil");
        }

        ApplyTheme("oax_");
        AddPostProcessing();
        AddPlaceFacts();
        AddFog();

        // Foto real de la ciudad, detrás de las ofrendas dibujadas
        CreateBackdrop(Camera.main, "FotoCiudad", "fondo_oaxaca_ciudad.png", 30f, -0.4f);
        SaveScene(name);
    }

    // ---------------------------------------------------------------- conexión con lo que ya existe
    [MenuItem("Xoot/39 Nivel 4 - conectar con menus y cierre")]
    public static void ConnectLevel4()
    {
        var puebla = AssetDatabase.LoadAssetAtPath<LevelData>(Data + "Nivel3_Puebla.asset");
        Set(puebla, "nextSceneName", "Nivel4_Oaxaca");
        EditorUtility.SetDirty(puebla);
        AssetDatabase.SaveAssets();

        var menu = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        var canvas = GameObject.Find("Menu").transform;
        AddFourthLevelButton(canvas.Find("PanelNiveles"));
        AddFourthLegend(canvas.Find("PanelLeyendas"));
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        var end = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var story = GameObject.Find("Cierre").transform.Find("Historia").GetComponent<TMP_Text>();
        story.text = "Querétaro, Guanajuato, Puebla y Oaxaca vuelven a recordar. Aketzali ya tiene cuatro recuerdos de su amigo.\nEl viaje sigue hacia Yucatán, donde espera el Ente del Olvido.";
        EditorUtility.SetDirty(story);
        EditorSceneManager.MarkSceneDirty(end);
        EditorSceneManager.SaveScene(end);

        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Oaxaca conectado.");
    }

    private static Button FindButton(Transform window, string name)
    {
        foreach (var button in window.GetComponentsInChildren<Button>(true))
            if (button.name == name) return button;
        return null;
    }

    private static void MoveTo(Component item, float x, float y)
    {
        item.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
    }

    private static void AddFourthLevelButton(Transform window)
    {
        if (FindButton(window, "Nivel4") != null) return;

        var box = FindButton(window, "Nivel1").transform.parent;
        var select = window.GetComponent<LevelSelectUI>();
        var button = UiButton(box, "Nivel4", "Nivel 4 · Oaxaca", Vector2.zero, new Vector2(520f, 54f), 28f);
        var status = UiText(box, "Estado4", "", 19f, Cream, TextAlignmentOptions.Center);
        Place(status.gameObject, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 26f));

        // Se acomodan los cuatro para que quepan en el mismo panel
        for (int i = 0; i < 4; i++)
        {
            var level = i == 3 ? button : FindButton(box, "Nivel" + (i + 1));
            var state = i == 3 ? status.transform : box.Find("Estado" + (i + 1));
            float y = 176f - i * 90f;
            MoveTo(level, 0f, y);
            level.GetComponent<RectTransform>().sizeDelta = new Vector2(520f, 54f);
            MoveTo(state, 0f, y - 41f);
        }

        MoveTo(FindButton(box, "ModoRevision"), 0f, -190f);
        MoveTo(FindButton(box, "Volver"), 0f, -255f);

        var so = new SerializedObject(select);
        var list = so.FindProperty("levels");
        list.arraySize = 4;
        var item = list.GetArrayElementAtIndex(3);
        item.FindPropertyRelative("title").stringValue = "Nivel 4 · Oaxaca";
        item.FindPropertyRelative("sceneName").stringValue = "Nivel4_Oaxaca";
        item.FindPropertyRelative("button").objectReferenceValue = button;
        item.FindPropertyRelative("label").objectReferenceValue = button.GetComponentInChildren<TMP_Text>();
        item.FindPropertyRelative("status").objectReferenceValue = status;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddFourthLegend(Transform window)
    {
        if (FindButton(window, "Leyenda4") != null) return;

        var box = FindButton(window, "Leyenda1").transform.parent;
        var tab = UiButton(box, "Leyenda4", "El Nahual", Vector2.zero, new Vector2(248f, 54f), 24f);
        for (int i = 0; i < 4; i++)
        {
            var button = i == 3 ? tab : FindButton(box, "Leyenda" + (i + 1));
            MoveTo(button, (i - 1.5f) * 262f, 200f);
            button.GetComponent<RectTransform>().sizeDelta = new Vector2(248f, 54f);
        }

        var so = new SerializedObject(window.GetComponent<LegendsUI>());
        var list = so.FindProperty("entries");
        list.arraySize = 4;
        var item = list.GetArrayElementAtIndex(3);
        item.FindPropertyRelative("legend").objectReferenceValue = Legend("Nahual");
        item.FindPropertyRelative("button").objectReferenceValue = tab;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
