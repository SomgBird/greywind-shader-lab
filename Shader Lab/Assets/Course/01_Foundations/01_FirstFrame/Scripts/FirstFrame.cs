using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static Greywind.LabUI;

namespace Greywind
{
    public sealed class FirstFrame : MonoBehaviour
    {
        public Camera eye;
        public Mesh rgb, noColor;
        public Material baseline, manual, graph;
        public MeshRenderer left, right;
        public ExperimentClock Clock { get; } = new();
        public bool Experiment { get; private set; }
        public int View { get; private set; }
        public bool MissingColor { get; private set; }
        RectTransform ui;
        UnityEngine.UI.Text status, title;
        readonly UnityEngine.UI.Image[] swatches = new UnityEngine.UI.Image[3];
        UnityEngine.UI.Text channel;
        float remainder;

        void Awake()
        {
            ui = Surface(transform);
            Panel(ui, Ink, 36, 26, 1208, 76);
            Label(ui, "L01    /    FROM MESH TO PIXEL", 60, 36, 460, 56, 22, Sand, true);
            status = Label(ui, "", 510, 36, 706, 56, 20, Paper, false, TextAnchor.MiddleRight);
            title = Label(ui, "", 40, 110, 1200, 40, 22, Paper, true, TextAnchor.MiddleCenter);
            channel = Label(ui, "", 36, 558, 620, 40, 18, Mist, false, TextAnchor.MiddleRight);
            for (int i = 0; i < 3; i++)
                swatches[i] = Panel(ui, Slate, 672 + 40*i, 565, 26, 26);
            Panel(ui, Ink, 36, 610, 1208, 84);
            Label(ui, "1   Baseline      2   Experiment      M   RGB / NoColor      C   Both / HLSL / Graph      R   Reset", 60, 616, 1160, 36, 20, Paper);
            Label(ui, "P   Pause      .   Step      H   HUD      F9   Capture      Esc   Menu", 60, 652, 1160, 34, 18, Mist);
            ResetLab();
        }

        public void ResetLab()
        {
            Clock.Reset();
            remainder = 0;
            ui.gameObject.SetActive(true);
            Configure(false, false, 0);
        }

        public void Configure(bool experiment, bool missing, int view)
        {
            Experiment = experiment;
            MissingColor = missing;
            View = view;
            left.enabled = view != 2;
            right.enabled = view != 1;
            left.transform.localPosition = Vector3.left * (view == 0 ? 1.65f : 0);
            right.transform.localPosition = -left.transform.localPosition;
            left.sharedMaterial = experiment ? manual : baseline;
            right.sharedMaterial = experiment ? graph : baseline;
            var mesh = missing ? noColor : rgb;
            left.GetComponent<MeshFilter>().sharedMesh = right.GetComponent<MeshFilter>().sharedMesh = mesh;
            var colors = mesh.colors;
            channel.text = colors.Length == 0 ? "Missing COLOR" : "COLOR     /     vertices 0, 1, 2";
            for (int i = 0; i < swatches.Length; i++)
            {
                swatches[i].enabled = i < colors.Length;
                if (i < colors.Length) swatches[i].color = colors[i];
            }
            title.text = !experiment ? "Control    /    solid white" :
                view == 0 ? "HLSL     /     left                              Shader Graph     /     right" :
                view == 1 ? "HLSL" : "Shader Graph";
        }

        void Update()
        {
            eye.orthographicSize = Mathf.Max(2.25f, 4f / eye.aspect);
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.escapeKey.wasPressedThisFrame) { SceneManager.LoadScene(LessonCatalog.Hub); return; }
                if (k.rKey.wasPressedThisFrame) { ResetLab(); return; }
                if (k.digit1Key.wasPressedThisFrame) Configure(false, MissingColor, View);
                if (k.digit2Key.wasPressedThisFrame) Configure(true, MissingColor, View);
                if (k.mKey.wasPressedThisFrame) Configure(Experiment, !MissingColor, View);
                if (k.cKey.wasPressedThisFrame) Configure(Experiment, MissingColor, (View + 1) % 3);
                if (k.pKey.wasPressedThisFrame) Clock.Paused = !Clock.Paused;
                if (k.periodKey.wasPressedThisFrame) { Clock.Paused = true; Clock.Step(); }
                if (k.hKey.wasPressedThisFrame) ui.gameObject.SetActive(!ui.gameObject.activeSelf);
                if (k.f9Key.wasPressedThisFrame) Capture();
            }
            if (!Clock.Paused)
            {
                remainder += Time.unscaledDeltaTime * ExperimentClock.Hertz;
                while (remainder >= 1) { Clock.Step(); remainder--; }
            }
            if (ui.gameObject.activeSelf)
                status.text = $"{(Experiment ? "B   Experiment" : "A   Baseline")}     /     {(MissingColor ? "NoColor" : "RGB")}     /     {Clock.Seconds:F2} s   {(Clock.Paused ? "Pause" : "")}";
        }

        void Capture()
        {
            var folder = Path.Combine(Application.isEditor ? Directory.GetCurrentDirectory() : Application.persistentDataPath, "Captures", "L01");
            Directory.CreateDirectory(folder);
            var file = $"{System.DateTime.UtcNow:yyyyMMdd-HHmmss-ffff}_{(Experiment ? "B" : "A")}_{(MissingColor ? "NoColor" : "RGB")}_{View}_{Clock.Tick}.png";
            FrameProbe.Save(eye, Path.Combine(folder,file));
        }
    }
}
