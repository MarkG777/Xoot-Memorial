using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// El agua y el vacío cuentan la caída al instante en todos los niveles.
public static partial class XootBuilder
{
    [MenuItem("Xoot/47 Agua y vacio - caida instantanea")]
    public static void InstantFall()
    {
        // El vacío es un prefab: al marcarlo, cambia en los cinco niveles
        var prefab = PrefabUtility.LoadPrefabContents(Prefabs + "Vacio.prefab");
        Set(prefab.GetComponent<Hazard>(), "instantFall", true);
        PrefabUtility.SaveAsPrefabAsset(prefab, Prefabs + "Vacio.prefab");
        PrefabUtility.UnloadPrefabContents(prefab);

        var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Nivel5_Yucatan.unity");
        int count = 0;
        foreach (var hazard in Object.FindObjectsByType<Hazard>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (hazard.name != "Pantano") continue;
            Set(hazard, "instantFall", true);
            count++;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        Debug.Log("Caída instantánea: vacío y " + count + " pantanos.");
    }
}
