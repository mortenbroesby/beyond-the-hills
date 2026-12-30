using System;
using System.Collections.Generic;
using static System.MathF;

namespace Hills
{
    // Segments are ordered from outlet to sources. A feeder starts at an
    // existing node, so a bend can cross any scanline any number of times.
    public sealed class RiverNetwork
    {
        public readonly struct Point
        {
            public readonly float X,Z,Radius;
            public Point(float x,float z,float radius) { X=x; Z=z; Radius=radius; }
        }

        public readonly struct Reach
        {
            public readonly Point Tip;
            public readonly int Drain;
            public readonly float Length,Area;
            public Reach(Point tip,int drain,Point foot)
            {
                Tip=tip;
                Drain=drain;
                float x=tip.X-foot.X,z=tip.Z-foot.Z;
                Length=Sqrt(x*x+z*z);
                Area=Length*(tip.Radius+foot.Radius);
            }
        }

        public struct Sample
        {
            public float Bank,Across,DirX,DirZ,Blend;
            public int Segment;
            public bool Lake;
        }

        readonly List<Reach> reaches=new();
        public Reach this[int i] => reaches[i];
        public int Count => reaches.Count;
        public int Junction { get; private set; }=-1;
        public int West { get; private set; }=int.MaxValue;
        public int East { get; private set; }=int.MinValue;
        // A fork can stretch the river bounds across the entire eastern
        // valley, but only rows crossed by the feeder need that wider search.
        internal int TrunkEast { get; private set; }
        int feederSouth=int.MaxValue,feederNorth=int.MinValue;
        internal int SurveyEast(int z) => z>=feederSouth && z<=feederNorth ? East : TrunkEast;
        public int Head { get; private set; }
        // Bucket only the neighbourhood of the channel. The rest of the map
        // does not need to examine any splines, including on the web player.
        readonly Dictionary<(int,int),List<int>> nearby=new();
        static int Bucket(float x) => (int)Floor(x*.25f);

        int Add(int parent,Point p)
        {
            int index=Count;
            Point q=parent<0 ? new Point(p.X,p.Z-1,p.Radius) : reaches[parent].Tip;
            var edge=new Reach(p,parent,q);
            reaches.Add(edge);
            West=Math.Min(West,(int)Floor(p.X-p.Radius));
            East=Math.Max(East,(int)Ceiling(p.X+p.Radius));
            if(parent<0) return index;
            float margin=Max(q.Radius,p.Radius)+2;
            if(Head>0) // Adding a feeder after the trunk.
            {
                feederSouth=Math.Min(feederSouth,(int)Floor(Min(p.Z,q.Z)-margin));
                feederNorth=Math.Max(feederNorth,(int)Ceiling(Max(p.Z,q.Z)+margin));
            }
            for(int j=Bucket(Min(p.Z,q.Z)-margin);j<=Bucket(Max(p.Z,q.Z)+margin);j++)
            for(int i=Bucket(Min(p.X,q.X)-margin);i<=Bucket(Max(p.X,q.X)+margin);i++)
            {
                if(!nearby.TryGetValue((i,j),out var bin)) nearby[(i,j)]=bin=new List<int>();
                bin.Add(index);
            }
            return index;
        }

        // Cubic centreline in two dimensions. Width eases independently of
        // heading so a bank keeps its thickness through a transverse bend.
        int Draw(int parent,List<Point> points,int join=-1)
        {
            if(parent<0) parent=Add(-1,points[0]);
            for(int i=1;i<points.Count;i++)
            {
                Point a=points[Math.Max(0,i-2)],b=points[i-1],c=points[i],d=points[Math.Min(points.Count-1,i+1)];
                float dx=c.X-b.X,dz=c.Z-b.Z;
                int steps=(int)Ceiling(Sqrt(dx*dx+dz*dz)*1.5f);
                for(int k=1;k<=steps;k++)
                {
                    float t=(float)k/steps,h=t*t*(3-2*t);
                    float Axis(float v0,float v1,float v2,float v3) =>
                        v1+(v2-v1)*h+.5f*t*(1-t)*((1-t)*(v2-v0)-t*(v3-v1));
                    parent=Add(parent,new Point(Axis(a.X,b.X,c.X,d.X),Axis(a.Z,b.Z,c.Z,d.Z),
                        b.Radius+(c.Radius-b.Radius)*h));
                }
                if(i==join) Junction=parent;
            }
            return parent;
        }

