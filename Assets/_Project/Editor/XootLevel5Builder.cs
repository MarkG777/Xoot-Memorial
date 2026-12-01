using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Herramienta de editor: Nivel 5 (Yucatán) y encuentro final con el Ente del Olvido. Solo agrega.
public static partial class XootBuilder
{
    // ---------------------------------------------------------------- arte, datos y prefabs
    [MenuItem("Xoot/41 Nivel 5 - crear contenido de Yucatan")]
    public static void CreateLevel5Content()
    {
        ImportYucatanArt();
        CreatePlaceFacts();

        FolderlessPuzzle("Q13_Glifos", p =>
        {
            Set(p, "type", (int)PuzzleData.PuzzleType.Choice);
            Set(p, "title", "El cofre de los dibujos");
            Set(p, "question", "Los dibujos tallados se repiten en orden. ¿Cuál sigue?");
            Set(p, "options", new[] { "Sol", "Piedra de jade", "Caracol" });
            Set(p, "correctChoice", 0);
            Set(p, "picture", S("glifo_patron"));
            Set(p, "optionPictures", new[] { S("glifo_0"), S("glifo_1"), S("glifo_2") });
        });
        FolderlessPuzzle("Q14_Anio", p =>
        {
            Set(p, "type", (int)PuzzleData.PuzzleType.Code);
            Set(p, "title", "La caja de la guía");
            Set(p, "question", "Pide un año de 4 números. ¿Qué año venía anotado en el boleto?");
            Set(p, "code", "1988");
        });
        FolderlessPuzzle("Q15_Fotografia", p =>
        {
            Set(p, "type", (int)PuzzleData.PuzzleType.Order);
            Set(p, "title", "Las piezas de la fotografía");
            Set(p, "question", "Arma la historia de la fotografía: ponla en orden.");
            Set(p, "options", new[] { "Dos amigos se toman una foto", "El olvido borra un rostro", "Alguien vuelve a buscarlo" });
            Set(p, "displayOrder", new[] { 2, 1, 0 });
        });

        CreateData<LegendData>(Data + "Leyendas/Xtabay.asset", legend =>
        {
            Set(legend, "legendName", "La Xtabay");
            Set(legend, "regionName", "Yucatán");
            Set(legend, "letterText", "«Para quien quiera recordar:\n\nEn Yucatán se cuenta que junto a una ceiba aparece una mujer de cabello muy largo que se peina. Quien la sigue sin pensar se pierde en el monte.\n\nEl olvido solo dejó el miedo. Escucha su historia completa.»");
            Set(legend, "menuText", "La Xtabay es una de las leyendas más conocidas de Yucatán: una mujer hermosa de cabello largo que aparece peinándose al pie de una ceiba, árbol sagrado para los mayas.\n\nSe cuenta para advertir a quien anda de noche por el monte. Hay varias versiones sobre quién fue y de dónde viene.");
            Set(legend, "picture", S("xtabay_0"));
        });

        CreateData<LevelData>(Data + "Nivel5_Yucatan.asset", level =>
        {
            Set(level, "levelName", "Nivel 5");
            Set(level, "regionName", "Yucatán");
            Set(level, "introText", "«Mi amigo quería conocer las pirámides. Aquí tiene que estar la última pista.»\n\nCuidado con el pantano: el cocodrilo asoma los ojos, mueve el agua y salta. Espera a que baje.");
            Set(level, "requiredKeys", 3);
            Set(level, "memoryFragmentText", "Entre raíces y piedras blancas, dos personas miran una pirámide...");
            Set(level, "memoryText", "Es el último recuerdo: tu amigo te pide que guardes la fotografía. «Si un día alguien nos olvida, tú cuéntalo». Su rostro casi está completo.\n\nSolo falta quien se llevó lo demás.");
            Set(level, "completedText", "La Xtabay descansa y ya tienes cinco recuerdos.\n\nAlgo hecho de niebla te espera al final del camino.");
            Set(level, "nextSceneName", "EncuentroFinal");
        });
        SetLevelLegend("Nivel5_Yucatan", "Xtabay");

        CreateData<AnimalData>(Data + "Animal_Cocodrilo.asset", animal =>
        {
            Set(animal, "commonName", "Cocodrilo de pantano");
            Set(animal, "species", "Crocodylus moreletii");
            Set(animal, "facts", "Vive en lagunas, pantanos y cenotes del sureste de México. Puede quedarse casi sumergido, dejando solo los ojos fuera. Es peligroso: en la vida real no te acerques al agua donde viva.");
            Set(animal, "picture", S("cocodrilo_salta"));
        });
        CreateData<AnimalData>(Data + "Animal_Pavo.asset", animal =>
        {
            Set(animal, "commonName", "Pavo ocelado");
            Set(animal, "species", "Meleagris ocellata");
            Set(animal, "facts", "Es un ave propia de la península de Yucatán y sus alrededores, de plumas brillantes y cabeza azul. Es silvestre: obsérvalo de lejos. ¡No choques con él!");
            Set(animal, "picture", S("pavo_0"));
        });

        CreateLevel5Prefabs();
        AssetDatabase.SaveAssets();
        Debug.Log("Contenido de Yucatán listo.");
    }

