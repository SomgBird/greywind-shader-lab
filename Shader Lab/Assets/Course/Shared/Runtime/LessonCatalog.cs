using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Greywind
{
    [Serializable]
    public sealed class LessonEntry
    {
        public string id, title, duration, scene, sheet;
        public bool installed;
        public bool Available => installed && SceneUtility.GetBuildIndexByScenePath(scene) >= 0;
        public void Open()
        {
            if (Available) SceneManager.LoadScene(SceneUtility.GetBuildIndexByScenePath(scene));
        }
    }

    [Serializable]
    public sealed class LessonCatalog
    {
        public const string Start = "Assets/Course/00_Start/";
        public const string Hub = Start + "Hub.unity";
        public const string Calibration = Start + "Calibration.unity";
        public List<LessonEntry> entries = new();

        public void Validate(Func<string, bool> enabled)
        {
            var ids = new HashSet<string>();
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in entries)
            {
                if (!ids.Add(e.id) || !paths.Add(e.scene) || string.IsNullOrWhiteSpace(e.title)
                    || string.IsNullOrWhiteSpace(e.duration) || string.IsNullOrWhiteSpace(e.sheet)
                    || !System.Text.RegularExpressions.Regex.IsMatch(e.id, @"^L\d\d$")
                    || !e.scene.EndsWith(".unity") || e.installed != enabled(e.scene))
                    throw new InvalidOperationException($"Check the catalog and scene list for {e.id}");
            }
        }
    }
}
