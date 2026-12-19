using System.IO;
using System.Linq;
using Greywind.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Greywind.Tests
{
    public class FirstFrameTests
    {
        const string Root = "Assets/Course/01_Foundations/01_FirstFrame/";

        [Test]
        public void EqualDepthAndBarycentre()
        {
            var rgb = AssetDatabase.LoadAssetAtPath<Mesh>(Root+"Geometry/RGB.asset");
            var plain = AssetDatabase.LoadAssetAtPath<Mesh>(Root+"Geometry/NoColor.asset");
            CollectionAssert.AreEqual(rgb.vertices, plain.vertices);
            CollectionAssert.AreEqual(new[]{0,1,2}, rgb.triangles);
            CollectionAssert.AreEqual(rgb.triangles, plain.triangles);
            Assert.IsFalse(plain.HasVertexAttribute(VertexAttribute.Color));
            CollectionAssert.AreEqual(new[]{Color.red,Color.green,Color.blue},rgb.colors);
            foreach (var v in rgb.vertices) Assert.AreEqual(0, v.z, .00001f);
            var mean = rgb.colors.Aggregate(Color.clear,(sum,c)=>sum+c)/3f;
            for (int c=0;c<3;c++) Assert.AreEqual(1f/3, mean[c], .00001f);
        }

        [Test]
        public void CopyKeepsBothMaterialBindings()
        {
            // Only work inside a new, disposable topic.
            var temp = "Assets/Course/L01Fixture" + System.Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets/Course",Path.GetFileName(temp));
            try
            {
                string path = Root+"Scenes/FirstFrame.unity";
                string source = temp+"/Scenes/FirstFrame.unity";
                var paths = AssetDatabase.GetDependencies(path).Where(p=>p.StartsWith(Root) && !p.EndsWith(".cs")).Append(path).Distinct().ToArray();
                foreach (string p in paths)
                {
                    string dest = temp+"/"+p.Substring(Root.Length);
                    string folder = dest.Substring(0,dest.LastIndexOf('/'));
                    if (!Directory.Exists(folder)) AssetDatabase.CreateFolder(temp,Path.GetFileName(folder));
                    Assert.IsTrue(AssetDatabase.CopyAsset(p,dest));
                }
                foreach (string p in paths)
                {
                    string dest = temp+"/"+p.Substring(Root.Length);
                    string text = File.ReadAllText(dest);
                    foreach (string file in paths)
                        text = text.Replace(AssetDatabase.AssetPathToGUID(file), AssetDatabase.AssetPathToGUID(temp+"/"+file.Substring(Root.Length)));
                    File.WriteAllText(dest,text);
                }
                AssetDatabase.Refresh();
                string copy = StudyWork.CopyScene(source);
                var deps = AssetDatabase.GetDependencies(copy);
                foreach (var binding in new[]{("Graph","Graphs/VertexTint.shadergraph"),("HLSL","Shaders/VertexTint.shader")})
                {
                    string mat = temp+"/Work/Materials/"+binding.Item1+".mat";
                    CollectionAssert.Contains(deps,mat);
                    Assert.AreEqual(temp+"/Work/"+binding.Item2, AssetDatabase.GetAssetPath(AssetDatabase.LoadAssetAtPath<Material>(mat).shader));
                }
            }
            finally { AssetDatabase.DeleteAsset(temp); }
        }
    }
}
