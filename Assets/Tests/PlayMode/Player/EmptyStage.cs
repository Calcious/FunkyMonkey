using System.Collections;
using UnityEngine.SceneManagement;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// A scene with nothing in it. Tests that build their own floor and boss start here, because a test that ran before may have
    /// left the Shrine or an arena behind, with floors, walls and a practice dummy of its own.
    /// </summary>
    public static class EmptyStage
    {
        private static int count;

        public static IEnumerator Clear()
        {
            Scene empty = SceneManager.CreateScene("Empty Stage " + ++count);
            SceneManager.SetActiveScene(empty);
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene old = SceneManager.GetSceneAt(i);
                // The test runner keeps its own scene, which must stay.
                if (old != empty && old.isLoaded && !old.name.StartsWith("InitTestScene")) yield return SceneManager.UnloadSceneAsync(old);
            }
        }
    }
}
