using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Greywind.EditorTests")]

namespace Greywind.Editor
{
    public static class StudyWork
    {
        const string Command = "Greywind/Study/Create Work from selected scene";
        static readonly HashSet<string> Editable = new(StringComparer.OrdinalIgnoreCase) {
            ".unity", ".prefab", ".mat", ".shader", ".hlsl", ".shadergraph", ".shadersubgraph", ".asset", ".compute"
        };

        [MenuItem(Command, true)]
        static bool IsScene() => Selection.activeObject is SceneAsset && !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(Command)]
        static void Create()
        {
            using var git = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                FileName = "git", Arguments = "branch --show-current",
                WorkingDirectory = Directory.GetParent(Application.dataPath).FullName,
                RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true
            });
            string branch = git.StandardOutput.ReadToEnd().Trim();
            git.WaitForExit();
            var source = AssetDatabase.GetAssetPath(Selection.activeObject);
            var catalog = JsonUtility.FromJson<LessonCatalog>(File.ReadAllText(LessonCatalog.Start + "Catalog.json"));
            if (git.ExitCode != 0 || branch != "study" || !catalog.entries.Exists(e => e.installed && e.scene == source))
            {
                Debug.LogWarning("Select an installed baseline scene on the study branch.");
                return;
            }
            var copy = CopyScene(source);
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(copy);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        internal static string CopyScene(string scene)
        {
            int split = scene.LastIndexOf("/Scenes/", StringComparison.Ordinal);
            if (split < 0 || !scene.StartsWith("Assets/Course/") || scene.Contains("/Work/") ||
                scene.Contains("..") || !AssetDatabase.LoadAssetAtPath<SceneAsset>(scene))
                throw new ArgumentException(scene);
            string topic = scene.Substring(0, split);
            string work = topic + "/Work";
            if (Directory.Exists(work) || File.Exists(work + ".meta"))
                throw new IOException("Work already exists. Existing copies and source files are unchanged.");
            // Include local HLSL and graph inputs even when the importer omits them from GetDependencies.
            var sources = AssetDatabase.FindAssets("", new[] { topic })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => Editable.Contains(Path.GetExtension(p)) && !p.Contains("/Tests/") &&
                    !p.Contains("/Reference/") && !p.Contains("/LFS/"))
                .ToDictionary(p => p, p => work + p.Substring(topic.Length));
            if (!sources.ContainsKey(scene)) throw new IOException(scene);
            foreach (string path in sources.Keys)
                if (path.EndsWith(".asset") && File.ReadLines(path).FirstOrDefault()?.StartsWith("%YAML") != true)
                    throw new IOException("Expected a text-based .asset file: " + path);
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(topic, "Work"))) throw new IOException(work);
            try
            {
                foreach (var pair in sources.OrderByDescending(p => p.Key.EndsWith(".hlsl")))
                {
                    string folder = work;
                    foreach (string part in pair.Value.Substring(work.Length + 1).Split('/').SkipLast(1))
                    {
                        if (!AssetDatabase.IsValidFolder(folder + "/" + part) &&
                            string.IsNullOrEmpty(AssetDatabase.CreateFolder(folder, part))) throw new IOException(part);
                        folder += "/" + part;
                    }
                    if (!AssetDatabase.CopyAsset(pair.Key, pair.Value)) throw new IOException(pair.Value);
                }
                var guids = sources.ToDictionary(p => AssetDatabase.AssetPathToGUID(p.Key),
                    p => AssetDatabase.AssetPathToGUID(p.Value));
                if (guids.Any(p => p.Key == p.Value || string.IsNullOrEmpty(p.Value))) throw new IOException(work);
                foreach (var pair in sources)
                {
                    string text = File.ReadAllText(pair.Value);
                    // Only rewrite complete asset GUIDs and explicit project paths in the copies.
                    text = Regex.Replace(text, @"\b[a-f0-9]{32}\b",
                        m => guids.TryGetValue(m.Value, out var id) ? id : m.Value);
                    foreach (var file in sources) text = text.Replace(file.Key, file.Value);
                    if (pair.Value.EndsWith(".shader"))
                        text = Regex.Replace(text, @"(?m)^(\s*Shader\s+"")", "$1Work/" + Path.GetFileName(topic) + "/");
                    File.WriteAllText(pair.Value, text);
                }
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                var unresolved = AssetDatabase.GetDependencies(sources.Values.ToArray(), true)
                    .FirstOrDefault(sources.ContainsKey);
                if (unresolved != null) throw new IOException("Unresolved reference to the original asset: " + unresolved);
                return sources[scene];
            }
            catch
            {
                // The folder did not exist before this synchronous operation.
                AssetDatabase.DeleteAsset(work);
                throw;
            }
        }
    }
}
