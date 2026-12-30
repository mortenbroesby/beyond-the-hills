using System;

namespace Hills
{
    public partial class Town
    {
        // FreeLogs and MillRoom already exclude this worker's booked log.
        public bool CanCartToMill(Site shed,int millIndex) =>
            Learned(Study.Handcarts) && FreeLogs(shed)>0 && MillRoom(millIndex)>0;

        Site LogSource(Worker w) => Sites.Find(s=>s.X==w.PickupX && s.Z==w.PickupZ &&
            s.Kind==Kind.Woodcutter && s.Complete);

        const int MillSlots=5;
        public int MillCapacity => MillSlots;

        public bool CanDeliverLog(Site s)
        {
            if(!AtGate(s) || s.Suspended || Workers[Controlled].Count(Good.Log)==0) return false;
            if(s.Kind==Kind.Warehouse) return HallRoom()>0;
            if(s.Kind!=Kind.Woodcutter && s.Kind!=Kind.Sawmill) return false;
            int index=Sites.IndexOf(s);
            if(s.Kind==Kind.Sawmill) return index>=0 && MillRoom(index)>0;
            int space=Site.LogCapacity-s.Logs;
            foreach(var w in Workers)
            {
                if(w.SiteIndex!=index) continue;
                if(w.Task==Work.Chop) space--;
                if(w.Cargo==Good.Log) space-=w.LoadCount;
            }
            return space>0;
        }

        public bool DeliverLog(Site s)
        {
            if(!CanDeliverLog(s)) return false;
            var slots=Workers[Controlled].Slots;
            int i=Array.FindIndex(slots,p=>p.Good==Good.Log && p.Fresh>0);
            if(i<0) i=Array.FindIndex(slots,p=>p.Good==Good.Log);
            FirSeeds+=slots[i].Remove(1).Fresh;
            if(s.Kind==Kind.Warehouse) Supply.Deposit(Good.Log,1);
            else
            {
                s.Stores[(int)Good.Log]++;
                if(s.Kind==Kind.Sawmill && s.Logs==1 && s.Shift.Last==SiteActivity.Logs)
                    s.Status="Log received";
            }
            Today.Transfer(Good.Log,1);
            return true;
        }

        public string LogPickupBlock(Site s)
        {
            if(!AtGate(s) || s.Kind!=Kind.Woodcutter) return "Approach rack";
            if(s.Logs==0) return "Rack empty";
            if(FreeLogs(s)<=0) return "Reserved";
            return Workers[Controlled].Room(Good.Log)==0 ? "Pack full" : null;
        }

        public bool TakeLog(Site s)
        {
            if(LogPickupBlock(s)!=null || !Workers[Controlled].Add(Good.Log)) return false;
            s.Stores[(int)Good.Log]--;
            Today.Transfer(Good.Log,-1);
            return true;
        }

        // A shed shares the managed grove with the player. Reserve the destination
        // during travel and check it again before changing the ground.
        bool Claimed(int x, int z)
        {
            if (HasTarget && Parent(TargetGX)==x && Parent(TargetGZ)==z) return true;
            foreach (Worker other in Workers)
                if(other.Task==Work.Garden && Parent(other.PickupX)==x && Parent(other.PickupZ)==z) return true;
                else if ((other.Task==Work.Chop || other.Task==Work.Replant) && other.PickupX==x && other.PickupZ==z) return true;
            return false;
        }

        Plot CutTarget(int cx,int cz)
        {
            Plot closest = null;
            int best = int.MaxValue;
            foreach (Plot tree in Trees)
            {
                int x = Parent(tree.GX), z = Parent(tree.GZ);
                int distance = Math.Abs(x-cx) + Math.Abs(z-cz);
                if (!tree.Ripe || distance >= best || !CanCut(x,z,tree) || AcrossRiver(x,z) || Claimed(x,z) || PendingClear(x,z)) continue;
                best = distance;
                closest = tree;
            }
            return closest;
        }

        public int TreeDistance(int x,int z,int facing)
        {
            var tree=CutTarget(x,z);
            if(tree==null || !Known(Parent(tree.GX),Parent(tree.GZ))) return -1;
            return Math.Abs(Parent(tree.GX)-GateX(x,facing))+Math.Abs(Parent(tree.GZ)-GateZ(z,facing));
        }

        void SendToCut(Site shed,Worker worker,int x,int z)
        {
            worker.Task = Work.Chop;
            worker.PickupX = x;
            worker.PickupZ = z;
            worker.Revision = -1;
            var tree=TreeAt(x,z);
            int work=worker.Gear == Gear.Axe ? (worker.IronTool ? 12 : 24) : 40;
            worker.Timer=VillageWork(worker,worker.WorkTicks(Gear.Axe,work+tree.ExtraStrikes*StrikeTicks));
            worker.Status="Felling "+tree.Species.ToString().ToLowerInvariant();
            shed.Status = worker.Name + " · " + worker.Status;
        }

        bool ForestJob(Site shed, Worker worker)
        {
            Plot closest=CutTarget(shed.X,shed.Z);
            if (closest == null) return false;
            SendToCut(shed,worker,Parent(closest.GX),Parent(closest.GZ));
            return true;
        }

        void FetchLogs(Worker w,Site s)
        {
            var shed=LogSource(w);
            if(shed==null || shed.Suspended || shed.Logs==0 || NeedsHeatDelivery) { w.GoHome(); return; }
            if(!Walk(w,shed.GateX,shed.GateZ)) return;
            w.CartLog=CanCartToMill(shed,w.SiteIndex);
            w.Cargo=Good.Log;
            shed.Stores[(int)Good.Log]-=w.LoadCount;
            w.Task=Work.HaulLog;
            w.Revision=-1;
            s.Status=w.Status=w.CartLog ? "Cart · 2 logs to mill" : "Hauling to sawmill";
        }

        void DeliverLogs(Worker w,Site s)
        {
            if(!Walk(w,s.GateX,s.GateZ)) return;
            s.Stores[(int)Good.Log]+=w.LoadCount;
            w.CartLog=false;
            w.Cargo=Good.None;
            w.GoHome();
        }

        void WorkGrove(Worker w,Site s)
        {
            int x = w.PickupX, z = w.PickupZ;
            bool plant = w.Task == Work.Replant;
            var tree=TreeAt(x,z);
            var crop=plant ? StandingCrop(s,x,z) : WoodLoad.None;
            if ((plant && crop==WoodLoad.None && !CanReplant(s,x,z)) ||
                (!plant && (!CanCut(x,z,tree) || tree?.Ripe != true)) ||
                (HasTarget && Parent(TargetGX)==x && Parent(TargetGZ)==z))
            {
                w.GoHome();
                return;
            }
            if (!Walk(w,x,z) || --w.Timer > 0) return;
            if(crop!=WoodLoad.None)
            {
                tree.PickedDay=Day;
                w.WoodBasket=crop;
                w.GoHome();
                w.Status="Bringing home "+crop.ToString().ToLowerInvariant();
                return;
            }
            if (plant) { PlantFir(x,z,s); w.GoHome(); return; }
            FellFir(w,x,z);
            w.Task=Work.Out;
            w.Revision=-1;
            s.Status=w.Status="Carrying to rack";
        }
    }
}
