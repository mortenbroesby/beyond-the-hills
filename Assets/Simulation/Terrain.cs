using static System.Math;

namespace Hills
{
    public enum Relief { Plain, Terraces, Highland }

    public sealed partial class ValleyDefinition
    {
        public static int Count => catalog.Length;
        public static ValleyDefinition For(Valley map) => catalog[(int)map];

        internal int Extent => this==For(Valley.Meadow) ? ValleyTerrain.Radius : ValleyTerrain.StandardRadius;
        public readonly Relief Shape;
        public readonly string Name, Benefit, Cost;
        public readonly int? Coast;
        public readonly int CrossingX, CrossingZ, Straight, Spacing, Logs, Stone;
        readonly System.Lazy<ValleyTerrain> terrain;
        internal ValleyTerrain Terrain => terrain.Value;
        readonly double amplitude, frequency, ripple, rippleFrequency;

        ValleyDefinition(Relief shape, string name, string benefit, string cost, int? coast,
            int x, int z, int straight, double amplitude, double frequency, double ripple,
            double rippleFrequency, int spacing, int logs, int stone)
        {
            terrain=new System.Lazy<ValleyTerrain>(() => new ValleyTerrain(this));
            Shape=shape;
            Name=name;
            Benefit=benefit;
            Cost=cost;
            Coast=coast;
            CrossingX=x;
            CrossingZ=z;
            Straight=straight;
            this.amplitude=amplitude;
            this.frequency=frequency;
            this.ripple=ripple;
            this.rippleFrequency=rippleFrequency;
            Spacing=spacing;
            Logs=logs;
            Stone=stone;
        }

        public int Bend(int u) => (int)Round(amplitude*Sin(u*frequency)+ripple*Sin(u*rippleFrequency));
    }

    // Bridges, roads and discovery belong to the settlement. Only this ground is shared.
    internal sealed class ValleyTerrain
    {
        // The route and terrain buffers use the same stride even on the smaller maps.
        internal const int Radius = 385, StandardRadius = 345, Width = 2*Radius, Cells = Width*Width;
        readonly int first,last;

        internal static readonly System.Lazy<ValleyTerrain> Journey =
            new(() => new ValleyTerrain(ValleyDefinition.For(Valley.Meadow), true));

        // Distance from the edge of the west-bank pasture, shared with the woodland blend.
        internal static double PastureEdge(int x,int z) => Sqrt((x+17)*(x+17)+1.5*z*z)-21;
        readonly int[] coast=new int[Width], stream=new int[Width], widths=new int[Width];
        byte[] heights=new byte[Cells];

        // River geometry never changes. Only the trial's elevations are writable.
        internal ValleyTerrain CopyHeights()
        {
            var copy=(ValleyTerrain)MemberwiseClone();
            copy.heights=(byte[])heights.Clone();
            return copy;
        }

        internal void SetRise(int x,int z,int height) => heights[Row(x)+Row(z)*Width]=(byte)height;

        int Row(int n) => Max(first,Min(last,n+Radius));
        public int RiverX(int z) => stream[Row(z)];
        public int HalfWidth(int z) => widths[Row(z)];
        public int ShoreZ(int x) => coast[Row(x)]+1;
        public int SeaDistance(int x,int z) => z-coast[Row(x)];
        public bool Water(int x,int z) => SeaDistance(x,z)<=0 || RiverDistance(x,z)==0;
        public int Rise(int x,int z) => heights[Row(x)+Row(z)*Width];

        public bool LevelYard(int x,int z,GridFootprint yard)
        {
            int level=Rise(x,z);
            for(int j=Town.Parent(yard.GZ);j<=Town.Parent(yard.MaxGZ);j++)
                for(int i=Town.Parent(yard.GX);i<=Town.Parent(yard.MaxGX);i++)
                    if(Rise(i,j)!=level) return false;
            return true;
        }

