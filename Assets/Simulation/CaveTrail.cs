using System;

namespace Hills
{
    // One floor shared by the renderer, tap routes, steering and checkpoint checks.
    public static class CaveTrail
    {
        public const int Radius=46, Side=Radius*2+1;
        public const int SpringX=-12, SpringZ=-6, ChestX=12, ChestZ=-38, StartZ=15;
        public const int WardenX=ChestX-2, WardenZ=ChestZ+5;
        static readonly bool[] floor=new bool[Side*Side];
        static readonly int[] offsets={1,-1,Side,-Side};
        public static int Cell(float x,float z) => ((int)Math.Round(z)+Radius)*Side+(int)Math.Round(x)+Radius;
        public static int X(int cell) => cell%Side-Radius;
        public static int Z(int cell) => cell/Side-Radius;
        public static bool Floor(int x,int z) => Math.Abs(x)<Radius && Math.Abs(z)<Radius && floor[Cell(x,z)];
        public static bool Open(float x,float z) => Math.Abs(x)<Radius && Math.Abs(z)<Radius &&
            floor[Cell(x,z)] && (Math.Abs(x-ChestX)>=1 || Math.Abs(z-ChestZ)>=1);
        static CaveTrail()
        {
            void Carve(float radius,params (int x,int z)[] points)
            {
                for(int i=1;i<points.Length;i++)
                {
                    var a=points[i-1]; var b=points[i];
                    int dx=b.x-a.x,dz=b.z-a.z;
                    for(int z=-Radius+1;z<Radius;z++)
                    for(int x=-Radius+1;x<Radius;x++)
                    {
                        float t=Math.Clamp(((x-a.x)*dx+(z-a.z)*dz)/(float)(dx*dx+dz*dz),0,1);
                        float u=x-a.x-t*dx,v=z-a.z-t*dz;
                        if(u*u+v*v<=radius*radius) floor[Cell(x,z)]=true;
                    }
                }
            }
            Carve(3.2f,(-1,15),(1,14));
            Carve(2.1f,(0,14),(-4,9),(0,3));
            Carve(4.6f,(-1,3),(1,1));
            Carve(2.2f,(1,1),(6,-1),(10,-8));
            Carve(2,(-2,2),(-10,1),(-13,-5),(-8,-11),(0,-9),(6,-12),(11,-10));
            Carve(3.6f,(-12,-6),(-11,-7));
            Carve(2,(-1,1),(-4,-5),(0,-9));
            Carve(5,(10,-9),(12,-13));
            // An unguarded outer gallery joins the old ore route before the throat.
            Carve(2.1f,(1,15),(21,15),(21,-18),(12,-18));
            Carve(3.5f,(20,3),(22,1));
            Carve(1.1f,(14,-18),(14,-33));
            Carve(5,(10,-32),(12,-36));
        }

        // Flood from the destination only on a new tap. The route is disposable on restore.
        internal static int[] Route(float x,float z)
        {
            var next=new int[floor.Length];
            var queue=new int[floor.Length];
            int start=Cell(x,z),end=1;
            queue[0]=next[start]=start;
            for(int i=0;i<end;i++)
                foreach(int offset in offsets)
                {
                    int cell=queue[i]+offset;
                    if(next[cell]!=0 || !Open(X(cell),Z(cell))) continue;
                    next[cell]=queue[i];
                    queue[end++]=cell;
                }
            return next;
        }
    }
}
