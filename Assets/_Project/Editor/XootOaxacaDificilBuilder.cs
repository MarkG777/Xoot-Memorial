using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Oaxaca más difícil: mono araña, mangos que caen, más peligros y música de chilena. Solo agrega.
public static partial class XootBuilder
{
    [MenuItem("Xoot/40 Oaxaca mas dificil - mono arana y chilena")]
    public static void HarderOaxaca()
    {
        AssetDatabase.Refresh();
        foreach (string name in new[] { "mono_0", "mono_1" }) ImportOaxacaSprite(name, SpriteAlignment.BottomCenter, false);
        ImportOaxacaSprite("mango", SpriteAlignment.Center, false);
        CreateMonkeyContent();

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel4_Oaxaca.unity");
        var map = GameObject.Find("Mapa").transform;
        if (map.Find("Contenido dificil") != null)
        {
            Debug.Log("Oaxaca ya tiene la dificultad nueva.");
            return;
        }

        var extra = new GameObject("Contenido dificil").transform;
        extra.SetParent(map, false);
        var player = Object.FindAnyObjectByType<PlayerController2D>().gameObject;
        var level = new LevelContext
        {
            map = extra,
            player = player,
            manager = Object.FindAnyObjectByType<LevelManager>(),
            hud = Object.FindAnyObjectByType<HUDController>()
        };
        var guide = Object.FindAnyObjectByType<AnimalGuide>();
        var cue = CueSource();

        // Primero se aprieta lo que ya había: lanzadores, brincos y plataformas un poco más rápidos
        Tighten(0.82f, 0.7f, 0.86f);

        // Dos monos araña
        Monkey(level, guide, "Mono 1", 14.6f, 7f, 1.1f, true);
        var hare = map.Find("Liebre 4");
        if (hare != null) hare.gameObject.SetActive(false);
        Monkey(level, guide, "Mono 2", 11.4f, 20.2f, 1.5f, false);

        // Mangos que caen en dos tramos
        Activator(extra, "Zona de mangos de la plaza", player.transform, null, Mangos(level, cue, 12.4f, 18.8f, 8.5f, 1f, 2.2f), -0.5f, 2.6f);
        Activator(extra, "Zona de mangos de las terrazas", player.transform, null, Mangos(level, cue, 17.8f, 20.2f, 19.5f, 14.4f, 2.4f), 13.4f, 15.4f);

        // Dos plataformas fijas pasan a caerse y hay una reja antes del tercer cofre
        TurnOff(map, "Plataforma", 9.5f, 11.4f);
        Spawn("PlataformaQueCae", new Vector2(9.5f, 11.4f), extra);
        TurnOff(map, "Plataforma", 6.5f, 21.6f);
        Spawn("PlataformaQueCae", new Vector2(6.5f, 21.6f), extra);
        Gate(level, 28.6f, 29.4f, 1.6f);

        // Música nueva, distinta de la de Puebla
        foreach (var source in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include))
        {
            if (source.clip == null || source.clip.name != "musica_oaxaca") continue;
            source.clip = Clip("musica_oaxaca_chilena");
            EditorUtility.SetDirty(source);
        }

