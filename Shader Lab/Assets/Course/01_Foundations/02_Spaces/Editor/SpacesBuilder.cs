using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Greywind.Editor
{
    public static class SpacesBuilder
    {
        const string Root = "Assets/Course/01_Foundations/02_Spaces/";
        const string ScenePath = Root + "Scenes/Spaces.unity";

        static Mesh MakeWedge()
        {
            var mesh = new Mesh { name = "Slate" };
            var vertices = new List<Vector3>();
            var colors = new List<Color>();
            var tangents = new List<Vector4>();
            var triangles = new List<int>();
            void Face(float value, params Vector3[] points)
            {
                int start = vertices.Count;
                vertices.AddRange(points);
                var edge = (points[1] - points[0]).normalized;
                tangents.AddRange(Enumerable.Repeat(new Vector4(edge.x,edge.y,edge.z,1), points.Length));
                colors.AddRange(Enumerable.Repeat(new Color(.48f,.69f,.84f) * value, points.Length));
                for (int i = 2; i < points.Length; i++)
                    triangles.AddRange(new[] { start, start + i - 1, start + i });
            }
            Vector3[] front = {
                new(-.85f,-.46f,-.62f), new(-.76f,.18f,-.62f), new(.42f,.53f,-.62f),
                new(.8f,.32f,-.62f), new(.87f,-.46f,-.62f)
            };
            var back = front.Select(p => p + Vector3.forward * 1.24f).ToArray();
            Face(.28f, front);
            Face(.35f, back.Reverse().ToArray());
            float[] tones = { .47f,.9f,.62f,.39f,.21f };
            for (int i = 0; i < front.Length; i++)
            {
                int j = (i+1) % front.Length;
                Face(tones[i], front[i], back[i], back[j], front[j]);
            }
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.SetTangents(tangents);
            return mesh;
        }

        public static void Generate()
        {
            if (File.Exists(ScenePath)) { StandChecks.Validate(); return; }
            string graph = Root + "Graphs/UpMask.shadergraph";
            if (!File.Exists(graph))
            {
                string template = File.ReadAllText("Assets/Course/01_Foundations/01_FirstFrame/Graphs/VertexTint.shadergraph");
                File.WriteAllText(graph, template.Replace("Greywind/FirstFrame/Graph", "Greywind/Spaces/Graph"));
                AssetDatabase.ImportAsset(graph, ImportAssetOptions.ForceSynchronousImport);
            }
            Material Make(string name, string path, Color? tint = null)
            {
                string file = Root + "Materials/" + name + ".mat";
                if (File.Exists(file)) return AssetDatabase.LoadAssetAtPath<Material>(file);
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                if (!shader || ShaderUtil.ShaderHasError(shader)) throw new System.Exception(path);
                var mat = new Material(shader);
                if (tint.HasValue) { mat.SetFloat("_Mode",-1); mat.SetColor("_Tint", tint.Value); }
                AssetDatabase.CreateAsset(mat,file);
                return mat;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var lab = new GameObject("Spaces").AddComponent<Spaces>();
            lab.eye = new GameObject("Main Camera").AddComponent<Camera>();
            lab.eye.tag = "MainCamera";
            lab.eye.clearFlags = CameraClearFlags.SolidColor;
            lab.eye.backgroundColor = LabUI.Slate;
            lab.eye.fieldOfView = 36;
            lab.eye.transform.rotation = Quaternion.Euler(22,-18,0);
            lab.eye.transform.position = -9 * lab.eye.transform.forward;
            const string probe = Root + "Shaders/Coordinates.shader";
            lab.baseline = Make("Coordinates",probe);
            lab.manual = Make("SpaceProbe",Root + "Shaders/SpaceProbe.shader");
            lab.graph = Make("UpMask",graph);
            string file = Root + "Slate.asset";
            if (!File.Exists(file)) AssetDatabase.CreateAsset(MakeWedge(),file);
            var wedge = AssetDatabase.LoadAssetAtPath<Mesh>(file);
            MeshRenderer Create(string name, Vector3 position, Vector3 scale, Material mat, Mesh mesh = null)
            {
                var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(obj.GetComponent<Collider>());
                obj.name = name;
                obj.transform.SetParent(lab.transform);
                obj.transform.position = position;
                obj.transform.localScale = scale;
                if (mesh) obj.GetComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = obj.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = mat;
                return renderer;
            }
            lab.control = Create("Unit",Vector3.left * 1.75f,Vector3.one,lab.baseline,wedge);
            lab.specimen = Create("Specimen",Vector3.right * 1.75f,new Vector3(1,2,.5f),lab.baseline,wedge);
            lab.specimen.transform.rotation = Quaternion.Euler(0,0,25);
            lab.cube = Create("Axis cube",Vector3.zero,Vector3.one * .48f,lab.baseline);
            void Axis(string name, Vector3 direction, Color color) =>
                Create(name, direction * .48f, Vector3.one * .036f + direction * .47f, Make(name,probe,color));
            Axis("X",Vector3.right,new Color(1,.27f,.18f));
            Axis("Y",Vector3.up,new Color(.4f,1,.48f));
            Axis("Z",Vector3.forward,new Color(.2f,.62f,1));
            if (!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException(ScenePath);
            if (!EditorBuildSettings.scenes.Any(s => s.path == ScenePath))
                EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath,true)).ToArray();
            StandChecks.Validate();
        }
    }
}
