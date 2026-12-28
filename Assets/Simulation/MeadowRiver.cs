using static System.Math;

namespace Hills
{
    // Continuous bank positions in tile coordinates. The grid samples these
    // curves at tile centres, while the mesh samples between them as well.
    public static class MeadowRiver
    {
        public const int Join=8, Spring=29, First=-24, Last=24;
        public readonly struct Reach
        {
            public readonly float Left,Right;
            public Reach(float x,float radius) { Left=x-radius; Right=x+radius; }
            public int West => (int)Ceiling(Left);
            public int East => (int)Floor(Right);
            public int Distance(int x) => Max(West-x,x-East);
        }

        // Cubic Hermite knots (row, centre, radius, heading, rate of widening).
        readonly struct Knot
        {
            public readonly float Z,X,R,Dx,Dr;
            public Knot(float z,float x,float r,float dx=0,float dr=0)
            { Z=z; X=x; R=r; Dx=dx; Dr=dr; }
        }
        static readonly Knot[] main={
            new(-24,0,1.5f,.8f), new(-16,9,1.38f), new(-14,9,1.48f,0,.05f),
            new(-8,9,1.62f), new(-6,8.85f,1.45f,-.19f,-.13f), new(-5,8.61f,1.3f,-.18f,-.09f), new(-2,8.35f,1.08f,-.2f,-.14f), new(0,8,.87f), new(1,8.27f,1.03f,.46f,.23f),
            new(6,11,2.38f,0,.04f), new(8,10.76f,2.17f,-.27f,-.28f),
            new(12,9,1.42f,-.38f), new(15,8.5f,1.61f), new(19,10.6f,1.78f,1,.1f),
            new(24,16,2.5f,.8f)
        };
        static readonly Knot[] east={
            new(Join,11.43f,1.50f,.20f,-.05f), new(13,17.1f,1.87f,1.68f),
            new(18,24,1.38f,1.16f), new(23,30,1.7f,.63f), new(28,30,1.88f),
            new(Spring,30,1.23f,0,-.8f), new(Spring+1,30,-.6f,0,-2)
        };

        static Reach Sample(Knot[] knots,float z)
        {
            int i=1;
            while(i<knots.Length-1 && z>knots[i].Z) i++;
            var a=knots[i-1];
            var b=knots[i];
            float span=b.Z-a.Z,t=Clamp((z-a.Z)/span,0,1);
            float Bend(float p,float q,float u,float v) =>
                p+(q-p)*t*t*(3-2*t)+span*t*(1-t)*((1-t)*u-t*v);
            return new Reach(Bend(a.X,b.X,a.Dx,b.Dx),Bend(a.R,b.R,a.Dr,b.Dr));
        }
        public static Reach Course(float z) => Sample(main,z);
        public static Reach Tributary(float z) => Sample(east,z);
    }
}