    private static void ImportYucatanArt()
    {
        AssetDatabase.Refresh();
        foreach (string name in new[] { "yuc_top", "yuc_fill", "yuc_platform", "yuc_platform_cracked", "bg_yucatan", "pantano_0", "pantano_1" })
            ImportOaxacaSprite(name, SpriteAlignment.Center, true);
        foreach (string name in new[] { "yuc_chest_closed", "yuc_chest_open", "yuc_door_closed", "yuc_door_open", "pavo_0", "pavo_1",
            "cocodrilo_salta", "cocodrilo_ojos" })
            ImportOaxacaSprite(name, SpriteAlignment.BottomCenter, false);
        foreach (string name in new[] { "xtabay_0", "xtabay_1", "hojarasca_0", "hojarasca_1", "ente_0", "ente_1", "hoja", "hoja_aviso",
            "cuenta_jade", "glifo_0", "glifo_1", "glifo_2", "glifo_patron" })
            ImportOaxacaSprite(name, SpriteAlignment.Center, false);
    }

    private static void CreateLevel5Prefabs()
    {
        if (!PrefabExists("Cocodrilo"))
        {
            var croc = new GameObject("Cocodrilo");
            var body = croc.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            Box(croc, new Vector2(0.78f, 0.95f), new Vector2(0.05f, 0.62f), true);
            var visual = Renderer(croc, "Visual", S("cocodrilo_ojos"), 9);
            croc.AddComponent<Hazard>();
            var script = croc.AddComponent<SwampCroc>();
            Set(script, "body", visual);
            Set(script, "biteArea", croc.GetComponent<BoxCollider2D>());
            Set(script, "eyesSprite", S("cocodrilo_ojos"));
            Set(script, "biteSprite", S("cocodrilo_salta"));
            AddSpeciesLabel(croc, "Animal_Cocodrilo", 1.3f);
            SavePrefab(croc, "Cocodrilo");
        }

        if (!PrefabExists("PavoOcelado"))
        {
            var turkey = new GameObject("PavoOcelado");
            var body = turkey.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            Box(turkey, new Vector2(0.66f, 0.68f), new Vector2(0.02f, 0.4f), true);
            var visual = Renderer(turkey, "Visual", S("pavo_0"), 9);
            turkey.AddComponent<Hazard>();
            var flip = turkey.AddComponent<SpriteFlipbook>();
            Set(flip, "spriteRenderer", visual);
            Set(flip, "frames", new[] { S("pavo_0"), S("pavo_1") });
            Set(flip, "framesPerSecond", 4f);
            var patrol = turkey.AddComponent<Patroller>();
            Set(patrol, "spriteRenderer", visual);
            Set(patrol, "walkAnimation", flip);
            AddSpeciesLabel(turkey, "Animal_Pavo", 1.55f);
            SavePrefab(turkey, "PavoOcelado");
        }

        if (!PrefabExists("HojaCeiba"))
        {
            var leaf = new GameObject("HojaCeiba");
            var body = leaf.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var circle = leaf.AddComponent<CircleCollider2D>();
            circle.radius = 0.22f;
            circle.isTrigger = true;
            var drop = Renderer(leaf, "Visual", S("hoja"), 11);
            var mark = Renderer(leaf, "Aviso", S("hoja_aviso"), 13);
            leaf.AddComponent<Hazard>();
            var script = leaf.AddComponent<TearDrop>();
            Set(script, "dropRenderer", drop);
            Set(script, "warningMark", mark);
            Set(script, "dropCollider", circle);
            SavePrefab(leaf, "HojaCeiba");
        }

        if (!PrefabExists("LanzaHojas"))
        {
            var spawner = new GameObject("LanzaHojas");
            var script = spawner.AddComponent<TearSpawner>();
            Set(script, "tearPrefab", PrefabAsset("HojaCeiba").GetComponent<TearDrop>());
            SavePrefab(spawner, "LanzaHojas");
        }

        if (!PrefabExists("Hojarasca"))
        {
            var swirl = new GameObject("Hojarasca");
            var body = swirl.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var circle = swirl.AddComponent<CircleCollider2D>();
            circle.radius = 0.28f;
            circle.isTrigger = true;
            var visual = Renderer(swirl, "Visual", S("hojarasca_0"), 11);
            swirl.AddComponent<Hazard>();
            var bat = swirl.AddComponent<Bat>();
            Set(bat, "spriteRenderer", visual);
            Set(bat, "waveAmplitude", 0.12f);
            var flip = swirl.AddComponent<SpriteFlipbook>();
            Set(flip, "spriteRenderer", visual);
            Set(flip, "frames", new[] { S("hojarasca_0"), S("hojarasca_1") });
            Set(flip, "framesPerSecond", 8f);
            SavePrefab(swirl, "Hojarasca");
        }
    }

