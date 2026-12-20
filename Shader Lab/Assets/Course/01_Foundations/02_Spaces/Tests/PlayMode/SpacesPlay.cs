using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Greywind.Tests
{
    public class SpacesPlay
    {
        const string Scene = "Assets/Course/01_Foundations/02_Spaces/Scenes/Spaces.unity";

        [UnityTest]
        public IEnumerator DirectThenHub()
        {
            yield return SceneManager.LoadSceneAsync(Scene);
            for (int visit = 0; visit < 2; visit++)
            {
                yield return null;
                var lab = Object.FindAnyObjectByType<Spaces>();
                Assert.IsNotNull(lab);
                Assert.AreEqual(Spaces.Pose.NonUniform, lab.Preset);
                Assert.AreEqual(Spaces.Output.Slate, lab.Mode);
                Assert.AreEqual(1, Camera.allCamerasCount);
                lab.Clock.Paused = true;
                int tick = lab.Clock.Tick;
                lab.Clock.Step();
                for (int i = 1; i <= 4; i++)
                {
                    lab.NextOutput();
                    Assert.AreEqual(i, (int)lab.Mode);
                    yield return null;
                }
                Assert.AreEqual(tick + 1, lab.Clock.Tick);
                lab.Tilt();
                Assert.AreEqual(Spaces.Pose.Invert, lab.Preset);
                lab.CameraNext();
                lab.Water();
                lab.Experiment();
                Assert.AreSame(lab.manual, lab.specimen.sharedMaterial);
                lab.ToggleGrid();
                yield return null;
                Assert.AreEqual(24, lab.GetComponentsInChildren<MeshRenderer>().Count(r => r.enabled));
                lab.NextOutput();
                Assert.AreSame(lab.graph, lab.specimen.sharedMaterial);
                yield return null;
                lab.ResetLab();
                lab.ResetLab();
                Assert.AreEqual(0,lab.Clock.Tick);
                Assert.AreEqual(0,lab.Angle);
                Assert.AreEqual(-.3f,lab.Tide);
                Assert.AreSame(lab.baseline, lab.specimen.sharedMaterial);
                Assert.AreEqual(6, lab.GetComponentsInChildren<MeshRenderer>().Count(r => r.enabled));
                yield return SceneManager.LoadSceneAsync(LessonCatalog.Hub);
                yield return null;
                Assert.AreEqual(1,Camera.allCamerasCount);
                Assert.IsFalse(Object.FindAnyObjectByType<Spaces>());
                if (visit == 0)
                {
                    var hub = Object.FindAnyObjectByType<HubMenu>();
                    hub.GetComponentsInChildren<Button>().Where(b => b.name == "Enter").ElementAt(1).onClick.Invoke();
                    yield return null;
                }
            }
        }

        [UnityTest]
        public IEnumerator AxisAndTangentFixture()
        {
            yield return SceneManager.LoadSceneAsync(Scene);
            var lab = Object.FindAnyObjectByType<Spaces>();
            var normals = lab.cube.GetComponent<MeshFilter>().sharedMesh.normals;
            foreach (float expected in new[] { -1f, 0f, 1f })
                Assert.IsTrue(normals.Any(n => Mathf.Abs(Vector3.Dot(lab.cube.transform.TransformDirection(n), Vector3.up) - expected) < 1e-5f));
            var mesh = lab.specimen.GetComponent<MeshFilter>().sharedMesh;
            var v = mesh.vertices;
            var indices = mesh.triangles;
            for (int pose = 0; pose < 3; pose++)
            {
                var t = lab.specimen.transform;
                for (int i = 0; i < indices.Length; i += 3)
                {
                    var a = t.TransformPoint(v[indices[i]]);
                    var b = t.TransformPoint(v[indices[i+1]]);
                    var c = t.TransformPoint(v[indices[i+2]]);
                    var face = Vector3.Cross(b-a,c-a).normalized;
                    Assert.AreEqual(1,face.magnitude,1e-5f);
                    var tangent = t.TransformVector(mesh.tangents[indices[i]]).normalized;
                    Assert.AreEqual(1,tangent.magnitude,1e-5f);
                    Assert.AreEqual(0,Vector3.Dot(face,tangent),1e-5f);
                }
                lab.Tilt();
            }
        }
    }
}
