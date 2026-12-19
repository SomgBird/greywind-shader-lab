using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Greywind.Tests
{
    public class StandPlayTests
    {
        static void CheckBase(LessonRoot root)
        {
            Assert.IsFalse(root.VariantB || root.PlayingBack || root.Recording);
            Assert.IsTrue(root.hero.enabled);
            Assert.AreEqual(0, root.View);
            Assert.AreEqual(34, root.eye.fieldOfView);
            Assert.AreEqual(root.views[0].position, root.eye.transform.position);
            Assert.IsFalse(root.eye.allowDynamicResolution);
            Assert.AreEqual(1, Camera.allCamerasCount);
            Assert.AreEqual(1, Object.FindObjectsByType<Light>().Length);
            Assert.AreEqual(1.6f, RenderSettings.sun.intensity, .001f);
            Assert.AreEqual(UnityEngine.Rendering.AmbientMode.Custom, RenderSettings.ambientMode);
            for (int channel = 0; channel < 3; channel++)
                Assert.AreEqual(RenderSettings.ambientLight.linear[channel], RenderSettings.ambientProbe[channel, 0], .00001f);
            Assert.AreEqual(1, Object.FindObjectsByType<Canvas>().Length);
            Assert.AreEqual(1, Time.timeScale);
            foreach (var renderer in Object.FindObjectsByType<MeshRenderer>())
                Assert.IsTrue(renderer.sharedMaterial && renderer.sharedMaterial.shader.isSupported, renderer.name);
        }

        static string Geometry()
        {
            return string.Join("|", Object.FindObjectsByType<MeshRenderer>().Select(r =>
                r.name + r.transform.localToWorldMatrix.ToString("F5") + r.sharedMaterial.name).OrderBy(x => x));
        }

        static byte[] AtZero(LessonRoot root)
        {
            root.ResetLab();
            root.Clock.Paused = true;
            var dir = root.Capture();
            Assert.IsNull(root.eye.targetTexture);
            Assert.IsTrue(File.Exists(Path.Combine(dir, "Record.json")));
            return File.ReadAllBytes(Path.Combine(dir, "Frame.png"));
        }

        [UnityTest]
        public IEnumerator DirectThenTwoHubCycles()
        {
            yield return SceneManager.LoadSceneAsync(LessonCatalog.Calibration);
            yield return null;
            var root = Object.FindAnyObjectByType<LessonRoot>();
            CheckBase(root);
            string geometry = Geometry();
            var direct = AtZero(root);
            int quality = QualitySettings.GetQualityLevel(), width = Screen.width, height = Screen.height;
            for (int i = 0; i < 2; ++i)
            {
                root.SetVariant(true);
                root.SelectView(1);
                root.Clock.Paused = true;
                int tick = root.Clock.Tick;
                yield return null;
                Assert.AreEqual(tick, root.Clock.Tick);
                root.Step(default);
                Assert.AreEqual(tick + 1, root.Clock.Tick);
                Assert.AreSame(root.polished, root.samples[0].sharedMaterial);
                root.ResetLab();
                root.ResetLab();
                Assert.AreEqual(0, root.Clock.Tick);
                CheckBase(root);
                root.Replay();
                root.SetVariant(true);
                root.Clock.Paused = true;
                root.ReturnToHub();
                yield return null;
                yield return null;
                Assert.IsFalse(root);
                Assert.AreEqual(1, Camera.allCamerasCount);
                Assert.IsNull(RenderSettings.sun);
                Assert.AreEqual(UnityEngine.Rendering.AmbientMode.Flat, RenderSettings.ambientMode);
                Assert.AreEqual(0, Object.FindObjectsByType<Light>().Length);
                Assert.AreEqual(1, Object.FindObjectsByType<EventSystem>().Length);
                Assert.AreEqual(quality, QualitySettings.GetQualityLevel());
                Assert.AreEqual(width, Screen.width);
                Assert.AreEqual(height, Screen.height);
                var hub = Object.FindAnyObjectByType<HubMenu>();
                Assert.IsNotNull(hub);
                for (int page = 0; page < 4; page++)
                {
                    hub.DrawPage(page);
                    yield return null;
                    foreach (var label in Object.FindObjectsByType<Text>())
                        Assert.LessOrEqual(label.preferredHeight, label.rectTransform.rect.height + 1, label.text);
                }
                var button = Object.FindObjectsByType<Button>().Single(b => b.name == "Open Calibration");
                ExecuteEvents.Execute(button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
                yield return null;
                yield return null;
                root = Object.FindAnyObjectByType<LessonRoot>();
                CheckBase(root);
                Assert.AreEqual(geometry, Geometry());
                Assert.IsTrue(direct.SequenceEqual(AtZero(root)), "Different image after Hub on the same device");
                Assert.AreEqual(0, Object.FindObjectsByType<EventSystem>().Length);
            }
            root.ReturnToHub();
            yield return null;
            yield return null;
            Assert.IsFalse(root);
        }

        [UnityTest]
        public IEnumerator MissingTheJumpFallsAndResets()
        {
            yield return SceneManager.LoadSceneAsync(LessonCatalog.Calibration);
            yield return null;
            var root = Object.FindAnyObjectByType<LessonRoot>();
            root.SelectView(2);
            var start = root.hero.transform.position;
            float lowest = start.y;
            for (int i = 0; i < 120 && root.View == 2; ++i)
            {
                root.Step(Vector2.up);
                lowest = Mathf.Min(lowest, root.hero.transform.position.y);
            }
            Assert.Less(lowest, -1.5f);
            Assert.Less(Vector3.Distance(start, root.hero.transform.position), .001f);
            CheckBase(root);
        }

        [UnityTest]
        public IEnumerator LiveJumpAndRecordedPlayback()
        {
            yield return SceneManager.LoadSceneAsync(LessonCatalog.Calibration);
            yield return null;
            var root = Object.FindAnyObjectByType<LessonRoot>();
            var reference = root.Track;
            Assert.AreEqual(111, reference.frames.Count);
            for (int pass = 0; pass < 2; pass++)
            {
                root.SetVariant(pass == 1);
                root.BeginRun();
                Assert.IsTrue(root.hero.enabled);
                for (int i = 1; i <= LessonRoot.LastTick; i++) root.Step(default);
                var track = root.Track;
                var events = track.frames.Where(f => f.contact != Contact.None).ToArray();
                Assert.AreEqual(2, events.Length);
                Assert.AreEqual(Contact.Takeoff, events[0].contact);
                Assert.AreEqual(Contact.Landing, events[1].contact);
                Assert.Greater(events[1].hero.z, 4.5f);
                Assert.IsTrue(root.hero.isGrounded);
                Assert.IsTrue(root.Clock.Paused);
                root.Replay();
                Assert.IsFalse(root.hero.enabled);
                Assert.AreSame(track, root.Track);
                for (int i = 0; i <= LessonRoot.LastTick; i++)
                {
                    if (i > 0) root.Step(default);
                    var expected = reference.frames[i];
                    Assert.AreEqual(i, root.Clock.Tick);
                    Assert.AreEqual(expected.contact, root.LastContact);
                    Assert.Less(Vector3.Distance(expected.hero, root.hero.transform.position), .001f);
                    Assert.Less(Vector3.Distance(expected.eye, root.eye.transform.position), .001f);
                    Assert.Less(Quaternion.Angle(expected.rotation, root.eye.transform.rotation), .1f);
                    Assert.Less(Quaternion.Angle(expected.facing, root.hero.transform.rotation), .1f);
                    Assert.AreEqual(expected.fov, root.eye.fieldOfView);
                    Assert.Less(Vector2.Distance(expected.viewport, root.eye.WorldToViewportPoint(expected.hero)), .001f);
                }
            }
        }
    }
}
