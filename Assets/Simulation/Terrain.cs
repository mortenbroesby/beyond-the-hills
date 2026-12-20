using static System.Math;

namespace Hills
{
    public enum Valley { Meadow, Pine, Crown }

    public partial class Town
    {
        public Valley Map;

        public int CrossingX => Map==Valley.Pine ? -9 : Map==Valley.Crown ? 10 : 8;
        public int CrossingZ => Map==Valley.Pine ? -5 : Map==Valley.Crown ? 6 : 0;
        public int RiverX(int z) => Land.Stream[Row(z)];
        public int HalfWidth(int z) => Land.Widths[Row(z)];
        public int SeaDistance(int x,int z) => z-Land.Coast[Row(x)];
        public bool Water(int x,int z) => SeaDistance(x,z)<=0 || Abs(x-RiverX(z))<=HalfWidth(z);
        static int Row(int n) => Max(0,Min(Width-1,n+Radius));

        // One immutable height field per landscape. The two sweeps propagate
        // low points out from the river and cap cardinal grades at one step.
        sealed class Profile
        {
            public readonly int[] Coast=new int[Width], Stream=new int[Width], Widths=new int[Width];
            public readonly byte[] Heights=new byte[Cells];

            public Profile(Town t)
            {
                bool pine=t.Map==Valley.Pine, crown=t.Map==Valley.Crown;
                for(int i=0;i<Width;i++)
                {
                    int x=i-Radius;
                    Coast[i]=crown ? -24+(int)Round(4*Sin(x*.12)+2*Sin(x*.23)) : -Width;
                }
                for(int j=0;j<Width;j++)
                {
                    int z=j-Radius, d=z-t.CrossingZ;
                    int u=Sign(d)*Max(0,Abs(d)-(pine ? 16 : crown ? 10 : 15));
                    double bend=pine ? 18*Sin(u*.031)+3*Sin(u*.097)
                        : crown ? 15*Sin(u*.041)+2*Sin(u*.084) : 11*Sin(u*.057)+4*Sin(u*.071);
                    Stream[j]=t.CrossingX+(int)Round(bend);
                    Widths[j]=u==0 ? 0 : Min(Abs(u),1+(int)(1.1+Sin(u*.093)));
                    for(int i=0;i<Width;i++)
                    {
                        int x=i-Radius, r=Max(Abs(x),Abs(z));
                        int bank=Max(0,Min(z-Coast[i],Abs(x-Stream[j])-Widths[j])-1);
                        double ridge=Abs(Sin(x*.076+Sin(z*.061))+Cos(z*.088+x*.026));
                        double crag=Abs(Sin(x*.21-z*.12)+Cos(z*.18+x*.14));
                        int outer=(int)(ridge*(crown ? 20 : pine ? 14 : 9)+crag*4);
                        int h=pine ? Min(3,Max(0,Abs(z)-3))+Max(0,r-12)
                            : crown ? 6+Max(0,-x-9)+Max(0,Abs(z)-10) : Max(0,r-22);
                        if(!pine && !crown) h=Min(h,4+Max(0,r-35));
                        h=Min(h,outer+(crown ? 6 : 4));
                        if(crown && x>Stream[j]) h=Min(h,Max(0,r-14));
                        int k=j*Width+i;
                        h=Min(bank,Min(48,h));
                        if(i>0) h=Min(h,Heights[k-1]+1);
                        if(j>0) h=Min(h,Heights[k-Width]+1);
                        Heights[k]=(byte)h;
                    }
                }
                for(int k=Cells-1;k>=0;k--)
                {
                    int h=Heights[k];
                    if(k%Width<Width-1) h=Min(h,Heights[k+1]+1);
                    if(k+Width<Cells) h=Min(h,Heights[k+Width]+1);
                    Heights[k]=(byte)h;
                }
            }
        }

        static readonly Profile[] Profiles=new Profile[3];
        Profile Land => Profiles[(int)Map] ??= new Profile(this);
        public int Rise(int x,int z) => Land.Heights[Row(x)+Row(z)*Width];

        public bool LevelYard(int x,int z)
        {
            int level=Rise(x,z);
            for(int j=z-1;j<=z+1;j++)
                for(int i=x-1;i<=x+1;i++)
                    if(Rise(i,j)!=level) return false;
            return true;
        }

        int Climb(int x,int z,int nextX,int nextZ,bool paved) =>
            Max(0,Rise(nextX,nextZ)-Rise(x,z))*(paved ? 2 : 5);
    }
}
