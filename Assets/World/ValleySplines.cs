using UnityEngine;
using UnityEngine.Splines;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Four samples per row keep the texture under 4096 pixels wide.
        // Store each bank as a fixed-point coordinate so bilinear filtering works
        // on mobile without floating-point texture support.
        const int BankSteps=4, BankSamples=Town.Width*BankSteps+1;

        readonly Vector2[] bankLimits=new Vector2[BankSamples];
        readonly float[] travel=new float[Town.Width+1];

        StreamFlow flow;
        Texture2D flowTexture;
        readonly Color32[] flowSamples=new Color32[Town.Width+1];
        float accumulated;

        void AdvanceWater(float seconds)
        {
            accumulated+=seconds;
            if(accumulated<StreamFlow.Interval) return;
            while(accumulated>=StreamFlow.Interval)
            {
                flow.Step(.31f,.08f+.075f*Sin((clock-accumulated)*.37f));
                accumulated-=StreamFlow.Interval;
            }
            for(int z=flow.Start;z<=flow.End;z++)
            {
                float depth=flow.Depth(z);
                flowSamples[Town.Width/2+z]=new Color32((byte)RoundToInt(depth*255),
                    (byte)RoundToInt(Clamp01(flow.Speed(z))*255),0,255);
            }
            flowTexture.SetPixels32(flowSamples);
            flowTexture.Apply(false);
        }

        Texture2D RiverBanks()
        {
            flow=new StreamFlow(town);
            // Integrate travel time from the ford in both directions. A single
            // moving crest keeps its phase as it slows into a wide pool.
            int mid=Town.Width/2;
            for(int i=1;i<=mid;i++)
            {
                float TimeAcross(int row) => .5f/flow.Speed(row)+.5f/flow.Speed(row+1);
                travel[mid+i]=travel[mid+i-1]+TimeAcross(i-1);
                travel[mid-i]=travel[mid-i+1]-TimeAcross(-i);
            }
            flowTexture=CurveTexture(flowSamples.Length,1,flowSamples);
            terrain.SetTexture("_Current",flowTexture);
            AdvanceWater(StreamFlow.Interval);
            var pixels=new Color32[BankSamples];
            Vector3 Row(int z)
            {
                float centre=town.RiverX(z), radius=town.HalfWidth(z)+.5f;
                return new Vector3(centre-radius,centre+radius,z);
            }
            // Round stair-stepped banks across five rows. Pin the centre of
            // straight landings and keep every wet and dry cell centre intact.
            Vector3 Section(int z)
            {
                var row=Row(z);
                var offset=(Row(z-1)+Row(z+1)-2*row)*.26f+
                    (Row(z-2)+Row(z+2)-2*row)*.085f;
                // Let each shoreline drift independently inside the dry/wet
                // cell boundary, retaining exact landings along a straight span.
                bool straight=Row(z-1).x==row.x && Row(z+1).x==row.x &&
                    Row(z-1).y==row.y && Row(z+1).y==row.y;
                if(straight) return row;
                float bend=.065f*Sin(.66f*z+.3f);
                return row+new Vector3(Clamp(offset.x+bend,-.36f,.36f),
                    Clamp(offset.y+bend-.05f*Sin(.91f*z),-.36f,.36f),0);
            }
            // Flat tangents at extrema prevent the bank swinging across a dry tile.
            float Slope(float a,float b) => a*b>0 ? Sign(a)*Min(Abs(a),Abs(b)) : 0;
            Vector3 Handle(int z)
            {
                var a=Section(z)-Section(z-1);
                var b=Section(z+1)-Section(z);
                return new Vector3(Slope(a.x,b.x),Slope(a.y,b.y),1)/3;
            }
            for(int i=0;i<Town.Width;i++)
            {
                int z=i-Town.Width/2;
                var a=Section(z);
                var b=Section(z+1);
                var curve=new BezierCurve(a,a+Handle(z),b-Handle(z+1),b);
                for(int j=0;j<=BankSteps;j++)
                {
                    var p=CurveUtility.EvaluatePosition(curve,j/(float)BankSteps);
                    int left=RoundToInt((p.x+512)*64), right=RoundToInt((p.y+512)*64);
                    bankLimits[i*BankSteps+j]=new Vector2(left/64f-512,right/64f-512);
                    pixels[i*BankSteps+j]=new Color32((byte)(left>>8),(byte)left,(byte)(right>>8),(byte)right);
                }
            }
            return CurveTexture(BankSamples,1,pixels);
        }

        // One small distance field per four-bit RoadEdges mask. Each tile owns
        // both boundary samples so filtering cannot borrow an unrelated exit.
        const int PathSteps=16, PathSize=PathSteps+1;
        Texture2D Footpaths()
        {
            var pixels=new Color32[16*PathSize*PathSize];
            var exits=new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down};
            for(int edges=0;edges<16;edges++)
            {
                var points=new System.Collections.Generic.List<Vector3>();
                for(int bit=0;bit<4;bit++)
                    if((edges&(1<<bit))!=0) points.Add(exits[bit]*.5f);
                var lines=new System.Collections.Generic.List<(Vector3 start,Vector3 delta)>();
                if(points.Count==2)
                {
                    var a=points[0];
                    var b=points[1];
                    var turn=new BezierCurve(a,a*.32f,b*.32f,b);
                    for(int j=1;j<=8;j++)
                    {
                        Vector3 next=CurveUtility.EvaluatePosition(turn,j/8f);
                        lines.Add((a,next-a));
                        a=next;
                    }
                }
                else foreach(var end in points) lines.Add((Vector3.zero,end));

                for(int y=0;y<PathSize;y++)
                    for(int x=0;x<PathSize;x++)
                    {
                        var p=new Vector3(x/(float)PathSteps-.5f,y/(float)PathSteps-.5f,0);
                        float distance=1;
                        foreach(var (start,delta) in lines)
                        {
                            var v=p-start;
                            distance=Min(distance,(v-delta*Clamp01(Vector3.Dot(v,delta)/delta.sqrMagnitude)).magnitude);
                        }
                        pixels[(edges*PathSize+y)*PathSize+x]=new Color32((byte)RoundToInt(distance*255),0,0,255);
                    }
            }
            return CurveTexture(PathSize,16*PathSize,pixels);
        }

