using System;
using static Hills.CaveTrail;

namespace Hills
{
    [Serializable]
    public sealed class TrollCave
    {
        [Serializable]
        public sealed class Troll
        {
            public float X,Z,AimX,AimZ;
            public int Health=3,Windup,Recovery,Counter;
            public bool Taken;
            public float Range(float x,float z) => Distance(x-X,z-Z);
        }
        public Troll[] Guards={new Troll{Z=2},new Troll{X=10,Z=-10}};
        public bool Active,Defeated,ChestOpen;
        public int Health=100,Stamina=100,Thrust,Guard;
        public float X,Z,GoalX,GoalZ;
        [NonSerialized] int[] route;
        [NonSerialized] public float PreviousX,PreviousZ;
        public const float Impact=1.48f;
        public int Cleared => (Guards[0].Health==0 ? 1 : 0)+(Guards[1].Health==0 ? 1 : 0);
        public Troll Enemy
        {
            get
            {
                foreach(var g in Guards) if(g.Health>0 && g.Range(X,Z)<7) return g;
                return null;
            }
        }
        public Troll Ore
        {
            get
            {
                foreach(var g in Guards) if(g.Health==0 && !g.Taken && g.Range(X,Z)<1.9f) return g;
                return null;
            }
        }
        public bool NearSpring => Distance(X-SpringX,Z-SpringZ)<2;
        public bool NearChest => Distance(X-ChestX,Z-ChestZ)<2;
        public bool Ready => Active && Thrust==0 && Guard==0;
        public bool InReach => Enemy!=null && Enemy.Range(X,Z)<=2.1f;
        public bool CanUse => Ready && (NearSpring ? Health<100 || Stamina<100 :
            NearChest && Cleared==2 ? !ChestOpen : InReach && Stamina>=20);
        public string Name => NearSpring ? "Hidden spring" : Z<-7 && X>5 ? "Treasure hall" :
            Z>7 ? "Troll cave" : "Stone galleries";
        public string ActionLabel => NearSpring ? "Drink" : NearChest && Cleared==2 ?
            (ChestOpen ? "Opened" : "Open chest") : Enemy?.Counter>0 ? "Counter!" : "Thrust";
        public string Hint => Guard>0 ? "Guard raised" : Enemy?.Windup>0 ? "Step out of red or guard!" :
            Enemy?.Counter>0 ? "Counter now · double damage" :
            NearSpring ? "Spring · restore health and stamina" :
            NearChest && Cleared<2 ? "Chest locked · defeat both trolls" :
            Enemy!=null ? (Stamina<20 ? "Rest to recover stamina" :
                InReach ? "Thrust in reach" : "Close in with your spear") :
            Ore!=null ? "Two ore · take now or return later" :
            ChestOpen ? "Treasure claimed · 12 coins" :
            Z>7 ? "Follow the amber stones" : "Blue · spring     Gold · treasure";

        static float Distance(float x,float z) => (float)Math.Sqrt(x*x+z*z);
        internal void Arrive()
        {
            PreviousX=X=GoalX=0;
            PreviousZ=Z=GoalZ=StartZ;
            Guard=Thrust=0;
            route=null;
            for(int i=0;i<2;i++)
                if(Guards[i].Health>0) Guards[i]=i==0 ? new Troll{Z=2} : new Troll{X=10,Z=-10};
        }
        internal bool Target(float x,float z)
        {
            if(!Active || !Open(x,z)) return false;
            GoalX=x; GoalZ=z;
            route=null;
            return true;
        }

        bool Clear(float x,float z)
        {
            int steps=(int)(Distance(x-X,z-Z)*5)+1;
            for(int i=1;i<steps;i++)
                if(!Open(X+(x-X)*i/steps,Z+(z-Z)*i/steps)) return false;
            return true;
        }
        bool Free(float x,float z)
        {
            if(!Open(x,z)) return false;
            foreach(var g in Guards) if(g.Health>0 && g.Range(x,z)<1) return false;
            return true;
        }
        void Move(float dx,float dz)
        {
            bool steering=dx!=0 || dz!=0;
            if(!steering)
            {
                if(X==GoalX && Z==GoalZ) return;
                float x=GoalX,z=GoalZ;
                if(!Clear(x,z))
                {
                    route??=Route(x,z);
                    int cell=Cell(X,Z);
                    do
                    {
                        cell=route[cell];
                        if(cell==0) break;
                        x=CaveTrail.X(cell); z=CaveTrail.Z(cell);
                    } while(route[cell]!=cell && Clear(CaveTrail.X(route[cell]),CaveTrail.Z(route[cell])));
                }
                dx=x-X; dz=z-Z;
                float d=Distance(dx,dz);
                if(d>.15f) { dx*=.15f/d; dz*=.15f/d; }
            }
            else { dx*=.15f; dz*=.15f; }
            if(Free(X+dx,Z+dz)) { X+=dx; Z+=dz; }
            else if(dx!=0 && Free(X+dx,Z)) X+=dx;
            else if(dz!=0 && Free(X,Z+dz)) Z+=dz;
            else steering=true;
            if(steering) Target(X,Z);
        }

