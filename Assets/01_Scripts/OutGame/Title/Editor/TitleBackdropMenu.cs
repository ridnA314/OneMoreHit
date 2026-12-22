using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEditor.SceneManagement;
using Motion = OneMoreHit.Title.TitleBackdrop.Motion;

namespace OneMoreHit.Title
{
    public static class TitleBackdropMenu
    {
        private const string Folder = "Assets/03_Sprites/Background/Title/";
        private const string MaterialPath =
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat";
        private const string Menu = "Tools/One More Hit/Create Title Background";

        private static Sprite[] LoadSheet(string name, int w, int h, int cols, int rows)
        {
            string path = Folder + name + ".png";
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (!imp) throw new InvalidOperationException("Missing title texture: " + path);
            bool multiple = cols * rows > 1;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = multiple ? SpriteImportMode.Multiple : SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100;
            imp.maxTextureSize = 4096;
            imp.mipmapEnabled = false;
            imp.isReadable = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.filterMode = FilterMode.Point;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.alphaSource = TextureImporterAlphaSource.FromInput;
            imp.alphaIsTransparency = true;
            var settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null || tex.width != w * cols || tex.height != h * rows)
                throw new InvalidOperationException("Unexpected size or import override: " + path);

            if (multiple)
            {
                var factory = new SpriteDataProviderFactories();
                factory.Init();
                var provider = factory.GetSpriteEditorDataProviderFromObject(tex);
                provider.InitSpriteEditorDataProvider();
                var oldRects = provider.GetSpriteRects();
                var ids = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
                var rects = new List<SpriteRect>();
                var pairs = new List<SpriteNameFileIdPair>();
                for (int i = 0; i < cols * rows; i++)
                {
                    string key = name + "_" + i.ToString("D2");
                    var prior = oldRects.FirstOrDefault(old => old.name == key);
                    var rect = new SpriteRect
                    {
                        name = key,
                        spriteID = prior == null ? GUID.Generate() : prior.spriteID,
                        rect = new Rect((i % cols) * w, (rows - 1 - i / cols) * h, w, h),
                        pivot = new Vector2(.5f, .5f),
                        alignment = SpriteAlignment.Center
                    };
                    rects.Add(rect);
                    pairs.Add(new SpriteNameFileIdPair(key, rect.spriteID));
                }
                provider.SetSpriteRects(rects.ToArray());
                ids.SetNameFileIdPairs(pairs);
                provider.Apply();
                ((AssetImporter)provider.targetObject).SaveAndReimport();
            }
            Sprite[] result = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
                .OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
            if (result.Length != cols * rows || result.Any(s => s.rect.width != w || s.rect.height != h))
                throw new InvalidOperationException("Sprite grid check failed: " + path);
            return result;
        }

