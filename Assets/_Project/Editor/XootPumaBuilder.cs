using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Puebla: el puma, un animal más peligroso. El teporingo se queda; el puma se agrega.
public static partial class XootBuilder
{
    [MenuItem("Xoot/49 Puebla - el puma")]
    public static void AddPuma()
    {
        AssetDatabase.Refresh();
        foreach (string frame in new[] { "puma_0", "puma_1", "puma_agazapado", "puma_salto" })
            ImportOaxacaSprite(frame, SpriteAlignment.BottomCenter, false);

        CreateData<AnimalData>(Data + "Animal_Puma.asset", animal =>
        {
            Set(animal, "commonName", "Puma");
            Set(animal, "species", "Puma concolor");
            Set(animal, "facts", "También le dicen león de montaña. En Puebla se ha registrado en la Sierra del Tentzo y en la reserva de Tehuacán-Cuicatlán. Perder su bosque y la cacería lo afectan. Cuando se agazapa va a saltar: ¡no te acerques, sáltalo!");
            Set(animal, "picture", S("puma_0"));
        });
        AssetDatabase.SaveAssets();

        if (!PrefabExists("Puma"))
        {
            var puma = new GameObject("Puma");
            var body = puma.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            Box(puma, new Vector2(0.95f, 0.55f), new Vector2(0f, 0.34f), true);
            var visual = new GameObject("Visual");
            visual.transform.SetParent(puma.transform, false);
            var picture = visual.AddComponent<SpriteRenderer>();
            picture.sprite = S("puma_0");
            picture.sortingOrder = 9;
            puma.AddComponent<Hazard>();

            var flip = puma.AddComponent<SpriteFlipbook>();
            Set(flip, "spriteRenderer", picture);
            Set(flip, "frames", new[] { S("puma_0"), S("puma_1") });
            Set(flip, "framesPerSecond", 4f);

            var hunter = puma.AddComponent<Pouncer>();
            Set(hunter, "spriteRenderer", picture);
            Set(hunter, "walkAnimation", flip);
            Set(hunter, "crouchSprite", S("puma_agazapado"));
            Set(hunter, "leapSprite", S("puma_salto"));
            Set(hunter, "restSprite", S("puma_0"));

            AddSpeciesLabel(puma, "Animal_Puma", 1.08f);
            SavePrefab(puma, "Puma");
        }

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel3_Puebla.unity");
        var extra = GameObject.Find("Mapa").transform.Find("Contenido extra");
        if (extra.Find("Puma") != null)
        {
            Debug.Log("Puebla ya tiene el puma.");
            return;
        }

        var player = Object.FindAnyObjectByType<PlayerController2D>().transform;
        var guide = Object.FindAnyObjectByType<AnimalGuide>();
        var cue = CueSource();

        // Vigila el final de la calle, antes de la primera subida
        var instance = Spawn("Puma", new Vector2(29f, 1f), extra);
        Link<Pouncer>(instance, ("levelManager", Object.FindAnyObjectByType<LevelManager>()), ("player", player),
            ("leftDistance", 1.9f), ("rightDistance", 2.1f), ("cueSource", cue), ("cueClip", Clip("aviso_puma")));
        Link<AnimalInfo>(instance, ("guide", guide), ("player", player));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Puebla: puma agregado.");
    }
}
