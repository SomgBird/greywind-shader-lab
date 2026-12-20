using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using static Greywind.LabUI;

namespace Greywind
{
    public sealed class Spaces : MonoBehaviour
    {
        public enum Pose { Identity, NonUniform, Invert }
        public enum Output { Slate, Object, World, View, NDC, HLSL, Graph }
        public Camera eye;
        public MeshRenderer control, specimen, cube;
        MeshRenderer[] axes;
        public Material baseline, manual, graph;
        public ExperimentClock Clock { get; } = new();
        public Pose Preset { get; private set; }
        public Output Mode { get; private set; }
        public int Angle { get; private set; }
        public float Tide { get; private set; }
        public bool Grid { get; private set; }
        MaterialPropertyBlock properties;
        readonly MeshRenderer[] copies = new MeshRenderer[24];
        RectTransform ui;
        UnityEngine.UI.Text status, caption;
        float remainder;

        void Awake()
        {
            properties = new MaterialPropertyBlock();
            axes = new[] { transform.Find("X").GetComponent<MeshRenderer>(),
                transform.Find("Y").GetComponent<MeshRenderer>(), transform.Find("Z").GetComponent<MeshRenderer>() };
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule))
                .transform.SetParent(transform, false);
            // Extend +Z beyond the silhouette of the cube in the elevated views.
            axes[2].transform.localPosition = Vector3.forward * .8f;
            axes[2].transform.localScale = new Vector3(.04f,.04f,1.12f);
            ui = Surface(transform);
            Panel(ui, Ink, 36, 26, 1208, 76);
            Label(ui, "L02    /    COORDINATES AND NORMALS", 60, 36, 490, 56, 22, Sand, true);
            status = Label(ui, "", 540, 36, 676, 56, 20, Paper, false, TextAnchor.MiddleRight);
            caption = Label(ui, "", 40, 106, 1200, 36, 19, Paper, false, TextAnchor.MiddleCenter);
            Button(ui, "1   Baseline", 36, 567, 182, 44, Baseline);
            Button(ui, "2   Experiment", 228, 567, 196, 44, Experiment);
            Button(ui, "T   Tilt", 434, 567, 146, 44, Tilt);
            Button(ui, "C   Camera", 590, 567, 165, 44, CameraNext);
            Button(ui, "W   Tide", 765, 567, 150, 44, Water);
            Button(ui, "M   Output", 925, 567, 164, 44, NextOutput);
            Button(ui, "R   Reset", 1099, 567, 145, 44, ResetLab);
            Panel(ui, Ink, 36, 624, 1208, 64);
            Label(ui, "G   Grid      P   Pause      .   Step      H   HUD      F9   Capture      Esc   Hub           Axes     X red     Y green     Z blue",
                60, 634, 1160, 44, 19, Mist, false, TextAnchor.MiddleCenter);
            ResetLab();
        }

        public void ResetLab()
        {
            Clock.Reset();
            remainder = 0;
            Angle = 0;
            Tide = -.3f;
            Grid = false;
            Preset = Pose.NonUniform;
            ui.gameObject.SetActive(true);
            Baseline();
        }

        public void Baseline() { Mode = Output.Slate; Apply(); }
        public void Experiment() { Mode = Output.HLSL; Apply(); }
        public void Tilt() { Preset = (Pose)(((int)Preset + 1) % 3); Apply(); }
        public void CameraNext() { Angle = (Angle + 1) % 3; Apply(); }
        public void Water() { Tide = Tide < 0 ? 0 : Tide == 0 ? .3f : -.3f; Apply(); }
        public void ToggleGrid() { Grid = !Grid; Apply(); }
        public void NextOutput()
        {
            Mode = Mode switch {
                Output.HLSL => Output.Graph, Output.Graph => Output.HLSL,
                Output.NDC => Output.Slate, _ => Mode + 1
            };
            Apply();
        }

        void Apply()
        {
            eye.transform.rotation = Quaternion.Euler(Angle == 2 ? -24 : 22, Angle == 1 ? 28 : -18, 0);
            eye.transform.position = -9 * eye.transform.forward;
            bool experiment = Mode is Output.HLSL or Output.Graph;
            var material = Mode == Output.Graph ? graph : experiment ? manual : baseline;
            properties.SetFloat("_Mode", (int)Mode);
            properties.SetFloat("_Tide", Tide);
            void SetSurface(MeshRenderer surface)
            {
                surface.sharedMaterial = material;
                surface.SetPropertyBlock(experiment ? null : properties);
            }
            SetSurface(control);
            SetSurface(specimen);
            SetSurface(cube);
            var target = specimen.transform;
            target.localScale = Preset == Pose.Identity ? Vector3.one : new Vector3(1,2,.5f);
            target.localRotation = Quaternion.Euler(0, 0, Preset == Pose.Identity ? 0 : Preset == Pose.Invert ? 205 : 25);
            control.enabled = specimen.enabled = cube.enabled = !Grid;
            foreach (var axis in axes) axis.enabled = !Grid;
            for (int i = 0; i < copies.Length; i++)
            {
                if (Grid && !copies[i]) copies[i] = Instantiate(specimen, transform);
                if (!copies[i]) continue;
                var item = copies[i];
                item.enabled = Grid;
                if (!Grid) continue;
                SetSurface(item);
                item.transform.localPosition = new Vector3((i % 6 - 2.5f) * .94f, (i / 6 - 1.5f) * .76f, 0);
                item.transform.localScale = target.localScale * .29f;
                item.transform.localRotation = target.localRotation;
            }
            caption.text = Grid ? "24 wedges    /    identical transforms except translation" :
                "Unit wedge                     Axis cube                     " + Preset + " wedge";
        }

        void Update()
        {
            eye.fieldOfView = Mathf.Max(36, 2 * Mathf.Rad2Deg * Mathf.Atan(.49f / eye.aspect));
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.escapeKey.wasPressedThisFrame) { SceneManager.LoadScene(LessonCatalog.Hub); return; }
                if (k.rKey.wasPressedThisFrame) ResetLab();
                if (k.digit1Key.wasPressedThisFrame) Baseline();
                if (k.digit2Key.wasPressedThisFrame) Experiment();
                if (k.tKey.wasPressedThisFrame) Tilt();
                if (k.cKey.wasPressedThisFrame) CameraNext();
                if (k.wKey.wasPressedThisFrame) Water();
                if (k.mKey.wasPressedThisFrame) NextOutput();
                if (k.gKey.wasPressedThisFrame) ToggleGrid();
                if (k.pKey.wasPressedThisFrame) Clock.Paused = !Clock.Paused;
                if (k.periodKey.wasPressedThisFrame) { Clock.Paused = true; Clock.Step(); }
                if (k.hKey.wasPressedThisFrame) ui.gameObject.SetActive(!ui.gameObject.activeSelf);
                if (k.f9Key.wasPressedThisFrame) StartCoroutine(Capture());
            }
            if (!Clock.Paused)
            {
                remainder += Time.unscaledDeltaTime * ExperimentClock.Hertz;
                while (remainder >= 1) { Clock.Step(); remainder--; }
            }
            status.text = $"{Mode}    /    {Preset}    /    C{Angle}    /    Tide {Tide:F1} m    /    {Clock.Seconds:F2} s {(Clock.Paused ? "Paused" : "")}";
        }

        System.Collections.IEnumerator Capture()
        {
            var folder = Path.Combine(Application.isEditor ? Directory.GetCurrentDirectory() : Application.persistentDataPath, "Captures", "L02");
            Directory.CreateDirectory(folder);
            bool visible = ui.gameObject.activeSelf;
            ui.gameObject.SetActive(false);
            yield return null;
            try
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,
                    $"{System.DateTime.UtcNow:yyyyMMdd-HHmmss-ffff}_{Mode}_{Preset}_C{Angle}_{Tide:F1}_{Grid}_{Clock.Tick}.png"));
                yield return new WaitForEndOfFrame();
            }
            finally { ui.gameObject.SetActive(visible); }
        }
    }
}
