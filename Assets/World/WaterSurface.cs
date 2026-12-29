using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        RiverCurrent current;
        Texture2D discharge;
        Color32[] volumes;
        float remainder;

        void CreateWater()
        {
            current=new RiverCurrent(town.Rivers);
            volumes=new Color32[town.Rivers.Count];
            // Blue stores the fixed constrictions of the eastern stream.
            // Keep the main stem, junction and scripted valleys calm.
            for(int i=town.Rivers.Head+1;i<volumes.Length;i++)
                volumes[i].b=(byte)RoundToInt(255*InverseLerp(1.75f,1.25f,town.Rivers[i].Tip.Radius));
            discharge=CurveTexture(volumes.Length,1,volumes);
            terrain.SetTexture("_Current",discharge);
            AdvanceWater(RiverCurrent.Interval);
        }

        void AdvanceWater(float seconds)
        {
            remainder+=seconds;
            if(remainder<RiverCurrent.Interval) return;
            while(remainder>=RiverCurrent.Interval)
            {
                float now=clock-remainder;
                current.Step(.31+.044*Sin(.23f*now),town.Rivers.Junction<0 ? 0 : .13+.034*Sin(.39f*now));
                remainder-=RiverCurrent.Interval;
            }
            for(int i=0;i<volumes.Length;i++)
                volumes[i]=new Color32((byte)RoundToInt(current.Depth(i)*255),
                    (byte)RoundToInt(Clamp01(current.Speed(i))*255),volumes[i].b,255);
            discharge.SetPixels32(volumes);
            discharge.Apply(false);
        }

        const int DetailSteps=4;
        readonly List<Vector3> terrainPoints=new();
        readonly List<Color32> terrainTint=new();
        readonly List<Vector2> terrainShore=new();
        readonly List<Vector4> surfaceData=new();
        readonly List<Vector4> flowData=new();
        readonly List<int> triangles=new();
        readonly Dictionary<int,int> refined=new();

        RiverNetwork.Sample WaterSample(float x,float z)
        {
            var sample=town.Rivers.At(x,z);
            if(!town.OpenMeadow)
            {
                // Scripted valleys have fixed tile widths at their mills.
                float Margin(int row) => Abs(x-town.RiverX(row))-town.HalfWidth(row)-.5f;
                int row=FloorToInt(z);
                sample.Bank=Lerp(Margin(row),Margin(row+1),z-row);
            }
            return sample;
        }

        static float Cut(float bank,float shore) =>
            SmoothStep(0,1,InverseLerp(.21f,-.41f,bank))*Clamp01(shore/3);

        float RiverDepth(float x,float z)
        {
            float u=x*DetailSteps,v=z*DetailSteps;
            int a=FloorToInt(u),b=FloorToInt(v);
            float Drop(int i,int j)
            {
                float px=i/(float)DetailSteps,pz=j/(float)DetailSteps;
                var sample=WaterSample(px,pz);
                float depth=sample.Lake ? RiverCurrent.Rest :
                    Lerp(current.Depth(town.Rivers[sample.Segment].Drain),current.Depth(sample.Segment),sample.Blend);
                return Cut(sample.Bank,town.SeaDistance(RoundToInt(px),RoundToInt(pz)))*(RiverCurrent.Bed-depth);
            }
            u-=a; v-=b;
            float right=Drop(a+1,b),top=Drop(a,b+1);
            return u+v<=1 ? (1-u-v)*Drop(a,b)+u*right+v*top :
                (u+v-1)*Drop(a+1,b+1)+(1-u)*top+(1-v)*right;
        }

        int Vertex(Vector3 point,Color32 tint,Vector2 shore)
        {
            var s=WaterSample(point.x,-point.z);
            float cut=Cut(s.Bank,shore.x);
            point.y-=cut*RiverCurrent.Bed;
            int index=terrainPoints.Count;
            terrainPoints.Add(point);
            terrainTint.Add(tint);
            terrainShore.Add(shore);
            surfaceData.Add(new Vector4(s.Bank,s.Across,s.DirX,cut));
            // Negative blend marks a still lake. Its level never samples discharge.
            flowData.Add(s.Lake ? new Vector4(0,0,-1,RiverCurrent.Rest) :
                new Vector4(town.Rivers[s.Segment].Drain,s.Segment,s.Blend,s.DirZ));
            return index;
        }

        // Refine a belt around any wet tile. Adjacent patches share vertex
        // indices, including where two streams meet and at the spring cap.
        int Corner(int col,int row,int u,int v)
        {
            int x=col*DetailSteps+u,z=row*DetailSteps+v;
            if(x%DetailSteps==0 && z%DetailSteps==0) return z/DetailSteps*(n+1)+x/DetailSteps;
            int key=z*(n*DetailSteps+1)+x;
            if(refined.TryGetValue(key,out int index)) return index;
            int k=row*(n+1)+col;
            float a=u/(float)DetailSteps,b=v/(float)DetailSteps;
            Vector3 point=vertices[k]+new Vector3(a,0,-b);
            point.y=Height(point.x,-point.z);
            Color tint=Color.Lerp(Color.Lerp(habitats[k],habitats[k+1],a),
                Color.Lerp(habitats[k+n+1],habitats[k+n+2],a),b);
            var shore=Vector2.Lerp(Vector2.Lerp(coast[k],coast[k+1],a),
                Vector2.Lerp(coast[k+n+1],coast[k+n+2],a),b);
            return refined[key]=Vertex(point,tint,shore);
        }

        void Quad(int a,int b,int c,int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(b); triangles.Add(d); triangles.Add(c);
        }

        void ShapeLandscape()
        {
            terrainPoints.Clear(); terrainTint.Clear(); terrainShore.Clear();
            surfaceData.Clear(); flowData.Clear(); triangles.Clear(); refined.Clear();
            for(int k=0;k<vertices.Length;k++) Vertex(vertices[k],habitats[k],coast[k]);
            for(int j=0;j<n;j++)
            for(int i=0;i<n;i++)
            {
                int k=j*(n+1)+i;
                if(!(Sculpted && InUplands(vertices[k].x+.5f,-vertices[k].z+.5f)) &&
                    surfaceData[k].x>1 && surfaceData[k+1].x>1 && surfaceData[k+n+1].x>1 && surfaceData[k+n+2].x>1)
                {
                    Quad(k,k+1,k+n+1,k+n+2);
                    continue;
                }
                for(int v=0;v<DetailSteps;v++)
                for(int u=0;u<DetailSteps;u++)
                    Quad(Corner(i,j,u,v),Corner(i,j,u+1,v),Corner(i,j,u,v+1),Corner(i,j,u+1,v+1));
            }
            relief.Clear();
            relief.indexFormat=terrainPoints.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            relief.SetVertices(terrainPoints);
            relief.SetColors(terrainTint);
            relief.SetUVs(1,terrainShore);
            relief.SetUVs(2,surfaceData);
            relief.SetUVs(3,flowData);
            relief.SetTriangles(triangles,0,false);
        }

        void CheckBanks()
        {
            for(int k=0;k<vertices.Length;k++)
            {
                int x=RoundToInt(vertices[k].x),z=RoundToInt(-vertices[k].z);
                if(x< -town.MapRadius || z< -town.MapRadius || x>town.MapMaxCoord || z>town.MapMaxCoord || town.SeaDistance(x,z)<=0) continue;
                if((surfaceData[k].x<=0)!=town.Water(x,z))
                    throw new System.Exception($"Land mask diverged at {x},{z}");
            }
        }
    }
}