    private static void AddSpeciesLabel(GameObject owner, string animalAsset, float height)
    {
        var label = new GameObject("Especie");
        label.transform.SetParent(owner.transform, false);
        label.transform.localPosition = new Vector3(0f, height, 0f);
        var text = label.AddComponent<TextMeshPro>();
        text.fontSize = 3.2f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.9f, 0.55f);
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.rectTransform.sizeDelta = new Vector2(7f, 0.6f);
        text.GetComponent<MeshRenderer>().sortingOrder = 14;
        var info = owner.AddComponent<AnimalInfo>();
        Set(info, "animal", AssetDatabase.LoadAssetAtPath<AnimalData>(Data + animalAsset + ".asset"));
        Set(info, "speciesLabel", text);
    }

    // Agua animada. Con deep = true, caer dentro cuesta un corazón
    private static GameObject Water(Transform parent, float left, float right, float surfaceY, float height, bool deep)
    {
        var water = new GameObject(deep ? "Pantano" : "Charco");
        water.transform.SetParent(parent, false);
        water.transform.position = new Vector3((left + right) / 2f, surfaceY, 0f);

        var renderer = Renderer(water, "Agua", S("pantano_0"), 12);
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(right - left, height);
        renderer.transform.localPosition = new Vector3(0f, -height / 2f, 0f);
        var flip = water.AddComponent<SpriteFlipbook>();
        Set(flip, "spriteRenderer", renderer);
        Set(flip, "frames", new[] { S("pantano_0"), S("pantano_1") });
        Set(flip, "framesPerSecond", 1.8f);

        if (deep)
        {
            var box = water.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(right - left - 0.2f, height - 0.35f);
            box.offset = new Vector2(0f, -0.35f - (height - 0.35f) / 2f);
            Set(water.AddComponent<Hazard>(), "instantFall", true);
        }

        return water;
    }

    private static void Croc(LevelContext level, AnimalGuide guide, AudioSource cue, float x, float surfaceY, float height, float wait, float offset)
    {
        var croc = Spawn("Cocodrilo", new Vector2(x, surfaceY - 0.08f), level.map);
        Link<SwampCroc>(croc, ("levelManager", level.manager), ("player", level.player.transform), ("jumpHeight", height),
            ("waitSeconds", wait), ("startOffset", offset), ("cueSource", cue), ("cueClip", Clip("aviso_cocodrilo")));
        Link<AnimalInfo>(croc, ("guide", guide), ("player", level.player.transform));
    }

    private static TearSpawner Leaves(LevelContext level, AudioSource cue, float minX, float maxX, float startY, float floorY, float interval)
    {
        var spawner = Spawn("LanzaHojas", new Vector2((minX + maxX) / 2f, startY), level.map);
        return Link<TearSpawner>(spawner, ("levelManager", level.manager), ("player", level.player.transform),
            ("minX", minX), ("maxX", maxX), ("startY", startY), ("floorY", floorY), ("interval", interval), ("warningTime", 0.95f),
            ("fallSpeed", 5.6f), ("aimAtPlayerChance", 0.4f), ("cueSource", cue), ("cueClip", Clip("aviso_hoja")));
    }

    private static BatSpawner Swirls(LevelContext level, AudioSource cue, string name, Vector2 position, float interval, float speed, float life)
    {
        var spawner = Bats(level, position, interval, speed, life, new Vector2(-0.05f, 0.12f));
        spawner.name = name;
        Set(spawner, "batPrefab", PrefabAsset("Hojarasca").GetComponent<Bat>());
        Set(spawner, "cueSource", cue);
        Set(spawner, "cueClip", Clip("aviso_hoja"));
        Set(spawner, "player", level.player.transform);
        return spawner;
    }

    // ---------------------------------------------------------------- escena del nivel
    [MenuItem("Xoot/42 Nivel 5 - construir Yucatan")]
    public static void BuildLevel5()
    {
        const string name = "Nivel5_Yucatan";
        if (!CanBuild(name)) return;

        var level = BeginLevel(name, new Vector2(2f, 1.05f), 32f, 44f, "musica_yucatan", Color.white,
            Pixel + "bg_yucatan.png", "bg_yucatan");
        var map = level.map;
        var cue = CueSource();

        var guide = new GameObject("GuiaDeFauna").AddComponent<AnimalGuide>();
        Set(guide, "hud", level.hud);
        Set(guide, "levelManager", level.manager);

        // Zona 1: el pantano. Se cruza sobre troncos y raíces, con tres cocodrilos
        Ground(map, 0f, 6f, 1f, 3f);
        Water(map, 6f, 26f, 0.35f, 2.6f, true);
        Moving(map, map.gameObject, 8.9f, 1.1f, 2.4f, new Vector2(1.2f, 0f), 4.2f, 0f);
        Platform(map, 13.7f, 1.4f, 2.2f);
        SafePoint(level, 13.7f, 1.4f);
        Moving(map, map.gameObject, 18.4f, 1.2f, 2.4f, new Vector2(1.4f, 0f), 4.6f, 0.5f);
        Spawn("PlataformaQueCae", new Vector2(23f, 1.2f), map);
        Ground(map, 26f, 32f, 1f, 3f);
        SafePoint(level, 4.6f, 1f);
        SafePoint(level, 27f, 1f);
        Croc(level, guide, cue, 11.5f, 0.35f, 1.9f, 2.2f, 0f);
        Croc(level, guide, cue, 16.1f, 0.35f, 1.9f, 2f, 1.5f);
        Croc(level, guide, cue, 21.3f, 0.35f, 1.9f, 2.1f, 2.9f);

        Platform(map, 29f, 2.8f, 4f);
        Platform(map, 24.5f, 4.4f, 3f);
        Platform(map, 19.5f, 5.8f, 3f);
        Spawn("PlataformaQueCae", new Vector2(15f, 7.2f), map);
        Platform(map, 8.5f, 8.4f, 7f);
        var turkey = Spawn("PavoOcelado", new Vector2(8.6f, 8.4f), map, "Pavo ocelado");
        Link<Patroller>(turkey, ("leftDistance", 1.1f), ("rightDistance", 1.1f), ("speed", 1.4f), ("pauseTime", 0.8f),
            ("hopHeight", 0.7f), ("hopSeconds", 0.5f), ("restBetweenHops", 0.9f));
        Link<AnimalInfo>(turkey, ("guide", guide), ("player", level.player.transform));
        SafePoint(level, 11.2f, 8.4f);
        Chest(level, 6f, 8.4f, "Q13_Glifos", "Pista 1: el boleto",
            "En el cofre hay un boleto viejo de Chichén Itzá. Alguien anotó: «Desde 1988 es de toda la humanidad. Algún día vamos juntos».", "Cofre 1 (estela)");

        // Zona 2: las ceibas, con charcos donde se esconden cocodrilos
        Platform(map, 4f, 10f, 3f);
        Moving(map, map.gameObject, 8.8f, 11.4f, 2.4f, new Vector2(0f, 1f), 4.8f, 0.75f);
        Platform(map, 13.5f, 12.8f, 3f);
        Platform(map, 20f, 14f, 7f);
        SafePoint(level, 17.1f, 14f);
        Water(map, 18.4f, 20.6f, 14.2f, 0.34f, false);
        Croc(level, guide, cue, 19.5f, 14.2f, 1.4f, 2.4f, 0.6f);
        Gate(level, 21.6f, 14f, 0.4f);
        Chest(level, 22.9f, 14f, "Q14_Anio", "Pista 2: la libreta",
            "En la caja hay una libreta: «La última pieza de la fotografía está donde las raíces tocan el cielo».", "Cofre 2 (cenote)");
        Platform(map, 26f, 15.6f, 3f);
        Spawn("PlataformaQueCae", new Vector2(29.5f, 17f), map);
        Platform(map, 24f, 18.4f, 3f);
        Moving(map, map.gameObject, 17.8f, 19.8f, 2.6f, new Vector2(1.4f, 0f), 4.2f, 0.25f);
        Platform(map, 10.5f, 21.2f, 6f);
        SafePoint(level, 12.8f, 21.2f);
        Water(map, 8.5f, 10.7f, 21.4f, 0.34f, false);
        Croc(level, guide, cue, 9.6f, 21.4f, 1.4f, 2.1f, 1.8f);
        Platform(map, 4f, 22.6f, 4.5f);
        SafePoint(level, 4.4f, 22.6f);

        // Zona 3: las raíces altas
        Spawn("PlataformaQueCae", new Vector2(9f, 24f), map);
        Moving(map, map.gameObject, 14f, 25.4f, 2.4f, new Vector2(1.2f, 0f), 4f, 0.5f);
        Platform(map, 20f, 26.8f, 5f);
        SafePoint(level, 18.4f, 26.8f);
        Spikes(map, 20.7f, 26.8f, 0.9f);
        Spawn("PlataformaQueCae", new Vector2(25f, 28f), map);
        Platform(map, 29f, 29.4f, 5f);
        SafePoint(level, 27.4f, 29.4f);
        Gate(level, 28.7f, 29.4f, 1.2f);
        Chest(level, 30.4f, 29.4f, "Q15_Fotografia", "Pista 3: la última pieza",
            "En el cofre está la pieza que faltaba de la fotografía. Atrás dice: «Si un día alguien nos olvida, tú cuéntalo».", "Cofre 3 (ceiba)");

        // Tramo del jefe: de derecha a izquierda
        var bossObject = new GameObject("La Xtabay");
        level.boss = bossObject.AddComponent<BossController>();
        var bossSprite = Decoration(bossObject.transform, "Silueta", S("xtabay_0"), new Vector3(13f, 36.2f, 0f), new Vector3(1.7f, 1.7f, 1f), 4, new Color(1f, 1f, 1f, 0.95f));
        var flip = bossSprite.gameObject.AddComponent<SpriteFlipbook>();
        Set(flip, "spriteRenderer", bossSprite);
        Set(flip, "frames", new[] { S("xtabay_0"), S("xtabay_1") });
        Set(flip, "framesPerSecond", 1.6f);
        Set(flip, "floatAmplitude", 0.22f);

        Platform(map, 24.8f, 30.8f, 2f);
        Platform(map, 19.5f, 32f, 7f);
        SafePoint(level, 22f, 32f);
        Platform(map, 11f, 32f, 6f);
        SafePoint(level, 13f, 32f);
        SafePoint(level, 9f, 32f);
        Spawn("PlataformaQueCae", new Vector2(6.2f, 32.8f), map);
        Platform(map, 2.5f, 33.6f, 3.5f);

        var firstLeaves = Leaves(level, cue, 16.4f, 21f, 37.4f, 32f, 1.15f);
        var swirls = Swirls(level, cue, "Hojarasca del jefe", new Vector2(6.5f, 32.55f), 2.1f, 3.9f, 3.4f);
        Set(swirls, "direction", 1f);
        var lastLeaves = Leaves(level, cue, 3.2f, 7.4f, 38.6f, 32f, 1.5f);

        Zone(level, 21.2f, 32f, 0, false);
        Zone(level, 16.8f, 32f, 0, true);
        Zone(level, 12.2f, 32f, 1, false);
        Zone(level, 8.8f, 32f, 1, true);
        Zone(level, 8.2f, 32f, 2, false);
        Zone(level, 3.8f, 33.6f, 2, true);

        var door = Spawn("PuertaSalida", new Vector2(1.5f, 33.6f), map);
        Link<ExitDoor>(door, ("progress", level.progress), ("levelManager", level.manager), ("hud", level.hud), ("boss", level.boss));

        Set(level.boss, "bossName", "La Xtabay");
        Set(level.boss, "introText", "Junto a la ceiba una mujer se peina sin mirarte. Las hojas empiezan a caer.\n\nEs la Xtabay, y el olvido solo dejó el miedo de su historia. No la sigas: esquiva y escucha.");
        Set(level.boss, "calmedText", "Al escuchar su historia completa, la Xtabay guarda el peine y la selva se queda en calma.");
        Set(level.boss, "progress", level.progress);
        Set(level.boss, "hud", level.hud);
        Set(level.boss, "bossSprite", bossSprite);
        Set(level.boss, "bossAppearedEvent", Ev("JefeAparece"));
        Set(level.boss, "phaseClearedEvent", Ev("FaseSuperada"));

        var so = new SerializedObject(level.boss);
        var phases = so.FindProperty("phases");
        phases.arraySize = 3;
        Phase(phases, 0, "las hojas de la ceiba", "En Yucatán cuentan que al pie de una ceiba, árbol sagrado para los mayas, aparece una mujer de cabello largo.", new BatSpawner[0]);
        Phase(phases, 1, "la hojarasca", "Quienes la cuentan dicen que se peina y llama a quien anda de noche por el monte.", new[] { swirls });
        Phase(phases, 2, "las raíces rotas", "Es un relato para cuidarse: no todo lo bonito se debe seguir sin pensar.", new BatSpawner[0]);
        PhaseTears(phases, 0, firstLeaves);
        PhaseTears(phases, 2, lastLeaves);
        so.ApplyModifiedPropertiesWithoutUndo();

        // Peligros de camino, solo a ciertas alturas
        var treeSwirls = Swirls(level, cue, "Hojarasca de las ceibas", new Vector2(25f, 19.1f), 3.6f, 3.3f, 7f);
        Activator(map, "Zona de hojarasca", level.player.transform, treeSwirls, null, 18f, 20.2f);
        var highLeaves = Leaves(level, cue, 17.6f, 22.4f, 32.4f, 26.8f, 2.3f);
        highLeaves.name = "Hojas de las raices altas";
        Activator(map, "Zona de hojas", level.player.transform, null, highLeaves, 26.3f, 28f);

        // Seis cuentas de jade para juntar
        var beads = new GameObject("CuentasDeJade").transform;
        beads.SetParent(map, false);
        foreach (var position in new[]
        {
            new Vector2(11.4f, 3.7f), new Vector2(21.4f, 3.9f), new Vector2(1.2f, 12.2f),
            new Vector2(30.2f, 19.2f), new Vector2(1.8f, 24.8f), new Vector2(28f, 33.4f)
        })
        {
            var item = new GameObject("Cuenta");
            item.transform.SetParent(beads, false);
            item.transform.position = position;
            Renderer(item, "Visual", S("cuenta_jade"), 14).transform.localScale = new Vector3(1.15f, 1.15f, 1f);
            var circle = item.AddComponent<CircleCollider2D>();
            circle.radius = 0.42f;
            circle.isTrigger = true;
            var script = item.AddComponent<TalaveraTile>();
            Set(script, "scoreManager", level.score);
            Set(script, "hud", level.hud);
            Set(script, "pickClip", Clip("llave"));
            Set(script, "itemName", "Cuenta de jade");
            Set(script, "groupName", "cuentas de jade");
        }

        ApplyTheme("yuc_");
        AddPostProcessing();
        AddPlaceFacts();
        AddFog();
        SaveScene(name);
    }

    // ---------------------------------------------------------------- encuentro final
    [MenuItem("Xoot/43 Nivel 5 - construir el encuentro final")]
    public static void BuildFinalEncounter()
    {
        const string name = "EncuentroFinal";
        if (!CanBuild(name)) return;

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.1f, 0.12f, 0.2f);
        cameraObject.AddComponent<AudioListener>();
        var music = cameraObject.AddComponent<AudioSource>();
        music.clip = Clip("musica_yucatan");
        music.loop = true;
        music.volume = 0.35f;

        var canvas = UiCanvas("Encuentro");
        CreateEventSystem();
        var sky = UiImage(canvas.transform, "Cielo", S("bg_sky"), new Color(0.75f, 0.75f, 0.85f));
        Stretch(sky.gameObject);

        var ent = UiImage(canvas.transform, "Ente", S("ente_0"), new Color(1f, 1f, 1f, 0.95f));
        ent.preserveAspect = true;
        Place(ent.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0f, 190f), new Vector2(300f, 330f));
        var entGroup = ent.gameObject.AddComponent<CanvasGroup>();

        var shade = UiImage(canvas.transform, "Sombra", UiSprite, new Color(0.06f, 0.05f, 0.11f, 0.88f), true);
        Place(shade.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0f, -170f), new Vector2(1180f, 370f));

        var title = UiText(canvas.transform, "Titulo", "El encuentro", 40f, Gold, TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        Place(title.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0f, -22f), new Vector2(1100f, 56f));
        var body = UiText(canvas.transform, "Texto", "", 27f, Cream, TextAlignmentOptions.Center);
        body.enableAutoSizing = true;
        body.fontSizeMin = 20f;
        body.fontSizeMax = 27f;
        Place(body.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0f, -125f), new Vector2(1100f, 150f));
        var feedback = UiText(canvas.transform, "Aviso", "", 23f, Gold, TextAlignmentOptions.Center);
        Place(feedback.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0f, -218f), new Vector2(1100f, 34f));

        var places = new GameObject("Lugares", typeof(RectTransform));
        places.transform.SetParent(canvas.transform, false);
        Stretch(places);
        // Los botones están en el orden correcto en la lista, pero revueltos en pantalla
        string[] captions = { "Querétaro", "Guanajuato", "Puebla", "Oaxaca", "Yucatán" };
        int[] slot = { 2, 4, 0, 3, 1 };
        var buttons = new Button[5];
        for (int i = 0; i < 5; i++)
            buttons[i] = UiButton(places.transform, "Lugar" + (i + 1), captions[i], new Vector2((slot[i] - 2) * 225f, -275f), new Vector2(212f, 62f), 26f);

        var next = UiButton(canvas.transform, "Continuar", "Continuar", new Vector2(0f, -290f), new Vector2(300f, 60f), 28f);

        var final = canvas.AddComponent<FinalEncounterUI>();
        Set(final, "titleText", title);
        Set(final, "bodyText", body);
        Set(final, "feedbackText", feedback);
        Set(final, "continueButton", next);
        Set(final, "continueLabel", next.GetComponentInChildren<TMP_Text>());
        Set(final, "placesGroup", places);
        Set(final, "placeButtons", buttons);
        Set(final, "levelScenes", new[] { "Nivel1_Queretaro", "Nivel2_Guanajuato", "Nivel3_Puebla", "Nivel4_Oaxaca", "Nivel5_Yucatan" });
        Set(final, "entity", entGroup);
        SaveScene(name);
    }

    // ---------------------------------------------------------------- conexión con lo que ya existe
    [MenuItem("Xoot/44 Nivel 5 - conectar con menus y cierre")]
    public static void ConnectLevel5()
    {
        var oaxaca = AssetDatabase.LoadAssetAtPath<LevelData>(Data + "Nivel4_Oaxaca.asset");
        Set(oaxaca, "nextSceneName", "Nivel5_Yucatan");
        EditorUtility.SetDirty(oaxaca);
        AssetDatabase.SaveAssets();

        var menu = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        var canvas = GameObject.Find("Menu").transform;
        AddFifthLevelButton(canvas.Find("PanelNiveles"));
        AddFifthLegend(canvas.Find("PanelLeyendas"));
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        var end = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var root = GameObject.Find("Cierre").transform;
        var title = root.Find("Titulo").GetComponent<TMP_Text>();
        title.text = "Fin";
        var story = root.Find("Historia").GetComponent<TMP_Text>();
        story.text = "Querétaro, Guanajuato, Puebla, Oaxaca y Yucatán vuelven a tener quien los cuente.\nGracias por recorrer México con Aketzali.";
        EditorUtility.SetDirty(title);
        EditorUtility.SetDirty(story);
        EditorSceneManager.MarkSceneDirty(end);
        EditorSceneManager.SaveScene(end);

        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Yucatán conectado.");
    }

    private static void AddFifthLevelButton(Transform window)
    {
        if (FindButton(window, "Nivel5") != null) return;

        var box = FindButton(window, "Nivel1").transform.parent;
        var button = UiButton(box, "Nivel5", "Nivel 5 · Yucatán", Vector2.zero, new Vector2(520f, 46f), 26f);
        var status = UiText(box, "Estado5", "", 17f, Cream, TextAlignmentOptions.Center);
        Place(status.gameObject, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 22f));

        for (int i = 0; i < 5; i++)
        {
            var level = i == 4 ? button : FindButton(box, "Nivel" + (i + 1));
            var state = i == 4 ? status.transform : box.Find("Estado" + (i + 1));
            float y = 188f - i * 76f;
            MoveTo(level, 0f, y);
            level.GetComponent<RectTransform>().sizeDelta = new Vector2(520f, 46f);
            MoveTo(state, 0f, y - 35f);
            state.GetComponent<TMP_Text>().fontSize = 17f;
        }

        MoveTo(FindButton(box, "ModoRevision"), 0f, -205f);
        MoveTo(FindButton(box, "Volver"), 0f, -262f);

        var so = new SerializedObject(window.GetComponent<LevelSelectUI>());
        var list = so.FindProperty("levels");
        list.arraySize = 5;
        var item = list.GetArrayElementAtIndex(4);
        item.FindPropertyRelative("title").stringValue = "Nivel 5 · Yucatán";
        item.FindPropertyRelative("sceneName").stringValue = "Nivel5_Yucatan";
        item.FindPropertyRelative("button").objectReferenceValue = button;
        item.FindPropertyRelative("label").objectReferenceValue = button.GetComponentInChildren<TMP_Text>();
        item.FindPropertyRelative("status").objectReferenceValue = status;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void AddFifthLegend(Transform window)
    {
        if (FindButton(window, "Leyenda5") != null) return;

        var box = FindButton(window, "Leyenda1").transform.parent;
        var tab = UiButton(box, "Leyenda5", "La Xtabay", Vector2.zero, new Vector2(202f, 54f), 22f);
        for (int i = 0; i < 5; i++)
        {
            var button = i == 4 ? tab : FindButton(box, "Leyenda" + (i + 1));
            MoveTo(button, (i - 2) * 211f, 200f);
            button.GetComponent<RectTransform>().sizeDelta = new Vector2(202f, 54f);
            var label = button.GetComponentInChildren<TMP_Text>();
            label.fontSize = 21f;
        }

        var so = new SerializedObject(window.GetComponent<LegendsUI>());
        var list = so.FindProperty("entries");
        list.arraySize = 5;
        var item = list.GetArrayElementAtIndex(4);
        item.FindPropertyRelative("legend").objectReferenceValue = Legend("Xtabay");
        item.FindPropertyRelative("button").objectReferenceValue = tab;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
