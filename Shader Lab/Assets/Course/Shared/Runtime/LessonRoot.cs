using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Greywind
{
    public sealed class LessonRoot : MonoBehaviour
    {
        public Camera eye;
        public Transform[] views;
        public CharacterController hero;
        public Renderer[] samples;
        public Material matte, polished;
        public Color studioSky, coastSky;
        public TextAsset reference;
        public readonly ExperimentClock Clock = new();
        public CameraTrack Track { get; private set; }
        public bool VariantB { get; private set; }
        public int View { get; private set; }
        public bool PlayingBack { get; private set; }
        public Contact LastContact { get; private set; }
        public bool Recording { get; private set; }
        bool atRunEnd;
        public const int LastTick = 110;
        const float Dt = 1f / ExperimentClock.Hertz;
        const int Walk = 2;
        ExperimentOverlay overlay;
        Vector3 start;
        float yaw, pitch, speed;
        bool grounded, jump;
        double remainder;
        string notice;
        int width, height;
        UnityEngine.Rendering.SphericalHarmonicsL2 probe;

        void Awake()
        {
            // Alpha can initialise a different ambient probe on direct and runtime scene loads.
            // Derive it from this scene's flat colour before the first (including offline) frame.
            probe = new UnityEngine.Rendering.SphericalHarmonicsL2();
            // AddAmbientLight scales the constant term differently during initial Editor startup.
            var linear = RenderSettings.ambientLight.linear;
            for (int channel = 0; channel < 3; channel++) probe[channel, 0] = linear[channel];
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Custom;
            RenderSettings.ambientProbe = probe;
            overlay = new ExperimentOverlay(transform);
            start = hero.transform.position;
            ResetLab();
        }

        void Start()
        {
            if (Application.isEditor || Array.IndexOf(Environment.GetCommandLineArgs(), "-greywind-export") < 0) return;
            try
            {
                Clock.Paused = true;
                Debug.Log(Capture());
                Replay();
                Clock.Paused = true;
                for (int i = 0; i < 50; i++) Step(Vector2.zero);
                Debug.Log(Capture());
                SetVariant(true);
                Debug.Log(Capture());
                Application.Quit(0);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                Application.Quit(1);
            }
        }

        public void ResetLab()
        {
            Clock.Reset();
            Recording = PlayingBack = jump = atRunEnd = false;
            if (reference) Track = JsonUtility.FromJson<CameraTrack>(reference.text);
            LastContact = Contact.None;
            notice = "";
            remainder = speed = yaw = 0;
            pitch = 25;
            hero.enabled = false;
            hero.transform.SetPositionAndRotation(start, Quaternion.identity);
            hero.enabled = true;
            grounded = (hero.Move(Vector3.down * .08f) & CollisionFlags.Below) != 0;
            overlay.Visible = true;
            SetVariant(false);
            SelectView(0);
        }

        public void SetVariant(bool b)
        {
            VariantB = b;
            foreach (var sample in samples) sample.sharedMaterial = b ? polished : matte;
        }

        public void SelectView(int index)
        {
            if (PlayingBack || Recording) ResetLab();
            atRunEnd = false;
            View = index;
            eye.backgroundColor = View == Walk ? coastSky : studioSky;
            if (View == Walk) Orbit(Vector2.zero);
            else
            {
                eye.transform.SetPositionAndRotation(views[index].position, views[index].rotation);
                eye.fieldOfView = 34;
            }
            Fit();
        }

        void Fit()
        {
            width = Screen.width;
            height = Screen.height;
            float scale = width * 9f / (16 * Mathf.Max(1, height));
            eye.rect = scale > 1 ? new Rect((1 - 1 / scale) / 2, 0, 1 / scale, 1)
                : new Rect(0, (1 - scale) / 2, 1, scale);
            eye.aspect = 16f / 9;
        }

        void Orbit(Vector2 delta)
        {
            yaw += delta.x * .16f;
            pitch = Mathf.Clamp(pitch - delta.y * .16f, -12, 75);
            var rotation = Quaternion.Euler(pitch, yaw, 0);
            var pivot = hero.transform.position + Vector3.up * 1.1f;
            var back = rotation * Vector3.back;
            float distance = Physics.SphereCast(pivot, .12f, back, out var hit, 6f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? Mathf.Max(.3f, hit.distance - .05f) : 6;
            eye.transform.SetPositionAndRotation(pivot + back * distance, rotation);
            eye.fieldOfView = 60;
        }

        void Update()
        {
            // In Editor a late environment update can replace the probe after Awake.
            if (!RenderSettings.ambientProbe.Equals(probe)) RenderSettings.ambientProbe = probe;
            if (Screen.width != width || Screen.height != height) Fit();
            var key = Keyboard.current;
            var mouse = Mouse.current;
            Vector2 move = default;
            if (key != null)
            {
                if (key.escapeKey.wasPressedThisFrame) { ReturnToHub(); return; }
                if (key.rKey.wasPressedThisFrame) { ResetLab(); return; }
                if (key.cKey.wasPressedThisFrame) SelectView((View + 1) % 3);
                if (key.f5Key.wasPressedThisFrame) BeginRun();
                if (key.f6Key.wasPressedThisFrame) Replay();
                if (key.digit1Key.wasPressedThisFrame) SetVariant(false);
                if (key.digit2Key.wasPressedThisFrame) SetVariant(true);
                if (key.hKey.wasPressedThisFrame) overlay.Visible = !overlay.Visible;
                if (key.pKey.wasPressedThisFrame) Clock.Paused = !Clock.Paused;
                if (View == Walk && !Recording && !PlayingBack)
                {
                    move = new Vector2(key.dKey.ReadValue() - key.aKey.ReadValue(),
                        key.wKey.ReadValue() - key.sKey.ReadValue());
                    jump |= key.spaceKey.wasPressedThisFrame;
                    if (!Clock.Paused && mouse != null && mouse.rightButton.isPressed) Orbit(mouse.delta.ReadValue());
                }
                if (key.periodKey.wasPressedThisFrame)
                {
                    Clock.Paused = true;
                    Step(move);
                }
                if (key.f9Key.wasPressedThisFrame)
                {
                    try { Capture(); notice = "Frame saved"; }
                    catch (Exception ex) { Debug.LogException(ex); notice = "Save failed"; }
                }
            }
            if (!Clock.Paused) remainder += Math.Min(.1, Time.unscaledDeltaTime);
            while (!Clock.Paused && remainder >= Dt)
            {
                remainder -= Dt;
                Step(move);
            }
            string mode = PlayingBack ? "replay" : Recording ? "record" : View == Walk ? "shore" : views[View].name;
            string contact = LastContact == Contact.Takeoff ? "takeoff" : LastContact == Contact.Landing ? "landing" : "";
            overlay.Show($"S01    /    {(VariantB ? "B" : "A")}     {mode}     {Clock.Seconds:F3} s     #{Clock.Tick}     seed {ExperimentClock.Seed}     {(Clock.Paused ? "pause" : "")}   {contact}   {notice}");
        }

        public void ReturnToHub() => SceneManager.LoadScene(LessonCatalog.Hub);

        public void BeginRun()
        {
            bool b = VariantB;
            ResetLab();
            SetVariant(b);
            SelectView(Walk);
            Recording = true;
            Track = new CameraTrack();
            SaveFrame();
        }

        public void Replay()
        {
            if (Track == null || Track.frames.Count != LastTick + 1) { notice = "Press F5 first"; return; }
            bool b = VariantB;
            var recorded = Track;
            ResetLab();
            Track = recorded;
            SetVariant(b);
            SelectView(Walk);
            PlayingBack = true;
            hero.enabled = false;
            ReadFrame();
        }

        public void Step(Vector2 move)
        {
            if (PlayingBack && Clock.Tick == LastTick) { Clock.Paused = true; return; }
            atRunEnd = false;
            Clock.Step();
            if (PlayingBack)
            {
                ReadFrame();
                if (Clock.Tick == LastTick) Clock.Paused = true;
                return;
            }
            if (View != Walk) return;
            if (Recording)
            {
                move = Vector2.up;
                jump = Clock.Tick == 29;
            }
            var direction = Quaternion.Euler(0, yaw, 0) * new Vector3(move.x, 0, move.y).normalized;
            if (direction.sqrMagnitude > 0) hero.transform.rotation = Quaternion.LookRotation(direction);
            LastContact = Contact.None;
            if (grounded)
            {
                speed = jump ? 7.4f : -2;
                if (jump) LastContact = Contact.Takeoff;
            }
            jump = false;
            speed -= 20 * Dt;
            var flags = hero.Move((direction * 4.8f + Vector3.up * speed) * Dt);
            if ((flags & CollisionFlags.Above) != 0) speed = Mathf.Min(speed, 0);
            bool below = (flags & CollisionFlags.Below) != 0;
            if (below && !grounded) LastContact = Contact.Landing;
            grounded = below;
            if (hero.transform.position.y < -2.5f) { ResetLab(); return; }
            Orbit(Vector2.zero);
            if (!Recording) return;
            SaveFrame();
            if (Clock.Tick == LastTick) { Recording = false; atRunEnd = true; Clock.Paused = true; }
        }

        void SaveFrame() => Track.frames.Add(new TrackFrame {
            tick = Clock.Tick, hero = hero.transform.position, facing = hero.transform.rotation,
            eye = eye.transform.position, rotation = eye.transform.rotation, fov = eye.fieldOfView,
            viewport = eye.WorldToViewportPoint(hero.transform.position), contact = LastContact
        });

        void ReadFrame()
        {
            var frame = Track.frames[Clock.Tick];
            hero.transform.SetPositionAndRotation(frame.hero, frame.facing);
            eye.transform.SetPositionAndRotation(frame.eye, frame.rotation);
            eye.fieldOfView = frame.fov;
            LastContact = frame.contact;
        }

        public string Capture()
        {
            RenderSettings.ambientProbe = probe;
            var folder = Path.Combine(Application.isEditor ? Directory.GetCurrentDirectory() : Application.persistentDataPath,
                "Captures", "S01", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff"));
            Directory.CreateDirectory(folder);
            var previous = RenderTexture.active;
            var target = eye.targetTexture;
            var rect = eye.rect;
            var rt = RenderTexture.GetTemporary(1280, 720, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            try
            {
                eye.rect = new Rect(0, 0, 1, 1);
                eye.targetTexture = rt;
                eye.Render();
                RenderTexture.active = rt;
                image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                File.WriteAllBytes(Path.Combine(folder, "Frame.png"), image.EncodeToPNG());
                bool track = PlayingBack || Recording || atRunEnd;
                if (track) File.WriteAllText(Path.Combine(folder, "Track.json"), JsonUtility.ToJson(Track));
                var record = new CaptureRecord {
                    version = Application.unityVersion, api = SystemInfo.graphicsDeviceType.ToString(),
                    variant = VariantB ? "B" : "A", tick = Clock.Tick, seconds = Clock.Seconds,
                    view = View, eye = eye.transform.position, rotation = eye.transform.rotation,
                    fov = eye.fieldOfView, track = track ? "Track.json" : "", playback = PlayingBack
                };
                File.WriteAllText(Path.Combine(folder, "Record.json"), JsonUtility.ToJson(record, true));
                return folder;
            }
            finally
            {
                eye.targetTexture = target;
                eye.rect = rect;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                Destroy(image);
            }
        }

        [Serializable]
        class CaptureRecord
        {
            public string id = "S01/Calibration", frame = "Frame.png", resolution = "1280x720",
                version, api, variant, track;
            public bool playback, countersAvailable = false;
            public int seed = ExperimentClock.Seed, tick, view;
            public double seconds;
            public Vector3 eye;
            public Quaternion rotation;
            public float fov;
        }
    }
}
