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

        // A shoulder occupies the first and last 40% of a cliff interval.
        // On a walkable interval the same samples instead follow the grade.
        static bool Sharp(int a,int b,int c,int d) =>
            Abs(a-b)>2 || Abs(a-c)>2 || Abs(d-b)>2 || Abs(d-c)>2;

        static float Shoulder(int i) => i switch { 0=>0, 1=>.4f, 2=>.6f, _=>1 };

        // Find the narrow approach from the grades themselves, including
        // restored or hand-shaped land. Both quads sharing an edge must agree.
        int Inset(int x,int z,int left,int right,bool picking)
        {
            if(Abs(left-right)!=2) return 0;
            int side=left<right ? -1 : 1;
            int beyond=side<0 ? x-1 : x+2;
            return (picking ? town.Rise(beyond,z) : RenderRise(beyond,z))>=Max(left,right) ? side : 0;
        }

        static float ShelfHeight(int a,int b,int c,int d,int u,int v,int upper=0,int lower=0)
        {
            // A single steep edge tapers toward the opposing walkable
            // grade. Interpolate across the ramp to avoid a diagonal notch.
            bool top=Abs(a-b)>2, bottom=Abs(c-d)>2;
            bool left=Abs(a-c)>2, right=Abs(b-d)>2;
            float h=Shoulder(u), k=Shoulder(v);
            float across=u<=1 ? 0 : 1, down=v<=1 ? 0 : 1;
            if(upper!=0 || lower!=0)
            {
                // Leave a boot-width tread either side of the centreline.
                float start=Lerp(a,c,left ? down : k), end=Lerp(b,d,right ? down : k);
                float blend=Lerp(upper!=0 || top ? across : h,lower!=0 || bottom ? across : h,k);
                return Lerp(start,end,blend);
            }
            if(!left && !right)
                return Lerp(Lerp(a,b,top ? across : h),Lerp(c,d,bottom ? across : h),k);
            if(!top && !bottom)
                return Lerp(Lerp(a,c,left ? down : k),Lerp(b,d,right ? down : k),h);

            // Start at the nearest corner. Interpolate only along the two
            // walkable incident edges, leaving sharp sides at full height.
            if(u>1) return ShelfHeight(b,a,d,c,3-u,v);
            if(v>1) return ShelfHeight(c,d,a,b,u,3-v);
            float x=Abs(a-b)>2 ? 0 : Shoulder(u);
            float z=Abs(a-c)>2 ? 0 : Shoulder(v);
            return a+(b-a)*x+(c-a)*z;
        }

        static int Interval(ref float t)
        {
            int i=t<.4f ? 0 : t<.6f ? 1 : 2;
            t=InverseLerp(Shoulder(i),Shoulder(i+1),t);
            return i;
        }

        static float Surface(int a,int b,int c,int d,float u,float v,int upper=0,int lower=0)
        {
            if(upper!=0 || lower!=0 || Sharp(a,b,c,d))
            {
                int x=Interval(ref u),z=Interval(ref v);
                float right=ShelfHeight(a,b,c,d,x+1,z,upper,lower), left=ShelfHeight(a,b,c,d,x,z+1,upper,lower);
                return .4f*(u+v<=1 ? (1-u-v)*ShelfHeight(a,b,c,d,x,z,upper,lower)+u*right+v*left :
                    (u+v-1)*ShelfHeight(a,b,c,d,x+1,z+1,upper,lower)+(1-u)*left+(1-v)*right);
            }
            return .4f*(u+v<=1 ? (1-u-v)*a+u*b+v*c : (u+v-1)*d+(1-u)*c+(1-v)*b);
        }


        // Place the channel below the bridge datum. Water approaches sea level
        // at the estuary. Outside the banks the original ground stays intact.
        Vector2 Limits(int row,int part) =>
            bankLimits[Clamp((row+Town.Width/2)*BankSteps+part,0,BankSamples-1)];

        static float ChannelDepth(float x,Vector2 bounds,float coastDistance)
        {
            float bank=Max(bounds.x-x,x-bounds.y);
            return .28f*SmoothStep(1,0,InverseLerp(-.20f,.25f,bank))*Clamp01(coastDistance/3);
        }

        // The diagonal follows the nearer bank, so a rising bend cannot
        // alternate between a submerged vertex and a dry one along its lip.
        bool AlongBend(int row,int part,float x)
        {
            var a=Limits(row,part);
            var b=Limits(row,part+1);
            return x*2<a.x+a.y ? b.x>a.x : b.y>a.y;
        }

        // The fishing wake samples the same triangles as the bank strips.
        float RiverDepth(float x,float z)
        {
            int row=FloorToInt(z), col=FloorToInt(x);
            float u=(x-col)*BankSteps,v=(z-row)*BankSteps;
            int i=FloorToInt(u),j=FloorToInt(v);
            u-=i; v-=j;
            float Sample(int a,int b)
            {
                float dx=a/(float)BankSteps;
                float shore=Lerp(town.SeaDistance(col,row),town.SeaDistance(col+1,row),dx);
                return ChannelDepth(col+dx,Limits(row,b),shore+b/(float)BankSteps);
            }
            float right=Sample(i+1,j),left=Sample(i,j+1);
            if(AlongBend(row,j,col+(i+.5f)/BankSteps))
                return (1-Max(u,v))*Sample(i,j)+Min(u,v)*Sample(i+1,j+1)+Abs(u-v)*(u>v ? right : left);
            return u+v<=1 ? (1-u-v)*Sample(i,j)+u*right+v*left :
                (u+v-1)*Sample(i+1,j+1)+(1-u)*left+(1-v)*right;
        }

        readonly List<Vector3> shaped=new();
        readonly List<Vector2> shoreData=new();
        readonly List<Color32> reliefColors=new();
        readonly List<int> reliefFaces=new();
        int[] ordinaryFaces;

        // Pack reusable slabs into one draw for the streamed window. The
        // face at a shared edge belongs to its north or west sample only.
        readonly Mesh[] outcrops=new Mesh[4];
        readonly List<CombineInstance> seams=new();
        Mesh exposedStone;
        void Expose(Vector3 high,Vector3 low)
        {
            if(high.y<low.y) (high,low)=(low,high);
            var centre=(high+low)*.5f;
            int key=Abs(RoundToInt(centre.x*1262+centre.z*326));
            int variant=(key^(key>>4))%outcrops.Length;
            if(!outcrops[variant]) outcrops[variant]=Keep(new BuildingModel().ShelfStone(variant));
            var face=low-high;
            face.y=0;
            float rise=high.y-low.y;
            var rotation=Quaternion.LookRotation(face);
            seams.Add(new CombineInstance {mesh=outcrops[variant], transform=Matrix4x4.TRS(
                centre,rotation,new Vector3(1,rise,1))});
        }

        void UploadRelief()
        {
            seams.Clear();
            shaped.Clear(); reliefColors.Clear(); shoreData.Clear(); reliefFaces.Clear();
            reliefColors.AddRange(habitats); shoreData.AddRange(coast);
            for(int j=0;j<=n;j++)
            {
                var bounds=Limits(originZ+j-n/2,0);
                for(int i=0;i<=n;i++)
                {
                    int k=j*(n+1)+i;
                    var point=vertices[k];
                    point.y-=ChannelDepth(point.x,bounds,coast[k].x);
                    shaped.Add(point);
                }
            }

            for(int j=0;j<n;j++)
            {
                int row=originZ+j-n/2;
                var from=Limits(row,0);
                var to=Limits(row+1,0);
                for(int i=0;i<n;i++)
                {
                    int k=j*(n+1)+i,t=(j*n+i)*6;
                    int a=RoundToInt(vertices[k].y*2.5f),b=RoundToInt(vertices[k+1].y*2.5f);
                    int c=RoundToInt(vertices[k+n+1].y*2.5f),d=RoundToInt(vertices[k+n+2].y*2.5f);
                    int x0=originX+i-n/2;
                    int upper=Inset(x0,row,a,b,false),lower=Inset(x0,row+1,c,d,false);
                    bool steep=upper!=0 || lower!=0 || Sharp(a,b,c,d);
                    float col=vertices[k].x;
                    bool river=col+1>=Min(from.x,to.x)-.25f && col<=Max(from.y,to.y)+.25f &&
                        (col<Max(from.x,to.x)+.20f || col+1>Min(from.y,to.y)-.20f);
                    if(!steep && !river)
                    {
                        for(int m=0;m<6;m++) reliefFaces.Add(ordinaryFaces[t+m]);
                        continue;
                    }
                    if(Abs(a-b)>2) Expose(vertices[k],vertices[k+1]);
                    if(Abs(a-c)>2) Expose(vertices[k],vertices[k+n+1]);
                    int steps=steep ? 3 : BankSteps;
                    for(int v=0;v<=steps;v++)
                    {
                        float z=steep ? Shoulder(v) : v/(float)steps;
                        var bounds=steep ? Vector2.Lerp(from,to,z) : Limits(row,v);
                        for(int u=0;u<=steps;u++)
                        {
                            float x=steep ? Shoulder(u) : u/(float)steps;
                            var point=vertices[k]+new Vector3(x,0,-z);
                            point.y=steep ? .4f*ShelfHeight(a,b,c,d,u,v,upper,lower) : Surface(a,b,c,d,x,z);
                            var shore=Vector2.Lerp(Vector2.Lerp(coast[k],coast[k+1],x),
                                Vector2.Lerp(coast[k+n+1],coast[k+n+2],x),z);
                            if(river) point.y-=ChannelDepth(point.x,bounds,shore.x);
                            int index=shaped.Count, above=index-steps-1;
                            shaped.Add(point);
                            Color tint=Color.Lerp(Color.Lerp(habitats[k],habitats[k+1],x),
                                Color.Lerp(habitats[k+n+1],habitats[k+n+2],x),z);
                            if(upper!=0 || lower!=0)
                            {
                                float Tread(int side) => side==0 ? 0 : Clamp01(1.3f-2*(side<0 ? x : 1-x));
                                tint.a=1-Lerp(Tread(upper),Tread(lower),z);
                            }
                            reliefColors.Add(tint);
                            shoreData.Add(shore);
                            if(v==0 || u==0) continue;
                            if(!steep && AlongBend(row,v-1,point.x-.5f/steps))
                            {
                                reliefFaces.Add(above-1); reliefFaces.Add(above); reliefFaces.Add(index);
                                reliefFaces.Add(above-1); reliefFaces.Add(index); reliefFaces.Add(index-1);
                                continue;
                            }
                            reliefFaces.Add(above-1); reliefFaces.Add(above); reliefFaces.Add(index-1);
                            reliefFaces.Add(above); reliefFaces.Add(index); reliefFaces.Add(index-1);
                        }
                    }
                }
            }
            if(exposedStone) exposedStone.Clear();
            if(seams.Count>0)
            {
                if(!exposedStone)
                {
                    exposedStone=Keep(new Mesh {name="Exposed schist", indexFormat=UnityEngine.Rendering.IndexFormat.UInt32});
                    CragSurface(Draw("Exposed schist",exposedStone,solidSurface));
                }
                exposedStone.CombineMeshes(seams.ToArray());
            }
            relief.Clear();
            relief.indexFormat=shaped.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            relief.SetVertices(shaped);
            relief.SetColors(reliefColors);
            relief.SetUVs(1,shoreData);
            relief.SetTriangles(reliefFaces,0,false);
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
