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
                Debug.LogWarning("Запустите FirstFrame в Play, нажмите R и 2. Оставьте оба оттенка белыми.");
                return;
            }
            foreach (var obj in new[]{lab.left,lab.right})
            {
                var mesh = obj.GetComponent<MeshFilter>().sharedMesh;
                if (!mesh || !mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color))
                {
                    string name = mesh ? mesh.name : "меш не назначен";
                    Debug.LogWarning($"{obj.name} / {name} — отсутствует COLOR. Выберите RGB клавишей M или проверьте Mesh Filter.", obj);
                    continue;
                }
                var color = FrameProbe.Read(lab.eye,obj.transform.position.x);
                bool ok = true;
                for (int c=0; c<3; c++) ok &= Mathf.Abs(color[c]-1f/3) <= .02f;
                Debug.Log($"{obj.name}   RGB {color}   центр ±0.02   {(ok ? "PASS" : "FAIL")}");
            }
        }
    }
}