        internal void Step(float dx,float dz)
        {
            PreviousX=X; PreviousZ=Z;
            bool blocking=Guard>0;
            if(blocking) Guard--;
            if(Thrust>0) Thrust--;
            if(Guard==0 && Thrust==0 && Stamina<100) Stamina++;
            Move(dx,dz);
            for(int i=0;i<Guards.Length;i++)
            {
                var g=Guards[i];
                if(g.Health==0) continue;
                if(g.Counter>0) g.Counter--;
                if(g.Windup>0)
                {
                    if(--g.Windup==0)
                    {
                        if(Distance(X-g.AimX,Z-g.AimZ)<=Impact)
                        {
                            if(blocking) g.Counter=23;
                            else Health=Math.Max(0,Health-25);
                        }
                        Guard=0;
                        g.Recovery=26;
                    }
                    continue;
                }
                if(g.Recovery>0) { g.Recovery--; continue; }
                float range=g.Range(X,Z);
                if(range<=1.55f)
                {
                    g.Windup=14;
                    g.AimX=X; g.AimZ=Z;
                    continue;
                }
                float homeX=i==0 ? 0 : 10,homeZ=i==0 ? 2 : -10;
                bool chase=range<6 && Distance(X-homeX,Z-homeZ)<6;
                float u=(chase ? X : homeX)-g.X,v=(chase ? Z : homeZ)-g.Z;
                float distance=Distance(u,v);
                if(distance==0) continue;
                float step=Math.Min(1,.081f/distance);
                if(Open(g.X+u*step,g.Z+v*step)) { g.X+=u*step; g.Z+=v*step; }
            }
        }
    }

    public partial class Town
    {
        public TrollCave Cave=new TrollCave();
        public bool HasWoodenSpear => Adventurer>=0;

        public bool EnterCave()
        {
            if(Cave.Active || !HasWoodenSpear || !GuidingHero || !AtSecret(Secret.Ruins)) return false;
            Cave.Arrive();
            Cave.Health=Cave.Stamina=100;
            Cave.Defeated=false;
            Cave.Active=true;
            return true;
        }
        public void LeaveCave() => Cave.Active=false;
        void StepCave(float x,float z)
        {
            Cave.Step(x,z);
            if(Cave.Health>0) return;
            Cave.Defeated=true;
            LeaveCave();
        }
        public bool CaveMove(float x,float z) => Cave.Target(x,z);
        public bool CaveGuard()
        {
            if(!Cave.Ready || Cave.Enemy==null || Cave.Stamina<20) return false;
            Cave.Guard=9;
            Cave.Stamina-=20;
            return true;
        }
        public bool TakeCaveOre()
        {
            var ore=Cave.Ore;
            if(!Cave.Ready || ore==null || !Workers[Adventurer].AddOre(2)) return false;
            ore.Taken=true;
            return true;
        }
        public bool CaveAction()
        {
            var c=Cave;
            if(!c.CanUse) return false;
            if(c.NearSpring) c.Health=c.Stamina=100;
            else if(c.NearChest && c.Cleared==2)
            {
                if(Coins>int.MaxValue-12) return false;
                Coins+=12;
                c.ChestOpen=true;
            }
            else
            {
                var g=c.Enemy;
                c.Thrust=8;
                c.Stamina-=20;
                g.Health=Math.Max(0,g.Health-(g.Counter>0 ? 2 : 1));
                g.Counter=0;
                if(g.Health==0) g.Windup=g.Recovery=0;
            }
            return true;
        }
        public bool ValidCave()
        {
            var c=Cave;
            if(c?.Guards?.Length!=2) return false;
            foreach(var g in c.Guards)
                if(g==null || !Open(g.X,g.Z) || g.Health<0 || g.Health>3 || (g.Taken && g.Health>0) ||
                    g.Windup<0 || g.Windup>14 || g.Recovery<0 || g.Recovery>26 ||
                    g.Counter<0 || g.Counter>g.Recovery || !Open(g.AimX,g.AimZ) ||
                    (g.Windup>0 && g.Recovery>0) || (g.Health==0 && g.Windup+g.Recovery>0)) return false;
            return (!c.ChestOpen || c.Cleared==2) &&
                (!c.Active || (GuidingHero && AtSecret(Secret.Ruins) && !c.Defeated)) &&
                c.Health>=0 && c.Health<=100 && (c.Health==0)==c.Defeated &&
                c.Stamina>=0 && c.Stamina<=100 && c.Guard>=0 && c.Guard<=9 &&
                c.Thrust>=0 && c.Thrust<=8 && Open(c.X,c.Z) && Open(c.GoalX,c.GoalZ);
        }
    }
}
