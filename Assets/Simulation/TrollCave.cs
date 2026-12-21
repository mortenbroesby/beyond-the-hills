using System;

namespace Hills
{
    [Serializable]
    public sealed class TrollCave
    {
        public bool Active,Defeated,ChestOpen;
        public const int Entrance=0, Passage=1, Vault=2, Fork=3, Spring=4;
        public int Room,Cleared;
        public int Health=100,Stamina=100,TrollHealth,Windup,Thrust,Guard,Recovery;
        public float X,Z,GoalX,GoalZ,TrollX,TrollZ;
        [Serializable]
        public struct Drop { public bool Taken; public float X,Z; }
        public Drop[] Drops=new Drop[2];

        public bool Wide => Room is Passage or Vault;
        public float DoorZ => Wide ? -3.25f : -2.5f;
        public float Limit => Wide ? 3.75f : 3;
        public bool OreWaiting => Wide && Room<=Cleared && !Drops[Room-1].Taken;
        public bool NearTroll => Distance(X-TrollX,Z-TrollZ)<=1.85f;
        public bool NearDoor => Distance(X,Z-DoorZ)<=1.35f;
        public bool NearBlue => Room is Fork or Spring && Distance(X+2.5f,Z)<=1.35f;
        public bool AtChest => Room==Vault && ChestOpen;
        public bool CanUse => Active && Thrust==0 && Guard==0 &&
            (TrollHealth>0 ? NearTroll && Stamina>=20 :
             NearBlue ? Room==Fork || Health<100 || Stamina<100 : NearDoor && !AtChest);
        public string Name => Room switch {
            Entrance=>"Troll cave", Passage=>"Stone passage", Fork=>"The fork",
            Spring=>"Hidden spring", _=>"Treasure hall" };
        public string ActionLabel => TrollHealth>0 ? "Thrust spear" : Room switch {
            Fork=>NearBlue ? "Visit spring" : "Enter treasure hall",
            Spring=>NearBlue ? "Drink" : "Return to fork",
            Vault=>ChestOpen ? "Opened" : "Open chest",
            _=>"Enter" };
        public string Hint => Defeated ? "Driven back · Gear safe" :
            Guard>0 ? "Guard raised" : Windup>0 ? "Guard now or step away!" :
            TrollHealth>0 ? (Stamina<20 ? "Rest to recover stamina" :
                NearTroll ? "In spear reach" : "Close in with your spear") :
            Room==Fork ? "Blue for healing · Gold for treasure" :
            Room==Spring ? (NearBlue && Health==100 && Stamina==100 ? "Restored · Return through the arch" :
                "Drink from the pool to recover") :
            AtChest ? "Cave cleared · 12 coins found" :
            NearDoor ? (Room==Vault ? "The chest is unlocked" : "Enter the next chamber") :
            OreWaiting && NearTroll ? "Take 2 ore or continue" :
            Room==Vault ? "Walk to the treasure chest" : "Walk to the far arch";

        internal void Arrive(int room)
        {
            Room=room;
            X=GoalX=0;
            Z=GoalZ=Wide ? 2.95f : 2.4f;
            TrollX=OreWaiting ? Drops[Room-1].X : 0;
            TrollZ=OreWaiting ? Drops[Room-1].Z : -1;
            TrollHealth=Wide && room>Cleared ? 3 : 0;
            Guard=Thrust=Recovery=Windup=0;
        }

        static float Distance(float x,float z) => (float)Math.Sqrt(x*x+z*z);

        static void Walk(ref float x,ref float z,float goalX,float goalZ,float speed)
        {
            float dx=goalX-x,dz=goalZ-z;
            float distance=Distance(dx,dz);
            if(distance<=speed) { x=goalX; z=goalZ; return; }
            x+=dx*speed/distance;
            z+=dz*speed/distance;
        }

        internal void Step()
        {
            bool blocking=Guard>0;
            if(blocking) Guard--;
            if(Thrust>0) Thrust--;
            if(Guard==0 && Thrust==0 && Stamina<100) Stamina++;
            float x=X,z=Z;
            Walk(ref x,ref z,GoalX,GoalZ,.11f);
            // Approach solid objects without stepping through them.
            if(Room==Vault && Math.Abs(x)<1.07f && z<DoorZ+1.06f)
            {
                if(Z>=DoorZ+1.06f) z=DoorZ+1.06f;
                else x=X;
            }
            if(TrollHealth>0 && Distance(x-TrollX,z-TrollZ)<1.02f)
            {
                GoalX=X;
                GoalZ=Z;
            }
            else { X=x; Z=z; }
            if(TrollHealth==0) return;
            float range=Distance(X-TrollX,Z-TrollZ);
            if(Windup>0)
            {
                if(--Windup==0)
                {
                    if(range<=1.65f && !blocking) Health=Math.Max(0,Health-25);
                    Guard=0;
                    Recovery=32;
                }
                return;
            }
            if(Recovery>0) { Recovery--; return; }
            if(range<=1.25f) Windup=14;
            else Walk(ref TrollX,ref TrollZ,X,Z,.064f);
        }
    }

