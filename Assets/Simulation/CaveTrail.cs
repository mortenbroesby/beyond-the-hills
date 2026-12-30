using System;

namespace Hills
{
    // One deterministic floor shared by collision, interaction and the mine renderer.
    public sealed class CaveTrail
    {
        public const int Radius=24, Side=Radius*2+1;
        public readonly int Seed,Level;
        public const int DoorX=3, DoorZ=19;
        public readonly int UpX=0,UpZ=15,DownX,DownZ=-14;
        public readonly bool Hidden;
        public float TrolleyX => (Seed&1)==0 ? 4.24f : -4.24f;
        public bool HasDown => Level<GemMine.Levels-1;
        public readonly (int x,int z)[] RoutePoints;
        public readonly (int x,int z,Good ore,int gem)[] Deposits;
        readonly bool[] floor=new bool[Side*Side];

        public CaveTrail(int seed,int level)
        {
            Seed=seed;
            Level=level;
            var random=new Random(unchecked(seed*7919+level*131+773));
            DownX=random.Next(-6,7);
            Hidden=HasDown && (level%2==1 || level>0 && random.Next(2)==0);
            RoutePoints=new (int x,int z)[]{
                (UpX,UpZ),(random.Next(-4,5),7),(random.Next(-5,6),0),(random.Next(-4,5),-7),(DownX,DownZ)
            };
            for(int i=1;i<RoutePoints.Length;i++) Carve(RoutePoints[i-1],RoutePoints[i],2.5f);
            foreach(var p in RoutePoints)
                Carve(p,p,p.z==UpZ ? 5 : !HasDown && p.z==DownZ ? 5.5f : 3.8f);

            // The first two seams always carry this depth's stone. The metal
            // deposits are finite and shared by every visit to the valley.
            Deposits=new (int,int,Good,int)[level==0 || level==3 ? 3 : 2];
            int side=random.Next(2)==0 ? -1 : 1;
            for(int i=0;i<2;i++)
            {
                var joint=RoutePoints[1+2*i];
                var bay=(x:side*random.Next(10,17),z:joint.z+random.Next(-3,4));
                Carve(joint,bay,1.8f);
                Carve(bay,bay,3.2f);
                Deposits[i]=(bay.x,bay.z,Good.None,level);
                side=-side;
            }
            if(level==0) Deposits[2]=(-4,13,Good.Copper,-1);
            if(level==3)
            {
                var bay=(x:-side*11,z:1);
                Carve(RoutePoints[2],bay,1.8f);
                Carve(bay,bay,3.2f);
                Deposits[2]=(bay.x,bay.z,Good.Gold,-1);
            }
        }

        static int Cell(int x,int z) => (z+Radius)*Side+x+Radius;
        public bool Floor(int x,int z) => Math.Abs(x)<Radius && Math.Abs(z)<Radius && floor[Cell(x,z)];
        public bool Open(float x,float z,int minedMask=0)
        {
            if(!(Math.Abs(x)<Radius && Math.Abs(z)<Radius) || !Floor((int)Math.Round(x),(int)Math.Round(z))) return false;
            // Keep feet on the gallery side of the round door and its stone surround.
            if(Math.Abs(x-DoorX)<2 && z>DoorZ-2 && (x-DoorX)*.6f+(z-DoorZ)*.8f>-.32f) return false;
            if(Math.Abs(x-TrolleyX)<.62f && Math.Abs(z-UpZ)<.5f) return false;
            if(HasDown && Math.Abs(x-DownX)<.7f && Math.Abs(z-DownZ)<.7f) return false;
            for(int i=0;i<Deposits.Length;i++)
            {
                if((minedMask&(1<<i))!=0) continue;
                var d=Deposits[i];
                if(Math.Abs(x-d.x)<.7f && Math.Abs(z-d.z)<.7f) return false;
            }
            return true;
        }

        void Carve((int x,int z) a,(int x,int z) b,float radius)
        {
            int dx=b.x-a.x,dz=b.z-a.z;
            int lengthSquared=dx*dx+dz*dz;
            for(int z=-Radius+1;z<Radius;z++)
            for(int x=-Radius+1;x<Radius;x++)
            {
                float t=lengthSquared==0 ? 0 : Math.Clamp(((x-a.x)*dx+(z-a.z)*dz)/(float)lengthSquared,0,1);
                float u=x-a.x-t*dx,v=z-a.z-t*dz;
                if(u*u+v*v<=radius*radius) floor[Cell(x,z)]=true;
            }
        }
    }
}
