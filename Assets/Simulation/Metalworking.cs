namespace Hills
{
    // One bundle travels with a worker, just like a catch. Logs use normal cargo.
    public enum MetalLoad { None, Charge, Charcoal, Iron, Ore, Fuel }

    public partial class Town
    {
        public int Charcoal;
        const int FiringTicks=120;
        public static bool Furnace(Kind kind) => kind==Kind.Kiln || kind==Kind.Blacksmith;
        public bool HasFuel(Kind kind) => kind==Kind.Kiln ? WorkshopLogs>0 :
            kind==Kind.Blacksmith && Charcoal>0 && Ore>=2;

        // The wheel sits on the left of the open front, one cell outside the yard.
        public bool ForgeWheel(Site s) => s.Kind==Kind.Blacksmith && ForgeWheel(s.X,s.Z,s.Facing);

        public bool ForgeWheel(int x,int z,int facing)
        {
            x+=facing==0 ? -2 : facing==2 ? 2 : 0;
            z+=facing==1 ? -2 : facing==3 ? 2 : 0;
            return x>=-MapRadius && x<=MapMaxCoord && z>=-MapRadius && z<=MapMaxCoord &&
                RiverDistance(x,z)==0 && !Bridges.Contains(z);
        }

        public const int ForgeCapacity=6;
        public int QueueSize(Site s) => System.Math.Min(3,System.Math.Min(Charcoal,(s.ForgeOre+Ore)/2));
        public bool QueueForge(int index)
        {
            if(index<=0 || index>=Sites.Count) return false;
            var s=Sites[index];
            if(s.Kind!=Kind.Blacksmith || !s.Complete || s.Suspended || !Unlocked(s.Kind) ||
               s.BatchOrdered || s.ForgeOutput || s.ForgeQueue>0 || QueueSize(s)<2 ||
               Workers.Exists(w=>w.SiteIndex==index && w.Task==Work.Fire)) return false;
            s.ForgeQueue=QueueSize(s);
            s.Status="Waiting for ore";
            return true;
        }

        public bool HasFuel(Site s) => s.Kind==Kind.Blacksmith ? QueueSize(s)>0 : HasFuel(s.Kind);

        public bool ForgeRoom(Site s) => s.ForgeOre+(Workers.Exists(w=>w.Metal==MetalLoad.Ore &&
            w.Task==Work.Fire && w.SiteIndex==Sites.IndexOf(s)) ? 2 : 0)<ForgeCapacity;

        public bool LoadForge(Site s)
        {
            if(!AtGate(s) || s.Kind!=Kind.Blacksmith || s.Suspended || !ForgeRoom(s) ||
                Workers[Controlled].Ore<2 || !Unlocked(s.Kind)) return false;
            SlotInventory.Withdraw(Workers[Controlled].Slots,new PackSlot {IsOre=true},2);
            s.ForgeOre+=2;
            return true;
        }

        public bool TakeForgeIron(Site s)
        {
            if(!AtGate(s) || s.Kind!=Kind.Blacksmith || !s.ForgeOutput ||
               !SlotInventory.AddStack(Workers[Controlled].Slots,new PackSlot {IsBar=true,Count=1})) return false;
            s.ForgeOutput=false;
            int index=Sites.IndexOf(s);
            foreach(var w in Workers)
                if(w.SiteIndex==index && w.Task==Work.Fire && w.Metal==MetalLoad.None)
                    w.GoHome();
            return true;
        }

        public bool OrderBatch(int index)
        {
            if(index<=0 || index>=Sites.Count) return false;
            var s=Sites[index];
            if(!s.Complete || s.Suspended || s.BatchOrdered || s.ForgeOutput || s.ForgeQueue>0 || !HasFuel(s) ||
                !Unlocked(s.Kind) || Workers.Exists(w=>w.SiteIndex==index && w.Task==Work.Fire)) return false;
            s.BatchOrdered=true;
            s.Status="Waiting for a worker";
            return true;
        }

        public void CancelBatch(int index)
        {
            if(index<=0 || index>=Sites.Count) return;
            Sites[index].BatchOrdered=false;
            Sites[index].ForgeQueue=0;
        }

        void StaffFurnace(Site s,int index,Worker free)
        {
            if(!s.BatchOrdered && s.ForgeQueue==0 && !s.ForgeOutput) { s.Observation=SiteActivity.Order; s.Status="Ready for an order"; return; }
            bool kiln=s.Kind==Kind.Kiln;
            if(!s.ForgeOutput && !HasFuel(s))
            {
                s.Observation=kiln ? SiteActivity.Logs : Charcoal<1 ? SiteActivity.Charcoal : SiteActivity.Ore;
                s.Status=kiln?"Needs a hall log":Charcoal<1?"Needs charcoal":"Needs two ore";
                return;
            }
            if(free==null) { s.Observation=SiteActivity.Labour; s.Status="Waiting for a worker"; return; }
            // The input chest is stocked in pairs. A queued delivery reserves
            // two free spaces until the carrier reaches the gate.
            bool stock=s.ForgeQueue*2>s.ForgeOre && Ore>=2 && !s.ForgeOutput;
            if(s.ForgeOutput) free.Metal=MetalLoad.None;
            else if(stock)
            {
                Ore-=2;
                free.Metal=MetalLoad.Ore;
            }
            else if(kiln)
            {
                Take(Good.Log,1);
                free.Cargo=Good.Log;
            }
            else
            {
                if(s.ForgeOre>=2) free.Metal=MetalLoad.Fuel;
                else { Ore-=2; free.Metal=MetalLoad.Charge; }
                Charcoal--;
                if(s.ForgeQueue>0) s.ForgeQueue--;
            }
            if(!s.ForgeOutput) s.BatchOrdered=false;
            s.Observation=SiteActivity.Delivery;
            free.SiteIndex=index;
            free.Task=Work.Fire;
            free.Revision=-1;
            // The full timer marks an unlit kiln until the first burning tick.
            bool lesson=free.ForgeLesson && free.Metal is MetalLoad.Charge or MetalLoad.Fuel;
            free.Timer=kiln ? FiringTicks : VillageWork(free,lesson ? FiringTicks*9/10 : FiringTicks);
            s.Status=free.Status=s.ForgeOutput?"Collecting iron":stock?"Stocking ore":
                free.Metal==MetalLoad.Fuel?"Delivering charcoal":kiln?"Delivering a log":"Delivering ore and charcoal";
        }

        public Worker FurnaceOperator(Site site)
        {
            foreach(var w in Workers)
                if(w.Task==Work.Fire && (site.Kind==Kind.Kiln || w.Metal==MetalLoad.Charge) && Sites[w.SiteIndex]==site && w.X==site.GateX && w.Z==site.GateZ && w.Steps==0)
                    return w;
            return null;
        }

        public bool Firing(Site site) => FurnaceOperator(site)!=null;

        void FireBatch(Worker w)
        {
            Site s=Sites[w.SiteIndex];
            if(!Walk(w,s.GateX,s.GateZ)) return;
            bool kiln=s.Kind==Kind.Kiln;
            if(w.Metal==MetalLoad.Ore)
            {
                s.ForgeOre+=2;
                w.Metal=MetalLoad.None;
                w.GoHome();
                return;
            }
            if(w.Metal==MetalLoad.Fuel)
            {
                s.ForgeOre-=2;
                w.Metal=MetalLoad.Charge;
            }
            if(s.ForgeOutput)
            {
                if(--w.Timer>0) return;
                s.ForgeOutput=false;
                w.Metal=MetalLoad.Iron;
                w.GoHome();
                w.Status="Returning iron";
                return;
            }
            if(kiln && w.Timer==FiringTicks)
            {
                bool kindling=Resin>0;
                if(kindling) Resin--;
                w.Timer=VillageWork(w,kindling ? FiringTicks*3/4 : FiringTicks);
            }
            s.Status=w.Status=kiln?"Burning charcoal":"Smelting iron";
            // The wheel does four units of work in three ticks. A motor replaces
            // that drive while supplied, so the two bonuses cannot stack.
            bool motor=!kiln && (s.Motor || s.Adapter) && HasPowerEquipment && driven.Contains(w);
            w.Timer-=motor || (!kiln && w.Timer%4==0 && ForgeWheel(s)) ? 2 : 1;
            if(w.Timer>0) return;
            w.Timer=0;
            w.Cargo=Good.None;
            if(kiln) Today.Consume(Good.Log);
            s.Shift.Made+=kiln ? 2 : 1;
            if(kiln)
            {
                w.Metal=MetalLoad.Charcoal;
                w.GoHome();
                w.Status="Returning two charcoal";
            }
            else
            {
                s.ForgeOutput=true;
                w.Metal=MetalLoad.None;
                w.Timer=60;
                s.Status=w.Status="Iron ready for collection";
            }
        }

        void UnloadMetal(Worker w)
        {
            if(w.Metal==MetalLoad.Fuel) Charcoal++;
            if(w.Metal==MetalLoad.Ore) Ore+=2;
            if(w.Metal==MetalLoad.Charge) { Ore+=2; Charcoal++; }
            if(w.Metal==MetalLoad.Charcoal) Charcoal+=2;
            if(w.Metal==MetalLoad.Iron) Iron++;
            w.Metal=MetalLoad.None;
        }

        public bool ValidIndustry()
        {
            if((uint)HighlandCuts>RichCuts || (uint)FarBankCuts>RichCuts) return false;
            if(Charcoal<0 || (Charcoal>0 && !Learned(Study.Metalworking))) return false;
            foreach(var s in Sites)
            {
                if(s.ForgeOre!=0 || s.ForgeOutput || s.ForgeQueue!=0)
                {
                    if(s.Kind!=Kind.Blacksmith || !s.Complete || !Learned(Study.Metalworking) ||
                       (uint)s.ForgeOre>ForgeCapacity || s.ForgeOre%2!=0 || (uint)s.ForgeQueue>3 ||
                       s.BatchOrdered && s.ForgeOutput || s.ForgeQueue>0 && (s.BatchOrdered || s.Suspended)) return false;
                }
                if(s.BatchOrdered && (!Furnace(s.Kind) || s.Suspended || !s.Complete)) return false;
                if(s.QuarryCuts!=0 && (s.Kind!=Kind.Quarry || !s.Complete || (uint)s.QuarryCuts>Site.QuarryLimit))
                    return false;
                if(s.RichPairReady && (!s.Complete || s.Kind!=Kind.Quarry || s.Ready!=Good.Stone ||
                    s.ReadyCount<2 || s.ReadyCount>3)) return false;
            }
            foreach(var w in Workers)
            {
                if(w.PairedStone && (w.Task!=Work.Back || w.Cargo!=Good.Stone || w.CartLog ||
                    w.Salvaging || !w.Freight.Empty || w.Metal!=MetalLoad.None)) return false;
                if(w.Metal!=MetalLoad.None && ((uint)w.Metal>(uint)MetalLoad.Fuel ||
                    !Learned(Study.Metalworking) || w.Cargo!=Good.None || w.Catch ||
                    (w.Task!=Work.Back && w.Task!=Work.Fire))) return false;
                if(w.Task!=Work.Fire) continue;
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || w.Timer<1 || w.Timer>FiringTicks) return false;
                var s=Sites[w.SiteIndex];
                if(!s.Complete || s.Suspended || s.BatchOrdered || !Furnace(s.Kind)) return false;
                if(s.Kind==Kind.Kiln) { if(w.Cargo!=Good.Log) return false; }
                else if(w.Cargo!=Good.None || !(w.Metal switch {
                    MetalLoad.None=>s.ForgeOutput,
                    MetalLoad.Ore=>!s.ForgeOutput && s.ForgeOre<ForgeCapacity,
                    MetalLoad.Fuel=>!s.ForgeOutput && s.ForgeOre>=2,
                    MetalLoad.Charge=>!s.ForgeOutput,
                    _=>false })) return false;
            }
            return true;
        }
    }
}
