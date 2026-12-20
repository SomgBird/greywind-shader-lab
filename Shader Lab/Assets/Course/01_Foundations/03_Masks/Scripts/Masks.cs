using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Greywind.LabUI;

namespace Greywind
{
    public sealed class Masks : MonoBehaviour
    {
        public enum Output { Baseline, HLSL, Nodes, Hybrid }
        public Camera eye;
        public MeshRenderer wall, plate, water, limit, feather;
        public Material baseline, manual, nodes, hybrid;
        public ExperimentClock Clock { get; } = new();
        public Output Mode { get; private set; }
        public int Angle { get; private set; }
        public Slider Level { get; private set; }
        public Slider Width { get; private set; }
        public Slider Softness { get; private set; }
        public Slider Lift { get; private set; }
        MaterialPropertyBlock inputs;
        RectTransform ui;
        Text status;
        float remainder;

        Slider Control(string title, int row, float min, float max)
        {
            float y = 172 + 83 * row;
            var label = Label(ui, "", 920, y, 278, 36, 20, Paper);
            var track = Panel(ui, Mist, 930, y + 48, 260, 8);
            track.name = title;
            track.raycastTarget = true;
            var thumb = Panel(track.transform, Sand, 0, -10, 18, 28);
            thumb.raycastTarget = true;
            thumb.rectTransform.pivot = Vector2.one * .5f;
            thumb.rectTransform.anchoredPosition = Vector2.zero;
            thumb.rectTransform.sizeDelta = new Vector2(18,20);
            var slider = track.gameObject.AddComponent<Slider>();
            slider.handleRect = thumb.rectTransform;
            slider.targetGraphic = thumb;
            slider.minValue = min;
            slider.maxValue = max;
            slider.onValueChanged.AddListener(v =>
            {
                slider.SetValueWithoutNotify(Mathf.Round(v * 100) / 100);
                label.text = $"{title}    {slider.value:F2} m";
                Apply();
            });
            return slider;
        }

        void Awake()
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule))
                .transform.SetParent(transform, false);
            inputs = new MaterialPropertyBlock();
            ui = Surface(transform);
            Panel(ui, Ink, 36, 26, 1208, 76);
            Label(ui, "L03    /    THE TIDAL ZONE", 60, 36, 480, 56, 22, Sand, true);
            status = Label(ui, "", 540, 36, 676, 56, 20, Paper, false, TextAnchor.MiddleRight);
            Panel(ui, Ink, 894, 132, 350, 400);
            Label(ui, "WORLD HEIGHT    /    0.25 m ticks", 920, 138, 308, 34, 17, Sand, true);
            Level = Control("Level", 0, -.75f, .5f);
            Width = Control("Width", 1, .05f, .75f);
            Softness = Control("Softness", 2, 0, .25f);
            Lift = Control("Wall lift", 3, -.5f, .5f);
            Button(ui, "1   Baseline", 36, 567, 210, 44, Baseline);
            Button(ui, "2   Experiment", 256, 567, 242, 44, Experiment);
            Button(ui, "M   Output", 508, 567, 230, 44, NextOutput);
            Button(ui, "C   Camera", 748, 567, 260, 44, CameraNext);
            Button(ui, "R   Reset", 1018, 567, 226, 44, ResetLab);
            Panel(ui, Ink, 36, 624, 1208, 64);
            Label(ui, "P   Pause      .   Step      H   HUD      F9   Capture      Esc   Hub           Cyan   level      Gold   upper edge      Sand   softness",
                50, 634, 1180, 44, 18, Mist, false, TextAnchor.MiddleCenter);
            ResetLab();
        }

        public void ResetLab()
        {
            Clock.Reset();
            remainder = 0;
            Angle = 0;
            ui.gameObject.SetActive(true);
            Level.SetValueWithoutNotify(0);
            Width.SetValueWithoutNotify(.5f);
            Softness.SetValueWithoutNotify(.1f);
            Lift.SetValueWithoutNotify(0);
            Baseline();
            foreach (var control in new[] { Level, Width, Softness, Lift })
                control.onValueChanged.Invoke(control.value);
        }

        public void Baseline() { Mode = Output.Baseline; Apply(); }
        public void Experiment() { Mode = Output.HLSL; Apply(); }
        public void NextOutput() { Mode = Mode == Output.Hybrid ? Output.HLSL : Mode + 1; Apply(); }
        public void CameraNext() { Angle = 1 - Angle; Apply(); }

        void Apply()
        {
            eye.transform.rotation = Angle == 0 ? Quaternion.identity : Quaternion.Euler(16,-18,0);
            eye.transform.position = eye.transform.right * 1.45f - eye.transform.forward * 9;
            float level = Level.value;
            water.transform.position = new Vector3(0,level - .015f,0);
            wall.transform.position = new Vector3(-1,Lift.value,0);
            limit.transform.position = new Vector3(0,level + Width.value,-.82f);
            feather.transform.position = new Vector3(0,level + Width.value + Softness.value / 2,-.81f);
            feather.transform.localScale = new Vector3(.16f,Softness.value,.02f);
            limit.enabled = Mode == Output.Baseline;
            feather.enabled = limit.enabled && Softness.value > 0;
            var material = Mode switch {
                Output.HLSL => manual, Output.Nodes => nodes, Output.Hybrid => hybrid, _ => baseline
            };
            inputs.SetFloat("_Level", level);
            inputs.SetFloat("_Width", Width.value);
            inputs.SetFloat("_Softness", Softness.value);
            wall.sharedMaterial = plate.sharedMaterial = material;
            wall.SetPropertyBlock(limit.enabled ? null : inputs);
            plate.SetPropertyBlock(limit.enabled ? null : inputs);
        }

        void Update()
        {
            eye.orthographicSize = Mathf.Max(2.85f, 5.07f / eye.aspect);
            var k = Keyboard.current;
            if (k != null)
            {
                if (k.escapeKey.wasPressedThisFrame) { SceneManager.LoadScene(LessonCatalog.Hub); return; }
                if (k.rKey.wasPressedThisFrame) ResetLab();
                if (k.digit1Key.wasPressedThisFrame) Baseline();
                if (k.digit2Key.wasPressedThisFrame) Experiment();
                if (k.cKey.wasPressedThisFrame) CameraNext();
                if (k.mKey.wasPressedThisFrame) NextOutput();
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
            status.text = $"{Mode}    /    C{Angle}    /    Level {Level.value:F2} m    /    {Clock.Seconds:F2} s {(Clock.Paused ? "Paused" : "")}";
        }

        System.Collections.IEnumerator Capture()
        {
            var folder = Path.Combine(Application.isEditor ? Directory.GetCurrentDirectory() : Application.persistentDataPath, "Captures", "L03");
            Directory.CreateDirectory(folder);
            bool visible = ui.gameObject.activeSelf;
            ui.gameObject.SetActive(false);
            yield return null;
            try
            {
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,
                    $"{System.DateTime.UtcNow:yyyyMMdd-HHmmss-ffff}_{Mode}_C{Angle}_{Level.value:F2}_{Width.value:F2}_{Softness.value:F2}_{Lift.value:F2}_{Clock.Tick}.png"));
                yield return new WaitForEndOfFrame();
            }
            finally { ui.gameObject.SetActive(visible); }
        }
    }
}
