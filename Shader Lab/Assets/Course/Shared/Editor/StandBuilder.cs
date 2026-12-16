using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static Greywind.LessonCatalog;
using Object = UnityEngine.Object;

namespace Greywind.Editor
{
    // One-time migration from the saved S00 scene. Never replace generated assets on re-entry.
    public static class StandBuilder
    {
        public const string Shared = "Assets/Course/Shared/";
        public const string TrackPath = Shared + "Fixtures/Jump.json";
        const string CoastPath = Shared + "Prefabs/Coast.prefab";

        [MenuItem("Greywind/S01/Create stand from S00")]
        public static void Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.sceneCount != 1 ||
                EditorSceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Save and stop first.");
            if (File.Exists(Hub) || File.Exists(CoastPath)) return;
            var scene = EditorSceneManager.OpenScene(Calibration);
            if (scene.rootCount != 5 || !GameObject.Find("Plinth") || !GameObject.Find("Sphere") ||
                !GameObject.Find("Cube")) throw new InvalidOperationException("Expected S00.");
            var root = new GameObject("Calibration").AddComponent<LessonRoot>();
            root.eye = Camera.main;
            root.studioSky = root.eye.backgroundColor;
            root.coastSky = Hex("ACBEC7");
            root.views = new[] { Marker("Шкала", new(0, 1.83f, -6.6f), new(0, .94f, 0)),
                Marker("Глубина", new(3.8f, 2.9f, -5.4f), new(0, .85f, 0)) };
            root.eye.transform.SetPositionAndRotation(root.views[0].position, root.views[0].rotation);
            var slate = Mat("Slate", "444F56");
            var brass = Mat("Ochre", "DF9B48");
            var mist = Mat("Mist", "B6C1C0");
            root.matte = Mat("Matte", "8AABB3");
            root.polished = Mat("Polished", "8AABB3", .91f, .35f);
            var matteSphere = GameObject.Find("Sphere");
            matteSphere.transform.position = new(-1.45f, .61f, .15f);
            matteSphere.GetComponent<Renderer>().sharedMaterial = root.matte;
            Shape("Gloss", PrimitiveType.Sphere, null, new(1.45f, .61f, .15f),
                Vector3.one * 1.22f, root.polished);
            var cube = GameObject.Find("Cube");
            cube.transform.position = new(0, .45f, .15f);
            cube.transform.localScale = Vector3.one * .9f;
            cube.GetComponent<Renderer>().sharedMaterial = root.matte;
            var plinth = GameObject.Find("Plinth");
            plinth.transform.localScale = new(5.4f, .075f, 3.7f);
            plinth.GetComponent<Renderer>().sharedMaterial = slate;
            Shape("Reference plane", PrimitiveType.Plane, null, new(0, -.16f, 0),
                new(.72f, 1, .5f), Mat("Reference", "808789"));
            var rig = new GameObject("Metric guides").transform;
            for (int i = 0; i <= 8; ++i)
            {
                Box($"Height {i * 25} cm", rig, new(-2.54f, i * .25f, 1),
                    new(i % 4 == 0 ? .32f : .16f, .026f, .04f), i % 4 == 0 ? brass : mist);
                Box($"Depth {i * 50} cm", rig, new(2.96f, -.15f, -2 + i * .5f),
                    new(i % 2 == 0 ? .52f : .25f, .02f, .035f), i % 2 == 0 ? brass : slate);
            }
            Box("Ruler", rig, new(-2.72f, .92f, 1), new(.035f, 2.16f, .04f), mist);
            var chart = Texture("ValueScale", 550, 60, (x,y) =>
            {
                float v = (x / 50) / 10f;
                if (y < 5 || x % 50 < 1) return Hex("23313B");
                return new Color(v, v, v);
            }, false);
            Shape("Linear 0 to 1", PrimitiveType.Quad, rig, new(0, 1.88f, 1.1f),
                new(4.66f, .51f, 1), Card("ValueScale", chart));
            var rgb = Texture("RGB", 128, 112, (x,y) =>
            {
                float r = y / 111f, b = x / 127f - .5f * r, g = 1 - b - r;
                return g < 0 || b < 0 ? Color.clear : new Color(r,g,b);
            }, true);
            Shape("RGB triangle", PrimitiveType.Quad, rig, new(0, 1.28f, .38f),
                new(.64f, .56f, 1), Card("RGB", rgb, true));
            var shore = Coast(slate, brass, mist);
            PrefabUtility.SaveAsPrefabAssetAndConnect(shore, CoastPath, InteractionMode.AutomatedAction);
            root.hero = shore.GetComponentInChildren<CharacterController>();
            root.reference = AssetDatabase.LoadAssetAtPath<TextAsset>(TrackPath);
            root.samples = new[] {cube.GetComponent<Renderer>(), root.hero.transform.Find("Pack").GetComponent<Renderer>()};
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException(Calibration);

