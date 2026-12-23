using System.IO;
using UnityEngine;

namespace ClickToEarn.Tests.PlayMode
{
    /// <summary>
    /// Renders the running game's UI to a PNG (works in batchmode, where there is no screen):
    /// overlay canvases are switched to a temporary camera with a render texture, then restored.
    /// </summary>
    public static class RuntimeUiCapture
    {
        public static void Capture(string path, int width = 1920, int height = 1080)
        {
            Camera camera = new GameObject("RuntimeUiCaptureCamera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
            RenderTexture target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;

            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            foreach (Canvas canvas in canvases)
            {
                if (canvas.isRootCanvas && canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = camera;
                    canvas.planeDistance = 1f;
                }
            }

            Canvas.ForceUpdateCanvases();
            camera.Render();

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;

            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? ".");
            File.WriteAllBytes(path, image.EncodeToPNG());

            foreach (Canvas canvas in canvases)
            {
                if (canvas.worldCamera == camera)
                {
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvas.worldCamera = null;
                }
            }
            Object.Destroy(image);
            Object.Destroy(camera.gameObject);
            target.Release();
        }
    }
}
