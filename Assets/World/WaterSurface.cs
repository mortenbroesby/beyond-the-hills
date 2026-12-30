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
        // A rendered window and one reusable build buffer. Only the immediately
        // preceding window can supply samples, even after long camera journeys.
        sealed class TerrainSamples
        {
            internal readonly List<Vector3> Points=new();
            internal readonly List<Color32> Tint=new();
            internal readonly List<Vector2> Shore=new();
            internal readonly List<Vector4> Surface=new(),Flow=new();
            internal readonly Dictionary<int,int> Refined=new();

            // The first pan needs a second set of vertex streams. Reserve once
            // from the active mesh instead of repeatedly doubling five lists.
            internal void ReserveLike(TerrainSamples source)
            {
                int size=source.Points.Capacity;
                Points.Capacity=Tint.Capacity=Shore.Capacity=Surface.Capacity=Flow.Capacity=size;
                Refined.EnsureCapacity(source.Refined.Count);
            }

            internal void Clear()
            {
                Points.Clear(); Tint.Clear(); Shore.Clear();
                Surface.Clear(); Flow.Clear(); Refined.Clear();
            }

            internal int Copy(TerrainSamples source,int index)
            {
                int next=Points.Count;
                Points.Add(source.Points[index]);
                Tint.Add(source.Tint[index]);
                Shore.Add(source.Shore[index]);
                Surface.Add(source.Surface[index]);
                Flow.Add(source.Flow[index]);
                return next;
            }
        }

        TerrainSamples window=new(), priorWindow=new();
        readonly List<int> triangles=new();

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
            int index=window.Points.Count;
            window.Points.Add(point);
            window.Tint.Add(tint);
            window.Shore.Add(shore);
            window.Surface.Add(new Vector4(s.Bank,s.Across,s.DirX,cut));
            // Negative blend marks a still lake. Its level never samples discharge.
            window.Flow.Add(s.Lake ? new Vector4(0,0,-1,RiverCurrent.Rest) :
                new Vector4(town.Rivers[s.Segment].Drain,s.Segment,s.Blend,s.DirZ));
            return index;
        }

        // Refine a belt around any wet tile. Adjacent patches share vertex
        // indices, including where two streams meet and at the spring cap.
        int Corner(int col,int row,int u,int v)
        {
            int x=col*DetailSteps+u,z=row*DetailSteps+v;
            if(x%DetailSteps==0 && z%DetailSteps==0) return z/DetailSteps*(n+1)+x/DetailSteps;
            // Signed quarter-tile world coordinates fit in two 16-bit lanes.
            int key=((originZ*DetailSteps+z)<<16) | ((originX*DetailSteps+x)&0xffff);
            if(window.Refined.TryGetValue(key,out int index)) return index;
            if(priorWindow.Refined.TryGetValue(key,out index))
                return window.Refined[key]=window.Copy(priorWindow,index);
            int k=row*(n+1)+col;
            float a=u/(float)DetailSteps,b=v/(float)DetailSteps;
            Vector3 point=vertices[k]+new Vector3(a,0,-b);
            point.y=Height(point.x,-point.z);
            Color tint=Color.Lerp(Color.Lerp(habitats[k],habitats[k+1],a),
                Color.Lerp(habitats[k+n+1],habitats[k+n+2],a),b);
            var shore=Vector2.Lerp(Vector2.Lerp(coast[k],coast[k+1],a),
                Vector2.Lerp(coast[k+n+1],coast[k+n+2],a),b);
            return window.Refined[key]=Vertex(point,tint,shore);
        }

        void Quad(int a,int b,int c,int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(b); triangles.Add(d); triangles.Add(c);
        }

        void ShapeLandscape(int dx,int dz)
        {
            (window,priorWindow)=(priorWindow,window);
            window.Clear();
            triangles.Clear();
            const int side=n+1;
            // StreamLandscape passes a full-width offset after terrain edits.
            if(Abs(dx)>=side || Abs(dz)>=side) priorWindow.Clear();
            if(window.Points.Capacity==0 && priorWindow.Points.Count>0) window.ReserveLike(priorWindow);
            for(int j=0;j<side;j++)
            for(int i=0;i<side;i++)
            {
                if((uint)(i+dx)<side && (uint)(j+dz)<side)
                    window.Copy(priorWindow,(j+dz)*side+i+dx);
                else
                {
                    int k=j*side+i;
                    Vertex(vertices[k],habitats[k],coast[k]);
                }
            }
            for(int j=0;j<n;j++)
            for(int i=0;i<n;i++)
            {
                int k=j*(n+1)+i;
                if(!(Sculpted && InUplands(vertices[k].x+.5f,-vertices[k].z+.5f)) &&
                    window.Surface[k].x>1 && window.Surface[k+1].x>1 && window.Surface[k+n+1].x>1 && window.Surface[k+n+2].x>1)
                {
                    Quad(k,k+1,k+n+1,k+n+2);
                    continue;
                }
                for(int v=0;v<DetailSteps;v++)
                for(int u=0;u<DetailSteps;u++)
                    Quad(Corner(i,j,u,v),Corner(i,j,u+1,v),Corner(i,j,u,v+1),Corner(i,j,u+1,v+1));
            }
            relief.Clear();
            relief.indexFormat=window.Points.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            relief.SetVertices(window.Points);
            relief.SetColors(window.Tint);
            relief.SetUVs(1,window.Shore);
            relief.SetUVs(2,window.Surface);
            relief.SetUVs(3,window.Flow);
            relief.SetTriangles(triangles,0,false);
        }

        void CheckBanks()
        {
            for(int k=0;k<vertices.Length;k++)
            {
                int x=RoundToInt(vertices[k].x),z=RoundToInt(-vertices[k].z);
                if(x< -town.MapRadius || z< -town.MapRadius || x>town.MapMaxCoord || z>town.MapMaxCoord || town.SeaDistance(x,z)<=0) continue;
                if((window.Surface[k].x<=0)!=town.Water(x,z))
                    throw new System.Exception($"Land mask diverged at {x},{z}");
            }
        }
    }
}