            var hub = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.42f, .45f, .5f);
            RenderSettings.reflectionIntensity = 0;
            var cam = new GameObject("Hub Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("11212A");
            cam.cullingMask = 0;
            var menu = new GameObject("Course").AddComponent<HubMenu>();
            menu.catalog = AssetDatabase.LoadAssetAtPath<TextAsset>(Start + "Catalog.json");
            if (!menu.catalog || !EditorSceneManager.SaveScene(hub, Hub)) throw new IOException(Hub);
            EditorBuildSettings.scenes = new[] {new EditorBuildSettingsScene(Hub, true)}
                .Concat(EditorBuildSettings.scenes.Where(s => s.path != Hub)).ToArray();
            EditorSceneManager.OpenScene(Calibration);
        }

        static GameObject Coast(Material slate, Material brass, Material mist)
        {
            Texture("Noise", 64, 64, (x,y) => {
                uint n = (uint)(x + 64 * y + ExperimentClock.Seed);
                n ^= n << 13; n ^= n >> 17; n ^= n << 5;
                return Color.white * ((n & 255) / 255f);
            }, false);
            var needles = Texture("Needles", 128, 128, (x,y) => {
                int d = Math.Abs(x - 64);
                if (d <= 2) return Hex("574737");
                if (d > 56 - y / 3 || y < d / 2 + 5 || (y - d / 2) % 13 > 6 - d / 12) return Color.clear;
                return (y - d / 2) % 13 < 2 ? Hex("67734A") : Hex("293625");
            }, true);
            var card = Card("Needles", needles, true);
            var water = Mat("Water", "526C80", .55f);
            var grass = Mat("Heather", "67734A");
            var rock = Mat("Rock", "54595A");
            var dark = Mat("Cave", "384547");
            var shore = new GameObject("Coast").transform;
            shore.position = new(80, 0, 0);
            var sea = Shape("Water", PrimitiveType.Plane, shore, new(0,-1.9f,10), new(8,1,11), water);
            Object.DestroyImmediate(sea.GetComponent<Collider>());
            Box("Start ledge", shore, new(0,-1.6f,-1.5f), new(5,3.2f,9), rock);
            Box("Landing ledge", shore, new(.5f,-1.5f,9.5f), new(6,3.4f,10), slate);
            Box("Trail", shore, new(.5f,.23f,10), new(5.8f,.06f,8.8f), grass);
            Box("Takeoff", shore, new(0,.004f,2.23f), new(3,.008f,.12f), brass);
            Box("Landing", shore, new(0,.204f,5.45f), new(3,.008f,.12f), brass);
            Box("Slope", shore, new(0,.83f,13), new(3,.4f,5), rock).transform.localRotation = Quaternion.Euler(-18,0,0);
            Box("Cave floor", shore, new(0,-.5f,18), new(6,4.1f,6), dark);
            foreach (int side in new[]{-1,1})
                Box("Cave wall", shore, new(2.35f*side,2.9f,18), new(1.4f,4,6), dark)
                    .transform.localRotation = Quaternion.Euler(0,0,side*9);
            Box("Cave roof", shore, new(0,5,18), new(6,1,6.3f), rock);
            for (int i = 0; i < 22; i++)
            {
                float h = 2 + i % 5 * .75f;
                float x = i % 3 == 0 ? -9 - i % 4 : 5 + i % 4;
                var crag = Box("Outcrop", shore, new(x, h * .5f - 2.6f, i * 1.4f - 4),
                    new(3.2f, h + 1, 4), i % 2 == 0 ? slate : rock);
                crag.transform.localRotation = Quaternion.Euler(8, 14 * i, i % 2 == 0 ? 12 : -16);
                if (i % 3 != 0 && i < 12)
                    Object.DestroyImmediate(Shape("Needle card", PrimitiveType.Quad, shore, new(3.7f,h - 1.25f,i * 1.4f),
                        new(1.6f,2.5f,1), card).GetComponent<Collider>());
            }
            var hero = new GameObject("Walker");
            hero.transform.SetParent(shore, false);
            hero.layer = LayerMask.NameToLayer("Ignore Raycast");
            hero.transform.localPosition = new(0,.04f,0);
            var body = hero.AddComponent<CharacterController>();
            body.height = 1.8f;
            body.center = Vector3.up * .9f;
            body.radius = .32f;
            body.skinWidth = .025f;
            body.minMoveDistance = 0;
            void Part(string name, Vector3 at, Vector3 size, Material material)
            {
                var part = Shape(name, PrimitiveType.Capsule, hero.transform, at, size, material);
                Object.DestroyImmediate(part.GetComponent<Collider>());
            }
            Part("Coat", new(0,1.02f,0), new(.58f,.45f,.42f), brass);
            Part("Hood", new(0,1.55f,0), new(.44f,.24f,.44f), mist);
            Part("Pack", new(0,1.1f,-.21f), new(.38f,.28f,.22f), dark);
            foreach (int s in new[]{-1,1})
            {
                Part("Boot", new(.15f*s,.37f,0), new(.23f,.37f,.26f), dark);
                Part("Arm", new(.34f*s,1,0), new(.18f,.34f,.21f), rock);
            }
            return shore.gameObject;
        }

