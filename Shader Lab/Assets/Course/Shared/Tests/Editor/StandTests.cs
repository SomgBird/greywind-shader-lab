using System;
using System.IO;
using System.Linq;
using Greywind.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Greywind.Tests
{
    public class StandTests
    {
        [Test]
        public void CatalogMatchesEnabledScenesAndRejectsDuplicates()
        {
            StandChecks.Validate();
            var catalog = JsonUtility.FromJson<LessonCatalog>(File.ReadAllText(LessonCatalog.Start + "Catalog.json"));
            var entry = catalog.entries[0];
            catalog.entries.Add(entry);
            Assert.Throws<InvalidOperationException>(() => catalog.Validate(p => catalog.entries.Any(e => e.scene == p && e.installed)));
            catalog.entries.RemoveAt(catalog.entries.Count - 1);
            entry.installed = true;
            Assert.Throws<InvalidOperationException>(() => catalog.Validate(_ => false));
        }

        [Test]
        public void ChartAndNoiseAreLinear()
        {
            foreach (string name in new[] { "ValueScale", "Noise" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(StandBuilder.Shared + "Textures/" + name + ".png");
                Assert.IsFalse(importer.sRGBTexture);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression);
            }
        }

        [Test]
        public void WorkHasIndependentReferencesAndPreservesSource()
        {
            string topic = "Assets/Course/Fixture" + Guid.NewGuid().ToString("N");
            Assert.IsNotEmpty(AssetDatabase.CreateFolder("Assets/Course", Path.GetFileName(topic)));
            Scene scene = default;
            try
            {
                AssetDatabase.CreateFolder(topic, "Scenes");
                string path = topic + "/Scenes/Probe.unity";
                string work = topic + "/Work";
                string matPath = topic + "/Local.mat";
                string shaderPath = topic + "/Probe.shader";
                string shared = LessonCatalog.Start + "Calibration.mat";
                File.WriteAllText(topic + "/Probe.hlsl", "#define WORK_FIXTURE 1\n");
                File.WriteAllText(shaderPath, "Shader \"Hidden/Probe" + Path.GetFileName(topic) +
                    "\" {\nHLSLINCLUDE\n#include \"" + topic + "/Probe.hlsl\"\nENDHLSL\nSubShader { Pass { } } }\n");
                AssetDatabase.ImportAsset(shaderPath, ImportAssetOptions.ForceSynchronousImport);
                AssetDatabase.ImportAsset(topic + "/Probe.hlsl");
                var material = new Material(AssetDatabase.LoadAssetAtPath<Shader>(shaderPath));
                AssetDatabase.CreateAsset(material, matPath);
                // The test runner owns an untitled scene. Save only a separate copy of it.
                var probe = new GameObject("Probe", typeof(MeshRenderer));
                try
                {
                    probe.GetComponent<Renderer>().sharedMaterials = new[] { material, AssetDatabase.LoadAssetAtPath<Material>(shared) };
                    PrefabUtility.SaveAsPrefabAssetAndConnect(probe, topic + "/Probe.prefab", InteractionMode.AutomatedAction);
                    Assert.IsTrue(EditorSceneManager.SaveScene(probe.scene, path, true));
                }
                finally { UnityEngine.Object.DestroyImmediate(probe); }
                var files = new[] {path, matPath, shaderPath, topic + "/Probe.prefab", shared};
                var before = files.ToDictionary(p => p, File.ReadAllText);
                string copy = StudyWork.CopyScene(path);
                Assert.AreNotEqual(AssetDatabase.AssetPathToGUID(path), AssetDatabase.AssetPathToGUID(copy));
                Assert.Throws<IOException>(() => StudyWork.CopyScene(path));
                Assert.IsTrue(File.ReadAllText(work + "/Probe.shader").Contains(work + "/Probe.hlsl"));
                scene = EditorSceneManager.OpenPreviewScene(copy);
                var instance = scene.GetRootGameObjects().Single(go => go.name == "Probe");
                Assert.AreEqual(work + "/Probe.prefab", PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(instance));
                var materials = instance.GetComponent<Renderer>().sharedMaterials;
                Assert.AreEqual(work + "/Local.mat", AssetDatabase.GetAssetPath(materials[0]));
                Assert.AreEqual(work + "/Probe.shader", AssetDatabase.GetAssetPath(materials[0].shader));
                StringAssert.StartsWith("Work/", materials[0].shader.name);
                Assert.AreEqual(shared, AssetDatabase.GetAssetPath(materials[1]));
                materials[0].renderQueue = 2100;
                EditorUtility.SetDirty(materials[0]);
                AssetDatabase.SaveAssetIfDirty(materials[0]);
                foreach (string p in files) Assert.AreEqual(before[p], File.ReadAllText(p), p);
            }
            finally
            {
                if (scene.IsValid() && scene.isLoaded) EditorSceneManager.ClosePreviewScene(scene);
                AssetDatabase.DeleteAsset(topic);
            }
        }
    }
}