        public int Climb(int x,int z,int nextX,int nextZ) =>
            Max(0,Rise(nextX,nextZ)-Rise(x,z))*5;

        // The route grid and terrain share a row stride. Both cells are already in bounds.
        internal int Climb(int from,int to) => Max(0,heights[to]-heights[from])*5;

        public readonly RiverNetwork Rivers;
        readonly byte[] distance=new byte[Cells];
        // Flood the dry north-east bank once. After a fork, a bridge to
        // one bank cannot grant access to the land across the other river.
        readonly bool[] upper;
        public bool Upper(int x,int z) => upper!=null && upper[Row(z)*Width+Row(x)];
        bool[] UpperBank()
        {
            var cells=new bool[Cells];
            var pending=new System.Collections.Generic.Queue<int>();
            void Visit(int cell)
            {
                if(distance[cell]==0 || cells[cell]) return;
                cells[cell]=true;
                pending.Enqueue(cell);
            }
            Visit(Cells-1);
            while(pending.Count>0)
            {
                int k=pending.Dequeue();
                if(k%Width!=0) Visit(k-1);
                if(k%Width!=Width-1) Visit(k+1);
                if(k>=Width) Visit(k-Width);
                if(k<Cells-Width) Visit(k+Width);
            }
            return cells;
        }
        readonly bool[] centred=new bool[Width];
        public int RiverDistance(int x,int z) => distance[Row(z)*Width+Row(x)];
        public bool Symmetric(int z) => centred[Row(z)];

        // The channel is a 2D mask. The main crossing index is derived from
        // it solely for the east-west bridge, mill and route heuristics.
        void Survey(bool village,int extent)
        {
            for(int j=first;j<=last;j++)
            {
                int z=j-Radius,west=int.MaxValue,east=int.MinValue;
                int start=j*Width+Radius;
                if(village)
                {
                    for(int x=Rivers.West;x<=Rivers.TrunkEast;x++)
                    {
                        if(Rivers.At(x,z,true).Bank>0) continue;
                        west=Min(west,x);
                        east=Max(east,x);
                    }
                    if(west>east) throw new System.InvalidOperationException("Broken river at "+z);
                }
                else
                {
                    var anchor=Rivers[z+extent+1].Tip;
                    west=(int)Ceiling(anchor.X-anchor.Radius);
                    east=(int)Floor(anchor.X+anchor.Radius);
                }
                stream[j]=(west+east)/2;
                widths[j]=(east-west)/2;
                centred[j]=(east-west)%2==0;
                int surveyEast=Rivers.SurveyEast(z);
                for(int i=first;i<=last;i++)
                {
                    int x=i-Radius;
                    bool wet=x>=west && x<=east;
                    if(village && !wet && x<=surveyEast)
                        wet=Rivers.At(x,z).Bank<=0;
                    int k=start+x;
                    distance[k]=wet ? (byte)0 : (byte)Min(255,1+Min(i>first ? distance[k-1] : 255,
                        village && j>first ? distance[k-Width] : 255));
                }
            }
            for(int j=last;j>=first;j--)
            for(int i=last;i>=first;i--)
            {
                int k=j*Width+i;
                int next=Min(i<last ? distance[k+1] : 255,village && j<last ? distance[k+Width] : 255);
                distance[k]=(byte)Min(distance[k],1+next);
            }
        }

