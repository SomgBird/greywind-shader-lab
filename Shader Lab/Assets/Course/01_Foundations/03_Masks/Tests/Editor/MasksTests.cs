using System.IO;
using System.Linq;
using Greywind.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace Greywind.Tests
{
    public class MasksTests
    {
        const string Root = "Assets/Course/01_Foundations/03_Masks/";

        [Test]
        public void WorkKeepsGraphShaderAndRelativeInclude()
        {
            string temp = "Assets/Course/L03Fixture" + System.Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets/Course",Path.GetFileName(temp));
            try
            {
                const string scene = "Scenes/Masks.unity";
                string Local(string path) => temp + "/" + path.Substring(Root.Length);
                var paths = AssetDatabase.GetDependencies(Root + scene)
                    .Where(p => p.StartsWith(Root) && !p.EndsWith(".cs"))
                    .Append(Root + "Shaders/TideBand.hlsl").Distinct().OrderByDescending(p => p.EndsWith(".hlsl")).ToArray();
                foreach (string path in paths)
                {
                    string folder = Path.GetDirectoryName(Local(path)).Replace('\\','/');
                    if (!Directory.Exists(folder)) AssetDatabase.CreateFolder(temp,Path.GetFileName(folder));
                    Assert.IsTrue(AssetDatabase.CopyAsset(path, Local(path)));
                }
                foreach (string path in paths)
                {
                    string text = File.ReadAllText(Local(path));
                    foreach (string source in paths)
                        text = text.Replace(AssetDatabase.AssetPathToGUID(source), AssetDatabase.AssetPathToGUID(Local(source)));
                    File.WriteAllText(Local(path),text);
                }
                AssetDatabase.Refresh();
                var copy = StudyWork.CopyScene(temp + "/" + scene);
                var deps = AssetDatabase.GetDependencies(copy);
                string work = temp + "/Work/";
                foreach (var shader in new[] { "Graphs/Nodes.shadergraph", "Shaders/Manual.shader", "Graphs/Shore.shadergraph" })
                {
                    string mat = work + "Materials/" + Path.GetFileNameWithoutExtension(shader) + ".mat";
                    CollectionAssert.Contains(deps,mat);
                    var asset = AssetDatabase.LoadAssetAtPath<Material>(mat).shader;
                    Assert.AreEqual(work + shader, AssetDatabase.GetAssetPath(asset));
                    Assert.IsFalse(ShaderUtil.ShaderHasError(asset));
                }
                Assert.IsTrue(File.Exists(work + "Shaders/TideBand.hlsl"));
                StringAssert.Contains("#include \"TideBand.hlsl\"", File.ReadAllText(work + "Shaders/Manual.shader"));
                StringAssert.Contains(AssetDatabase.AssetPathToGUID(work + "Shaders/TideBand.hlsl"),
                    File.ReadAllText(work + "Graphs/Shore.shadergraph"));
                for (int visit = 0; visit < 2; visit++)
                {
                    var opened = EditorSceneManager.OpenScene(copy, OpenSceneMode.Additive);
                    try
                    {
                        var wall = opened.GetRootGameObjects().Single(o => o.name == "Masks").transform.Find("Sea wall");
                        Assert.AreEqual(work + "Materials/Slate.mat",
                            AssetDatabase.GetAssetPath(wall.GetComponent<MeshRenderer>().sharedMaterial));
                    }
                    finally { EditorSceneManager.CloseScene(opened, true); }
                }
                Assert.Throws<IOException>(() => StudyWork.CopyScene(temp + "/" + scene));
            }
            finally { AssetDatabase.DeleteAsset(temp); }
        }
    }
}
