using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildSetup
{
    private const string ScenePath = "Assets/_Project/Scenes/Title.unity";

    public static void PreExport()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("TitleScreen").AddComponent<TitleScreen>();

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new BuildFailedException("Could not save the title scene.");

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        PlayerSettings.productName = GameInfo.Name;
        PlayerSettings.bundleVersion = GameInfo.Version;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, GameInfo.AndroidId);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        AssetDatabase.SaveAssets();
    }
}
