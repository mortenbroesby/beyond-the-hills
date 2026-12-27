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
    public static void Mac() => Build("Mac", "Builds/Mac/Beyond the Hills.app");

    [MenuItem("Valley/Build Mac proofs")]
    public static void ProofMac() => Build("Mac Proof", "Builds/ProofMac/Beyond the Hills.app");

    public static void ProfileMac() => Build("Mac Performance", "Builds/ProfileMac/Valley.app");

    [MenuItem("Valley/Build Web")]
    public static void Web() => Build("Web", "Builds/Web");
    public static void ProfileWeb() => Build("Web Performance", "Builds/ProfileWeb", BuildOptions.CleanBuildCache);

    static void Build(string name, string path, BuildOptions options = BuildOptions.None)
    {
        // A target-only build can inherit the active profile's test symbols.
        string asset = $"Assets/Settings/Build Profiles/{name}.asset";
        var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(asset);
        if (!profile) throw new FileNotFoundException("Missing build profile", asset);
        Prepare();
        foreach(var shader in Resources.LoadAll<Shader>(""))
            if(ShaderUtil.ShaderHasError(shader)) throw new Exception("Shader failed: "+shader.name);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions {
            buildProfile = profile, locationPathName = path, options = options
        });
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed: " + report.summary.result);
        if (report.summary.platform == BuildTarget.WebGL) AddWebArtwork(path);
        Debug.Log("Built " + path + " in " + report.summary.totalTime);
    }

    static void AddWebArtwork(string path)
    {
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
    }
}
