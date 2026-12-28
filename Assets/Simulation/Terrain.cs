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
        readonly byte[] heights=new byte[Cells];

        int Row(int n) => Max(first,Min(last,n+Radius));
        public int RiverX(int z) => stream[Row(z)];
        public int HalfWidth(int z) => widths[Row(z)];
        public int ShoreZ(int x) => coast[Row(x)]+1;
        public int SeaDistance(int x,int z) => z-coast[Row(x)];
        public bool Water(int x,int z) => SeaDistance(x,z)<=0 || Abs(x-RiverX(z))<=HalfWidth(z);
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

        // Preserve the ford, the two mill faces and the hand-off to distant bends.
        // Each pair describes the centre and half-width of the wet cells.
        static (int centre,int width) MeadowReach(int z) => z switch
        {
            >=-12 and <=-6 => (9,1),
            -5 or -3 or 3 => (10,1),
            -2 or 2 => (9,1),
            -4 or 4 => (11,1),
            >=5 and <=7 => (12,2),
            8 => (11,2),
            9 => (10,2),
            >=10 and <=13 => (9,1),
            _ => (8,0)
        };

        // Two sweeps propagate low points from water and cap cardinal grades.
        internal ValleyTerrain(ValleyDefinition t, bool journey=false)
        {
            first=Radius-t.Extent;
            last=Radius+t.Extent-1;
            bool pine=t.Shape==Relief.Terraces, crown=t.Shape==Relief.Highland;
            for(int i=first;i<=last;i++)
            {
                int x=i-Radius;
                coast[i]=t.Coast.HasValue ? t.Coast.Value+(int)Round(4*Sin(x*.12)+2*Sin(x*.23)) : -2*t.Extent;
            }
            for(int j=first;j<=last;j++)
            {
                int z=j-Radius, d=z-t.CrossingZ;
                int u=Sign(d)*Max(0,Abs(d)-t.Straight);
                stream[j]=t.CrossingX+t.Bend(u);
                widths[j]=u==0 ? 0 : Min(Abs(u),1+(int)(1.1+Sin(u*.093)));
                if(journey && Abs(z)<=t.Straight) (stream[j],widths[j])=MeadowReach(z);
                for(int i=first;i<=last;i++)
                {
                    int x=i-Radius, r=Max(Abs(x),Abs(z));
                    int bank=Max(0,Min(z-coast[i],Abs(x-stream[j])-widths[j])-1);
                    double ridge=Abs(Sin(x*.076+Sin(z*.061))+Cos(z*.088+x*.026));
                    double crag=Abs(Sin(x*.21-z*.12)+Cos(z*.18+x*.14));
                    int outer=(int)(ridge*(crown ? 20 : pine ? 14 : 9)+crag*4);
                    int h=pine ? Min(3,Max(0,Abs(z)-3))+Max(0,r-12)
                        : crown ? 6+Max(0,-x-9)+Max(0,Abs(z)-10) : Max(0,r-22);
                    if(!pine && !crown) h=Min(h,4+Max(0,r-35));
                    if(journey) h=Min(h,Max(0,(int)PastureEdge(x,z)));
                    h=Min(h,outer+(crown ? 6 : 4));
                    if(crown && x>stream[j]) h=Min(h,Max(0,r-14));
                    int k=j*Width+i;
                    h=Min(bank,Min(48,h));
                    if(i>first) h=Min(h,heights[k-1]+1);
                    if(j>first) h=Min(h,heights[k-Width]+1);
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
        ValleyTerrain Land => OpenMeadow ? ValleyTerrain.Journey.Value : Definition.Terrain;
        public int RiverX(int z) => Land.RiverX(z);
        public int HalfWidth(int z) => Land.HalfWidth(z);
        public int SeaDistance(int x,int z) => Land.SeaDistance(x,z);
        public bool Water(int x,int z) => Land.Water(x,z);
        public int Rise(int x,int z) => Land.Rise(x,z);
        public bool LevelYard(int x,int z,Kind kind=Kind.Hall,int facing=0) => Land.LevelYard(x,z,Yard(x,z,kind,facing));
    }
}