    public partial class Town
    {
        public TrollCave Cave=new TrollCave();
        public bool HasWoodenSpear => Adventurer>=0;

        public bool EnterCave()
        {
            if(Cave.Active || !HasWoodenSpear || !GuidingHero || !AtSecret(Secret.Ruins)) return false;
            Cave.Arrive(TrollCave.Entrance);
            Cave.Health=Cave.Stamina=100;
            Cave.Defeated=false;
            Cave.Active=true;
            return true;
        }

        public void LeaveCave() => Cave.Active=false;

        public void StepCave()
        {
            if(!Cave.Active) return;
            Cave.Step();
            if(Cave.Health>0) return;
            Cave.Defeated=true;
            LeaveCave();
        }

        static bool CavePoint(float x,float z,float limit) => Math.Abs(x)<=limit && Math.Abs(z)<=limit;

        public bool CaveMove(float x,float z)
        {
            if(!Cave.Active || !CavePoint(x,z,Cave.Limit)) return false;
            if(Cave.Room==TrollCave.Vault && Math.Abs(x)<1.07f) z=Math.Max(z,Cave.DoorZ+1.06f);
            Cave.GoalX=x;
            Cave.GoalZ=z;
            return true;
        }

        public bool CaveGuard()
        {
            var c=Cave;
            if(!c.Active || c.TrollHealth==0 || c.Guard>0 || c.Thrust>0 || c.Stamina<20) return false;
            c.Guard=14;
            c.Stamina-=20;
            return true;
        }

        public bool TakeCaveOre()
        {
            var c=Cave;
            if(!c.Active || !c.OreWaiting || !c.NearTroll || c.Thrust>0 ||
                !Workers[Adventurer].AddOre(2)) return false;
            c.Drops[c.Room-1].Taken=true;
            return true;
        }

        public bool CaveAction()
        {
            var c=Cave;
            if(!c.CanUse) return false;
            if(c.TrollHealth>0)
            {
                c.Thrust=8;
                c.Stamina-=20;
                if(--c.TrollHealth==0)
                {
                    c.Cleared=c.Room;
                    c.Drops[c.Room-1]=new TrollCave.Drop{X=c.TrollX,Z=c.TrollZ};
                    c.Windup=c.Recovery=0;
                }
                return true;
            }
            switch(c.Room)
            {
                case TrollCave.Entrance: c.Arrive(TrollCave.Passage); break;
                case TrollCave.Passage: c.Arrive(TrollCave.Fork); break;
                case TrollCave.Fork: c.Arrive(c.NearBlue ? TrollCave.Spring : TrollCave.Vault); break;
                case TrollCave.Spring:
                    if(c.NearBlue) c.Health=c.Stamina=100;
                    else c.Arrive(TrollCave.Fork);
                    break;
                case TrollCave.Vault:
                    if(Coins>int.MaxValue-12 || c.Cleared!=2) return false;
                    Coins+=12;
                    c.ChestOpen=true;
                    break;
            }
            return true;
        }

        public bool ValidCave()
        {
            var c=Cave;
            if(c==null || c.Drops?.Length!=2 || c.Cleared<0 || c.Cleared>2 ||
                c.Room<0 || c.Room>TrollCave.Spring || (c.Room>=TrollCave.Vault && c.Cleared<1) ||
                (c.ChestOpen && c.Cleared!=2)) return false;
            for(int i=0;i<2;i++)
                if((c.Drops[i].Taken && c.Cleared<=i) || !CavePoint(c.Drops[i].X,c.Drops[i].Z,3.75f)) return false;
            return (!c.Active || (GuidingHero && AtSecret(Secret.Ruins) && !c.Defeated)) &&
                c.Health>=0 && c.Health<=100 && (c.Health==0)==c.Defeated &&
                c.Stamina>=0 && c.Stamina<=100 && c.TrollHealth>=0 && c.TrollHealth<=3 &&
                (c.TrollHealth>0)==(c.Wide && c.Room>c.Cleared) &&
                c.Windup>=0 && c.Windup<=14 && c.Guard>=0 && c.Guard<=14 &&
                c.Thrust>=0 && c.Thrust<=8 && c.Recovery>=0 && c.Recovery<=32 &&
                CavePoint(c.X,c.Z,c.Limit) && CavePoint(c.GoalX,c.GoalZ,c.Limit) &&
                CavePoint(c.TrollX,c.TrollZ,c.Limit);
        }
    }
}
