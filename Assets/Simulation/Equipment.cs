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
            PackHarvest = false;
            if (!w.Add(w.Cargo,1,true)) { w.GoHome(); return; }
            w.Status = "Packed " + w.Cargo;
            w.CarriesSeed = false;
            w.Cargo = Good.None;
        }

        public bool AtHall => Depth == 0 && Controlled >= 0 && Workers[Controlled].Task == Work.Manual &&
            Parent(Fine(Workers[Controlled].X)) == 0 && Parent(Fine(Workers[Controlled].Z)) == 1 && !HasTarget && Workers[Controlled].Steps==0;

        public int SparePlanks => !HallReady ? 0 : Math.Max(0, Available(Good.Plank) -
            (Secured(Kind.Woodcutter) ? 0 : 1) - (Secured(Kind.Sawmill) ? 0 : 1));

        int Transferable(Good good) => good==Good.Plank ? SparePlanks : Available(good);

        public bool CanTransfer(Good good,bool toPack)
        {
            if (!AtHall || good<=Good.None || good>Good.Biscuit) return false;
            Worker w=Workers[Controlled];
            return toPack ? w.Room(good)>0 && Transferable(good)>0 : w.Count(good)>0;
        }

        public bool Transfer(Good good,bool toPack,bool stack=false)
        {
            if (!CanTransfer(good,toPack)) return false;
            Worker w=Workers[Controlled];
            if (!toPack)
            {
                // World harvest shortcut gives fresh produce first, even after sorting.
                int i=Array.FindIndex(w.Slots,s=>s.Good==good && s.Fresh>0);
                return GiveSlot(i>=0 ? i : Array.FindIndex(w.Slots,s=>s.Good==good),stack);
            }
            int limit=stack ? new PackSlot {Good=good}.Limit : 1;
            int amount=Math.Min(limit,Math.Min(Transferable(good),w.Room(good)));
            if (!w.Add(good,amount)) return false;
            Stock[(int)good]-=amount;
            return true;
        }

        void Receive(PackSlot part)
        {
            if(part.IsOre) Ore+=part.Count;
            else if(part.Tool!=Gear.None)
            {
                Stock[(int)Good.Plank]+=PlanksFor(part.Tool);
                Stock[(int)Good.Stone]+=StoneFor(part.Tool);
                if(part.Iron) Iron++;
            }
            else
            {
                Stock[(int)part.Good]+=part.Count;
                if(part.Good==Good.Log) FirSeeds+=part.Fresh;
                if(part.Good==Good.Grain && part.Fresh>0) { GrainSeeds+=part.Fresh; DeliveredGrain=true; }
            }
        }

        public bool GiveSlot(int index,bool stack=false)
        {
            if (!AtHall || index<0 || index>=PackSize) return false;
            ref var slot=ref Workers[Controlled].Slots[index];
            if (slot.Empty || slot.Tool!=Gear.None) return false;
            Receive(slot.Remove(stack ? slot.Count : 1));
            return true;
        }

        public bool DepositAll()
        {
            if (!AtHall) return false;
            bool any=false;
            for(int i=0;i<PackSize;i++) any|=GiveSlot(i,true);
            return any;
        }

        public static int PlanksFor(Gear gear) => gear == Gear.Hammer ? 2 : 1;
        public static int StoneFor(Gear gear) => gear == Gear.Hammer ? 0 : 1;

        public bool CanEquip(Gear gear)
        {
            if (!AtHall || gear<=Gear.None || gear>Gear.Pickaxe) return false;
            Worker w=Workers[Controlled];
            int planks=PlanksFor(gear), stone=StoneFor(gear);
            if(w.Count(Good.Plank)+SparePlanks<planks || w.Count(Good.Stone)+Available(Good.Stone)<stone) return false;
            // Payment can free the slot for the tool in an otherwise full pack.
            bool ClearsStack(Good good,int amount)
            {
                int first=Array.FindIndex(w.Slots,s=>s.Good==good);
                return first>=0 && w.Slots[first].Count<=amount;
            }
            return w.Packed<PackSize || ClearsStack(Good.Plank,planks) || ClearsStack(Good.Stone,stone);
        }

        public bool Equip(Gear gear)
        {
            if (!CanEquip(gear)) return false;
            Worker w=Workers[Controlled];
            Stock[(int)Good.Plank]-=w.Spend(Good.Plank,PlanksFor(gear));
            Stock[(int)Good.Stone]-=w.Spend(Good.Stone,StoneFor(gear));
            w.Equipped=w.Selected=Array.FindIndex(w.Slots,s=>s.Empty);
            w.Slots[w.Equipped]=new PackSlot {Tool=gear,Count=1};
            return true;
        }

        static int ToolSlot(Worker w) => w.Equipped>=0 ? w.Equipped : Array.FindIndex(w.Slots,s=>s.Empty);
        public bool CanExchangeTool(int other)
        {
            if (!AtHall || other<0 || other>=Workers.Count || other==Controlled) return false;
            Worker a=Workers[Controlled], b=Workers[other];
            return b.Task==Work.Idle && b.X==0 && b.Z==1 && b.Cargo==Good.None &&
                (a.Gear!=b.Gear || a.IronTool!=b.IronTool) && ToolSlot(a)>=0 && ToolSlot(b)>=0;
        }

        public bool ExchangeTool(int other)
        {
            if (!CanExchangeTool(other)) return false;
            Worker a=Workers[Controlled], b=Workers[other];
            int i=ToolSlot(a), j=ToolSlot(b);
            (a.Slots[i],b.Slots[j])=(b.Slots[j],a.Slots[i]);
            a.Equipped=a.Slots[i].Empty ? -1 : i;
            b.Equipped=b.Slots[j].Empty ? -1 : j;
            return true;
        }

        public bool Recycle()
        {
            if (!AtHall) return false;
            Worker w=Workers[Controlled];
            if (w.Equipped<0) return false;
            Receive(w.Slots[w.Equipped].Remove(1));
            w.Equipped=-1;
            return true;
        }
    }
}
