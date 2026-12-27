using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Reporting;
using UnityEditor.Build.Profile;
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

    [MenuItem("Valley/Build Mac")]
    public static void Mac() => Build("Mac", "Builds/Mac/Beyond the Hills.app");

    [MenuItem("Valley/Build Mac proofs")]
    public static void ProofMac() => Build("Mac Proof", "Builds/ProofMac/Beyond the Hills.app");

    public static void ProfileMac() => Build("Mac Performance", "Builds/ProfileMac/Valley.app");

    [MenuItem("Valley/Build Web")]
    public static void Web() => BuildWeb("Web", "Builds/Web", BuildOptions.None);
    public static void ProfileWeb() => BuildWeb("Web Performance", "Builds/ProfileWeb", BuildOptions.CleanBuildCache);

    static void BuildWeb(string name, string path, BuildOptions options)
    {
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
            throw new InvalidOperationException("Switch to WebGL before building Addressables.");
        // Building bundles unloads editor assets. Resolve the profile afterwards.
        AddressableAssetSettings.BuildPlayerContent(out var content);
        if(!string.IsNullOrEmpty(content.Error)) throw new Exception(content.Error);
        var bundles=content.AssetBundleBuildResults.Select(item=>Path.GetFileName(item.FilePath)).ToArray();
        if(bundles.Length==0) throw new Exception("Missing Addressables bundles");
        Build(name,path,options);
        File.WriteAllLines(Path.Combine(path,"addressables.txt"),bundles);
    }

    static void Build(string name, string path, BuildOptions options = BuildOptions.None)
    {
        // A target-only build can inherit the active profile's test symbols.
        string asset = $"Assets/Settings/Build Profiles/{name}.asset";
        var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(asset);
        if (!profile) throw new FileNotFoundException("Missing build profile", asset);
        var firstScene = profile.GetScenesForBuild().FirstOrDefault(scene => scene.enabled);
        if (firstScene?.path != Scene || !File.Exists(Scene))
            throw new InvalidOperationException($"Expected {Scene} as the first enabled build scene.");
        foreach(var shader in Resources.LoadAll<Shader>(""))
            if(ShaderUtil.ShaderHasError(shader)) throw new Exception("Shader failed: "+shader.name);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string version = PlayerSettings.bundleVersion;
        BuildReport report;
        try
        {
            if (int.TryParse(Environment.GetEnvironmentVariable("VALLEY_RELEASE"), out int release))
                PlayerSettings.bundleVersion = "1.0." + release;
            report = BuildPipeline.BuildPlayer(new BuildPlayerWithProfileOptions {
                buildProfile = profile, locationPathName = path, options = options
            });
        }
        finally
        {
            if (PlayerSettings.bundleVersion != version) PlayerSettings.bundleVersion = version;
        }
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Build failed: " + report.summary.result);
        if (report.summary.platform == BuildTarget.WebGL) AddWebArtwork(path);
        Debug.Log("Built " + path + " in " + report.summary.totalTime);
    }

    static void AddWebArtwork(string path)
    {
        File.Copy("Assets/Resources/FjordLights.ogg",Path.Combine(path,"Build","FjordLights.ogg"),true);
        foreach(string art in new[]{"Dusk.jpg","DuskWide.jpg"})
            File.Copy("Assets/Editor/"+art,Path.Combine(path,"Build",art),true);
        // Keep artwork URLs stable across game versions. Only the small WebGL
        // previews are imported into the player, native builds keep full textures.
        var artDir=Path.Combine(path,"Build","Art");
        Directory.CreateDirectory(artDir);
        var urls=new System.Collections.Generic.List<string>();
        foreach(string filePath in Directory.GetFiles("Assets/Resources").OrderBy(p=>p,StringComparer.Ordinal))
        {
            string source=filePath.Replace('\\','/');
            if(!(source.EndsWith(".jpg") || source.EndsWith(".png"))) continue;
            var importer=(TextureImporter)AssetImporter.GetAtPath(source);
            var web=importer.GetPlatformTextureSettings("WebGL");
            if(!web.overridden || web.maxTextureSize>512) continue;
            string name=Path.GetFileName(source);
            string key=Path.GetFileNameWithoutExtension(name);
            if(File.Exists("Assets/ResidentMaps/"+key+".residentmap")) continue;
            if(!System.Text.RegularExpressions.Regex.IsMatch(key,@"^[A-Za-z_][A-Za-z_0-9]*$"))
                throw new Exception("Invalid web art key: "+key);
            string file=key+"-"+Hash128.Compute(File.ReadAllBytes(source))+Path.GetExtension(name);
            File.Copy(source,Path.Combine(artDir,file),true);
            urls.Add(key+":'Build/Art/"+file+"'");
        }
        string html=Path.Combine(path,"index.html");
        string template=File.ReadAllText(html);
        if(!template.Contains("/*VALLEY_ART*/")) throw new Exception("Missing web art manifest");
        // The small guide can be read while the runtime downloads. Share the
        // manuscript and its chapter boundaries with the in-game reader.
        string guide=System.Net.WebUtility.HtmlEncode(File.ReadAllText("Assets/Resources/Roadmap.txt"));
        File.WriteAllText(html,template.Replace("/*VALLEY_ART*/",string.Join(",",urls))
            .Replace("<!--VALLEY_GUIDE-->",guide));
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
