using static System.Math;

namespace Hills
{
    public enum Valley { Meadow, Pine, Crown }

    public partial class Town
    {
        public Valley Map;

        // Heights in walking increments. Each ramp rises at most one increment
        // per tile and the bridge and its banks always meet at zero.
        public static int Rise(Valley map,int x,int z)
        {
            int bank=Max(0,Abs(x-CrossingX)-1);
            int north=Abs(z);
            int rise=map switch
            {
                Valley.Pine => Min(3,Max(0,north-3)) + Min(4,Max(0,north-13)) +
                    Min(3,Max(0,north-24)),
                Valley.Crown => x<CrossingX ? Min(5,Max(0,15-north)) + Min(4,Max(0,-x-12))
                    : Min(4,Max(0,x-14)),
                _ => Min(4,Max(0,Max(Abs(x),north)-22))
            };
            return Min(bank,rise);
        }

        public int Rise(int x,int z) => Rise(Map,x,z);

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
