using UnityEngine;
using UnityEngine.TerrainTools;
using UnityEngine.Splines;
using Unity.Mathematics;
using UnityEngine.Rendering;
using Hills;
using System;
// Run in a disposable editor project with Terrain Tools. See trial-hillside-village.
public static class RidgeLab
{
    public static void Run()
    {
        var town=Town.HillsideVillage();
        var t=new TerrainData { heightmapResolution=65,size=new Vector3(64,20,64) };
        float[,] heights=new float[65,65];
        for(int z=0;z<65;z++)for(int x=0;x<65;x++)heights[z,x]=town.Rise(x-32,z-32)/50f;
        t.SetHeights(0,0,heights);
        var obj=Terrain.CreateTerrainGameObject(t);
        Terrain terrain=obj.GetComponent<Terrain>();
        float crest=t.GetHeight(23,18);
        t.SetHoles(19,23,new bool[1,2]);
        if(!t.IsHole(19,23)||t.IsHole(18,23)||Mathf.Abs(crest-4.8f)>.005f)throw new Exception("terrain samples");
        Debug.Log($"RIDGE terrain crest {crest}m, inset opening {t.IsHole(19,23)}, adjacent solid {!t.IsHole(18,23)}");
        var spline=new Spline();
        for(int z=-13;z<=-5;z++)spline.Add(new BezierKnot(new float3(-11,town.Rise(-11,z)*.4f,z)),TangentMode.AutoSmooth);
        float gap=0;
        for(int i=0;i<=100;i++){var p=spline.EvaluatePosition(i*.01f);gap=Mathf.Max(gap,Mathf.Abs(p.y-t.GetInterpolatedHeight((p.x+32)/64,(p.z+32)/64)));}
        CheckMesh(town,crest);
        Debug.Log($"RIDGE spline length {spline.GetLength()}, maximum gap {gap}m");
        var brush=TerrainPaintUtility.CalculateBrushTransform(terrain,new Vector2(.35f,.3f),12,0);
        var pc=TerrainPaintUtility.BeginPaintHeightmap(terrain,brush.GetBrushXYBounds(),1);
        var m=new Material(Shader.Find("Hidden/TerrainTools/TerraceErosion"));
        if(!m.shader.isSupported)throw new Exception("terracing shader unavailable");
        TerrainPaintUtility.SetupTerrainToolMaterialProperties(pc,brush,m);
        m.SetTexture("_BrushTex",Texture2D.whiteTexture);
        m.SetTexture("_FilterTex",Texture2D.whiteTexture);
        m.SetVector("_BrushParams",new Vector4(.85f,40,0,0));
        Graphics.Blit(pc.sourceRenderTexture,pc.destinationRenderTexture,m,0);
        TerrainPaintUtility.EndPaintHeightmap(pc,"Trial terrace");
        t.SyncHeightmap();
        int edits=0;
        for(int z=0;z<65;z++)for(int x=0;x<65;x++)if(Mathf.Abs(t.GetHeight(x,z)-heights[z,x]*20)>.01f)edits++;
        if(edits==0) throw new Exception("No ground changed");
        Debug.Log($"RIDGE Terrain Tools terrace changed {edits} out of 4225 samples on {SystemInfo.graphicsDeviceType}");
    }

    // Build the same 64 by 64 patch through writable mesh buffers.
    static void CheckMesh(Town town,float crest)
    {
        const int side=65;
        var buffers=Mesh.AllocateWritableMeshData(1);
        var data=buffers[0];
        data.SetVertexBufferParams(side*side,new VertexAttributeDescriptor(VertexAttribute.Position));
        data.SetIndexBufferParams(64*64*6,IndexFormat.UInt16);
        var vertices=data.GetVertexData<Vector3>();
        var indices=data.GetIndexData<ushort>();
        int n=0;
        for(int z=0;z<side;z++)
        for(int x=0;x<side;x++)
        {
            int i=z*side+x;
            vertices[i]=new Vector3(x,.4f*town.Rise(x-32,z-32),z);
            if(x==64 || z==64) continue;
            indices[n++]=(ushort)i;
            indices[n++]=(ushort)(i+side);
            indices[n++]=(ushort)(i+1);
            indices[n++]=(ushort)(i+1);
            indices[n++]=(ushort)(i+side);
            indices[n++]=(ushort)(i+side+1);
        }
        data.subMeshCount=1;
        data.SetSubMesh(0,new SubMeshDescriptor(0,n));
        var mesh=new Mesh();
        Mesh.ApplyAndDisposeWritableMeshData(buffers,mesh);
        mesh.RecalculateNormals();
        if(Mathf.Abs(mesh.vertices[18*side+23].y-crest)>.005f || mesh.GetIndexCount(0)!=24576)
            throw new Exception("Mesh and Terrain disagree");
        Debug.Log($"RIDGE MeshData {mesh.vertexCount} vertices, {n/3} triangles, crest agrees");
    }
}
