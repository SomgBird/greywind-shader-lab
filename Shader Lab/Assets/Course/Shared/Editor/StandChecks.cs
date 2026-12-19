using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Greywind.Editor
{
    public sealed class StandChecks : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => Validate();

        [MenuItem("Greywind/S01/Validate catalog")]
        public static void Validate()
        {
            var enabled = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var catalog = JsonUtility.FromJson<LessonCatalog>(File.ReadAllText(LessonCatalog.Start + "Catalog.json"));
            if (enabled.FirstOrDefault() != LessonCatalog.Hub || !enabled.Contains(LessonCatalog.Calibration) ||
                catalog.entries.Count != 26) throw new BuildFailedException("Check Hub, Calibration and the catalog.");
            catalog.Validate(enabled.Contains);
            foreach (var entry in catalog.entries)
                if (!File.Exists(entry.sheet) || entry.installed && !File.Exists(entry.scene))
                    throw new BuildFailedException(entry.id);
            foreach (string scene in enabled.Where(s => s.StartsWith("Assets/Course/") && !s.Contains("/Work/")))
            {
                if (!File.Exists(scene)) throw new BuildFailedException(scene);
                foreach (var path in AssetDatabase.GetDependencies(scene))
                {
                    if (path.Contains("/Work/")) throw new BuildFailedException(path);
                    if (path.EndsWith(".mat"))
                    {
                        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (!mat || !mat.shader || !mat.shader.isSupported || ShaderUtil.ShaderHasError(mat.shader))
                            throw new BuildFailedException(path);
                    }
                }
            }
        }
    }
}
