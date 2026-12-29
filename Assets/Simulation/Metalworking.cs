namespace Hills
{
    // One bundle travels with a worker, just like a catch. Logs use normal cargo.
    public enum MetalLoad { None, Charge, Charcoal, Iron }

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

        public bool OrderBatch(int index)
        {
            if(index<=0 || index>=Sites.Count) return false;
            var s=Sites[index];
            if(!s.Complete || s.Suspended || s.BatchOrdered || !HasFuel(s.Kind) ||
                !Unlocked(s.Kind) || Workers.Exists(w=>w.SiteIndex==index && w.Task==Work.Fire)) return false;
            s.BatchOrdered=true;
            s.Status="Waiting for a worker";
            return true;
        }

        public void CancelBatch(int index)
        {
            if(index>0 && index<Sites.Count) Sites[index].BatchOrdered=false;
        }

        void StaffFurnace(Site s,int index,Worker free)
        {
            if(!s.BatchOrdered) { s.Observation=SiteActivity.Order; s.Status="Ready for an order"; return; }
            bool kiln=s.Kind==Kind.Kiln;
            if(!HasFuel(s.Kind))
            {
                s.Observation=kiln ? SiteActivity.Logs : Charcoal<1 ? SiteActivity.Charcoal : SiteActivity.Ore;
                s.Status=kiln?"Needs a hall log":Charcoal<1?"Needs charcoal":"Needs two ore";
                return;
            }
            if(free==null) { s.Observation=SiteActivity.Labour; s.Status="Waiting for a worker"; return; }
            if(kiln)
            {
                Take(Good.Log,1);
                free.Cargo=Good.Log;
            }
            else
            {
                Ore-=2;
                Charcoal--;
                free.Metal=MetalLoad.Charge;
            }
            s.BatchOrdered=false;
            s.Observation=SiteActivity.Delivery;
            free.SiteIndex=index;
            free.Task=Work.Fire;
            free.Revision=-1;
            // The full timer marks an unlit kiln until the first burning tick.
            free.Timer=kiln ? FiringTicks : VillageWork(free,FiringTicks);
            s.Status=free.Status=kiln?"Delivering a log":"Delivering ore and charcoal";
        }

        public Worker FurnaceOperator(Site site)
        {
            foreach(var w in Workers)
                if(w.Task==Work.Fire && Sites[w.SiteIndex]==site && w.X==site.GateX && w.Z==site.GateZ && w.Steps==0)
                    return w;
            return null;
        }

        public bool Firing(Site site) => FurnaceOperator(site)!=null;

        void FireBatch(Worker w)
        {
            Site s=Sites[w.SiteIndex];
            if(!Walk(w,s.GateX,s.GateZ)) return;
            bool kiln=s.Kind==Kind.Kiln;
            if(kiln && w.Timer==FiringTicks)
            {
                bool kindling=Resin>0;
                if(kindling) Resin--;
                w.Timer=VillageWork(w,kindling ? FiringTicks*3/4 : FiringTicks);
            }
            s.Status=w.Status=kiln?"Burning charcoal":"Smelting iron";
            // The wheel does four units of work in three ticks. A motor replaces
            // that drive while supplied, so the two bonuses cannot stack.
            bool motor=!kiln && s.Motor && HasPowerEquipment && driven.Contains(w);
            w.Timer-=motor || (!kiln && w.Timer%4==0 && ForgeWheel(s)) ? 2 : 1;
            if(w.Timer>0) return;
            w.Timer=0;
            w.Cargo=Good.None;
            if(kiln) Today.Consume(Good.Log);
            s.Shift.Made+=kiln ? 2 : 1;
            w.Metal=kiln ? MetalLoad.Charcoal : MetalLoad.Iron;
            w.GoHome();
            w.Status=kiln?"Returning two charcoal":"Returning iron";
        }

        void UnloadMetal(Worker w)
        {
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
                if(w.Metal!=MetalLoad.None && ((uint)w.Metal>(uint)MetalLoad.Iron ||
                    !Learned(Study.Metalworking) || w.Cargo!=Good.None || w.Catch ||
                    (w.Task!=Work.Back && w.Task!=Work.Fire))) return false;
                if(w.Task!=Work.Fire) continue;
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || w.Timer<1 || w.Timer>FiringTicks) return false;
                var s=Sites[w.SiteIndex];
                if(!s.Complete || s.Suspended || s.BatchOrdered || !Furnace(s.Kind)) return false;
                if(s.Kind==Kind.Kiln ? w.Cargo!=Good.Log : w.Metal!=MetalLoad.Charge) return false;
            }
            return true;
        }
    }
}
