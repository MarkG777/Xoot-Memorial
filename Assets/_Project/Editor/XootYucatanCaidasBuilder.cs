using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Yucatán, segunda versión: sin charcos arriba. El pantano sube, hay bloques que empujan
// y más plataformas que se mueven en lo alto. Lo anterior se apaga, no se borra.
public static partial class XootBuilder
{
    [MenuItem("Xoot/45 Yucatan - caidas al pantano y bloques que empujan")]
    public static void YucatanFalls()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel5_Yucatan.unity");
        var map = GameObject.Find("Mapa").transform;
        if (map.Find("Caidas al pantano") != null)
        {
            Debug.Log("Yucatán ya tiene las caídas.");
            return;
        }

        var extra = new GameObject("Caidas al pantano").transform;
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

        // 1. Fuera los charcos y cocodrilos de las plataformas altas
        foreach (Transform child in map)
        {
            bool highWater = child.name == "Charco";
            bool highCroc = child.GetComponent<SwampCroc>() != null && child.position.y > 5f;
            if (highWater || highCroc) child.gameObject.SetActive(false);
        }

        // 2. Un pantano que sube y cubre todo el fondo, con sus cocodrilos
        var swamp = new GameObject("Pantano que sube");
        swamp.transform.SetParent(extra, false);
        swamp.transform.position = new Vector3(0f, -6f, 0f);
        var water = Water(swamp.transform, 0f, 32f, -6f, 9f, true);
        water.transform.position = new Vector3(16f, -4.45f, 0f);
        level.map = swamp.transform;
        int i = 0;
        foreach (float x in new[] { 4f, 10.5f, 17f, 23.5f, 29f })
        {
            Croc(level, guide, cue, x, -4.45f, 2.1f, 1.9f, i * 0.8f);
            i++;
        }

        level.map = extra;
        var rising = swamp.AddComponent<RisingSwamp>();
        Set(rising, "player", player.transform);
        Set(rising, "levelManager", level.manager);
        Set(rising, "hud", level.hud);

        // 3. Más plataformas que se mueven en lo alto
        Moving(extra, TurnOff(map, "Plataforma", 26f, 15.6f), 26f, 15.6f, 2.8f, new Vector2(1f, 0f), 3.8f, 0f);
        Moving(extra, TurnOff(map, "Plataforma", 24f, 18.4f), 24f, 18.4f, 2.8f, new Vector2(0f, 0.7f), 3.6f, 0.5f);
        Moving(extra, TurnOff(map, "Plataforma", 24.8f, 30.8f), 24.8f, 30.8f, 2.2f, new Vector2(0.9f, 0f), 3.6f, 0.25f);

        // 4. Bloques que empujan para tirar. Los pinchos de las raíces altas se cambian por un bloque
        TurnOff(map, "Pinchos", 20.7f, 26.8f);
        Pusher(extra, level, 15f, 12.8f, -3.6f, 0f);
        Pusher(extra, level, 14.3f, 21.2f, -6.4f, 1.4f);
        Pusher(extra, level, 16.8f, 26.8f, 6.1f, 2.6f);

        ApplyTheme("yuc_");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Yucatán: caídas al pantano listas.");
    }

    // Bloque de piedra que sale desde la orilla de una plataforma
    private static void Pusher(Transform parent, LevelContext level, float x, float floorY, float travel, float offset)
    {
        var block = new GameObject("Bloque que empuja");
        block.transform.SetParent(parent, false);
        block.transform.position = new Vector3(x, floorY + 0.56f, 0f);
        block.layer = LayerMask.NameToLayer("Default");

        var body = block.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        var box = block.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.95f, 1.05f);

        var visual = Renderer(block, "Visual", S("yuc_fill"), 6);
        visual.drawMode = SpriteDrawMode.Tiled;
        visual.size = new Vector2(0.95f, 1.05f);
        visual.color = new Color(1f, 0.82f, 0.62f);

        var push = block.AddComponent<PushBlock>();
        Set(push, "travel", travel);
        Set(push, "startOffset", offset);
        Set(push, "levelManager", level.manager);
        Set(push, "visual", visual.transform);
    }
}