        static Transform Marker(string name, Vector3 eye, Vector3 target)
        {
            var mark = new GameObject(name).transform;
            mark.position = eye;
            mark.LookAt(target);
            return mark;
        }

        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material mat)
            => Shape(name, PrimitiveType.Cube, parent, pos, size, mat);

        static GameObject Shape(string name, PrimitiveType kind, Transform parent, Vector3 pos, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(kind);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static Color Hex(string code)
        {
            ColorUtility.TryParseHtmlString("#" + code, out var value);
            return value;
        }

        static Material Mat(string name, string code, float smoothness = .08f, float metal = 0)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", Hex(code));
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metal);
            return Store(mat, name);
        }

        static Material Card(string name, Texture2D texture, bool cutout = false)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetTexture("_BaseMap", texture);
            if (cutout)
            {
                mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetFloat("_AlphaClip", 1);
                mat.SetFloat("_Cull", 0);
                mat.renderQueue = 2450;
            }
            return Store(mat, name);
        }

        static Material Store(Material mat, string name)
        {
            string path = Shared + "Rendering/" + name + ".mat";
            if (File.Exists(path)) throw new IOException(path);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        static Texture2D Texture(string name, int w, int h, Func<int,int,Color> pixel, bool srgb)
        {
            string path = Shared + "Textures/" + name + ".png";
            if (File.Exists(path)) throw new IOException(path);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
            for (int y = 0; y < h; ++y)
                for (int x = 0; x < w; ++x) tex.SetPixel(x,y,pixel(x,y));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = srgb;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = name == "Needles";
            importer.wrapMode = name == "Noise" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.filterMode = name == "ValueScale" ? FilterMode.Point : FilterMode.Bilinear;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
