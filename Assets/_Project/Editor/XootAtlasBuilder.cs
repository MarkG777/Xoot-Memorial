using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

// AU, optimización: junta los dibujos pequeños en un Sprite Atlas para compartir textura.
public static partial class XootBuilder
{
    private const string AtlasPath = "Assets/_Project/Art/Atlas/AtlasDelJuego.spriteatlasv2";
    private const int LargestInAtlas = 256;

    [MenuItem("Xoot/51 AU - Sprite Atlas")]
    public static void BuildAtlas()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Atlas")) AssetDatabase.CreateFolder("Assets/_Project/Art", "Atlas");

        // Los fondos grandes se quedan fuera: llenarían el atlas ellos solos
        var packables = new List<Object>();
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Pixel.TrimEnd('/') }))
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid));
            if (texture.width <= LargestInAtlas && texture.height <= LargestInAtlas) packables.Add(texture);
        }

        var asset = new SpriteAtlasAsset();
        asset.Add(packables.ToArray());
        SpriteAtlasAsset.Save(asset, AtlasPath);
        AssetDatabase.ImportAsset(AtlasPath);

        var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(AtlasPath);
        importer.includeInBuild = true;
        var packing = importer.packingSettings;
        packing.enableRotation = false;
        packing.enableTightPacking = false;
        packing.padding = 4;
        importer.packingSettings = packing;

        // Igual que los dibujos sueltos: pixel art nítido, sin mipmaps ni compresión
        var texture2 = importer.textureSettings;
        texture2.filterMode = FilterMode.Point;
        texture2.generateMipMaps = false;
        texture2.sRGB = true;
        importer.textureSettings = texture2;

        var platform = importer.GetPlatformSettings("DefaultTexturePlatform");
        platform.maxTextureSize = 2048;
        platform.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SetPlatformSettings(platform);
        importer.SaveAndReimport();

        EditorSettings.spritePackerMode = SpritePackerMode.SpriteAtlasV2;
        SpriteAtlasUtility.PackAllAtlases(EditorUserBuildSettings.activeBuildTarget);
        AssetDatabase.SaveAssets();

        var atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(AtlasPath);
        Debug.Log("Sprite Atlas listo: " + (atlas != null ? atlas.spriteCount : 0) + " sprites de " + packables.Count + " texturas.");
    }
}
