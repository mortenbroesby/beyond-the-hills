using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        GridFootprint gradeArea;
        Grade gradeMode;
        int gradeLevel;

        // Only the rendered mesh changes while the player considers a site.
        // Picking and route planning keep using the real terrain until Apply.
        int RenderRise(int x,int z) => gradeArea.Width>0 && gradeArea.Contains(x*2,z*2) ?
            town.ProposedHeight(x,z,gradeMode,gradeLevel,gradeArea) : town.Rise(x,z);

        // Divide just the steep squares into thirds. The shoulder stays
        // grassy, the middle third carries the drop, and the toe flattens out.
        static bool Sharp(int a,int b,int c,int d) =>
            Abs(a-b)>2 || Abs(a-c)>2 || Abs(d-b)>2 || Abs(d-c)>2;

        static float ShelfHeight(int a,int b,int c,int d,int u,int v)
        {
            if(u+v>3) return ShelfHeight(d,c,b,a,3-u,3-v);
            int w=3-u-v;
            if(w==1 && u==1 && v==1 && (Abs(a-b)>2 || Abs(a-c)>2 || Abs(b-c)>2))
                return a+b+c-Min(a,Min(b,c))-Max(a,Max(b,c));
            if(w==0 && Abs(b-c)>2) return u>v ? b : c;
            if(u==0 && Abs(a-c)>2) return w>v ? a : c;
            if(v==0 && Abs(a-b)>2) return w>u ? a : b;
            return (a*w+b*u+c*v)/3f;
        }

        static float Surface(int a,int b,int c,int d,float u,float v)
        {
            if(Sharp(a,b,c,d))
            {
                u*=3; v*=3;
                int x=Min(2,(int)u),z=Min(2,(int)v);
                u-=x; v-=z;
                float right=ShelfHeight(a,b,c,d,x+1,z), left=ShelfHeight(a,b,c,d,x,z+1);
                return .4f*(u+v<=1 ? (1-u-v)*ShelfHeight(a,b,c,d,x,z)+u*right+v*left :
                    (u+v-1)*ShelfHeight(a,b,c,d,x+1,z+1)+(1-u)*left+(1-v)*right);
            }
            return .4f*(u+v<=1 ? (1-u-v)*a+u*b+v*c : (u+v-1)*d+(1-u)*c+(1-v)*b);
        }

        // Reuse the streamed window and its colour/shore channels. Only edits
        // can add cliff faces outside the fixed stone backdrop.
        readonly List<Vector3> shaped=new();
        readonly List<Vector2> shoreData=new();
        readonly List<Color32> reliefColors=new();
        readonly List<int> reliefFaces=new();
        readonly int[] patchIndices=new int[16];
        int[] ordinaryFaces;
        bool shapedMesh;

        void UploadRelief()
        {
            if(town.Earth.Count==0 && gradeArea.Width==0)
            {
                if(shapedMesh) relief.Clear();
                relief.vertices=vertices;
                relief.colors32=habitats;
                relief.uv2=coast;
                if(shapedMesh) { relief.triangles=ordinaryFaces; shapedMesh=false; }
                return;
            }
            shaped.Clear(); reliefColors.Clear(); shoreData.Clear(); reliefFaces.Clear();
            shaped.AddRange(vertices); reliefColors.AddRange(habitats); shoreData.AddRange(coast);
            for(int j=0;j<n;j++)
            for(int i=0;i<n;i++)
            {
                int k=j*(n+1)+i,t=(j*n+i)*6;
                int a=RoundToInt(vertices[k].y*2.5f),b=RoundToInt(vertices[k+1].y*2.5f);
                int c=RoundToInt(vertices[k+n+1].y*2.5f),d=RoundToInt(vertices[k+n+2].y*2.5f);
                if(!Sharp(a,b,c,d))
                {
                    for(int m=0;m<6;m++) reliefFaces.Add(ordinaryFaces[t+m]);
                    continue;
                }
                for(int v=0;v<=3;v++)
                for(int u=0;u<=3;u++)
                {
                    int index=v*4+u;
                    patchIndices[index]=shaped.Count;
                    var point=vertices[k]+new Vector3(u/3f,0,-v/3f);
                    point.y=.4f*ShelfHeight(a,b,c,d,u,v);
                    shaped.Add(point);
                    reliefColors.Add(Habitat(point.x,-point.z));
                    shoreData.Add(Vector2.Lerp(Vector2.Lerp(coast[k],coast[k+1],u/3f),
                        Vector2.Lerp(coast[k+n+1],coast[k+n+2],u/3f),v/3f));
                    if(v==0 || u==0) continue;
                    reliefFaces.Add(patchIndices[index-5]); reliefFaces.Add(patchIndices[index-4]); reliefFaces.Add(patchIndices[index-1]);
                    reliefFaces.Add(patchIndices[index-4]); reliefFaces.Add(patchIndices[index]); reliefFaces.Add(patchIndices[index-1]);
                }
            }
            relief.Clear();
            relief.indexFormat=shaped.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            relief.SetVertices(shaped);
            relief.SetColors(reliefColors);
            relief.SetUVs(1,shoreData);
            relief.SetTriangles(reliefFaces,0,false);
            shapedMesh=true;
        }

        void RedrawSlope()
        {
            originX=int.MinValue;
            guideBounds=default;
            StreamLandscape();
            foreach(var grove in groves) SeatGrove(grove.root);
        }

        public void ClearGrade()
        {
            if(gradeArea.Width==0) return;
            gradeArea=default;
            RedrawSlope();
        }

        public void PreviewGrade(GridFootprint area,Grade mode,int level,bool valid)
        {
            if(preview) preview.gameObject.SetActive(false);
            if(!valid) ClearGrade();
            else if(area.GX!=gradeArea.GX || area.GZ!=gradeArea.GZ || area.Width!=gradeArea.Width ||
                area.Height!=gradeArea.Height || gradeMode!=mode || gradeLevel!=level)
            {
                gradeArea=area;
                gradeMode=mode;
                gradeLevel=level;
                RedrawSlope();
            }
            GuideArea(area,valid);
        }
    }
}
