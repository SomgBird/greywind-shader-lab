using System.IO;
using System.Linq;
using Greywind.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Greywind.Tests
{
    public class SpacesTests
    {
        const string Root = "Assets/Course/01_Foundations/02_Spaces/";

        [Test]
        public void WorkKeepsGraphShaderAndRelativeInclude()
        {
            string temp = "Assets/Course/L02Fixture" + System.Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets/Course",Path.GetFileName(temp));
            try
            {
                const string scene = "Scenes/Spaces.unity";
                string Local(string path) => temp + "/" + path.Substring(Root.Length);
                var paths = AssetDatabase.GetDependencies(Root + scene)
                    .Where(p => p.StartsWith(Root) && !p.EndsWith(".cs"))
                    .Append(Root + "Shaders/UpMask.hlsl").Distinct().OrderByDescending(p => p.EndsWith(".hlsl")).ToArray();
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
                foreach (var shader in new[] { "Shaders/Coordinates.shader", "Shaders/SpaceProbe.shader", "Graphs/UpMask.shadergraph" })
                {
                    string mat = work + "Materials/" + Path.GetFileNameWithoutExtension(shader) + ".mat";
                    CollectionAssert.Contains(deps,mat);
                    var asset = AssetDatabase.LoadAssetAtPath<Material>(mat).shader;
                    Assert.AreEqual(work + shader, AssetDatabase.GetAssetPath(asset));
                    Assert.IsFalse(ShaderUtil.ShaderHasError(asset));
                }
                Assert.IsTrue(File.Exists(work + "Shaders/UpMask.hlsl"));
                StringAssert.Contains("#include \"UpMask.hlsl\"", File.ReadAllText(work + "Shaders/SpaceProbe.shader"));
                Assert.Throws<IOException>(() => StudyWork.CopyScene(temp + "/" + scene));
            }
            finally { AssetDatabase.DeleteAsset(temp); }
        }
    }
}