        internal RiverNetwork(ValleyDefinition map,bool village)
        {
            if(!village)
            {
                // Challenge maps have authored crossing widths and shorelines.
                // Keep those landmarks while sharing the new bed and hydraulics.
                int last=-1;
                for(int z=-map.Extent-1;z<=map.Extent;z++)
                {
                    int d=z-map.CrossingZ;
                    int u=Math.Sign(d)*Math.Max(0,Math.Abs(d)-map.Straight);
                    int w=u==0 ? 0 : Math.Min(Math.Abs(u),1+(int)(1.1+Math.Sin(u*.093)));
                    last=Add(last,new Point(map.CrossingX+map.Bend(u),z,w+.5f));
                }
                Head=last;
                TrunkEast=East;
                return;
            }

            var path=new List<Point>();
            Point Distant(int z) => new(9+9*Sin(z*.062f)+4*Sin(z*.131f),z,2.3f+.28f*Cos(.112f*z));
            for(int z=-map.Extent-28;z<-32;z+=12) path.Add(Distant(z));
            path.AddRange(new Point[]{
                new(2,-30,2.4f), new(10,-23,2.37f), new(10.5f,-18,2.24f),
                new(10,-15,2.15f), new(10,-11,2.27f), new(10,-7,2.11f),
                new(10.04f,-6,2.09f), new(10.31f,-4,2.08f), new(10.82f,0,2.14f),
                new(11.29f,3,2.16f), new(12,5.5f,2.31f), new(12,8,2.37f)
            });
            int join=path.Count-1;
            path.AddRange(new Point[]{
                new(9.8f,13,2.05f), new(9.5f,18,2.14f), new(13,24,2.04f),
                new(18,28,2.1f), new(18,34,2.45f)
            });
            for(int z=44;z<map.Extent+37;z+=12) path.Add(Distant(z));
            Head=Draw(-1,path,join);
            TrunkEast=East;
            // The eastern catchment sweeps around Iron tor. Continue past
            // the playable boundary so the visible reach never ends in a cap.
            var east=new List<Point>{
                reaches[Junction].Tip,new(16,12,1.32f),new(22,17.4f,1.53f),
                new(29,19,1.75f),new(36,15,1.46f),new(43,9,1.26f),
                new(50,11,1.68f),new(58,21,1.28f),new(68,23,1.64f)
            };
            for(int x=80;x<map.Extent+42;x+=12)
                east.Add(new Point(x,19+8*Sin(x*.081f)+5*Cos(x*.12f),1.5f+.24f*Sin(.17f*x)));
            Draw(Junction,east);
        }

        // A broad, lobed forest lake and a glacial trough west of the pasture.
        // Margins are in tiles, negative under water. The same contours feed
        // the route survey and sub-tile mesh without creating hydraulic nodes.
        static float LakeBank(float x,float z)
        {
            if(x< -80 || x> -29 || z< -79 || z>51 || (z> -26 && z<8)) return 3;
            float Oval(float u,float v,float a,float b) =>
                (Sqrt(u*u/(a*a)+v*v/(b*b))-1)*Min(a,b);
            float margin;
            if(z>0)
            {
                float u=x+54,v=z-29;
                margin=Min(Oval(u+.34f*v,v,12,8),Oval(u-8,v-6,7,5));
                margin=Min(margin,Oval(u+10,v+4,6,6));
                margin=Min(margin,Oval(u+5,v-7,5,6));
                // Leave a wooded neck to the mainland between the two coves.
                margin=Max(margin,-Oval(u+4+.26f*v,v+8,3.2f,7.6f));
            }
            else
            {
                float v=z+52;
                float u=x+49-.48f*v-1.6f*Sin(.33f*v);
                margin=Min(Oval(u,v+6,5.1f,13),Oval(u,v-10,3.8f,9));
            }
            return margin+.48f*Sin(.79f*x+.31f*z)+.27f*Cos(1.23f*z-.25f*x);
        }

