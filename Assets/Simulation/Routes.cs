using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        const int GridRadius = ValleyTerrain.Radius;
        public const int Width = ValleyTerrain.Width, Cells = ValleyTerrain.Cells;
        // Shared memory of the valley. Only arrival, never issuing a route or
        // moving the camera, uncovers ground. Include water in the sight radius.
        public const int SightWords=(Cells+31)/32, RoadWords=(Cells+7)/8;
        public int[] Discovered = new int[SightWords];
        public int DiscoveryRevision;
        bool InBounds(int x,int z)
        {
            int radius=MapRadius;
            return x>=-radius && x<radius && z>=-radius && z<radius;
        }
        public bool Known(int x,int z) => InBounds(x,z) && (Discovered[Cell(x,z)>>5] & (1<<(Cell(x,z)&31)))!=0;

        // Seed the signed distance field and return the explored rectangle.
        // Clip once per window so the fixed grid stride cannot wrap across edges.
        public (int left,int bottom,int right,int top) SampleDiscovery(
            int centreX,int centreZ,int side,float horizon,float[] samples)
        {
            Array.Fill(samples,-horizon);
            int x0=centreX-side/2,z0=centreZ-side/2,radius=MapRadius;
            int first=Math.Max(0,-radius-x0),end=Math.Min(side,radius-x0);
            int left=side,bottom=side,right=-1,top=-1;
            for(int j=Math.Max(0,-radius-z0);j<Math.Min(side,radius-z0);j++)
            {
                int row=Cell(x0,z0+j);
                for(int i=first;i<end;i++)
                {
                    int cell=row+i,word=Discovered[cell>>5];
                    if(word==0) { i+=31-(cell&31); continue; }
                    if((word & (1<<(cell&31)))==0) continue;
                    samples[j*side+i]=horizon;
                    left=Math.Min(left,i);
                    right=Math.Max(right,i);
                    bottom=Math.Min(bottom,j);
                    top=j;
                }
            }
            return (left,bottom,right,top);
        }

        public int ScoutRange(Worker w) =>
            Controlled<0 || Workers[Controlled]!=w ? 7 :
            (w.Adventurer && HasCompass ? 12 : w.Gear==Gear.Lantern ? 10 : 7) +
            (w.Adventurer && Direction==Pathway.Exploration ? 3 : 0);

        void Reveal(int x,int z,int range)
        {
            bool changed=false;
            for(int j=Math.Max(-MapRadius,z-range);j<=Math.Min(MapMaxCoord,z+range);j++)
                for(int i=Math.Max(-MapRadius,x-range);i<=Math.Min(MapMaxCoord,x+range);i++)
                {
                    if((i-x)*(i-x)+(j-z)*(j-z)>range*range) continue;
                    int cell=Cell(i,j);
                    if(Known(i,j)) continue;
                    Discovered[cell>>5]|=1<<(cell&31);
                    changed=true;
                }
            if(changed) DiscoveryRevision++;
        }

        // Four reciprocal cardinal bits. Foot traffic never creates pavement.
        public int[] Roads = new int[RoadWords];
        static int EdgesAt(int[] words,int i) => (words[i>>3]>>((i&7)*4))&15;
        static void Connect(int[] words,int i,int bit) => words[i>>3]|=1<<((i&7)*4+bit);
        public int MapRevision;

        public bool Inside(int x, int z) => InBounds(x,z) && (!Water(x,z) || (Bridges.Contains(z) && Math.Abs(x-RiverX(z))<=HalfWidth(z)));
        static int Cell(int x, int z) => x+GridRadius+(z+GridRadius)*Width;
        static int CellX(int cell) => cell % Width - GridRadius;
        static int CellZ(int cell) => cell / Width - GridRadius;
        public int RoadEdges(int x,int z) => Inside(x,z) ? EdgesAt(Roads,Cell(x,z)) : 0;
        public bool Road(int x,int z) => RoadEdges(x,z)!=0;

        // BuildRoad publishes a new array only after validating the whole plan.
        // Compare packed words so a view can update its mask without probing
        // water and bridge access for every empty cell in the valley.
        public IEnumerable<(int x,int z,int edges)> RoadChanges(int[] previous)
        {
            for(int word=0;word<RoadWords;word++)
            {
                int changed=Roads[word]^(previous==null ? 0 : previous[word]);
                if(changed==0) continue;
                for(int bit=0;bit<8;bit++)
                {
                    if((changed & (15<<(4*bit)))==0) continue;
                    int cell=word*8+bit;
                    yield return (CellX(cell),CellZ(cell),EdgesAt(Roads,cell));
                }
            }
        }

        public bool ValidRoads() => ValidRoads(Roads);

        // Union each undirected edge once. Joining points already in the same
        // tree would create two routes, even midway through a longer order.
        bool ValidRoads(int[] roads)
        {
            if(roads?.Length!=RoadWords || (roads[RoadWords-1]>>16)!=0) return false;
            var parent=new Dictionary<int,int>();
            int Root(int node)
            {
                while(parent.TryGetValue(node,out int next))
                {
                    if(parent.TryGetValue(next,out int grand)) parent[node]=grand;
                    node=next;
                }
                return node;
            }
            for(int i=0;i<Cells;i++)
            {
                if(roads[i>>3]==0) { i|=7; continue; }
                int edges=EdgesAt(roads,i);
                if(edges==0) continue;
                if(!Inside(CellX(i),CellZ(i)) || Bank(CellX(i),CellZ(i)) || !Known(CellX(i),CellZ(i))) return false;
                if(OpenMeadow)
                {
                    var step=StepArea(CellX(i),CellZ(i));
                    if(Body(InnX,InnZ).Overlaps(step) || Body(MillX,MillZ).Overlaps(step) || PartApproach(step))
                        return false;
                }
                for(int bit=0;bit<4;bit++)
                {
                    if((edges&(1<<bit))==0) continue;
                    int next=i+Directions[bit];
                    if(next<0 || next>=Cells || Math.Abs(CellX(next)-CellX(i))>1 ||
                        (EdgesAt(roads,next)&(1<<(bit^1)))==0) return false;
                    if(next<i) continue;
                    int a=Root(i), b=Root(next);
                    if(a==b) return false;
                    parent[b]=a;
                }
            }
            return true;
        }

        // Fir occupancy affects paving but does not change walking routes.
        int forestryRevision;
        (int map,int discovery,int forestry) RoadRevision => (MapRevision,DiscoveryRevision,forestryRevision);

        public sealed class RoadPlan
        {
            readonly (int map,int discovery,int forestry) revision;
            internal RoadPlan(Town town) => revision=town.RoadRevision;
            public bool IsCurrent(Town town) => revision==town.RoadRevision;

            public readonly List<(int X,int Z)> Cells = new List<(int,int)>();
            public string Issue;
            public float TripSeconds;
        }

        RoadPlan TraceRoad(int x,int z,int endX,int endZ,bool alternate,out int[] proposed)
        {
            var plan=new RoadPlan(this);
            proposed=null;
            if(!InBounds(x,z) || !InBounds(endX,endZ))
            {
                plan.Issue="Choose points inside the valley";
                return plan;
            }
            proposed=(int[])Roads.Clone();
            // Trace through failures so the entire proposed bend remains visible.
            while(true)
            {
                plan.Cells.Add((x,z));
                if(!CanRoad(x,z))
                    plan.Issue ??= !Known(x,z) ? "Explore the route first" :
                        Bank(x,z) ? "Cross the river at the bridge" : "Avoid buildings, trees and plots";
                if(x==endX && z==endZ) break;
                int from=Cell(x,z);
                if(x!=endX && (!alternate || z==endZ)) x+=Math.Sign(endX-x);
                else z+=Math.Sign(endZ-z);
                int to=Cell(x,z);
                int bit=Array.IndexOf(Directions,to-from);
                if((EdgesAt(Roads,from)&(1<<bit))!=0) plan.Issue ??= "Road overlaps an existing stretch";
                Connect(proposed,from,bit);
                Connect(proposed,to,bit^1);
            }
            if(plan.Cells.Count==1) plan.Issue="Choose a different endpoint";
            if(plan.Issue==null && !ValidRoads(proposed)) plan.Issue="Already connected by road";
            return plan;
        }

        public RoadPlan PlanRoad(int x1,int z1,int x2,int z2,bool alternate=false)
        {
            var plan=TraceRoad(x1,z1,x2,z2,alternate,out _);
            if(plan.Issue==null) plan.TripSeconds=TravelTime(x1,z1,x2,z2);
            return plan;
        }

        public bool BuildRoad(int x1,int z1,int x2,int z2,bool alternate=false)
        {
            var plan=TraceRoad(x1,z1,x2,z2,alternate,out var proposed);
            if(plan.Issue!=null) return false;
            Roads=proposed;
            MapRevision++;
            return true;
        }

        // Integer costs keep ties deterministic. Block the river except at its bridge.
        // Each pair shares a trail axis. The upper four bits project to
        // horizontal and vertical screen travel. Roads still follow grid edges.
        static readonly int[] Directions = { 1,-1,Width,-Width, Width+1,-Width-1, Width-1,1-Width };
        const int WalkTicks=9;
        const float RunTicks=5/1.1f;
        public const float WalkInput=RunTicks/WalkTicks;
        const float SteeringSeconds=.06f;
        public const float WalkingTilesPerSecond=1/(WalkTicks*SteeringSeconds);

        public bool RunningPace(Worker w) => w.Adventurer && GuidingHero && !Independent && Depth==0 &&
            w.Task is Work.Manual or Work.Fishing &&
            !(HasTarget && Tool==PlotKind.Walk && (TargetGX==Fine(InnX) && TargetGZ==Fine(InnZ+1) ||
                PassOpen && WalkingTogether()));

        static int CardinalCost(bool stroll) => stroll ? 15 : WalkTicks;
        static int Cost(ValleyTerrain land,int from,int to,bool stroll,Worker runner=null,bool running=false)
        {
            int run=Math.Abs(to-from);
            bool diagonal=run==Width+1 || run==Width-1;
            int flat=diagonal ? (stroll ? 21 : 13) : CardinalCost(stroll);
            if(runner!=null)
            {
                // Round cumulative travel time to the nearest tick, including mixed
                // routes. Each 11 old ticks now costs 10.
                int units=(diagonal ? 70 : 50)+(runner.Cursor==0 ? 5 : runner.RunRemainder);
                flat=units/11;
                runner.RunRemainder=units%11;
            }
            return runner!=null || running ? flat : flat+land.Climb(from,to);
        }
        // Queries on a thread are serial. Keep search memory out of saves.
        [ThreadStatic] static RouteSearch navigation;

        int Route(int start, int end, List<int> path, bool stroll=false,bool running=false) =>
            (navigation ??= new RouteSearch()).Find(this, start, end, path, stroll,running:running);

        public float TravelTime(int x1, int z1, int x2, int z2)
        {
            if (!Inside(x1, z1) || !Inside(x2, z2)) return -1;
            int cost = Route(Cell(x1, z1), Cell(x2, z2), null);
            return cost < 0 ? -1 : cost / 20f;
        }

        // The stick supplies a velocity for this tick only. Sweep each axis
        // separately so a diagonal push can slide along a wall or riverbank.
        void WalkFree(Worker w,float dx,float dz)
        {
            // Direct steering keeps the old 60 ms stride even on a slower valley clock.
            // Test walls and discoveries at least as often per tile as before.
            float scale=RunningPace(w) ? SimulationClock.TickSeconds/SteeringSeconds : 1;
            int parts=(int)MathF.Ceiling(scale);
            for(int i=0;i<parts;i++) Sweep(w,dx,dz,scale/parts);
        }

        void Sweep(Worker w,float dx,float dz,float fraction)
        {
            int x=Parent(Fine(w.X)), z=Parent(Fine(w.Z));
            float length=MathF.Sqrt(dx*dx+dz*dz);
            float ticks=RunningPace(w) ? RunTicks : WalkTicks+Land.Climb(x,z,x+(int)MathF.Round(dx/length),z+(int)MathF.Round(dz/length));
            float divisor=ticks*Math.Max(1,length)/fraction;
            float nextX=w.X+dx/divisor, nextZ=w.Z+dz/divisor;
            // Slide along the outside of a wall before crossing a cell boundary.
            void Slide(GridFootprint body)
            {
                if(body.CrowdsWall(nextX,w.Z)) nextX=w.X;
                if(body.CrowdsWall(nextX,nextZ)) nextZ=w.Z;
            }
            for(int n=0;n<SolidCount;n++) Slide(SolidArea(n));
            Slide(Body(PostX,PostZ));
            for(int i=0;i<LeadCount;i++) Slide(Lead(i).Body);
            int a=Parent(Fine(nextX)), b=Parent(Fine(nextZ));
            bool Open(int i,int j) => Inside(i,j) && !SiteIn(StepArea(i,j),false);
            if(a!=x && !Open(a,z)) { a=x; nextX=w.X; }
            if(b!=z && (!Open(x,b) || !Open(a,b))) { b=z; nextZ=w.Z; }
            if(x!=a || z!=b)
            {
                Reveal(a,b,ScoutRange(w));
                Walked=true;
            }
            w.X=nextX;
            w.Z=nextZ;
        }

        public bool Walked;

        bool Walk(Worker w, int x, int z)
        {
            // Only visits within the settlement use the slower local stroll.
            bool stroll = w.Task==Work.Visit && w.SiteIndex!=-1 || w.Task==Work.StrollHome && !w.ReturningFromInn;
            if (w.Steps == 0)
            {
                if (w.X == x && w.Z == z) return true;
                // Rejoin a route from the precise point where the stick stopped.
                int cx=Parent(Fine(w.X)), cz=Parent(Fine(w.Z));
                if(w.X!=cx || w.Z!=cz)
                {
                    float dx=cx-w.X, dz=cz-w.Z;
                    float ticks=Math.Max(1,MathF.Ceiling(MathF.Sqrt(dx*dx+dz*dz)*(RunningPace(w) ? RunTicks : WalkTicks)));
                    w.X+=dx/ticks;
                    w.Z+=dz/ticks;
                    w.Revision=-1;
                    return w.X==x && w.Z==z;
                }
                if (w.Revision != MapRevision || w.Cursor >= w.Path.Count)
                {
                    w.Cursor = 0;
                    w.Revision = MapRevision;
                    if (Route(Cell(cx,cz), Cell(x,z), w.Path,stroll,RunningPace(w)) < 0) return false;
                }
                int from=Cell(cx,cz);
                w.Steps = Cost(Land,from,w.Path[w.Cursor],stroll,RunningPace(w) ? w : null);
            }
            int next = w.Path[w.Cursor];
            w.X += (CellX(next) - w.X) / w.Steps;
            w.Z += (CellZ(next) - w.Z) / w.Steps;
            if (--w.Steps > 0) return false;
            w.X = CellX(next);
            w.Z = CellZ(next);
            Reveal(CellX(next),CellZ(next),ScoutRange(w));
            if(w.Task==Work.Manual && Tool==PlotKind.Walk) Walked=true;
            w.Cursor++;
            return w.X == x && w.Z == z;
        }
    }
}
