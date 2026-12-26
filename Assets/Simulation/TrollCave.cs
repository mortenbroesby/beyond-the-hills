using System;
using static Hills.CaveTrail;

namespace Hills
{
    [Serializable]
    public sealed class TrollCave
    {
        [Serializable]
        public sealed class Monster
        {
            public float X,Z,AimX,AimZ;
            public int Health=3,Windup,Recovery,Counter;
            public bool Taken,Quake,Venom;
            public int RecoveryTicks => Kind==Species.Warden ? 14 : 26;
            public bool Armoured => Kind!=Species.Spider && Recovery==0;
            public Species Kind;
            public int Maximum => Kind==Species.Spider ? 2 : Kind==Species.Warden ? 6 : 3;
            public string Name => Kind==Species.Spider ? "Spider" : Kind==Species.Warden ? "Warden" : "Troll";
            public float Radius => Quake ? 2.45f : Kind==Species.Spider ? 1.13f : 1.48f;
            public bool Covers(float x,float z) => Distance(x-AimX,z-AimZ)<=Radius;
            public float Range(float x,float z) => Distance(x-X,z-Z);
        }
        public enum Species { Troll, Spider, Warden }
        public enum Challenge { Available, Fighting, Won, Lost }
        public Challenge Trial;
        public int Prize => Trial==Challenge.Won ? 24 : Trial==Challenge.Lost ? 6 : 12;
        public bool WardenWaiting => Trial==Challenge.Available && !ChestOpen;
        public bool AtVault => NearChest && Trial!=Challenge.Fighting;
        public bool CanChallenge => Ready && AtVault && WardenWaiting;
        public const int Warden=4;
        public static Species KindAt(int index) => index<2 ? Species.Troll : index==Warden ? Species.Warden : Species.Spider;
        static Monster Spawn(int index)
        {
            var g=new Monster { Kind=KindAt(index) };
            (g.X,g.Z)=index switch {0=>(0,2),1=>(10,-10),2=>(-13,-1),3=>(0,-11),_=>(WardenX,WardenZ)};
            g.Health=g.Maximum;
            return g;
        }
        public Monster[] Guards={ Spawn(0),Spawn(1),Spawn(2),Spawn(3),new Monster{Kind=Species.Warden,Health=0,X=WardenX,Z=WardenZ} };
        public bool Active,Defeated,ChestOpen,FromMap;
        public int Health=100,Stamina=100,Thrust,Guard;
        public float X,Z,GoalX,GoalZ;
        [NonSerialized] int[] route;
        [NonSerialized] public float PreviousX,PreviousZ;
        public int Cleared => (Guards[0].Health==0 ? 1 : 0)+(Guards[1].Health==0 ? 1 : 0);
        public bool Danger => Active && (Enemy!=null || VenomPool?.Covers(X,Z)==true);
        public Monster Enemy
        {
            get
            {
                Monster target=null;
                float closest=7;
                foreach(var g in Guards)
                {
                    if(g.Health==0) continue;
                    if(g.Windup>0) return g;
                    float distance=g.Range(X,Z);
                    if(distance>=closest || (g.Kind==Species.Spider && distance>4.5f)) continue;
                    closest=distance;
                    target=g;
                }
                return target;
            }
        }
        public Monster VenomPool
        {
            get
            {
                foreach(var g in Guards) if(g.Venom) return g;
                return null;
            }
        }
        public Monster Ore
        {
            get
            {
                foreach(var g in Guards) if(g.Kind==Species.Troll && g.Health==0 && !g.Taken && g.Range(X,Z)<1.9f) return g;
                return null;
            }
        }
        public bool NearSpring => Distance(X-SpringX,Z-SpringZ)<2;
        public bool NearChest => Distance(X-ChestX,Z-ChestZ)<2;
        public static readonly (int x,int z,Good ore)[] OreSites={ (-4,13,Good.Copper), (16,-9,Good.Gold) };
        public Good VeinOre => Outcrop<0 ? Good.None : OreSites[Outcrop].ore;
        public int MinedMask,ExtractionTicks;
        public int Outcrop
        {
            get
            {
                for(int i=0;i<OreSites.Length;i++)
                {
                    var p=OreSites[i];
                    if((MinedMask & (1<<i))==0 && Distance(X-p.x,Z-p.z)<=1.85f) return i;
                }
                return -1;
            }
        }
        public bool Ready => Active && ExtractionTicks==0 && Thrust==0 && Guard==0;
        public bool InReach => Enemy!=null && Enemy.Range(X,Z)<=2.1f;
        public bool CanUse => Ready && (NearSpring ? Health<100 || Stamina<100 :
            AtVault ? !ChestOpen : InReach && !Enemy.Armoured && Stamina>=20);
        public string Name => NearSpring ? "Hidden spring" : Z<=-29 ? "Warden’s hall" :
            Z<=-18 ? "Warden’s pass" : X>=18 ? "Outer gallery" : Z<-7 && X>5 ? "Ore hall" :
            Z>7 ? "Troll cave" : "Stone galleries";
        public string ActionLabel => NearSpring ? "Drink" : AtVault ?
            (ChestOpen ? "Opened" : $"Take {Prize}") : Enemy?.Armoured==true ? "Braced" : Enemy?.Counter>0 ? "Counter!" : "Thrust";
        public string Hint => Enemy?.Windup>0 && Enemy.Quake ? "Quake · run out of red!" :
            Guard>0 ? "Guard raised" : Enemy?.Windup>0 ?
                (Enemy.Kind==Species.Spider ? "Venom · move or guard!" : "Step out of red or guard!") :
            VenomPool?.Covers(X,Z)==true ? "Venom · leave the pool!" :
            Enemy!=null && Stamina<20 ? "Rest to recover stamina" :
            Enemy?.Counter>0 ? "Counter now · double damage" :
            Enemy?.Armoured==true ? "Bait a swing · then strike" :
            Enemy?.Recovery>0 && InReach ? "Exposed · strike now!" :
            NearSpring ? "Spring · restore health and stamina" :
            CanChallenge ? "Take 12 coins or face the warden" :
            AtVault && !ChestOpen ? $"Chest unlocked · {Prize} coins" :
            Trial==Challenge.Fighting && Enemy==null ? "Warden awake · retreat leaves 6" :
            Enemy!=null ? (InReach ? "Thrust in reach" : "Close in with your spear") :
            Ore!=null ? "Two ore · take now or return later" :
            ChestOpen ? $"Treasure claimed · {Prize} coins" :
            Z<=-29 ? "Approach the chest to choose" :
            Z<=-13 || X>=18 ? "Red stones · Warden’s pass" :
            Z>7 ? "Red · warden     Gold · trolls" : "Blue · spring     Gold · ore";

