using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class ValleyImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/")) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Default;
        // Resident.shader performs display conversion after lighting.
        if (assetPath=="Assets/Resources/RunaColour.png" || assetPath=="Assets/Resources/RunaRelief.png")
            t.sRGBTexture=false;
        t.npotScale = TextureImporterNPOTScale.None;
        t.alphaIsTransparency = true;
        t.mipmapEnabled = true;
        t.wrapMode = (assetPath.EndsWith("Grass.png") || assetPath.EndsWith("Clover.png")) ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        t.filterMode = FilterMode.Bilinear;
        t.maxTextureSize = assetPath=="Assets/Resources/FjordInn.png" || assetPath=="Assets/Resources/FjordNeighbours.png" ? 512 : 4096;
        t.textureCompression = TextureImporterCompression.Uncompressed;
    }
}

public static class ValleyBuild
{
    const string Scene = "Assets/Valley.unity";
    public static void Prepare()
    {
        if (!File.Exists(Scene))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, Scene);
        }
        EditorBuildSettings.scenes = new[] {new EditorBuildSettingsScene(Scene,true)};
        PlayerSettings.companyName = "Broesby-Olsen";
        PlayerSettings.productName = "Beyond the Hills";
        if(int.TryParse(Environment.GetEnvironmentVariable("VALLEY_RELEASE"), out int release))
            PlayerSettings.bundleVersion = "1.0." + release;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,"dk.broesby.beyondthehills");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;
        PlayerSettings.WebGL.template = "PROJECT:Valley";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.dataCaching = false;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.SplashScreen.show = false;
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Valley/Build Mac")]
    public static void Mac() => BuildMac("Mac", "Builds/Mac/Beyond the Hills.app");

    [MenuItem("Valley/Build Mac proofs")]
    public static void ProofMac() => BuildMac("Mac Proof", "Builds/ProofMac/Beyond the Hills.app");

    public static void ProfileMac() => BuildMac("Mac Performance", "Builds/ProfileMac/Valley.app");

    [MenuItem("Valley/Build Web")]
    public static void Web() => BuildWeb("Builds/Web", false);
    public static void ProfileWeb() => BuildWeb("Builds/ProfileWeb", true);

    static void PrepareBuild(string path)
    {
        Prepare();
        foreach(var shader in Resources.LoadAll<Shader>(""))
            if(ShaderUtil.ShaderHasError(shader)) throw new Exception("Shader failed: "+shader.name);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
    }

    static void RequireSuccess(BuildReport report)
    {
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed: " + report.summary.result);
    }

    static void BuildMac(string name, string path)
    {
        // A target-only build can inherit the active profile's test symbols.
        string asset = $"Assets/Settings/Build Profiles/{name}.asset";
        var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(asset);
        if (!profile) throw new FileNotFoundException("Missing Mac build profile", asset);
        PrepareBuild(path);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions {
            buildProfile = profile, locationPathName = path
        });
        RequireSuccess(report);
        Debug.Log("Built " + path + " in " + report.summary.totalTime);
    }

    static void BuildWeb(string path, bool profile)
    {
        if (BuildProfile.GetActiveBuildProfile() && EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            throw new InvalidOperationException("Switch to Web before exporting from a Mac profile.");
        PrepareBuild(path);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { Scene }, locationPathName = path, target = BuildTarget.WebGL,
            options = profile ? BuildOptions.Development | BuildOptions.CleanBuildCache : BuildOptions.None,
            extraScriptingDefines = profile ? new[] { "VALLEY_PROFILE" } : Array.Empty<string>()
        });
        RequireSuccess(report);
        foreach(string art in new[]{"Dusk.jpg","DuskWide.jpg"})
            File.Copy("Assets/Editor/"+art,Path.Combine(path,"Build",art),true);
        // Use the sleeping troll from the bottom right command slot.
        var atlas = new Texture2D(2, 2);
        if (!atlas.LoadImage(File.ReadAllBytes("Assets/Resources/Toolbar.png"))) throw new Exception("Toolbar missing");
        var icon = new Texture2D(512, 512, TextureFormat.RGB24, false);
        var pine = new Color32(23,61,49,255);
        for (int y=0;y<512;y++)
        for (int x=0;x<512;x++)
        {
            var pixel = atlas.GetPixelBilinear(.75f+(x+.5f)/2048f,(y+.5f)/2048f);
            icon.SetPixel(x,y,Color.Lerp(pine,pixel,pixel.a));
        }
        File.WriteAllBytes(Path.Combine(path,"troll.png"),icon.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(icon);
        UnityEngine.Object.DestroyImmediate(atlas);
        Debug.Log("Built " + path + " in " + report.summary.totalTime);
    }
}
