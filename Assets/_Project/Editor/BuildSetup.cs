using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class BuildSetup
{
    private const string ScenePath = "Assets/_Project/Scenes/Title.unity";
    private const string SettingsPath = "Assets/_Project/Settings";

    public static void PreExport()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        Directory.CreateDirectory(SettingsPath);
        AssetDatabase.Refresh();

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Switch on URP.
        var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
        AssetDatabase.CreateAsset(rendererData, SettingsPath + "/Renderer.asset");
        var pipeline = UniversalRenderPipelineAsset.Create(rendererData);
        AssetDatabase.CreateAsset(pipeline, SettingsPath + "/Pipeline.asset");
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;

        var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetFloat("_Smoothness", 0f);
        AssetDatabase.CreateAsset(material, SettingsPath + "/Blocks.mat");

        Camera camera = Camera.main;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.45f, 0.70f, 0.92f);
        camera.fieldOfView = 40f;
        camera.transform.position = new Vector3(-16f, 20f, -16f);
        camera.transform.LookAt(new Vector3(0f, 3f, 0f));

        Light sun = Object.FindFirstObjectByType<Light>();
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50f, -20f, 0f);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.65f);

        var chunk = new GameObject("Chunk").AddComponent<VoxelChunk>();
        chunk.transform.position = new Vector3(-8f, 0f, -8f);
        chunk.material = material;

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
