using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Foto real de Chichén Itzá en el Nivel 5, fotos de cocodrilo, pavo y mono araña, y cocodrilo mejorado.
public static partial class XootBuilder
{
    private const string AllCredits =
        "Fotos reales de Wikimedia Commons (recortadas u oscurecidas) · Puma: Juan Pablo Esparza (CC BY-SA 4.0)\n" +
        "Querétaro: Drone Films (CC BY 3.0) · Guanajuato: KennyOMG (CC BY-SA 4.0) · Volcanes: Luisalvaz (CC BY-SA 4.0)\n" +
        "Oaxaca: Gabriel Tobías Ayora Tobilla (dominio público) · Chichén Itzá: Adam Jones, Ph.D. (CC BY-SA 3.0)\n" +
        "Víbora: Juan Cruzado Cortés (CC BY-SA 4.0) · Alacrán: Tomas Castelazo (CC BY-SA 3.0) · Teporingo: ProtoplasmaKid (CC BY-SA 4.0)\n" +
        "Liebre: tereso30 (CC BY 4.0) · Mono araña: Amado Demesa (CC BY-SA 2.0) · Cocodrilo: Cvmontuy (CC BY 4.0) · Pavo: Rbreidbrown (CC BY-SA 4.0)";

    [MenuItem("Xoot/46 Yucatan - foto real, fichas y cocodrilo mejorado")]
    public static void YucatanPhotos()
    {
        AssetDatabase.Refresh();
        ImportOaxacaSprite("cocodrilo_salta", SpriteAlignment.BottomCenter, false);
        ImportOaxacaSprite("cocodrilo_ojos", SpriteAlignment.BottomCenter, false);
        ImportPhoto("fondo_yucatan_ciudad.png", 1920f / 30f);
        foreach (string file in new[] { "foto_cocodrilo.jpg", "foto_pavo.jpg", "foto_mono.jpg" }) ImportPhoto(file, 100f);
        SetCardPhoto("Animal_Cocodrilo", "foto_cocodrilo.jpg");
        SetCardPhoto("Animal_Pavo", "foto_pavo.jpg");
        SetCardPhoto("Animal_MonoArana", "foto_mono.jpg");
        AssetDatabase.SaveAssets();

        // La zona de mordida crece con el dibujo nuevo
        var prefab = PrefabUtility.LoadPrefabContents(Prefabs + "Cocodrilo.prefab");
        var box = prefab.GetComponent<BoxCollider2D>();
        box.size = new Vector2(0.95f, 1.15f);
        box.offset = new Vector2(0.12f, 0.72f);
        prefab.transform.Find("Especie").localPosition = new Vector3(0f, 2f, 0f);
        PrefabUtility.SaveAsPrefabAsset(prefab, Prefabs + "Cocodrilo.prefab");
        PrefabUtility.UnloadPrefabContents(prefab);

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel5_Yucatan.unity");
        var camera = Camera.main;
        if (camera.transform.Find("FotoCiudad") == null)
            CreateBackdrop(camera, "FotoCiudad", "fondo_yucatan_ciudad.png", 30f, -1.4f);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        var end = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var credits = GameObject.Find("Cierre").transform.Find("CreditosFotos");
        var text = credits.GetComponent<TMP_Text>();
        text.text = AllCredits;
        text.fontSize = 14f;
        var rect = credits.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(1260f, 104f);
        rect.anchoredPosition = new Vector2(0f, -306f);
        EditorUtility.SetDirty(text);
        EditorSceneManager.MarkSceneDirty(end);
        EditorSceneManager.SaveScene(end);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Yucatán: foto y fichas listas.");
    }
}