        static float Distance(float x,float z) => (float)Math.Sqrt(x*x+z*z);
        internal void Arrive()
        {
            PreviousX=X=GoalX=0;
            PreviousZ=Z=GoalZ=StartZ;
            Guard=Thrust=0;
            route=null;
            for(int i=0;i<Warden;i++)
                if(Guards[i].Health>0) Guards[i]=Spawn(i);
        }
        internal bool ChallengeVault()
        {
            if(!CanChallenge) return false;
            Trial=Challenge.Fighting;
            Guards[Warden]=Spawn(Warden);
            Target(X,Z);
            return true;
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
            foreach(var g in Guards) if((g.Health>0 || (g.Kind==Species.Warden && WardenWaiting)) && g.Range(x,z)<1) return false;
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
                        if(g.Covers(X,Z))
                        {
                            if(blocking && !g.Quake) g.Counter=Math.Min(23,g.RecoveryTicks);
                            else Health=Math.Max(0,Health-(g.Quake ? 40 : g.Kind==Species.Spider ? 16 : 25));
                        }
                        Guard=0;
                        g.Venom=g.Kind==Species.Spider && g.Counter==0;
                        g.Recovery=g.RecoveryTicks;
                    }
                    continue;
                }
                if(g.Recovery>0)
                {
                    g.Recovery--;
                    if(g.Venom && (g.Recovery==16 || g.Recovery==6) && g.Covers(X,Z))
                        Health=Math.Max(0,Health-8);
                    if(g.Recovery==0) g.Venom=false;
                    continue;
                }
                float range=g.Range(X,Z);
                bool spider=g.Kind==Species.Spider;
                bool quake=g.Kind==Species.Warden && !g.Quake;
                if(range<=(spider ? 4.5f : quake ? 2.15f : 1.55f) && Clear(g.X,g.Z) && Enemy==g)
                {
                    g.Quake=quake;
                    g.Windup=quake ? 22 : spider ? 16 : 14;
                    g.AimX=quake ? g.X : X;
                    g.AimZ=quake ? g.Z : Z;
                    continue;
                }
                if(spider) continue;
                float homeX=i==Warden ? WardenX : i==0 ? 0 : 10;
                float homeZ=i==Warden ? WardenZ : i==0 ? 2 : -10;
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
            return BeginCave(false);
        }

        // Taking control of a travelling hero recalls her. Only borrow an idle Runa.
        public bool CanEnterMappedCave => !Cave.Active && Controlled<0 && Adventurer>=0 &&
            Workers[Adventurer].Task==Work.Standby && Eligible(Workers[Adventurer]);

        public bool EnterMappedCave() => CanEnterMappedCave && TakeControl(Adventurer) && BeginCave(true);

        bool BeginCave(bool fromMap)
        {
            Cave.FromMap=fromMap;
            Cave.Arrive();
            Cave.Health=Cave.Stamina=100;
            Cave.Defeated=false;
            Cave.Active=true;
            return true;
        }
        public bool ChallengeVault() => Cave.ChallengeVault();
        public void LeaveCave()
        {
            if(Cave.Trial==TrollCave.Challenge.Fighting)
            {
                Cave.Trial=TrollCave.Challenge.Lost;
                Cave.Guards[TrollCave.Warden]=new TrollCave.Monster {Kind=TrollCave.Species.Warden,Health=0,X=WardenX,Z=WardenZ};
            }
            if(Cave.Active && Cave.FromMap) ReleaseControl();
            Cave.ExtractionTicks=0;
            Cave.Active=false;
        }
        public int CaveYield => !AtVein ? 0 : Workers[Adventurer].Fitted==Fitting.Gold && Workers[Adventurer].Room(Cave.VeinOre)>=3 ? 3 : 2;
        bool AtVein => Cave.Active && Cave.Outcrop>=0 && Cave.Enemy==null && GuidingHero &&
            Workers[Adventurer].Gear==Gear.Pickaxe && Workers[Adventurer].Room(Cave.VeinOre)>=2;

        public bool MineCaveOre()
        {
            if(!Cave.Ready || !AtVein) return false;
            Cave.Target(Cave.X,Cave.Z);
            Cave.ExtractionTicks=MiningDuration;
            return true;
        }

        void StepCave(float x,float z)
        {
            Cave.Step(x,z);
            if(Cave.ExtractionTicks>0)
            {
                if(x!=0 || z!=0 || !AtVein) Cave.ExtractionTicks=0;
                else if(--Cave.ExtractionTicks==0 && Workers[Adventurer].Add(Cave.VeinOre,CaveYield))
                {
                    Cave.MinedMask|=1<<Cave.Outcrop;
                    Workers[Adventurer].Learn(Gear.Pickaxe);
                }
            }
            if(Cave.Health>0) return;
            var hero=Workers[Adventurer];
            hero.X=Sites[0].GateX;
            hero.Z=Sites[0].GateZ;
            hero.OffsetX=hero.OffsetZ=hero.DeltaX=hero.DeltaZ=0;
            hero.ClearPreviousFoot();
            HasTarget=false;
            Cave.Defeated=true;
            LeaveCave();
        }
        public bool CaveMove(float x,float z)
        {
            if(!Cave.Target(x,z)) return false;
            Cave.ExtractionTicks=0;
            return true;
        }
        public bool CanCaveGuard => Cave.Ready && Cave.Enemy!=null && !(Cave.Enemy.Quake && Cave.Enemy.Windup>0) && Cave.Stamina>=20;
        public bool CaveGuard()
        {
            if(!CanCaveGuard) return false;
            Cave.Target(Cave.X,Cave.Z);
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
            else if(c.AtVault)
            {
                if(Coins>int.MaxValue-c.Prize) return false;
                Coins+=c.Prize;
                c.ChestOpen=true;
            }
            else
            {
                var g=c.Enemy;
                c.Target(c.X,c.Z);
                c.Thrust=8;
                c.Stamina-=20;
                g.Health=Math.Max(0,g.Health-(g.Counter>0 ? 2 : 1));
                g.Counter=0;
                if(g.Health==0)
                {
                    g.Windup=g.Recovery=0;
                    g.Venom=false;
                    if(g.Kind==TrollCave.Species.Warden) c.Trial=TrollCave.Challenge.Won;
                    if(g.Kind==TrollCave.Species.Spider) Coins+=Math.Min(3,int.MaxValue-Coins);
                }
            }
            return true;
        }
        public bool ValidCave()
        {
            var c=Cave;
            if(c?.Guards?.Length!=TrollCave.Warden+1 || (uint)c.Trial>(uint)TrollCave.Challenge.Lost) return false;
            if((uint)c.MinedMask>=(1<<TrollCave.OreSites.Length) || c.ExtractionTicks<0 ||
                (c.ExtractionTicks>0 && (!AtVein || c.ExtractionTicks>MiningDuration || c.Guard!=0 || c.Thrust!=0))) return false;
            for(int i=0;i<c.Guards.Length;i++)
            {
                var g=c.Guards[i];
                if(g==null || g.Kind!=TrollCave.KindAt(i) || !Open(g.X,g.Z) || g.Health<0 || g.Health>g.Maximum ||
                    (g.Taken && (g.Health>0 || g.Kind!=TrollCave.Species.Troll)) ||
                    (g.Quake && g.Kind!=TrollCave.Species.Warden) ||
                    g.Windup<0 || g.Windup>(g.Quake ? 22 : g.Kind==TrollCave.Species.Spider ? 16 : 14) || g.Recovery<0 || g.Recovery>g.RecoveryTicks ||
                    (g.Venom && (g.Kind!=TrollCave.Species.Spider || g.Recovery==0 || g.Counter>0)) ||
                    g.Counter<0 || g.Counter>g.Recovery || !Open(g.AimX,g.AimZ) ||
                    (g.Windup>0 && g.Recovery>0) || (g.Health==0 && g.Windup+g.Recovery>0)) return false;
            }
            bool fighting=c.Trial==TrollCave.Challenge.Fighting;
            return fighting==(c.Guards[TrollCave.Warden].Health>0) && (!fighting || (c.Active && !c.ChestOpen)) &&
                (!c.Active || (GuidingHero && !c.Defeated && (c.FromMap ? CanArrangePack : AtSecret(Secret.Ruins)))) &&
                c.Health>=0 && c.Health<=100 && (c.Health==0)==c.Defeated &&
                c.Stamina>=0 && c.Stamina<=100 && c.Guard>=0 && c.Guard<=9 &&
                c.Thrust>=0 && c.Thrust<=8 && Open(c.X,c.Z) && Open(c.GoalX,c.GoalZ);
        }
    }
}