        // La tercera reja usa la imagen del tema
        ApplyTheme("oax_");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Oaxaca: más difícil.");
    }

    // Acorta las pausas de los peligros del nivel abierto
    private static void Tighten(float spawnerFactor, float hopRestFactor, float platformFactor)
    {
        foreach (var spawner in Object.FindObjectsByType<TearSpawner>(FindObjectsInactive.Include)) Scale(spawner, "interval", spawnerFactor);
        foreach (var spawner in Object.FindObjectsByType<BatSpawner>(FindObjectsInactive.Include)) Scale(spawner, "interval", spawnerFactor);
        foreach (var patrol in Object.FindObjectsByType<Patroller>(FindObjectsInactive.Include))
        {
            Scale(patrol, "restBetweenHops", hopRestFactor);
            Scale(patrol, "speed", 1.12f);
        }

        foreach (var platform in Object.FindObjectsByType<MovingPlatform>(FindObjectsInactive.Include)) Scale(platform, "period", platformFactor);
    }

    private static void Scale(Component target, string field, float factor)
    {
        var so = new SerializedObject(target);
        var property = so.FindProperty(field);
        property.floatValue *= factor;
        so.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }

    private static void CreateMonkeyContent()
    {
        CreateData<AnimalData>(Data + "Animal_MonoArana.asset", animal =>
        {
            Set(animal, "commonName", "Mono araña");
            Set(animal, "species", "Ateles geoffroyi");
            Set(animal, "facts", "Vive en selvas de Oaxaca, como los Chimalapas, y está en peligro de extinción. Es un animal silvestre: no se toca ni se molesta. ¡Cuidado con sus brincos y con los mangos que caen!");
            Set(animal, "picture", S("mono_0"));
        });

        if (!PrefabExists("MonoArana"))
        {
            var monkey = new GameObject("MonoArana");
            var body = monkey.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            Box(monkey, new Vector2(0.7f, 0.72f), new Vector2(0.03f, 0.42f), true);
            var visual = Renderer(monkey, "Visual", S("mono_0"), 9);
            monkey.AddComponent<Hazard>();
            var flip = monkey.AddComponent<SpriteFlipbook>();
            Set(flip, "spriteRenderer", visual);
            Set(flip, "frames", new[] { S("mono_0"), S("mono_1") });
            Set(flip, "framesPerSecond", 4.5f);
            var patrol = monkey.AddComponent<Patroller>();
            Set(patrol, "spriteRenderer", visual);
            Set(patrol, "walkAnimation", flip);

            var label = new GameObject("Especie");
            label.transform.SetParent(monkey.transform, false);
            label.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var text = label.AddComponent<TextMeshPro>();
            text.fontSize = 3.2f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(1f, 0.9f, 0.55f);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.rectTransform.sizeDelta = new Vector2(7f, 0.6f);
            text.GetComponent<MeshRenderer>().sortingOrder = 14;
            var info = monkey.AddComponent<AnimalInfo>();
            Set(info, "animal", AssetDatabase.LoadAssetAtPath<AnimalData>(Data + "Animal_MonoArana.asset"));
            Set(info, "speciesLabel", text);
            SavePrefab(monkey, "MonoArana");
        }

        if (!PrefabExists("Mango"))
        {
            var fruit = new GameObject("Mango");
            var body = fruit.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var circle = fruit.AddComponent<CircleCollider2D>();
            circle.radius = 0.2f;
            circle.isTrigger = true;
            var drop = Renderer(fruit, "Visual", S("mango"), 11);
            var mark = Renderer(fruit, "Aviso", S("pluma_aviso"), 8);
            fruit.AddComponent<Hazard>();
            var script = fruit.AddComponent<TearDrop>();
            Set(script, "dropRenderer", drop);
            Set(script, "warningMark", mark);
            Set(script, "dropCollider", circle);
            SavePrefab(fruit, "Mango");
        }

        if (!PrefabExists("LanzaMangos"))
        {
            var spawner = new GameObject("LanzaMangos");
            var script = spawner.AddComponent<TearSpawner>();
            Set(script, "tearPrefab", PrefabAsset("Mango").GetComponent<TearDrop>());
            SavePrefab(spawner, "LanzaMangos");
        }

        AssetDatabase.SaveAssets();
    }

    private static void Monkey(LevelContext level, AnimalGuide guide, string name, float x, float floorY, float reach, bool startLeft)
    {
        var monkey = Spawn("MonoArana", new Vector2(x, floorY), level.map, name);
        Link<Patroller>(monkey, ("leftDistance", reach), ("rightDistance", reach), ("speed", 1.5f), ("pauseTime", 0.8f),
            ("startToTheLeft", startLeft), ("hopHeight", 1.3f), ("hopSeconds", 0.65f), ("restBetweenHops", 0.7f));
        Link<AnimalInfo>(monkey, ("guide", guide), ("player", level.player.transform));
    }

    private static TearSpawner Mangos(LevelContext level, AudioSource cue, float minX, float maxX, float startY, float floorY, float interval)
    {
        var spawner = Spawn("LanzaMangos", new Vector2((minX + maxX) / 2f, startY), level.map);
        return Link<TearSpawner>(spawner, ("levelManager", level.manager), ("player", level.player.transform),
            ("minX", minX), ("maxX", maxX), ("startY", startY), ("floorY", floorY), ("interval", interval), ("warningTime", 0.95f),
            ("fallSpeed", 5.6f), ("aimAtPlayerChance", 0.4f), ("cueSource", cue), ("cueClip", Clip("aviso_pluma")));
    }
}