        [MenuItem(Menu, true)]
        private static bool CanBuild() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(Menu)]
        private static void Create()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var existing = scene.GetRootGameObjects().Select(r => r.GetComponent<TitleBackdrop>())
                .FirstOrDefault(c => c != null);
            if (existing)
            {
                Selection.activeGameObject = existing.gameObject;
                Debug.Log("One More Hit title already exists in this scene.", existing);
                return;
            }
            GameObject root = null;
            try
            {
                var sheets = new Dictionary<string, Sprite[]>();
                void Import(string name, int w, int h, int cols, int rows)
                {
                    EditorUtility.DisplayProgressBar("One More Hit", name, sheets.Count / 17f);
                    sheets.Add(name, LoadSheet(name, w, h, cols, rows));
                }
                Import("Sky", 1980, 600, 1, 1);
                Import("Landscape", 1980, 1080, 1, 1);
                Import("Canopy", 784, 332, 4, 3);
                Import("Cloud01", 392, 136, 1, 1);
                Import("Cloud02", 346, 72, 1, 1);
                Import("Cloud03", 145, 80, 1, 1);
                Import("ShrubsLeft", 208, 200, 4, 3);
                Import("ShrubsRight", 496, 286, 4, 3);
                Import("FlowersLeft", 256, 384, 4, 3);
                Import("FlowersRight", 464, 384, 4, 3);
                Import("Rotor", 136, 136, 1, 1);
                Import("Windmill", 136, 136, 6, 4);
                Import("Pennants", 216, 124, 4, 2);
                Import("Waterfall", 176, 220, 4, 2);
                Import("Miasma", 252, 192, 4, 4);
                Import("Glint", 56, 56, 4, 2);
                Import("Leaf", 60, 60, 4, 3);
                var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
                root = new GameObject("One More Hit - Title Background");
                var title = root.AddComponent<TitleBackdrop>();
                title.targetCamera = Camera.main;
                var layers = new List<TitleBackdrop.Layer>();
                void Add(string key, int x, int y, int order, float seconds, float offset, Motion mode, float opacity)
                {
                    var go = new GameObject(key + " " + layers.Count.ToString("D2"));
                    go.transform.SetParent(root.transform, false);
                    if (mode == Motion.SmallLeaf) go.transform.localScale = Vector3.one * .5f;
                    var sr = go.AddComponent<SpriteRenderer>();
                    if (mat) sr.sharedMaterial = mat;
                    sr.sortingOrder = -100 + order;
                    layers.Add(new TitleBackdrop.Layer
                    {
                        target = sr,
                        frames = sheets[key],
                        motion = mode,
                        topLeft = new Vector2(x, y),
                        cycleSeconds = seconds,
                        startPhase = offset,
                        opacity = opacity
                    });
                }
                Add("Sky", 0, 0, 0, 0f, 0f, Motion.Loop, 1f);
                Add("Cloud03", 861, 407, 2, 121f, 0f, Motion.Drift, 0.64f);
                Add("Cloud02", 406, 334, 3, 108f, 0f, Motion.Drift, 0.75f);
                Add("Cloud01", 1070, 139, 4, 83f, 0f, Motion.Drift, 0.8f);
                Add("Landscape", 0, 0, 10, 0f, 0f, Motion.Loop, 1f);
                Add("Canopy", 0, 0, 15, 3f, 0f, Motion.Loop, 1f);
                Add("ShrubsLeft", 0, 608, 18, 2.4f, 0f, Motion.Loop, 1f);
                Add("ShrubsRight", 1484, 550, 18, 3f, 0.19f, Motion.Loop, 1f);
                Add("Windmill", 260, 464, 19, 2.4f, 0f, Motion.Loop, 1f);
                Add("Waterfall", 1540, 538, 20, 0.8f, 0f, Motion.Loop, 1f);
                Add("Miasma", 1672, 332, 20, 2.4f, 0f, Motion.Loop, 1f);
                Add("Pennants", 1634, 358, 21, 1f, 0f, Motion.Loop, 1f);
                Add("FlowersLeft", 0, 696, 24, 2f, 0f, Motion.Loop, 1f);
                Add("FlowersRight", 1516, 696, 24, 2.4f, 0.61f, Motion.Loop, 1f);
                Add("Leaf", 16, 109, 31, 8.4f, 0.43f, Motion.Leaf, 1f);
                Add("Leaf", 205, 96, 31, 11.5f, 0.08f, Motion.SmallLeaf, 1f);
                Add("Leaf", 1402, -40, 31, 9.7f, 0.53f, Motion.Leaf, 1f);
                Add("Leaf", 475, 18, 31, 13.2f, 0.78f, Motion.SmallLeaf, 1f);
                Add("Glint", 1660, 801, 32, 4.8f, 0.04f, Motion.Twinkle, 1f);
                Add("Glint", 1582, 828, 32, 6.3f, 0.68f, Motion.Twinkle, 1f);
                Add("Glint", 1615, 926, 32, 5.5f, 0.45f, Motion.Twinkle, 1f);
                Add("Glint", 1695, 833, 32, 4.8f, 0.13f, Motion.Twinkle, 1f);
                title.layers = layers.ToArray();
                title.Sample(0);
                Undo.RegisterCreatedObjectUndo(root, "Create One More Hit title");
                EditorSceneManager.MarkSceneDirty(scene);
                Selection.activeGameObject = root;
                if (!title.targetCamera)
                    Debug.LogWarning("Assign the title scene camera to Target Camera.", title);
            }
            catch (Exception ex)
            {
                if (root) UnityEngine.Object.DestroyImmediate(root);
                Debug.LogException(ex);
            }
            finally { EditorUtility.ClearProgressBar(); }
        }
    }
}
