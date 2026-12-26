using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ReefBloom.EditorTools
{
    /// <summary>Builds the browser version with one click.</summary>
    public static class WebBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string OutputPath = "Builds/Web";

        /// <summary>GitHub Pages serves the docs folder, which has its own index.html.</summary>
        private const string PublishedPath = "docs/Build";

        [MenuItem("Reef Bloom/Build Web")]
        public static void Build()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                EditorUtility.DisplayDialog("Reef Bloom", "Web Build Support is not installed for this Unity version.", "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EnsureSceneExists();

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = OutputPath,
                targetGroup = BuildTargetGroup.WebGL,
                target = BuildTarget.WebGL
            });

            bool succeeded = report.summary.result == BuildResult.Succeeded;
            if (succeeded) FileUtil.ReplaceDirectory(OutputPath + "/Build", PublishedPath);

            EditorUtility.DisplayDialog("Reef Bloom", succeeded ? "Web build is ready." : "Web build failed. See the Console.", "OK");
            if (succeeded) EditorUtility.RevealInFinder(Path.Combine(OutputPath, "index.html"));
        }

        /// <summary>The game builds itself in code, so an empty scene is enough.</summary>
        private static void EnsureSceneExists()
        {
            if (File.Exists(ScenePath)) return;

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
    }
}
