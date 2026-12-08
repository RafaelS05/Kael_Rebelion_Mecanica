#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Kael.EditorTools
{
    /// <summary>
    /// Importa los cuadros de animación (Assets/Sprites/Anim) como pixel art (16 px por unidad, sin filtro).
    /// </summary>
    public class KaelAnimSpriteImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Sprites/Anim/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 16;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            ti.SetTextureSettings(s);
        }
    }

    /// <summary>
    /// Asigna las animaciones a los prefabs de Kael y de los enemigos.
    /// Se ejecuta solo al abrir el proyecto (si aún no están asignadas) y también desde
    /// el menú Kael → Configurar animaciones.
    /// </summary>
    [InitializeOnLoad]
    public static class KaelAnimationSetup
    {
        const string Anim = "Assets/Sprites/Anim/";

        static KaelAnimationSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (SessionState.GetBool("KaelAnimChecked", false)) return;
                SessionState.SetBool("KaelAnimChecked", true);
                Apply(false);
            };
        }

        [MenuItem("Kael/Configurar animaciones", priority = 2)]
        public static void ApplyFromMenu() => Apply(true);

        public static void Apply(bool force)
        {
            const string kaelPrefab = "Assets/Prefabs/Characters/Kael.prefab";
            if (!File.Exists(kaelPrefab)) return; // el proyecto aún no se ha construido

            if (!force)
            {
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(kaelPrefab);
                var pa = existing != null ? existing.GetComponent<PlayerAnimator>() : null;
                if (pa != null && pa.walk != null && pa.walk.Length > 0 && pa.walk[0] != null) return;
            }

            Sprite[] kaelIdle = Load("Kael_Quieto_0", "Kael_Quieto_1");
            Sprite[] kaelWalk = Load("Kael_Caminar_0", "Kael_Caminar_1", "Kael_Caminar_2", "Kael_Caminar_3");
            if (kaelIdle == null || kaelWalk == null)
            {
                Debug.LogWarning("[Kael] No se encontraron los cuadros en " + Anim + ". Use Kael → Configurar animaciones cuando terminen de importarse.");
                return;
            }

            Configure(kaelPrefab, go =>
            {
                var a = go.GetComponent<PlayerAnimator>();
                if (a == null) a = go.AddComponent<PlayerAnimator>();
                a.idle = kaelIdle;
                a.walk = kaelWalk;
                a.jump = One("Kael_Saltar");
                a.fall = One("Kael_Caer");
                a.shoot = One("Kael_Disparar");
                go.GetComponent<SpriteRenderer>().sprite = kaelIdle[0];
            });

            Loop(new[] { "Assets/Prefabs/Enemies/Chatarra.prefab", "Assets/Prefabs/Enemies/Chatarra_Reforzado.prefab" },
                 Load("Chatarra_0", "Chatarra_1"), 6f, true);
            Loop(new[] { "Assets/Prefabs/Enemies/Voltio.prefab", "Assets/Prefabs/Enemies/Voltio_Reforzado.prefab" },
                 Load("Voltio_0", "Voltio_1"), 5f, false);
            Loop(new[] { "Assets/Prefabs/Enemies/Electabot.prefab", "Assets/Prefabs/Enemies/Electabot_Reforzado.prefab" },
                 Load("Electabot_0", "Electabot_1"), 12f, false);

            AssetDatabase.SaveAssets();
            Debug.Log("[Kael] Animaciones asignadas a Kael, Chatarra, Voltio y Electabot.");
        }

        static void Loop(string[] prefabs, Sprite[] frames, float fps, bool onlyWhenMoving)
        {
            if (frames == null) return;
            foreach (string path in prefabs)
            {
                if (!File.Exists(path)) continue;
                Configure(path, go =>
                {
                    var l = go.GetComponent<LoopAnimator>();
                    if (l == null) l = go.AddComponent<LoopAnimator>();
                    l.frames = frames;
                    l.fps = fps;
                    l.onlyWhenMoving = onlyWhenMoving;
                    go.GetComponent<SpriteRenderer>().sprite = frames[0];
                });
            }
        }

        static void Configure(string prefabPath, System.Action<GameObject> configure)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                configure(root);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static Sprite One(string name)
        {
            string path = Anim + name + ".png";
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null && File.Exists(path))
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return s;
        }

        static Sprite[] Load(params string[] names)
        {
            var list = new Sprite[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                list[i] = One(names[i]);
                if (list[i] == null) return null;
            }
            return list;
        }
    }
}
#endif
