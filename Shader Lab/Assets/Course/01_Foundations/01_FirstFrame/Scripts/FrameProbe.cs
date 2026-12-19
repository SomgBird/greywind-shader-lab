using UnityEngine;

namespace Greywind
{
    public static class FrameProbe
    {
        // Read the interior in linear space before display encoding.
        public static Color Read(Camera eye, float x) => Render(eye,x,null,null);

        public static void Save(Camera eye, string path, Canvas panel = null) => Render(eye,0,path,panel);

        static Color Render(Camera eye, float x, string path, Canvas panel)
        {
            var active = RenderTexture.active;
            var previous = eye.targetTexture;
            bool probe = path == null;
            int w = probe ? 640 : Screen.width, h = probe ? 360 : Screen.height;
            var rt = RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,
                probe ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
            var pixel = new Texture2D(probe ? 1 : w,probe ? 1 : h,TextureFormat.RGB24,false,probe);
            try
            {
                eye.targetTexture = rt;
                if (panel)
                {
                    panel.renderMode = RenderMode.ScreenSpaceCamera;
                    panel.worldCamera = eye;
                    panel.planeDistance = 1;
                    Canvas.ForceUpdateCanvases();
                }
                eye.Render();
                var p = eye.WorldToScreenPoint(new Vector3(x,-.25f,0));
                RenderTexture.active = rt;
                if (!probe)
                {
                    pixel.ReadPixels(new Rect(0,0,w,h),0,0);
                    System.IO.File.WriteAllBytes(path,pixel.EncodeToPNG());
                    return default;
                }
                pixel.ReadPixels(new Rect(Mathf.Floor(p.x),Mathf.Floor(p.y),1,1),0,0);
                return pixel.GetPixel(0,0);
            }
            finally
            {
                if (panel)
                {
                    panel.worldCamera = null;
                    panel.renderMode = RenderMode.ScreenSpaceOverlay;
                }
                eye.targetTexture = previous;
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(pixel);
            }
        }
    }
}
