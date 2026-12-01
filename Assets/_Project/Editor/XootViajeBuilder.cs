using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Contexto del viaje: antes de jugar se explica que Aketzali vuelve a recorrer los lugares que visitó
// con su amigo; cada nivel empieza con la foto de ese recuerdo y se avisa que el viaje continuará.
// El storyboard no se modifica: las páginas nuevas van después de él.
public static partial class XootBuilder
{
    private const string TripArt = "Assets/_Project/Art/Viaje/";

    [MenuItem("Xoot/53 Contexto - el viaje que hicieron juntos")]
    public static void AddTripContext()
    {
        AssetDatabase.Refresh();
        TripLevels();
        TripIntro();
        TripClue();
        TripEnding();
        TripClosing();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Contexto del viaje listo.");
    }

    // Con los mismos ajustes de importación que las viñetas del storyboard
    private static Sprite TripSprite(string name)
    {
        string path = TripArt + name + ".png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var model = (TextureImporter)AssetImporter.GetAtPath("Assets/_Project/Art/Cinematica/escena_16.png");
        var settings = new TextureImporterSettings();
        model.ReadTextureSettings(settings);
        importer.SetTextureSettings(settings);
        importer.textureCompression = model.textureCompression;
        importer.maxTextureSize = 2048;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void TripLevels()
    {
        TripLevel("Nivel1_Queretaro", 1, "«Aquí empezó todo: el primer lugar que visitamos juntos.»",
            "«Esta estación... aquí empezamos el viaje, pero no la recuerdo así.»\n\nSube hasta la puerta. En 3 cofres hay llaves y pistas sobre tu amigo.\n\nA/D o flechas: moverte · Shift: correr · Espacio: saltar · E: abrir");
        TripLevel("Nivel2_Guanajuato", 2, "«Aquí nos perdimos juntos en los callejones.»", null);
        TripLevel("Nivel3_Puebla", 3, "«Aquí mi amigo dibujó los dos volcanes.»",
            "«Hace tiempo, desde estas azoteas, miramos juntos los dos volcanes.»\n\nAquí viven los teporingos: no los pises. Las rocas brillan en el suelo antes de caer.");
        TripLevel("Nivel4_Oaxaca", 4, "«Aquí pusimos juntos una ofrenda con flores.»", null);
        TripLevel("Nivel5_Yucatan", 5, "«Aquí nos tomamos nuestra última foto.»",
            "«Hace tiempo vinimos juntos a conocer las pirámides. Aquí tiene que estar la última pista.»\n\nCuidado con el pantano: el cocodrilo asoma los ojos, mueve el agua y salta. Espera a que baje.");

        // La fotografía recupera sus colores; el recuerdo ya no promete ver el rostro
        var last = AssetDatabase.LoadAssetAtPath<LevelData>(Data + "Nivel5_Yucatan.asset");
        Set(last, "memoryText", last.MemoryText.Replace("Su rostro casi está completo.", "El recuerdo casi está completo."));
        EditorUtility.SetDirty(last);
    }

    private static void TripLevel(string asset, int number, string travelText, string introText)
    {
        var data = AssetDatabase.LoadAssetAtPath<LevelData>(Data + asset + ".asset");
        Set(data, "travelPhoto", TripSprite("nivel_" + number));
        Set(data, "travelText", travelText);
        if (introText != null) Set(data, "introText", introText);
        EditorUtility.SetDirty(data);
    }

    private static void TripIntro()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Intro.unity");
        var intro = Object.FindAnyObjectByType<IntroComic>();
        var so = new SerializedObject(intro);
        var panels = so.FindProperty("panels");

        AddTripPanel(panels, TripSprite("inicio_1_recuerdo"), 6f, false);
        AddTripPanel(panels, TripSprite("inicio_2_carta"), 8f, true);
        AddTripPanel(panels, TripSprite("inicio_3_album"), 8f, true);

        var hint = GameObject.Find("Comic").transform.Find("Saltar").GetComponent<TMP_Text>();
        so.FindProperty("hintLabel").objectReferenceValue = hint;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void AddTripPanel(SerializedProperty panels, Sprite sprite, float seconds, bool wait)
    {
        for (int i = 0; i < panels.arraySize; i++)
            if (panels.GetArrayElementAtIndex(i).FindPropertyRelative("image").objectReferenceValue == sprite) return;

        panels.arraySize++;
        var panel = panels.GetArrayElementAtIndex(panels.arraySize - 1);
        panel.FindPropertyRelative("image").objectReferenceValue = sprite;
        panel.FindPropertyRelative("duration").floatValue = seconds;
        panel.FindPropertyRelative("zoomStart").floatValue = 1f;
        panel.FindPropertyRelative("zoomEnd").floatValue = wait ? 1f : 1.04f;
        panel.FindPropertyRelative("sound").objectReferenceValue = null;
        panel.FindPropertyRelative("soundVolume").floatValue = 1f;
        panel.FindPropertyRelative("waitForPlayer").boolValue = wait;
    }

    // La pista del boleto cuenta una visita que ya pasó
    private const string TicketClue = "En el cofre hay un boleto viejo, de cuando tú y tu amigo visitaron juntos Chichén Itzá. "
        + "Detrás, alguien anotó: «Desde 1988 es de toda la humanidad. Nosotros la conocimos juntos».";

    private static void TripClue()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel5_Yucatan.unity");
        foreach (var chest in Object.FindObjectsByType<KeyChest>(FindObjectsInactive.Include))
        {
            var so = new SerializedObject(chest);
            var clue = so.FindProperty("clueText");
            if (clue == null || !clue.stringValue.Contains("Desde 1988")) continue;

            clue.stringValue = TicketClue;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void TripEnding()
    {
        var pages = new[] { TripSprite("final_1_album"), TripSprite("final_2_carta") };
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/EncuentroFinal.unity");
        var ui = Object.FindAnyObjectByType<FinalEncounterUI>();
        var canvas = GameObject.Find("Encuentro").transform;
        if (canvas.Find("Epilogo") == null)
        {
            var black = UiImage(canvas, "Epilogo", null, Color.black);
            Stretch(black.gameObject);
            black.raycastTarget = true; // tapa los botones de abajo
            var picture = UiImage(black.transform, "Pagina", pages[0], Color.white);
            picture.preserveAspect = true;
            Stretch(picture.gameObject);

            var next = Object.Instantiate(canvas.Find("Continuar").gameObject, black.transform);
            next.name = "Siguiente";
            next.SetActive(true);
            var rect = next.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-22f, 18f);
            rect.sizeDelta = new Vector2(200f, 50f);
            next.GetComponentInChildren<TMP_Text>().text = "Continuar";

            Set(ui, "epilogue", black.gameObject);
            Set(ui, "epiloguePicture", picture);
            Set(ui, "epilogueButton", next.GetComponent<Button>());
            black.gameObject.SetActive(false);
        }

        Set(ui, "epiloguePages", pages);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void TripClosing()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var canvas = GameObject.Find("Cierre").transform;
        var title = canvas.Find("Titulo").GetComponent<TMP_Text>();
        title.text = "Continuará…";
        var story = canvas.Find("Historia").GetComponent<TMP_Text>();
        story.text = "Querétaro, Guanajuato, Puebla, Oaxaca y Yucatán son los primeros lugares del viaje.\n"
            + "El viaje continuará por los demás lugares que recorrieron juntos.";
        story.fontSize = 25f;
        EditorUtility.SetDirty(title);
        EditorUtility.SetDirty(story);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
