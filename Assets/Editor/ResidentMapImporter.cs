using System;
using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;

// Keep the original PNG payload in the Addressables bundle. The Web player
// imports the same source through Resources at preview size.
[ScriptedImporter(1, "residentmap")]
public sealed class ResidentMapImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext context)
    {
        string source = "Assets/Resources/" + Path.GetFileNameWithoutExtension(context.assetPath) + ".png";
        context.DependsOnSourceAsset(source);
        var map = new TextAsset(new ReadOnlySpan<byte>(File.ReadAllBytes(source)));
        context.AddObjectToAsset("png", map);
        context.SetMainObject(map);
    }
}
