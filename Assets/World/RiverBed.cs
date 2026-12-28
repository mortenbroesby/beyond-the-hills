using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Place the channel below the bridge datum. Water approaches sea level
        // at the estuary. Outside the banks the original ground stays intact.
        Vector2 Limits(int row,int part,bool feeder=false) =>
            (feeder ? branchLimits : bankLimits)[Clamp((row+Town.Width/2)*BankSteps+part,0,BankSamples-1)];

        static float Margin(float x,Vector2 bounds) => Max(bounds.x-x,x-bounds.y);

        // Union the beds before displacement so there is no seam or ridge
        // through the fork. The third component blends the two currents.
        Vector3 Channel(float x,int row,int part,float coastDistance)
        {
            float a=Margin(x,Limits(row,part)),b=Margin(x,Limits(row,part,true));
            float fraction=SmoothStep(1,0,InverseLerp(-.20f,.25f,Min(a,b)))*Clamp01(coastDistance/3);
            float t=part/(float)BankSteps;
            float weight=SmoothStep(0,1,InverseLerp(-.65f,.65f,a-b))*
                Clamp01(row+t-MeadowRiver.Join);
            if(!town.OpenMeadow || row>MeadowRiver.Spring || row<MeadowRiver.Join) weight=0;
            int k=Clamp(row+Town.Width/2,0,Town.Width-1);
            float time=Lerp(Lerp(travel[k],travel[k+1],t),Lerp(branchTravel[k],branchTravel[k+1],t),weight);
            return new Vector3(fraction,time,weight);
        }

        // The diagonal follows the nearer bank, so a rising bend cannot
        // alternate between a submerged vertex and a dry one along its lip.
        bool AlongBend(int row,int part,float x)
        {
            bool feeder=Margin(x,Limits(row,part,true))<Margin(x,Limits(row,part));
            var a=Limits(row,part,feeder);
            var b=Limits(row,part+1,feeder);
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
                float t=b/(float)BankSteps;
                var channel=Channel(col+dx,row,b,shore+t);
                float depth=Lerp(flow.Depth(row),flow.Depth(row+1),t);
                depth=Lerp(depth,Lerp(flow.BranchDepth(row),flow.BranchDepth(row+1),t),channel.z);
                return Max(0,channel.x*(StreamFlow.Bed-depth));
            }
            float right=Sample(i+1,j),left=Sample(i,j+1);
            if(AlongBend(row,j,col+(i+.5f)/BankSteps))
                return (1-Max(u,v))*Sample(i,j)+Min(u,v)*Sample(i+1,j+1)+Abs(u-v)*(u>v ? right : left);
            return u+v<=1 ? (1-u-v)*Sample(i,j)+u*right+v*left :
                (u+v-1)*Sample(i+1,j+1)+(1-u)*left+(1-v)*right;
        }

        readonly List<Vector3> shaped=new();
        readonly List<Vector2> shoreData=new();
        readonly List<Vector3> streamBed=new();
        readonly List<Color32> reliefColors=new();
        readonly List<int> reliefFaces=new();
        int[] ordinaryFaces;

        // Preserve the original terrain and its diagonals outside the channel.
        // On the bed, store the wetted fraction for surface displacement.
        void UploadRiver()
        {
            streamBed.Clear();
            shaped.Clear(); reliefColors.Clear(); shoreData.Clear(); reliefFaces.Clear();
            reliefColors.AddRange(habitats); shoreData.AddRange(coast);
            for(int j=0;j<=n;j++)
            {
                int row=originZ+j-n/2;
                for(int i=0;i<=n;i++)
                {
                    int k=j*(n+1)+i;
                    var point=vertices[k];
                    var channel=Channel(point.x,row,0,coast[k].x);
                    streamBed.Add(channel);
                    point.y-=channel.x*StreamFlow.Bed;
                    shaped.Add(point);
                }
            }

            for(int j=0;j<n;j++)
            {
                int row=originZ+j-n/2;
                bool Outside(float col,bool feeder)
                {
                    if(feeder && (!town.OpenMeadow || row<MeadowRiver.Join-1 || row>MeadowRiver.Spring)) return true;
                    var from=Limits(row,0,feeder);
                    var to=Limits(row+1,0,feeder);
                    return col+1<Min(from.x,to.x)-.5f || col>Max(from.y,to.y)+.5f;
                }
                for(int i=0;i<n;i++)
                {
                    int k=j*(n+1)+i,t=(j*n+i)*6;
                    float col=vertices[k].x;
                    if(Outside(col,false) && Outside(col,true))
                    {
                        for(int m=0;m<6;m++) reliefFaces.Add(ordinaryFaces[t+m]);
                        continue;
                    }
                    const int steps=BankSteps;
                    for(int v=0;v<=steps;v++)
                    {
                        float z=v/(float)steps;
                        for(int u=0;u<=steps;u++)
                        {
                            float x=u/(float)steps;
                            var point=vertices[k]+new Vector3(x,0,-z);
                            point.y=Height(point.x,-point.z);
                            var shore=Vector2.Lerp(Vector2.Lerp(coast[k],coast[k+1],x),
                                Vector2.Lerp(coast[k+n+1],coast[k+n+2],x),z);
                            var channel=Channel(point.x,row,v,shore.x);
                            streamBed.Add(channel);
                            point.y-=channel.x*StreamFlow.Bed;
                            int index=shaped.Count, above=index-steps-1;
                            shaped.Add(point);
                            Color tint=Color.Lerp(Color.Lerp(habitats[k],habitats[k+1],x),
                                Color.Lerp(habitats[k+n+1],habitats[k+n+2],x),z);
                            reliefColors.Add(tint);
                            shoreData.Add(shore);
                            if(v==0 || u==0) continue;
                            if(AlongBend(row,v-1,point.x-.5f/steps))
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
            relief.Clear();
            relief.indexFormat=shaped.Count>65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            relief.SetVertices(shaped);
            relief.SetColors(reliefColors);
            relief.SetUVs(1,shoreData);
            relief.SetUVs(2,streamBed);
            relief.SetTriangles(reliefFaces,0,false);
        }

    }
}
