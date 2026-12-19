using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Greywind.Tests
{
    public class FirstFramePlay
    {
        const string Path = "Assets/Course/01_Foundations/01_FirstFrame/Scenes/FirstFrame.unity";

        [UnityTest]
        public IEnumerator DirectAndTwoVisits()
        {
            yield return SceneManager.LoadSceneAsync(Path);
            for (int i = 0; i < 3; i++)
            {
                yield return null;
                var lab = Object.FindAnyObjectByType<FirstFrame>();
                Assert.IsFalse(lab.Experiment);
                Assert.AreEqual(1, Camera.allCamerasCount);
                Assert.AreSame(lab.baseline, lab.left.sharedMaterial);
                lab.Clock.Paused = true;
                int tick = lab.Clock.Tick;
                lab.Clock.Step();
                lab.Configure(true, true, 1);
                Assert.IsFalse(lab.right.enabled);
                Assert.AreSame(lab.noColor, lab.left.GetComponent<MeshFilter>().sharedMesh);
                Assert.AreSame(lab.manual, lab.left.sharedMaterial);
                yield return null;
                Assert.AreEqual(tick+1, lab.Clock.Tick);
                lab.Configure(true, false, 2);
                Assert.IsFalse(lab.left.enabled);
                Assert.IsTrue(lab.right.enabled);
                Assert.AreSame(lab.graph, lab.right.sharedMaterial);
                Assert.AreEqual(Vector3.zero, lab.right.transform.position);
                lab.ResetLab();
                lab.ResetLab();
                Assert.AreEqual(0, lab.Clock.Tick);
                Assert.IsFalse(lab.Clock.Paused || lab.Experiment || lab.MissingColor);
                Assert.IsTrue(lab.left.enabled && lab.right.enabled);
                yield return SceneManager.LoadSceneAsync(LessonCatalog.Hub);
                yield return null;
                Assert.IsFalse(lab);
                Assert.AreEqual(1, Time.timeScale);
                Assert.AreEqual(1, Camera.allCamerasCount);
                if (i < 2)
                    Object.FindAnyObjectByType<HubMenu>().GetComponentsInChildren<Button>().First(b => b.name == "Войти").onClick.Invoke();
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator WhiteStarters()
        {
            yield return SceneManager.LoadSceneAsync(Path);
            var lab = Object.FindAnyObjectByType<FirstFrame>();
            lab.Clock.Paused = true;
            foreach (var view in new[]{0,1,2})
            {
                lab.Configure(view != 0, false, view);
                yield return null;
                var sample = FrameProbe.Read(lab.eye, view == 0 ? -1.65f : 0);
                for (int c=0; c<3; c++) Assert.AreEqual(1f, sample[c], .02f, $"view {view}");
            }
        }
    }
}
