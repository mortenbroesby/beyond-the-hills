using System;

namespace Hills
{
    public enum Difficulty { Easy, Normal, Hard }
    public enum Gear { None, Axe, Hammer, Pickaxe, Lantern }

    public partial class Town
    {
        public int Player;
        public bool Temporary;

        public Difficulty Mode=Difficulty.Normal;
        // Centre for siting buildings, gate for travel and deliveries. An unclaimed
        // valley has no destination, so callers must check for a site before routing.
        public int HallX => Sites.Count>0 ? Sites[0].X : 0;
        public int HallZ => Sites.Count>0 ? Sites[0].Z : 0;
        public int HomeX => Sites.Count>0 ? Sites[0].GateX : 0;
        public int HomeZ => Sites.Count>0 ? Sites[0].GateZ : 0;
        public bool HallReady => Sites.Count>0 && Sites[0].Kind==Kind.Hall && Sites[0].Complete;

        // The camp is the delivery point even before the first walls go up.
        public bool FoundHall()
        {
            if(SoloJourney) return false;
            var camp=Sites[0];
            if(HallReady || !camp.Suspended || !CanSpendPlank(Kind.Hall)) return false;
            camp.Suspended=false;
            camp.Status="Waiting for builder";
            PlanningTicks=0;
            return true;
        }

        public static Town NewValley(int seed=0,Valley map=Valley.Meadow,Difficulty mode=Difficulty.Normal)
            => CreateValley(seed,map,mode,true);

        // A settlement can also be exercised independently of the player's adventure.
        public static Town NewSettlement(int seed=0,Valley map=Valley.Meadow,Difficulty mode=Difficulty.Normal)
            => CreateValley(seed,map,mode,false);

        static Town CreateValley(int seed,Valley map,Difficulty mode,bool withHero)
        {
            var valley = new Town { Map=map, Mode=mode, LayoutSeed=seed, PackedSupper=mode!=Difficulty.Hard };
            valley.Cave.Seed=seed;
            foreach(var resident in valley.Workers) resident.Name=valley.ResidentName(resident.Face);
            if(mode==Difficulty.Easy) valley.Bridges.Add(valley.CrossingZ);
            else
            {
                valley.Loose[(int)Good.Plank]=valley.Available(Good.Plank);
                valley.Loose[(int)Good.Stone]=valley.Available(Good.Stone);
                valley.Sites[0]=new Site {Kind=Kind.Hall,Number=1,Suspended=true,Status="Supply camp"};
            }
            // The first three firs can all be at the sawmill by the time the quarry opens.
            foreach(var (x,z) in new[]{(-12,-4),(-11,-5),(-12,-2),(-11,-1),(-12,1),(-11,3),(-12,4),(-10,6)})
                if(valley.Known(x,z) && valley.GardenGround(x,z) && !valley.PlotIn(StepArea(x,z)))
                    valley.Trees.Add(Fir(x,z,true));
            valley.Supply.Deposit(Good.Log,valley.Definition.Logs);
            valley.Supply.Deposit(Good.Stone,valley.Definition.Stone);
            if(withHero)
            {
                valley.Player=valley.Workers.Count;
                valley.Workers.Add(new Worker { Name="Runa", Face=Worker.HeroFace, X=0, Z=1 });
            }
            valley.OpenDay();
            valley.TakeControl(valley.Player);
            valley.SpaceWorkers(true);
            valley.Appoint(MayorSlot);
            return valley;
        }

        public bool PackHarvest;
        void FinishHarvest(Worker w)
        {
            if (!PackHarvest) { w.GoHome(); return; }
            PackHarvest = false;
            if (!w.Add(w.Cargo,1,true)) { w.GoHome(); return; }
            Today.Goods[(int)w.Cargo].Made--; // Harvested directly into the private pack.
            w.Status = "Packed " + w.Cargo;
            w.CarriesSeed = false;
            w.Cargo = Good.None;
        }

        public bool AtHall => Sites.Count>0 && Depth == 0 && Controlled >= 0 && Workers[Controlled].Task == Work.Manual &&
            Parent(Fine(Workers[Controlled].X)) == HomeX && Parent(Fine(Workers[Controlled].Z)) == HomeZ && !HasTarget && Workers[Controlled].Steps==0;

        public int Transferable(Good good) => Supply.Transferable(good,Available(good));

        public bool CanTransfer(Good good,bool toPack,RoomVisit hall=null)
        {
            if(good<=Good.None || good>Good.Gold) return false;
            if(hall==null ? !AtHall : good!=Good.Log || Sites.Count==0 || hall.House!=Sites[0] ||
                hall.House.Kind!=Kind.Hall || !AtDoor(hall.House)) return false;
            Worker w=Workers[Controlled];
            return toPack ? w.Room(good)>0 && Transferable(good)>0 : w.Count(good)>0;
        }

        public bool Transfer(Good good,bool toPack,bool stack=false,RoomVisit hall=null)
        {
            if (!CanTransfer(good,toPack,hall)) return false;
            Worker w=Workers[Controlled];
            if (!toPack)
            {
                // World harvest shortcut gives fresh produce first, even after sorting.
                int i=Array.FindIndex(w.Slots,s=>s.Good==good && s.Fresh>0);
                return GiveFromPack(i>=0 ? i : Array.FindIndex(w.Slots,s=>s.Good==good),stack);
            }
            int limit=stack ? new PackSlot {Good=good}.Limit : 1;
            int amount=Math.Min(limit,Math.Min(Transferable(good),w.Room(good)));
            if (!w.Add(good,amount)) return false;
            Take(good,amount);
            Today.Transfer(good,-amount);
            return true;
        }

