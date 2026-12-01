using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// La ficha del puma usa una foto real, como las de los demás animales, y se agrega a los créditos.
public static partial class XootBuilder
{
    [MenuItem("Xoot/52 Puebla - foto real del puma")]
    public static void PumaPhoto()
    {
        AssetDatabase.Refresh();
        ImportPhoto("foto_puma.jpg", 100f);
        SetCardPhoto("Animal_Puma", "foto_puma.jpg");
        AssetDatabase.SaveAssets();

        var end = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Cierre.unity");
        var text = GameObject.Find("Cierre").transform.Find("CreditosFotos").GetComponent<TMP_Text>();
        text.text = AllCredits;
        EditorUtility.SetDirty(text);
        EditorSceneManager.MarkSceneDirty(end);
        EditorSceneManager.SaveScene(end);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Puma: foto real y créditos listos.");
    }
}
