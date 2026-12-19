using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Greywind
{
    // Opt-in standalone run. Keep the overlay and readbacks outside measured frames.
    public sealed class FirstFrameRun : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            if (Application.isEditor || !System.Array.Exists(System.Environment.GetCommandLineArgs(), a => a == "-l01-probe")) return;
            var go = new GameObject("L01 probe");
            DontDestroyOnLoad(go);
            go.AddComponent<FirstFrameRun>();
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            var dir = Path.Combine(Application.persistentDataPath, "Captures", "L01", System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-ffff"));
            Directory.CreateDirectory(dir);
            Debug.Log($"L01 output {dir}");
            yield return null;
            var hub = Object.FindAnyObjectByType<HubMenu>();
            var catalog = JsonUtility.FromJson<LessonCatalog>(hub.catalog.text);
            catalog.entries.Find(e => e.id == "L01").Open();
            yield return null;
            yield return null;
            var lab = Object.FindAnyObjectByType<FirstFrame>();
            lab.ResetLab();
            lab.Clock.Paused = true;
            Debug.Log($"L01 {Screen.width}x{Screen.height} {QualitySettings.names[QualitySettings.GetQualityLevel()]} {QualitySettings.activeColorSpace} HDR={lab.eye.allowHDR} MSAA={QualitySettings.antiAliasing} dynamic={lab.eye.allowDynamicResolution}");
            var end = new WaitForEndOfFrame();
            lab.Configure(true,false,0);
            for (int i=0;i<30;i++) yield return null;
            yield return end;
            FrameProbe.Save(lab.eye, Path.Combine(dir,"Pair.png"), lab.GetComponentInChildren<Canvas>());
            yield return null;
            lab.GetComponentInChildren<Canvas>().gameObject.SetActive(false);
            var rows = new System.Collections.Generic.List<string>{"view,frame,ms"};
            foreach (int view in new[]{1,2,2,1})
            {
                lab.Configure(true,false,view);
                for (int i=0;i<90;i++) yield return null;
                var samples = new float[240];
                for (int i=0;i<samples.Length;i++)
                {
                    yield return null;
                    samples[i] = Time.unscaledDeltaTime*1000;
                }
                for (int i=0;i<samples.Length;i++)
                    rows.Add($"{view},{i},{samples[i].ToString("F5", CultureInfo.InvariantCulture)}");
                var pixel = FrameProbe.Read(lab.eye,0);
                Debug.Log($"L01 view {view} center {pixel}");
                if (pixel.r < .98f || pixel.g < .98f || pixel.b < .98f) { Application.Quit(2); yield break; }
                yield return end;
                FrameProbe.Save(lab.eye, Path.Combine(dir,$"View{view}-{rows.Count}.png"));
                yield return null;
            }
            File.WriteAllLines(Path.Combine(dir,"frames.csv"), rows);
            lab.ResetLab();
            yield return SceneManager.LoadSceneAsync(LessonCatalog.Hub);
            yield return null;
            Application.Quit(Object.FindAnyObjectByType<HubMenu>() && !lab ? 0 : 3);
        }
    }
}