        void Receive(PackSlot part)
        {
            // A departing carrier leaves the light at the ruin, never as scrap.
            if(part.Tool==Gear.Lantern) return;
            if(part.IsOre) Ore+=part.Count;
            else if(part.IsBar) Iron+=part.Count;
            else if(part.Tool!=Gear.None)
            {
                Supply.Deposit(Good.Plank,PlanksFor(part.Tool));
                Supply.Deposit(Good.Stone,StoneFor(part.Tool));
                Today.Transfer(Good.Plank,PlanksFor(part.Tool));
                Today.Transfer(Good.Stone,StoneFor(part.Tool));
                if(part.Iron) Iron++;
                if(part.Copper) CopperIngots++;
                if(part.Fit==Fitting.Gold) GoldIngots++;
                if(part.Fit==Fitting.Brass) BrassIngots++;
            }
            else
            {
                Supply.Deposit(part.Good,part.Count);
                Today.Transfer(part.Good,part.Count);
                ReleaseSeeds(part);
            }
        }

        void ReleaseSeeds(PackSlot part)
        {
            if(part.Good==Good.Log) FirSeeds+=part.Fresh;
            if(part.Good==Good.Grain && part.Fresh>0) { GrainSeeds+=part.Fresh; DeliveredGrain=true; }
        }

        public bool GiveSlot(int index,bool stack=false) => AtHall && GiveFromPack(index,stack);

        bool GiveFromPack(int index,bool stack)
        {
            if (index<0 || index>=PackSize) return false;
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

        public readonly struct RecipeQuote
        {
            public readonly Gear Tool;
            public readonly int PackPlanks, PackStone, HallPlanks, HallStone, MissingPlanks, MissingStone;
            public readonly bool AtStation, Reserved, HasRoom;
            // Keep the worker and ingredient stocks in the snapshot so even a
            // still-affordable change needs a fresh confirmation.
            readonly Worker owner;
            readonly int storedPlanks, storedStone, packedPlanks, packedStone;
            public bool Ready => AtStation && HasRoom && MissingPlanks==0 && MissingStone==0;

            internal RecipeQuote(Town t,Gear tool)
            {
                Tool=tool;
                owner=t.Workers[t.Controlled];
                AtStation=t.AtHall;
                int planks=PlanksFor(tool), stone=StoneFor(tool);
                storedPlanks=t.Available(Good.Plank);
                storedStone=stone>0 ? t.Available(Good.Stone) : 0;
                packedPlanks=owner.Count(Good.Plank);
                packedStone=stone>0 ? owner.Count(Good.Stone) : 0;
                PackPlanks=Math.Min(planks,packedPlanks);
                PackStone=Math.Min(stone,packedStone);
                HallPlanks=Math.Min(planks-PackPlanks,t.SparePlanks);
                HallStone=Math.Min(stone-PackStone,t.Supply.SpareStone);
                MissingPlanks=planks-PackPlanks-HallPlanks;
                MissingStone=stone-PackStone-HallStone;
                Reserved=MissingPlanks>0 && storedPlanks>HallPlanks || MissingStone>0 && storedStone>HallStone;
                HasRoom=owner.Packed<PackSize || Clears(owner,Good.Plank,PackPlanks) ||
                    Clears(owner,Good.Stone,PackStone);
            }

            // Payment can free the last slot. Spend consumes the first matching stack first.
            static bool Clears(Worker w,Good good,int amount)
            {
                int first=Array.FindIndex(w.Slots,s=>s.Good==good);
                return first>=0 && w.Slots[first].Count<=amount;
            }
        }

        public RecipeQuote Quote(Gear gear) => Controlled<0 || gear<=Gear.None || gear>Gear.Pickaxe
            ? default : new RecipeQuote(this,gear);
        public bool CanEquip(Gear gear) => Quote(gear).Ready;
        public bool Equip(Gear gear) => Craft(Quote(gear));

        public bool Craft(RecipeQuote cost)
        {
            if(!cost.Ready || !cost.Equals(Quote(cost.Tool))) return false;
            Worker w=Workers[Controlled];
            w.Spend(Good.Plank,cost.PackPlanks);
            w.Spend(Good.Stone,cost.PackStone);
            Take(Good.Plank,cost.HallPlanks);
            Take(Good.Stone,cost.HallStone);
            Today.Consume(Good.Plank,cost.HallPlanks);
            Today.Consume(Good.Stone,cost.HallStone);
            w.Equipped=w.Selected=Array.FindIndex(w.Slots,s=>s.Empty);
            w.Slots[w.Equipped]=new PackSlot {Tool=cost.Tool,Count=1};
            return true;
        }

        static int ToolSlot(Worker w) => w.Equipped>=0 ? w.Equipped : Array.FindIndex(w.Slots,s=>s.Empty);
        public bool CanExchangeTool(int other)
        {
            if (!AtHall || other<0 || other>=Workers.Count || other==Controlled) return false;
            Worker a=Workers[Controlled], b=Workers[other];
            return (b.Task==Work.Idle || b.Task==Work.Standby) && b.X==HomeX && b.Z==HomeZ && b.Cargo==Good.None &&
                (a.Gear!=b.Gear || a.IronTool!=b.IronTool || a.CopperTool!=b.CopperTool || a.Fitted!=b.Fitted) && ToolSlot(a)>=0 && ToolSlot(b)>=0;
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
            if (w.Equipped<0 || w.Gear==Gear.Lantern) return false;
            Receive(w.Slots[w.Equipped].Remove(1));
            w.Equipped=-1;
            return true;
        }
    }
}
