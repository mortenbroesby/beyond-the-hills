using System;

namespace Hills
{
    public enum Difficulty { Easy, Normal, Hard }
    public enum Gear { None, Axe, Hammer, Pickaxe }

    public partial class Town
    {
        public int Player;
        public bool Temporary;

        public Difficulty Mode=Difficulty.Normal;
        public bool HallReady => Sites[0].Complete;

        // The camp is the delivery point even before the first walls go up.
        public bool FoundHall()
        {
            var camp=Sites[0];
            if(HallReady || !camp.Suspended || !CanSpendPlank(Kind.Hall)) return false;
            camp.Suspended=false;
            camp.Status="Waiting for builder";
            PlanningTicks=0;
            return true;
        }

        public static Town NewValley(int seed=0,Valley map=Valley.Meadow,Difficulty mode=Difficulty.Normal)
        {
            var valley = new Town { Map=map, Mode=mode, LayoutSeed=seed, PackedSupper=mode!=Difficulty.Hard };
            if(mode==Difficulty.Easy) valley.Bridges.Add(valley.CrossingZ);
            else valley.Sites[0]=new Site {Kind=Kind.Hall,Suspended=true,Status="Supply camp"};
            if(map==Valley.Pine) valley.Stock[(int)Good.Log]+=3;
            if(map==Valley.Crown) valley.Stock[(int)Good.Stone]+=2;
            valley.TakeControl(valley.Player);
            valley.SpaceWorkers(true);
            valley.Appoint(1);
            return valley;
        }

        public bool MakeMine()
        {
            if (Controlled < 0 || Controlled == Player) return false;
            Player = Controlled;
            return true;
        }

        public bool PackHarvest;
        void FinishHarvest(Worker w)
        {
            if (!PackHarvest) { w.GoHome(); return; }
            w.Pack[(int)w.Cargo]++;
            if (w.Cargo == Good.Log) w.FreshLogs++;
            else w.FreshGrain++;
            w.Status = "Packed " + w.Cargo;
            w.CarriesSeed = false;
            w.Cargo = Good.None;
            PackHarvest = false;
        }

        public const int PackSize = 6;
        public bool AtHall => Depth == 0 && Controlled >= 0 && Workers[Controlled].Task == Work.Manual &&
            Parent(Fine(Workers[Controlled].X)) == 0 && Parent(Fine(Workers[Controlled].Z)) == 1 && !HasTarget && Workers[Controlled].Steps==0;

        public int SparePlanks => !HallReady ? 0 : Math.Max(0, Available(Good.Plank) -
            (Secured(Kind.Woodcutter) ? 0 : 1) - (Secured(Kind.Sawmill) ? 0 : 1));

        public bool CanTransfer(Good good, bool toPack)
        {
            if (!AtHall || good <= Good.None || good > Good.Biscuit) return false;
            Worker w = Workers[Controlled];
            if (!toPack) return w.Pack[(int)good] > 0;
            return w.Packed < PackSize && (good == Good.Plank ? SparePlanks : Available(good)) > 0;
        }

        public bool Transfer(Good good, bool toPack)
        {
            if (!CanTransfer(good, toPack)) return false;
            int amount = toPack ? 1 : -1;
            Worker w = Workers[Controlled];
            w.Pack[(int)good] += amount;
            if (!toPack && good == Good.Log && w.FreshLogs > 0) { w.FreshLogs--; FirSeeds++; }
            if (!toPack && good == Good.Grain && w.FreshGrain > 0) { w.FreshGrain--; GrainSeeds++; DeliveredGrain = true; }
            Stock[(int)good] -= amount;
            return true;
        }

        public static int PlanksFor(Gear gear) => gear == Gear.Hammer ? 2 : 1;
        public static int StoneFor(Gear gear) => gear == Gear.Hammer ? 0 : 1;

        public bool CanEquip(Gear gear)
        {
            if (!AtHall || (gear <= Gear.None || gear > Gear.Pickaxe)) return false;
            Worker w = Workers[Controlled];
            return w.Gear == Gear.None &&
                w.Pack[(int)Good.Plank] + SparePlanks >= PlanksFor(gear) &&
                w.Pack[(int)Good.Stone] + Available(Good.Stone) >= StoneFor(gear);
        }

        public bool Equip(Gear gear)
        {
            if (!CanEquip(gear)) return false;
            Worker w = Workers[Controlled];
            void Spend(Good g, int cost)
            {
                int packed = Math.Min(w.Pack[(int)g], cost);
                w.Pack[(int)g] -= packed;
                Stock[(int)g] -= cost - packed;
            }
            Spend(Good.Plank, PlanksFor(gear));
            Spend(Good.Stone, StoneFor(gear));
            w.Gear = gear;
            return true;
        }

        public bool CanExchangeTool(int other)
        {
            if (!AtHall || other<0 || other>=Workers.Count || other==Controlled) return false;
            Worker a=Workers[Controlled], b=Workers[other];
            return b.Task==Work.Idle && b.X==0 && b.Z==1 && b.Cargo==Good.None &&
                (a.Gear!=b.Gear || a.IronTool!=b.IronTool);
        }

        public bool ExchangeTool(int other)
        {
            if (!CanExchangeTool(other)) return false;
            Worker a=Workers[Controlled], b=Workers[other];
            (a.Gear,b.Gear)=(b.Gear,a.Gear);
            (a.IronTool,b.IronTool)=(b.IronTool,a.IronTool);
            return true;
        }

        public bool Recycle()
        {
            if (!AtHall) return false;
            Worker w = Workers[Controlled];
            if (w.Gear == Gear.None) return false;
            ReclaimTool(w);
            return true;
        }

        void ReclaimTool(Worker w)
        {
            if(w.Gear==Gear.None) return;
            Stock[(int)Good.Plank] += PlanksFor(w.Gear);
            Stock[(int)Good.Stone] += StoneFor(w.Gear);
            if (w.IronTool) Iron++;
            w.IronTool = false;
            w.Gear = Gear.None;
        }
    }
}
