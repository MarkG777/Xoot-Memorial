using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Fotos reales (Wikimedia Commons): fondos de Querétaro y Puebla, fichas de animales y créditos al final.
// Solo agrega: los fondos dibujados no se borran, quedan apagados.
public static partial class XootBuilder
{
    private const string Photos = "Assets/_Project/Art/Fotos/";

    private const string PhotoCredits =
        "Fotos reales de Wikimedia Commons (licencias CC BY-SA 4.0 y 3.0)\n" +
        "Acueducto de Querétaro: icastaneda · Popocatépetl e Iztaccíhuatl: Luisalvaz (fondos recortados u oscurecidos, CC BY-SA 4.0)\n" +
        "Víbora de cascabel: Juan Cruzado Cortés (4.0) · Alacrán: Tomas Castelazo (3.0) · Teporingo: ProtoplasmaKid (4.0)";

    [MenuItem("Xoot/34 Fotos reales - fondos, fichas y créditos")]
    public static void AddRealPhotos()
    {
        ImportPhoto("fondo_arcos.png", 1920f / 23f);
        ImportPhoto("fondo_volcanes_foto.png", 1400f / 28f);
        // En la ficha la imagen se ajusta sola al espacio
        foreach (string file in new[] { "foto_cascabel.jpg", "foto_alacran.jpg", "foto_teporingo.jpg" })
            ImportPhoto(file, 100f);

        SetCardPhoto("Animal_Cascabel", "foto_cascabel.jpg");
        SetCardPhoto("Animal_Alacran", "foto_alacran.jpg");
        SetCardPhoto("Animal_Teporingo", "foto_teporingo.jpg");
        AssetDatabase.SaveAssets();

        AddBackdrop("Nivel1_Queretaro", "fondo_arcos.png", "Fondo/Acueducto", 23f, -1.8f);
        AddBackdrop("Nivel3_Puebla", "fondo_volcanes_foto.png", "VolcanesLejanos", 28f, -3.4f);
        AddEndCredits();
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Fotos reales agregadas.");
    }

    private static void ImportPhoto(string file, float pixelsPerUnit)
    {
        string path = Photos + file;
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.filterMode = FilterMode.Bilinear;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.alphaIsTransparency = file.EndsWith(".png");
        importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        importer.SaveAndReimport();
    }

    private static void SetCardPhoto(string asset, string file)
    {
        var data = AssetDatabase.LoadAssetAtPath<AnimalData>(Data + asset + ".asset");
        Set(data, "photo", AssetDatabase.LoadAssetAtPath<Sprite>(Photos + file));
        EditorUtility.SetDirty(data);
    }

    private static void AddBackdrop(string sceneName, string file, string drawnBackground, float width, float bottomOffset)
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + sceneName + ".unity");
        var camera = Camera.main;
        if (camera.transform.Find("FotoDeFondo") != null) return;

        var item = new GameObject("FotoDeFondo");
        item.transform.SetParent(camera.transform, false);
        item.transform.localPosition = new Vector3(0f, 0f, 9.9f);
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Photos + file);
        renderer.sortingOrder = -96; // delante del cielo (-100) y detrás del decorado
        var backdrop = item.AddComponent<PhotoBackdrop>();
        Set(backdrop, "targetCamera", camera);
        Set(backdrop, "minWidth", width);
        Set(backdrop, "bottomOffset", bottomOffset);
        backdrop.Place(0f);

        // El fondo dibujado se conserva, solo apagado
        var drawn = FindInScene(drawnBackground);
        if (drawn != null) drawn.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static GameObject FindInScene(string path)
    {
        string[] parts = path.Split('/');
        var root = GameObject.Find(parts[0]);
        if (root == null) return null;
        Transform current = root.transform;
        for (int i = 1; i < parts.Length && current != null; i++) current = current.Find(parts[i]);
        return current != null ? current.gameObject : null;
    }

    private static void AddEndCredits()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var canvas = GameObject.Find("Cierre");
        if (canvas == null || canvas.transform.Find("CreditosFotos") != null) return;

        var credits = UiText(canvas.transform, "CreditosFotos", PhotoCredits, 16f, Cream, TextAlignmentOptions.Center);
        Place(credits.gameObject, new Vector2(0.5f, 0.5f), new Vector2(0f, -300f), new Vector2(1200f, 80f));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
