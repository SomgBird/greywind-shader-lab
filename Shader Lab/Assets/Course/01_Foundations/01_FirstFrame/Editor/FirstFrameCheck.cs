using UnityEditor;
using UnityEngine;

namespace Greywind.Editor
{
    public static class FirstFrameCheck
    {
        [MenuItem("Greywind/L01/Check active experiment")]
        static void Check()
        {
            var lab = Object.FindAnyObjectByType<FirstFrame>();
            if (!Application.isPlaying || !lab || !lab.Experiment || lab.View != 0)
            {
                Debug.LogWarning("Run FirstFrame in Play Mode, then press R and 2. Keep both tints white.");
                return;
            }
            foreach (var obj in new[]{lab.left,lab.right})
            {
                var mesh = obj.GetComponent<MeshFilter>().sharedMesh;
                if (!mesh || !mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color))
                {
                    string name = mesh ? mesh.name : "no mesh assigned";
                    Debug.LogWarning($"{obj.name} / {name} — COLOR is missing. Press M to select RGB or check the Mesh Filter.", obj);
                    continue;
                }
                var color = FrameProbe.Read(lab.eye,obj.transform.position.x);
                bool ok = true;
                for (int c=0; c<3; c++) ok &= Mathf.Abs(color[c]-1f/3) <= .02f;
                Debug.Log($"{obj.name}   RGB {color}   centroid ±0.02   {(ok ? "PASS" : "FAIL")}");
            }
        }
    }
}
