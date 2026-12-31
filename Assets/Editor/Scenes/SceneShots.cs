using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FunkyMonkey.EditorTools
{
    /// <summary>Headless still renders of built scenes for review. Output: Logs/shots.</summary>
    public static class SceneShots
    {
        public static void Take()
        {
            Shot("Hub", 10f, "shrine_left"); Shot("Hub", 15f, "shrine_dojo"); Shot("Hub", 27f, "shrine_mid"); Shot("Hub", 40f, "shrine_devices"); Shot("Hub", 49f, "shrine_right");
            Shot("Metal", 10f, "lounge_left"); Shot("Metal", 14f, "lounge_right");
            Shot("Metal", 72f, "arena_mid");
        }

        private static void Shot(string scene, float x, string file)
        {
            EditorSceneManager.OpenScene($"Assets/Scenes/{scene}.unity");
            Camera cam = Camera.main;
            cam.transform.position = new Vector3(x, 3.625f, -10f);
            // Edit mode does not run ParallaxLayer, so place layers the way it would.
            foreach (ParallaxLayer layer in Object.FindObjectsByType<ParallaxLayer>(FindObjectsSortMode.None))
                layer.transform.position += Vector3.right * ((x - layer.anchor.x) * layer.factorX);

            var target = new RenderTexture(1280, 720, 24);
            cam.targetTexture = target;
            cam.Render();
            cam.Render();   // the first render after a load can miss shaders that are still compiling
            RenderTexture.active = target;
            var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            Directory.CreateDirectory("Logs/shots");
            File.WriteAllBytes($"Logs/shots/{file}.png", image.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
        }
    }
}
