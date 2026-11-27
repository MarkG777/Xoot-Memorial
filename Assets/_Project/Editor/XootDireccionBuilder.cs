using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// DE: Blend Trees por velocidad y dirección para Aketzali.
// Solo agrega: crea las imágenes y los clips mirando a la izquierda y cambia los árboles del Animator.
public static class XootDireccionBuilder
{
    private const string Folder = "Assets/_Project/Animations/";
    private const string ControllerPath = Folder + "Aketzali.controller";
    private static readonly string[] Actions = { "Idle", "Walk", "Run", "Jump", "Fall", "Hurt" };

    [MenuItem("Xoot/33 DE - Blend Tree por velocidad y direccion")]
    public static void Build()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (HasParameter(controller, "Direction"))
        {
            Debug.Log("El Blend Tree ya tiene el parámetro Direction; no se cambió nada.");
            return;
        }

        var right = new Dictionary<string, AnimationClip>();
        var left = new Dictionary<string, AnimationClip>();
        foreach (string action in Actions)
        {
            right[action] = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "Aketzali_" + action + ".anim");
            left[action] = CreateLeftClip(right[action], Folder + "Aketzali_" + action + "_Left.anim");
        }

        controller.AddParameter(new AnimatorControllerParameter
        {
            name = "Direction",
            type = AnimatorControllerParameterType.Float,
            defaultFloat = 1f
        });

        foreach (ChildAnimatorState child in controller.layers[0].stateMachine.states)
        {
            AnimatorState state = child.state;
            if (state.name == "Locomotion")
            {
                // 2D: en X la dirección (-1 izquierda, 1 derecha) y en Y la velocidad (0, 0.5 y 1)
                var tree = (BlendTree)state.motion;
                tree.blendType = BlendTreeType.FreeformCartesian2D;
                tree.blendParameter = "Direction";
                tree.blendParameterY = "Speed";
                tree.children = new ChildMotion[0];
                tree.AddChild(right["Idle"], new Vector2(1f, 0f));
                tree.AddChild(right["Walk"], new Vector2(1f, 0.5f));
                tree.AddChild(right["Run"], new Vector2(1f, 1f));
                tree.AddChild(left["Idle"], new Vector2(-1f, 0f));
                tree.AddChild(left["Walk"], new Vector2(-1f, 0.5f));
                tree.AddChild(left["Run"], new Vector2(-1f, 1f));
                EditorUtility.SetDirty(tree);
            }
            else if (right.ContainsKey(state.name))
            {
                // Saltar, caer y recibir daño: el árbol elige el lado
                var tree = new BlendTree
                {
                    name = state.name + " por direccion",
                    blendType = BlendTreeType.Simple1D,
                    blendParameter = "Direction",
                    useAutomaticThresholds = false,
                    hideFlags = HideFlags.HideInHierarchy
                };
                AssetDatabase.AddObjectToAsset(tree, controller);
                tree.AddChild(left[state.name], -1f);
                tree.AddChild(right[state.name], 1f);
                state.motion = tree;
            }
        }

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("Blend Tree por velocidad y dirección listo.");
    }

    private static bool HasParameter(AnimatorController controller, string name)
    {
        foreach (var parameter in controller.parameters)
            if (parameter.name == name) return true;
        return false;
    }

    // Copia el clip y cambia cada imagen por su versión espejo
    private static AnimationClip CreateLeftClip(AnimationClip source, string path)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(source), path);
            clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        }

        foreach (EditorCurveBinding binding in AnimationUtility.GetObjectReferenceCurveBindings(source))
        {
            ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(source, binding);
            for (int i = 0; i < keys.Length; i++)
                keys[i].value = MirrorSprite((Sprite)keys[i].value);
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        }

        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static Sprite MirrorSprite(Sprite original)
    {
        string sourcePath = AssetDatabase.GetAssetPath(original);
        string path = sourcePath.Replace(".png", "_izq.png");
        var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (existing != null) return existing;

        var image = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        image.LoadImage(File.ReadAllBytes(sourcePath));
        Color32[] pixels = image.GetPixels32();
        var mirrored = new Color32[pixels.Length];
        for (int y = 0; y < image.height; y++)
            for (int x = 0; x < image.width; x++)
                mirrored[y * image.width + x] = pixels[y * image.width + (image.width - 1 - x)];
        image.SetPixels32(mirrored);
        File.WriteAllBytes(path, image.EncodeToPNG());
        Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(path);

        // Mismos ajustes de importación que la imagen original
        var from = (TextureImporter)AssetImporter.GetAtPath(sourcePath);
        var to = (TextureImporter)AssetImporter.GetAtPath(path);
        var settings = new TextureImporterSettings();
        from.ReadTextureSettings(settings);
        to.SetTextureSettings(settings);
        to.textureCompression = from.textureCompression;
        to.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