        public Sample At(float x,float z,bool trunkOnly=false)
        {
            var best=new Sample { Bank=3,Segment=1 };
            if(!trunkOnly && Junction>=0 && x<West-3)
            {
                float bank=LakeBank(x,z);
                return bank<3 ? new Sample { Lake=true, Bank=bank } : best;
            }
            if(!nearby.TryGetValue((Bucket(x),Bucket(z)),out var bin)) return best;
            foreach(int id in bin)
            {
                if(trunkOnly && id>Head) continue;
                var edge=reaches[id];
                var foot=reaches[edge.Drain];
                var p=foot.Tip;
                float dx=edge.Tip.X-p.X,dz=edge.Tip.Z-p.Z,u=x-p.X,v=z-p.Z;
                float t=Math.Clamp((dx*u+dz*v)/(edge.Length*edge.Length),0,1);
                float radius=p.Radius+(edge.Tip.Radius-p.Radius)*t;
                float a=u-t*dx,b=v-t*dz;
                float margin=Sqrt(a*a+b*b)-radius;
                if(margin>=best.Bank) continue;
                best=new Sample { Segment=id,Blend=t,Bank=margin,
                    Across=(dz*u-dx*v)/(edge.Length*radius),
                    DirX=dx/edge.Length,DirZ=dz/edge.Length };
            }
            return best;
        }
    }

    // Explicit volume routing. Transfers read the prior tick, then the
    // receiving reaches collect every upstream contribution exactly once.
    public sealed class RiverCurrent
    {
        public const float Interval=.1f,Rest=.42f,Bed=.72f;
        readonly RiverNetwork network;
        readonly double[] water,change;
        public double Stored { get; private set; }
        public RiverCurrent(RiverNetwork course)
        {
            network=course;
            water=new double[course.Count];
            change=new double[course.Count];
            for(int i=0;i<water.Length;i++)
                Stored+=water[i]=course[i].Area*Rest;
        }
        public float Depth(int i) => (float)(water[i]/network[i].Area);
        public float Speed(int i) => (float)(Flux(i)*network[i].Length/Math.Max(.00001,water[i]));
        double Flux(int i)
        {
            double head=Depth(i)/Rest;
            double capacity=i>network.Head ? .13 : i<=network.Junction ? .44 : .31;
            return Math.Min(water[i]/Interval,capacity*head*Math.Sqrt(head));
        }
        public double Step(double upstream,double spring)
        {
            if(!(upstream>=0 && upstream<=.43)) throw new ArgumentOutOfRangeException(nameof(upstream));
            if(!(spring>=0 && spring<=.2) || (network.Junction<0 && spring!=0))
                throw new ArgumentOutOfRangeException(nameof(spring));
            Array.Clear(change,0,change.Length);
            change[network.Head]+=upstream*Interval;
            change[network.Count-1]+=spring*Interval;
            double drained=0;
            for(int i=0;i<water.Length;i++)
            {
                double transfer=Flux(i)*Interval;
                change[i]-=transfer;
                int to=network[i].Drain;
                if(to>=0) change[to]+=transfer;
                else drained=transfer;
            }
            Stored=0;
            for(int i=0;i<water.Length;i++) Stored+=water[i]+=change[i];
            return drained;
        }
    }
}
