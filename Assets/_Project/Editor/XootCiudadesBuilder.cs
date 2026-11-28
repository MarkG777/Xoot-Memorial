using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Panorámicas reales de Querétaro y Guanajuato. Los fondos anteriores no se borran, quedan apagados.
public static partial class XootBuilder
{
    private const string CityCredits =
        "Fotos reales de Wikimedia Commons\n" +
        "Querétaro: Drone Films (CC BY 3.0) · Guanajuato: KennyOMG (CC BY-SA 4.0) · Popocatépetl e Iztaccíhuatl: Luisalvaz (CC BY-SA 4.0)\n" +
        "Oaxaca: Gabriel Tobías Ayora Tobilla (dominio público) · Fondos recortados u oscurecidos\n" +
        "Víbora: Juan Cruzado Cortés (CC BY-SA 4.0) · Alacrán: Tomas Castelazo (CC BY-SA 3.0)\n" +
        "Teporingo: ProtoplasmaKid (CC BY-SA 4.0) · Liebre de Tehuantepec: tereso30 (CC BY 4.0)";

    [MenuItem("Xoot/36 Panoramicas de Queretaro y Guanajuato")]
    public static void AddCityPanoramas()
    {
        ImportPhoto("fondo_queretaro_ciudad.png", 1920f / 26f);
        ImportPhoto("fondo_guanajuato_ciudad.png", 1920f / 28f);
        ReplaceBackground("Nivel1_Queretaro", "fondo_queretaro_ciudad.png", "FotoDeFondo", 26f, -2.4f);
        ReplaceBackground("Nivel2_Guanajuato", "fondo_guanajuato_ciudad.png", "Fondo/Acueducto", 28f, -2.2f);
        UpdateEndCredits();
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Panorámicas agregadas.");
    }

    // Pone la foto nueva en la cámara y apaga el fondo anterior (hijo de la cámara u objeto de la escena)
    private static void ReplaceBackground(string sceneName, string file, string previous, float width, float bottomOffset)
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + sceneName + ".unity");
        var camera = Camera.main;
        if (camera.transform.Find("FotoCiudad") != null) return;

        var old = camera.transform.Find(previous);
        var oldObject = old != null ? old.gameObject : FindInScene(previous);

        CreateBackdrop(camera, "FotoCiudad", file, width, bottomOffset);
        if (oldObject != null) oldObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void CreateBackdrop(Camera camera, string name, string file, float width, float bottomOffset)
    {
        var item = new GameObject(name);
        item.transform.SetParent(camera.transform, false);
        item.transform.localPosition = new Vector3(0f, 0f, 9.9f);
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Photos + file);
        renderer.sortingOrder = -96;
        var backdrop = item.AddComponent<PhotoBackdrop>();
        Set(backdrop, "targetCamera", camera);
        Set(backdrop, "minWidth", width);
        Set(backdrop, "bottomOffset", bottomOffset);
        backdrop.Place(0f);
    }

    private static void UpdateEndCredits()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var credits = GameObject.Find("Cierre").transform.Find("CreditosFotos");
        var text = credits.GetComponent<TMP_Text>();
        text.text = CityCredits;
        text.fontSize = 15f;
        credits.GetComponent<RectTransform>().sizeDelta = new Vector2(1200f, 104f);
        credits.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -305f);
        EditorUtility.SetDirty(text);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
