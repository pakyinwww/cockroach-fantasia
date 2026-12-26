using UnityEditor;
using UnityEditor.SceneManagement;

namespace CockroachFantasia.Editor
{
    [InitializeOnLoad]
    public static class PlayModeStartupScene
    {
        private const string BootstrapScenePath = "Assets/CockroachFantasia/Scenes/Bootstrap.unity";

        static PlayModeStartupScene()
        {
            // Let the test runner use its own Play Mode scene.
            if (System.Array.Exists(System.Environment.GetCommandLineArgs(),
                    arg => string.Equals(arg, "-runTests", System.StringComparison.OrdinalIgnoreCase))) return;
            EditorApplication.delayCall += Configure;
        }

        private static void Configure()
        {
            var bootstrap = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScenePath);
            if (bootstrap != null && EditorSceneManager.playModeStartScene != bootstrap)
                EditorSceneManager.playModeStartScene = bootstrap;
        }
    }
}
