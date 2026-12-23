using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ClickToEarn.Tools
{
    /// <summary>
    /// Renders a scene's UI to a PNG without entering Play Mode, to review layout changes
    /// (also from the command line: <c>-executeMethod ClickToEarn.Tools.SceneCapture.CaptureMainFromCommandLine</c>).
    /// Screen Space Overlay canvases are switched to a temporary camera for the render;
    /// the scene is not saved.
    /// </summary>
    public static class SceneCapture
    {
        private const string MainScenePath = "Assets/_Project/Scenes/Main.unity";
        private const string DefaultOutputPath = "Builds/Captures/Main.png";

        [MenuItem("Tools/Debug/Capture Main Scene UI")]
        public static void CaptureMain()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Capture(MainScenePath, DefaultOutputPath, 1920, 1080);
            EditorUtility.RevealInFinder(DefaultOutputPath);
        }

        public static void CaptureMainFromCommandLine()
        {
            string output = GetArgument("-captureOut") ?? DefaultOutputPath;
            Capture(MainScenePath, output, 1920, 1080);
        }

        /// <param name="prepare">Optional tweak before rendering, e.g. showing a hidden popup. Not saved.</param>
        public static void Capture(string scenePath, string outputPath, int width, int height, Action prepare = null)
        {
            EditorSceneManager.OpenScene(scenePath);
            prepare?.Invoke();

            Camera camera = new GameObject("SceneCaptureCamera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.2f, 0.2f, 0.2f);
            RenderTexture target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;

            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    continue;

                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 1f;
            }

            Canvas.ForceUpdateCanvases();
            camera.Render();

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            Texture2D image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? ".");
            File.WriteAllBytes(outputPath, image.EncodeToPNG());
            Debug.Log($"[SceneCapture] {scenePath} → {outputPath}");

            Object.DestroyImmediate(image);
            Object.DestroyImmediate(camera.gameObject);
            target.Release();
            // Discard the temporary canvas changes.
            EditorSceneManager.OpenScene(scenePath);
        }

        private static string GetArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }
    }
}
