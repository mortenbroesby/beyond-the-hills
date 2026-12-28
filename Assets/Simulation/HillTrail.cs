using System;

namespace Hills
{
    // One small immutable distance field for both the painted trail and travel.
    internal static class HillTrail
    {
        const int Left=-21, North=-20, Width=25, Depth=20;
        static readonly float[] distances=Trace();

        static float[] Trace()
        {
            (int x,int z)[] bends={
                (-2,-3),(-3,-5),(-3,-7),(-4,-8),(-6,-8),
                (-9,-9),(-11,-10),(Town.HillX,Town.HillZ+1),(-16,-11),
                (-17,-12),(-17,-13),(-16,-14),(-16,-16),(Town.BakerX,Town.BakerZ+1)
            };
            var cells=new float[Width*Depth];
            for(int i=0;i<cells.Length;i++)
            {
                int x=Left+i%Width,z=North+i/Width;
                float best=4;
                for(int j=1;j<bends.Length;j++)
                {
                    var a=bends[j-1];
                    int dx=bends[j].x-a.x,dz=bends[j].z-a.z;
                    float t=Math.Clamp(((x-a.x)*dx+(z-a.z)*dz)/(float)(dx*dx+dz*dz),0,1);
                    float u=x-a.x-t*dx,v=z-a.z-t*dz;
                    best=Math.Min(best,u*u+v*v);
                }
                cells[i]=MathF.Sqrt(best);
            }
            return cells;
        }

        internal static float Distance(int x,int z) => (uint)(x-Left)<Width && (uint)(z-North)<Depth ?
            distances[(z-North)*Width+x-Left] : 2;

        internal static int RoughGround(int x,int z) =>
            x>=Left && x<Left+Width && z>=North && z<=-7 && Distance(x,z)>.72f ? 4 : 0;
    }

    public partial class Town
    {
        public float PassTrail(int x,int z) => OpenMeadow ? HillTrail.Distance(x,z) : 2;
    }
}
