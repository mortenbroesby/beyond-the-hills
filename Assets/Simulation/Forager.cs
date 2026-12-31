using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class BerryPatch
    {
        public const int Ripen=2400;
        public int X,Z,Age;
        public bool Painted,Pending,Picked;
        public bool Ripe => Age>=Ripen;
    }

    public partial class Town
    {
        public int Berries;
        public const int PatchLimit=3;

        // Faces survive a departure that changes the worker list indices.
        public Worker HutWorker(Site hut,bool harvest=false)
        {
            int face=harvest ? hut.HarvestFace : hut.HutFace;
            if(face>=0) foreach(var w in Workers) if(w.Face==face) return w;
            return null;
        }

        public bool HasHut(Worker w,Kind? kind=null)
        {
            foreach(var s in Sites)
                if((s.HutFace==w.Face || s.HarvestFace==w.Face) && (kind==null || s.Kind==kind)) return true;
            return false;
        }

        public bool CanStaffHut(int i) => i>=0 && i<Workers.Count && i!=Controlled &&
            !Workers[i].Adventurer && !Workers[i].Retired && Workers[i].Task!=Work.Studying && !AwayFromVillage(Workers[i]) &&
            Workers[i].BuilderSlot==0 && Workers[i].HaulSlot==0 && !HasHut(Workers[i]);

        public bool AssignHut(int site,int i,bool harvest=false)
        {
            if(site<=0 || site>=Sites.Count || !CanStaffHut(i)) return false;
            Site hut=Sites[site];
            if(hut.Kind is not (Kind.Forager or Kind.Fishery or Kind.Woodcutter or Kind.Forester or Kind.Farm or Kind.Windmill or Kind.Bakery) || !hut.Complete || hut.Suspended) return false;
            if(harvest)
            {
                if(hut.Kind!=Kind.Farm) return false;
                hut.HarvestFace=Workers[i].Face;
                return true;
            }
            Worker prior=HutWorker(hut);
            if(prior!=null && prior.SiteIndex==site && prior.Task is Work.Forage or Work.Fishing) prior.GoHome();
            if(hut.Kind is Kind.Woodcutter or Kind.Forester)
            {
                var busy=Workers.Find(w=>w.SiteIndex==site && w.Task is Work.Chop or Work.Replant or Work.Out);
                if(busy!=null && busy!=Workers[i]) hut.Status="Waiting for "+busy.Name;
            }
            hut.HutFace=Workers[i].Face;
            return true;
        }

        public bool AutomaticWorkshop(int index)
        {
            if(index<=0 || index>=Sites.Count || Sites[index].Kind is not (Kind.Woodcutter or Kind.Forester or Kind.Windmill or Kind.Bakery)) return false;
            Sites[index].HutFace=-1;
            return true;
        }

        public string Profession(Worker worker)
        {
            if(worker.Retired) return "Retired builder";
            if(worker.BuilderSlot>0) return "Builder";
            if(worker.HaulSlot>0) return "Hauler";
            foreach(var s in Sites)
                if(s.HarvestFace==worker.Face) return "Harvester";
                else if(s.HutFace==worker.Face) return s.Kind switch {
                    Kind.Farm=>"Farmer", Kind.Windmill=>"Miller", Kind.Bakery=>"Baker",
                    Kind.Fishery=>"Fisherman", Kind.Forager=>"Forager", Kind.Woodcutter=>"Woodcutter",
                    Kind.Forester=>"Forester", _=>null };
            return null;
        }

        void ReleaseHut(Worker w)
        {
            foreach(var hut in Sites)
            {
                if(hut.HutFace==w.Face) hut.HutFace=-1;
                if(hut.HarvestFace==w.Face) hut.HarvestFace=-1;
            }
        }

        public int WaitingBaskets(Site hut)
        {
            int count=hut.Baskets;
            foreach(var w in Workers)
                if(w.Task==Work.Recover && w.Product==Good.None && w.PickupX==hut.GateX && w.PickupZ==hut.GateZ)
                    count++;
            return count;
        }

        void CollectBaskets(WorkerScheduler carriers)
        {
            int post=PostIndex;
            foreach(var hut in Sites)
            {
                if(hut.Baskets==0) continue;
                bool staffed=false;
                if(post>=0 && Sites[post].Complete && !Sites[post].Suspended)
                    foreach(var w in Workers)
                        if(carriers.IsHauler(w) && !HasHut(w,Kind.Forager) && w.Task!=Work.Studying)
                        {
                            staffed=true;
                            break;
                        }
                foreach(var carrier in Workers)
                {
                    if(carrier.Task!=Work.Idle || HasHut(carrier,Kind.Forager)) continue;
                    int slot=staffed ? FreeHaulSlot(carrier,carriers) : 0;
                    if(staffed && slot==0) continue;
                    carrier.HaulTrip=slot;
                    // Transfer custody to a standard pickup. No material product means a berry basket.
                    carrier.Task=Work.Recover;
                    carrier.Product=Good.None;
                    carrier.PickupX=hut.GateX;
                    carrier.PickupZ=hut.GateZ;
                    carrier.Revision=-1;
                    carrier.Status="Collecting berries";
                    hut.Baskets--;
                    break;
                }
            }
        }

        void StaffForagers()
        {
            for(int i=1;i<Sites.Count;i++)
            {
                var hut=Sites[i];
                if(hut.Kind!=Kind.Forager || !hut.Complete || hut.Suspended) continue;
                if(DayTick>=NightTick) { hut.Status="Resting until dawn"; continue; }
                if(hut.MayorField)
                {
                    hut.MayorField=false;
                    var patch=FoodPlot(hut);
                    if(patch!=null) MarkBushes(i,patch);
                }
                Worker w=HutWorker(hut);
                if(w==null)
                {
                    for(int j=0;j<Workers.Count;j++)
                        if(Workers[j].Task==Work.Idle && CanStaffHut(j) && !IsHauler(Workers[j]))
                        {
                            hut.HutFace=Workers[j].Face;
                            w=Workers[j];
                            break;
                        }
                }
                if(w==null) { hut.Status="Waiting for a villager"; continue; }
                if(Controlled>=0 && Workers[Controlled]==w)
                {
                    hut.Status=w.Task==Work.Forage ? "Returning to hut" : "Under your control";
                    continue;
                }
                if(w.Task==Work.Idle)
                {
                    w.Task=Work.Forage;
                    w.SiteIndex=i;
                    ToPatch(w,hut.GateX,hut.GateZ,"Walking to hut");
                }
                hut.Status=w.Basket ? "Returning to hut" : w.Task==Work.Forage ? w.Status : "Finishing another job";
            }
        }

        bool BerryGround(int x,int z) => Known(x,z) && GardenGround(x,z) &&
            !PlotIn(StepArea(x,z));

        bool HasBush(int x,int z)
        {
            foreach(var s in Sites)
                if(s.Kind==Kind.Forager)
                    foreach(var p in s.Patches)
                        if(p.X==x && p.Z==z) return true;
            return false;
        }

        // A two-by-two patch with one open corner. Try each elbow and orientation
        // in a stable order so a returning worker can complete the same group.
        CropSquare[] BerryGroup(Site hut,bool starter,List<CropSquare> reserved=null)
        {
            int radius=starter ? 4 : 7;
            int dx=hut.GateX-hut.X,dz=hut.GateZ-hut.Z;
            bool Planted(int x,int z)
            {
                if(starter)
                    foreach(var p in hut.Patches)
                        if(!p.Painted && p.X==x && p.Z==z) return true;
                return false;
            }
            var checkedCells=new Dictionary<(int,int),bool>();
            bool Open(int x,int z)
            {
                if(checkedCells.TryGetValue((x,z),out bool open)) return open;
                return checkedCells[(x,z)]=Available(x,z);
            }
            bool Available(int x,int z)
            {
                if(starter && !NearHut(hut,x,z)) return false;
                if(reserved!=null)
                    foreach(var p in reserved)
                        if(Math.Abs(p.X-x)<=1 && Math.Abs(p.Z-z)<=1) return false;
                foreach(var site in Sites)
                    if(site.Kind==Kind.Forager)
                        foreach(var p in site.Patches)
                        {
                            if(starter && site==hut && !p.Painted) continue;
                            if(Math.Abs(p.X-x)<=1 && Math.Abs(p.Z-z)<=1) return false;
                        }
                return BerrySpace(hut,x,z);
            }

            var existing=starter ? Starters(hut) : 0;
            CropSquare[] pair=null;
            int side=((hut.X+hut.Z)&1)==0 ? 1 : -1;
            // Search beside the counter first, then behind it and farther out.
            for(int r=3;r<=radius;r++)
            for(int n=0;n<8*r;n++)
            {
                // Walk each side of the ring from its middle out (0, -1, 1, -2, 2, ...).
                int a=n%(2*r), b=a%2==0 ? a/2 : -(a+1)/2;
                int right=n<2*r ? r : n<4*r ? -r : n<6*r ? b : -b;
                int front=n<2*r ? b : n<4*r ? -b : n<6*r ? -r : r;
                right*=side;
                int x=hut.X+right*dz+front*dx,z=hut.Z-right*dx+front*dz;
                bool centre=Planted(x,z);
                if(!centre && !Open(x,z)) continue;
                for(int sx=-1;sx<=1;sx+=2)
                for(int sz=-1;sz<=1;sz+=2)
                {
                    bool horizontal=Planted(x+sx,z),vertical=Planted(x,z+sz);
                    int members=(centre ? 1 : 0)+(horizontal ? 1 : 0)+(vertical ? 1 : 0);
                    if(members!=existing) continue;
                    bool across=horizontal || Open(x+sx,z),along=vertical || Open(x,z+sz);
                    if(!across && !along) continue;
                    var first=new CropSquare(x,z);
                    var second=new CropSquare(x+sx,z);
                    var third=new CropSquare(x,z+sz);
                    // The initial plan reserves the whole group. On later trips
                    // only the next unplanted square is needed.
                    if(across && along)
                    {
                        if(existing==0) return new[]{first,second,third};
                        return new[]{!centre ? first : !horizontal ? second : third};
                    }
                    if(existing==0) pair ??= new[]{first,across ? second : third};
                    else if(existing==1) pair ??= new[]{!centre ? first : across ? second : third};
                }
            }
            return pair;
        }

        bool BerrySpace(Site hut,int x,int z)
        {
            int dx=x-hut.X,dz=z-hut.Z;
            if(dx==0 && dz*(hut.GateZ-hut.Z)>0 || dz==0 && dx*(hut.GateX-hut.X)>0) return false;
            var cell=StepArea(x,z);
            return Inside(x,z) && Known(x,z) && !WithVerge(Yard(hut.X,hut.Z,hut.Kind,hut.Facing)).Overlaps(cell) &&
                !SiteIn(WithVerge(cell),true) && !CrowdsSquare(cell) && !Claimed(x,z) && !Occupied(cell) && !BoulderAt(x,z) &&
                TravelTime(hut.GateX,hut.GateZ,x,z)>=0;
        }

        CropSquare[] BerryOrders(Site hut)
        {
            var reserved=new List<CropSquare>();
            var starters=BerryGroup(hut,true);
            if(starters!=null) reserved.AddRange(starters);
            int skip=reserved.Count;
            for(int i=0;i<2;i++)
            {
                var group=BerryGroup(hut,false,reserved);
                if(group==null) break;
                reserved.AddRange(group);
            }
            return reserved.Count==skip ? null : reserved.GetRange(skip,reserved.Count-skip).ToArray();
        }

        public string BushIssue(int index,CropSquare[] plan)
        {
            if(index<=0 || index>=Sites.Count) return "Choose a hut";
            var hut=Sites[index];
            if(hut.Kind!=Kind.Forager || !hut.Complete || hut.Suspended) return "Choose an active hut";
            return CheckField(hut,plan,false);
        }

        public bool MarkBushes(int index,params CropSquare[] plan)
        {
            if(BushIssue(index,plan)!=null) return false;
            foreach(var cell in plan)
                Sites[index].Patches.Add(new BerryPatch { X=cell.X,Z=cell.Z,Painted=true,Pending=true });
            return true;
        }

        static bool NearHut(Site hut,int x,int z)
        {
            int dx=x-hut.X,dz=z-hut.Z;
            return dx*dx+dz*dz<=16;
        }

        static int Starters(Site hut)
        {
            int count=0;
            foreach(var p in hut.Patches) if(!p.Painted) count++;
            return count;
        }

        void GrowBerries()
        {
            foreach(var hut in Sites)
            {
                if(hut.Kind!=Kind.Forager) continue;
                for(int i=hut.Patches.Count-1;i>=0;i--)
                {
                    var p=hut.Patches[i];
                    // Cultivated land and deliberate construction take precedence.
                    if(!BerryGround(p.X,p.Z)) hut.Patches.RemoveAt(i);
                    else if(!p.Pending && !p.Ripe) p.Age++;
                }
            }
        }

        static void ToPatch(Worker w,int x,int z,string action)
        {
            w.PickupX=x;
            w.PickupZ=z;
            w.Revision=-1;
            w.Timer=20;
            w.Status=action;
        }

        void Forage(Worker w)
        {
            var hut=Sites[w.SiteIndex];
            if(DayTick>=NightTick && !w.Basket) { w.GoHome(); return; }
            int x=w.PickupX,z=w.PickupZ;
            if(!Walk(w,x,z))
            {
                if(w.Steps==0 && w.Path.Count==0 && w.Revision==MapRevision) w.GoHome();
                return;
            }
            if(--w.Timer>0) return;
            if(x!=hut.GateX || z!=hut.GateZ)
            {
                var patch=hut.Patches.Find(p=>p.X==x && p.Z==z);
                if(patch!=null && patch.Ripe && BerryGround(x,z))
                {
                    patch.Age=0;
                    patch.Picked=true;
                    w.Basket=true;
                    ToPatch(w,hut.GateX,hut.GateZ,"Bringing fruit to hut");
                    return;
                }
                if(patch!=null && patch.Pending && BerryGround(x,z) && !Claimed(x,z))
                    patch.Pending=false;
                else if(patch==null && NearHut(hut,x,z) && Starters(hut)<PatchLimit && BerrySpace(hut,x,z))
                    hut.Patches.Add(new BerryPatch { X=x,Z=z });
                ToPatch(w,hut.GateX,hut.GateZ,"Returning to hut");
                return;
            }

            if(w.Basket) { hut.Baskets++; w.Basket=false; }
            if(Controlled>=0 && Workers[Controlled]==w)
            {
                w.GoHome();
                BeginManual(w);
                return;
            }
            if(DayTick>=NightTick) { w.GoHome(); return; }
            w.Timer=40;
            // Cover tonight and a prospective neighbour's first supper.
            int reserve=SettlementPolicy.BerryReserve(Villagers,BedGoal,FoundedVillage);
            bool full=Berries>=reserve || WaitingBaskets(hut)>=PatchLimit;
            // Keep harvesting during large planting orders, and plant while awaiting pickup.
            if(!full)
                foreach(var p in hut.Patches)
                    if(p.Ripe && TravelTime(x,z,p.X,p.Z)>=0)
                    {
                        ToPatch(w,p.X,p.Z,"Picking berries");
                        return;
                    }
            foreach(var order in hut.Patches)
                if(order.Pending && !Claimed(order.X,order.Z) && TravelTime(x,z,order.X,order.Z)>=0)
                {
                    ToPatch(w,order.X,order.Z,"Planting berries");
                    return;
                }
            if(full) { w.Status="Berry baskets full"; return; }
            if(Starters(hut)<PatchLimit)
            {
                var group=BerryGroup(hut,true);
                if(group!=null)
                {
                    ToPatch(w,group[0].X,group[0].Z,"Planting berries");
                    return;
                }
                w.Status="Need clear ground";
            }
            else w.Status="Berries growing";
        }

        public bool ValidForaging()
        {
            if(Berries<0) return false;
            var faces=new HashSet<int>();
            var used=new HashSet<(int,int)>();
            foreach(var hut in Sites)
            {
                if(hut.Baskets<0 || (hut.Kind==Kind.Forager && WaitingBaskets(hut)>PatchLimit) || hut.Patches==null || hut.HutFace< -1) return false;
                if(hut.HarvestFace< -1) return false;
                if(hut.HarvestFace>=0)
                {
                    var w=HutWorker(hut,true);
                    if(hut.Kind!=Kind.Farm || w==null || w.Adventurer || !hut.Complete || hut.Suspended || !faces.Add(w.Face)) return false;
                }
                if(hut.HutFace>=0)
                {
                    var w=HutWorker(hut);
                    if(hut.Kind is not (Kind.Forager or Kind.Fishery or Kind.Woodcutter or Kind.Forester or Kind.Farm or Kind.Windmill or Kind.Bakery) || w==null || w.Adventurer || !hut.Complete || hut.Suspended || !faces.Add(w.Face)) return false;
                }
                if(hut.Kind!=Kind.Forager || !hut.Complete)
                {
                    if(hut.Baskets!=0 || hut.Patches.Count!=0) return false;
                    continue;
                }
                int starters=0;
                foreach(var p in hut.Patches)
                {
                    if(p==null || !Known(p.X,p.Z) || p.Age<0 || p.Age>BerryPatch.Ripen || !used.Add((p.X,p.Z))) return false;
                    if(!Inside(p.X,p.Z) || !WithinFarm(hut,p.X,p.Z) || InParcel(p.X,p.Z,hut.X,hut.Z)) return false;
                    if(!p.Painted && (++starters>PatchLimit || !NearHut(hut,p.X,p.Z))) return false;
                    if(p.Pending && (!p.Painted || p.Age!=0 || p.Picked)) return false;
                }
            }
            foreach(var w in Workers)
            {
                if(w.Basket && ((w.Task!=Work.Back && w.Task!=Work.Forage) || w.Cargo!=Good.None || w.Catch || w.Metal!=MetalLoad.None)) return false;
                if(w.Task==Work.Fishing && w.SiteIndex!=-1 &&
                    (w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || Sites[w.SiteIndex].Kind!=Kind.Fishery ||
                     HutWorker(Sites[w.SiteIndex])!=w || (Controlled>=0 && Workers[Controlled]==w))) return false;
                if(w.Task!=Work.Forage) continue;
                if(Controlled>=0 && Workers[Controlled]==w && !w.Basket) return false;
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || Sites[w.SiteIndex].Kind!=Kind.Forager || HutWorker(Sites[w.SiteIndex])!=w ||
                    w.Cargo!=Good.None || w.Timer<1 || w.Timer>40 || !Known(w.PickupX,w.PickupZ)) return false;
                var s=Sites[w.SiteIndex];
                if(w.Basket && (w.PickupX!=s.GateX || w.PickupZ!=s.GateZ)) return false;
                if(!WithinFarm(s,w.PickupX,w.PickupZ)) return false;
            }
            return true;
        }
    }
}