        // Two sweeps propagate low points from water and cap cardinal grades.
        internal ValleyTerrain(ValleyDefinition t, bool journey=false)
        {
            Rivers=new RiverNetwork(t,journey);
            first=Radius-t.Extent;
            last=Radius+t.Extent-1;
            Survey(journey,t.Extent);
            if(journey) upper=UpperBank();
            bool pine=t.Shape==Relief.Terraces, crown=t.Shape==Relief.Highland;
            int floor=crown ? 6 : 4, ridgeScale=crown ? 20 : pine ? 14 : 9;
            for(int i=first;i<=last;i++)
            {
                int x=i-Radius;
                coast[i]=t.Coast.HasValue ? t.Coast.Value+(int)Round(4*Sin(x*.12)+2*Sin(x*.23)) : -2*t.Extent;
            }
            for(int j=first;j<=last;j++)
            {
                int z=j-Radius;
                double bend=Sin(z*.061);
                for(int i=first;i<=last;i++)
                {
                    int x=i-Radius, r=Max(Abs(x),Abs(z));
                    int k=j*Width+i;
                    int h=pine ? Min(3,Max(0,Abs(z)-3))+Max(0,r-12)
                        : crown ? 6+Max(0,-x-9)+Max(0,Abs(z)-10) : Max(0,r-22);
                    if(!pine && !crown) h=Min(h,4+Max(0,r-35));
                    if(journey) h=Min(h,Max(0,(int)PastureEdge(x,z)));
                    if(crown && x>stream[j]) h=Min(h,Max(0,r-14));
                    int bank=Max(0,Min(z-coast[i],distance[k])-1);
                    h=Min(bank,Min(48,h));
                    if(i>first) h=Min(h,heights[k-1]+1);
                    if(j>first) h=Min(h,heights[k-Width]+1);
                    // Both terms can only increase the cap. A lower neighbour
                    // or bank often determines the height before the crags matter.
                    if(h>floor)
                    {
                        double ridge=Abs(Sin(x*.076+bend)+Cos(z*.088+x*.026))*ridgeScale;
                        if(h>floor+(int)ridge)
                        {
                            double crag=Abs(Sin(x*.21-z*.12)+Cos(z*.18+x*.14));
                            h=Min(h,floor+(int)(ridge+crag*4));
                        }
                    }
                    heights[k]=(byte)h;
                }
            }
            for(int j=last;j>=first;j--)
            for(int i=last;i>=first;i--)
            {
                int k=j*Width+i;
                int h=heights[k];
                if(i<last) h=Min(h,heights[k+1]+1);
                if(j<last) h=Min(h,heights[k+Width]+1);
                heights[k]=(byte)h;
            }
        }
    }

    public partial class Town
    {
        public Valley Map;

        public ValleyDefinition Definition => ValleyDefinition.For(Map);
        public int CrossingX => Definition.CrossingX;
        public int CrossingZ => Definition.CrossingZ;
        public int MapRadius => Definition.Extent;
        public int MapMaxCoord => MapRadius-1;
        public bool OpenMeadow => (SoloJourney || FoundedVillage) && Map==Valley.Meadow;
        public static float PastureEdge(int x,int z) => (float)ValleyTerrain.PastureEdge(x,z);
        ValleyTerrain Land => Hillside ? uplands ??= MakeUplands() : OpenMeadow ? ValleyTerrain.Journey.Value : Definition.Terrain;
        public int RiverX(int z) => Land.RiverX(z);
        public int HalfWidth(int z) => Land.HalfWidth(z);
        public int SeaDistance(int x,int z) => Land.SeaDistance(x,z);
        public bool Water(int x,int z) => Land.Water(x,z);
        public RiverNetwork Rivers => Land.Rivers;
        public int RiverDistance(int x,int z) => Land.RiverDistance(x,z);
        public (int x,int z) CastDirection(int x,int z)
        {
            if(SeaDistance(x,z)==1) return (0,-1);
            if(Water(x-1,z)) return (-1,0);
            if(Water(x+1,z)) return (1,0);
            return Water(x,z-1) ? (0,-1) : (0,1);
        }
        public int Rise(int x,int z) => Land.Rise(x,z);
        public bool LevelYard(int x,int z,Kind? kind=null,int facing=0) =>
            Hillside && kind is Kind.Cottage or Kind.FamilyCottage
                ? SupportsHome(x,z,kind.Value,facing) : Land.LevelYard(x,z,Yard(x,z,kind,facing));
    }
}
