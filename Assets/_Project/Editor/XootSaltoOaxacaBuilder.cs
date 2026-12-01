using UnityEditor;
using UnityEngine;

// Las plataformas que se caen, igual que las normales, se atraviesan desde abajo y solo son
// sólidas al pisarlas. En el nivel 4 una colgaba sobre el salto del elevador y lo bloqueaba.
public static partial class XootBuilder
{
    [MenuItem("Xoot/48 Plataformas que se caen - se atraviesan desde abajo")]
    public static void OneWayFallingPlatforms()
    {
        // Se cambia el prefab para que quede igual en todos los niveles
        var prefab = PrefabUtility.LoadPrefabContents(Prefabs + "PlataformaQueCae.prefab");
        prefab.GetComponent<BoxCollider2D>().usedByEffector = true;
        var effector = prefab.GetComponent<PlatformEffector2D>();
        if (effector == null) effector = prefab.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.surfaceArc = 160f;
        PrefabUtility.SaveAsPrefabAsset(prefab, Prefabs + "PlataformaQueCae.prefab");
        PrefabUtility.UnloadPrefabContents(prefab);
        Debug.Log("Plataformas que se caen: ahora se atraviesan desde abajo.");
    }
}
