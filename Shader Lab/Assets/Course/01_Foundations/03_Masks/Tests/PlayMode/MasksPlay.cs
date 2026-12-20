using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Greywind.Tests
{
    public class MasksPlay
    {
        const string Scene = "Assets/Course/01_Foundations/03_Masks/Scenes/Masks.unity";

        [UnityTest]
        public IEnumerator DirectThenHub()
        {
            yield return SceneManager.LoadSceneAsync(Scene);
            for (int visit = 0; visit < 2; visit++)
            {
                yield return null;
                var lab = Object.FindAnyObjectByType<Masks>();
                Assert.AreEqual(Masks.Output.Baseline, lab.Mode);
                Assert.AreEqual(1, Camera.allCamerasCount);
                lab.Clock.Paused = true;
                int tick = lab.Clock.Tick;
                lab.Clock.Step();
                lab.CameraNext();
                lab.Level.value = -.25f;
                lab.Width.value = .75f;
                lab.Softness.value = 0;
                lab.Experiment();
                foreach (var material in new[] {lab.manual, lab.nodes, lab.hybrid})
                {
                    yield return null;
                    foreach (var surface in new[] {lab.wall,lab.plate})
                    {
                        Assert.AreSame(material,surface.sharedMaterial);
                        var block = new MaterialPropertyBlock();
                        surface.GetPropertyBlock(block);
                        foreach (var key in new[] {"_Level","_Width","_Softness"})
                            Assert.IsTrue(material.HasProperty(key),material.name + key);
                        Assert.AreEqual(-.25f,block.GetFloat("_Level"));
                        Assert.AreEqual(.75f,block.GetFloat("_Width"));
                        Assert.AreEqual(0,block.GetFloat("_Softness"));
                    }
                    lab.NextOutput();
                }
                Assert.AreEqual(tick + 1,lab.Clock.Tick);
                lab.ResetLab();
                lab.ResetLab();
                Assert.AreEqual(0,lab.Clock.Tick);
                Assert.AreEqual(0,lab.Angle);
                Assert.AreEqual(0,lab.Level.value);
                Assert.AreEqual(.5f,lab.Width.value);
                Assert.AreEqual(.1f,lab.Softness.value);
                Assert.IsTrue(lab.feather.enabled);
                Assert.AreSame(lab.baseline,lab.wall.sharedMaterial);
                Assert.IsFalse(lab.wall.HasPropertyBlock());
                yield return SceneManager.LoadSceneAsync(LessonCatalog.Hub);
                yield return null;
                Assert.AreEqual(1,Camera.allCamerasCount);
                Assert.IsFalse(Object.FindAnyObjectByType<Masks>());
                if (visit == 0)
                {
                    var hub = Object.FindAnyObjectByType<HubMenu>();
                    hub.GetComponentsInChildren<Button>().Where(b => b.name == "Enter").ElementAt(2).onClick.Invoke();
                    yield return null;
                }
            }
        }

        [UnityTest]
        public IEnumerator GaugeInMetres()
        {
            yield return SceneManager.LoadSceneAsync(Scene);
            var lab = Object.FindAnyObjectByType<Masks>();
            const float tolerance = 1e-5f;
            for (int i = -6; i <= 6; i++)
                Assert.AreEqual(i * .25f, lab.transform.Find("Tick " + i).position.y,tolerance);
            var point = lab.wall.transform.TransformPoint(Vector3.up * .1f);
            float initial = point.y - lab.water.bounds.max.y;
            lab.Lift.value = lab.Level.value = .25f;
            point = lab.wall.transform.TransformPoint(Vector3.up * .1f);
            Assert.AreEqual(initial,point.y - lab.water.bounds.max.y,tolerance);
            lab.Width.value = .25f;
            lab.Softness.value = 0;
            Assert.AreEqual(.25f,lab.water.bounds.max.y,tolerance);
            Assert.AreEqual(.5f,lab.limit.transform.position.y,tolerance);
            Assert.IsFalse(lab.feather.enabled);
            Assert.IsTrue(float.IsFinite(lab.feather.transform.position.y));
        }
    }
}
