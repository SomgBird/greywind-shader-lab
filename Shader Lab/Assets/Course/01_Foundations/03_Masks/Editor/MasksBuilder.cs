using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Greywind.Editor
{
    public static class MasksBuilder
    {
        const string Root = "Assets/Course/01_Foundations/03_Masks/";
        const string ScenePath = Root + "Scenes/Masks.unity";

        public static void Generate()
        {
            if (!File.Exists(ScenePath)) CreateScene();
            if (!EditorBuildSettings.scenes.Any(s => s.path == ScenePath))
                EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath,true)).ToArray();
            StandChecks.Validate();
        }

        static void CreateScene()
        {
            Material Make(string name, string path, Color? tint = null)
            {
                string file = Root + "Materials/" + name + ".mat";
                if (File.Exists(file)) return AssetDatabase.LoadAssetAtPath<Material>(file);
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(Root + path);
                if (!shader || ShaderUtil.ShaderHasError(shader)) throw new System.Exception(path);
                var mat = new Material(shader);
                if (tint.HasValue) mat.SetColor("_Tint", tint.Value);
                AssetDatabase.CreateAsset(mat,file);
                return mat;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lab = new GameObject("Masks").AddComponent<Masks>();
            lab.eye = new GameObject("Main Camera").AddComponent<Camera>();
            lab.eye.tag = "MainCamera";
            lab.eye.clearFlags = CameraClearFlags.SolidColor;
            lab.eye.backgroundColor = LabUI.Slate;
            lab.eye.orthographic = true;
            lab.eye.orthographicSize = 2.85f;
            lab.eye.transform.position = new Vector3(1.45f,0,-9);
            const string gauge = "Shaders/Gauge.shader";
            lab.baseline = Make("Slate",gauge,new Color(.32f,.44f,.48f));
            lab.manual = Make("Manual","Shaders/Manual.shader");
            lab.nodes = Make("Nodes","Graphs/Nodes.shadergraph");
            lab.hybrid = Make("Shore","Graphs/Shore.shadergraph");
            MeshRenderer Box(string name, Vector3 position, Vector3 size, Material material)
            {
                var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(obj.GetComponent<Collider>());
                obj.name = name;
                obj.transform.SetParent(lab.transform);
                obj.transform.position = position;
                obj.transform.localScale = size;
                var renderer = obj.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                return renderer;
            }
            lab.wall = Box("Sea wall",Vector3.left,new Vector3(2.9f,2.75f,.32f),lab.baseline);
            lab.plate = Box("Inclined plate",Vector3.right * 1.7f,new Vector3(1.55f,2.9f,.16f),lab.baseline);
            lab.plate.transform.rotation = Quaternion.Euler(24,0,0);
            lab.water = Box("Water",new Vector3(0,-.015f,0),new Vector3(6,.03f,2),
                Make("Water",gauge,new Color(.06f,.78f,.86f)));
            lab.limit = Box("Upper edge",new Vector3(0,.5f,-.82f),new Vector3(5,.023f,.02f),
                Make("Gold",gauge,new Color(1,.53f,.09f)));
            var sand = Make("Sand",gauge,new Color(1,.86f,.62f));
            lab.feather = Box("Softness",new Vector3(0,.55f,-.81f),new Vector3(.16f,.1f,.02f),sand);
            for (int i = -6; i <= 6; i++)
                Box("Tick " + i,new Vector3(-2.53f,i * .25f,-.3f),
                    new Vector3(i % 4 == 0 ? .46f : .25f,.018f,.025f),sand);
            if (!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
        }
    }
}