#if VALLEY_PROOF
        void CheckBanks()
        {
            var banks=(Texture2D)terrain.GetTexture("_Banks");
            for(int z=-town.MapRadius;z<=town.MapMaxCoord;z++)
            {
                Color32 p=banks.GetPixel((z+Town.Width/2)*BankSteps,0);
                float left=(p.r*256+p.g)/64f-512, right=(p.b*256+p.a)/64f-512;
                int x=town.RiverX(z),w=town.HalfWidth(z);
                float tolerance=town.Bridges.Contains(z) ? 0 : .365f;
                if(Abs(left-(x-w-.5f))>tolerance || Abs(right-(x+w+.5f))>tolerance ||
                    town.Inside(x,z)!=town.Bridges.Contains(z))
                    throw new System.Exception("Bank alignment at "+z);
            }
        }

        public void CheckSplines()
        {
            CheckBanks();
            var tiles=(Texture2D)terrain.GetTexture("_Footpaths");
            var directions=new[]{Vector2Int.right,Vector2Int.left,Vector2Int.up,Vector2Int.down};
            for(int edges=0;edges<16;edges++)
            {
                const int mid=PathSteps/2;
                float Distance(int x,int y) => tiles.GetPixel(x+mid,y+mid+edges*PathSize).r;
                if((Distance(0,0)<.26f)!=(edges!=0)) throw new System.Exception("Road centre");
                for(int bit=0;bit<4;bit++)
                {
                    var d=directions[bit];
                    bool connected=(edges&(1<<bit))!=0;
                    for(int i=-mid;i<=mid;i++)
                    {
                        float distance=Distance(d.x*mid+d.y*i,d.y*mid+d.x*i);
                        if(connected ? i==0 && distance>.01f : distance<.35f)
                            throw new System.Exception("Road exit "+edges+"/"+bit);
                    }
                }
            }
            var map=paths.GetPixels32();
            for(int i=0;i<map.Length;i++)
            {
                int x=i%MapSide-MapSide/2,z=i/MapSide-MapSide/2;
                if(map[i].g!=town.RoadEdges(x,z) || map[i].g!=0 && !town.CanRoad(x,z))
                    throw new System.Exception("Road clearance "+x+","+z);
            }
        }
#endif

        Texture2D CurveTexture(int width,int height,Color32[] pixels)
        {
            var texture=Keep(new Texture2D(width,height,TextureFormat.RGBA32,false,true)
                {wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear});
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }
    }
}
