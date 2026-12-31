using System;

namespace Hills
{
    public partial class Town
    {
#if VALLEY_PROFILE
        [NonSerialized] public int DispatchCount, PickupDecisions, PickupClaims;
        [NonSerialized] public long DispatchTicks;
#endif
        // Earlier assignments consume workers and goods before later sites bid.
        void ScheduleWork()
        {
#if VALLEY_PROFILE
            long start=System.Diagnostics.Stopwatch.GetTimestamp();
            DispatchCount++;
#endif
            ScheduleDismantling();
            ScheduleRoomOrders();
            DispatchRecovery();
            StaffForagers();
            for(int order=0;order<Sites.Count;order++)
            {
                var source=Sites[DeliveryIndex(order)];
                if(source.Complete && !source.Suspended && source.Ready!=Good.None && FoodSite(source) && GateReachable(source) &&
                    !BeingFetched(source)) SendFood(source);
            }
            // Forager assignments are final for this pass. Tasks and trips still change.
            var carriers=Roster(true,fixedCrew:true);
            bool reserved=ReserveHaulers;
            var scheduler=reserved ? carriers : Roster(false);
            // Give existing appointments first refusal before general jobs claim idle hands.
            void ResumeAppointment(int i)
            {
                var hut=Sites[i];
                if(hut.HutFace<0 && hut.HarvestFace<0) return;
                if(hut.Kind==Kind.Fishery) StaffHut(hut,i,HutWorker(hut));
                if(hut.Kind is Kind.Woodcutter or Kind.Forester or Kind.Farm or Kind.Windmill or Kind.Bakery) Assign(i,scheduler,true);
            }
            if(Priority>0) ResumeAppointment(Priority);
            for(int i=1;i<Sites.Count;i++)
                if(i!=Priority) ResumeAppointment(i);
            // With two founders the automatic carrier is the only builder while the other tends berries.
            bool share=FoundedVillage && ActiveAdults==2 && !Workers.Exists(w=>w.HaulSlot>0);
            var relief=share ? Roster(false) : scheduler;
            bool directed=DispatchProjects(relief);
            bool foraging=share && Workers.Exists(w=>w.Task==Work.Forage);
            CollectBaskets(carriers);
            DispatchHall(carriers);
            StaffMachines(scheduler,carriers);
            DispatchTimber(carriers);
            StaffBench(scheduler);

            if (!HallReady) Assign(0, scheduler);
            if (Priority > 0 && (!directed || Sites[Priority].Complete)) Assign(Priority, scheduler);
            // The automatic carrier can saw the first load while the other founder cuts timber.
            if(share && Priority==0)
                for(int i=1;i<Sites.Count;i++)
                    if(Sites[i].Kind==Kind.Sawmill && Sites[i].Complete && Sites[i].Logs>0)
                        Assign(i,relief);
            // Give the oven spare hands before routine jobs when the next meal is short.
            bool needsBread=!PackedSupper && Available(Good.Bread)<SupperCost;
            int supply=-1;
            if(needsBread)
            {
                for(int i=1;i<Sites.Count;i++)
                    if(i!=Priority && Sites[i].Complete && Sites[i].Kind==Kind.Bakery) Assign(i,scheduler);
                if(!directed) supply=FirstBreadProjectNeedingStone();
                if(supply>0) Assign(supply,scheduler);
            }
            // Restore a depleted grove before an open-ended quarry job takes the last hand.
            int renewal=Trees.Count<3 && FirSeeds>0 ?
                Sites.FindIndex(s=>s.Kind==Kind.Forester && s.Complete && s.GroveSet && !s.Suspended) : -1;
            if(renewal>0 && renewal!=Priority) Assign(renewal,relief);
            // Relief includes anyone the regular roster could offer, plus a shared carrier.
            ulong searches=relief.RoutineSearchMask();
            int advanced=-1;
            bool considerRelief=searches==ulong.MaxValue;
            for (int i = 1; i < Sites.Count; i++)
                if (i != Priority && i!=renewal && i!=supply && i!=advanced && (!directed || Sites[i].Complete) &&
                    !(needsBread && Sites[i].Complete && Sites[i].Kind==Kind.Bakery))
                {
                    // Preserve earlier farm and building decisions. Allow one
                    // food or material job to move ahead of competing routine extraction.
                    if(considerRelief && Sites[i].Complete && Sites[i].Kind is Kind.Quarry or Kind.Woodcutter)
                    {
                        int candidate=SupperJob(i,needsBread,scheduler);
                        if(candidate<0) candidate=MaterialJob(i,scheduler);
                        if(candidate<0) considerRelief=false;
                        else if(ExtractionNeedsHand(i,scheduler))
                        {
                            considerRelief=false;
                            advanced=candidate;
                            Assign(advanced,scheduler,advanced:true);
                        }
                    }
                    bool cover=!Sites[i].Complete || (foraging && Sites[i].Kind==Kind.Woodcutter);
                    Assign(i,cover ? relief : scheduler,search:(searches & (1UL << (i & 63)))!=0);
                }
            if(reserved && ActiveAdults>2) HelpStockedWorkshop(carriers);
            RecordShifts();
            Provision(scheduler);
            StartVisit(scheduler);
            FreeTime(scheduler);
#if VALLEY_PROFILE
            DispatchTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-start;
#endif
        }

        // Relief waits for existing work, including output still at the
        // workshop. A loaded carrier alone does not describe the whole queue.
        bool BatchPending(Kind kind,Good product)
        {
            if(Carried(product)>0) return true;
            for(int i=1;i<Sites.Count;i++)
            {
                var site=Sites[i];
                if(site.Kind!=kind || !site.Complete || site.Suspended) continue;
                if(site.Ready==product || Claims.FoodReceiverBusy(i)) return true;
            }
            return false;
        }

        // Trips and normal staffing have had first refusal. An automatic
        // carrier can help for one batch without taking a new appointment.
        void HelpStockedWorkshop(WorkerScheduler carriers)
        {
            Worker helper=null;
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[i];
                if(w.Task!=Work.Idle || w.HaulSlot!=0 || w.HaulTrip!=0 ||
                    FreeHaulSlot(w,carriers)==0 || !CanStaffHut(i)) continue;
                helper=w;
                break;
            }
            if(helper==null) return;

            int oven=-1,mill=-1,saw=-1;
            for(int i=1;i<Sites.Count;i++)
            {
                var s=Sites[i];
                if(s.Observation!=SiteActivity.Labour || !s.Complete || s.Suspended ||
                    s.HutFace>=0 || s.Feeder || s.Ready!=Good.None ||
                    s.Kind is not (Kind.Bakery or Kind.Windmill or Kind.Sawmill)) continue;
                var batch=ProductionCatalog.Batch(s.Output);
                if(s.Stores[(int)batch.Input]<batch.Amount || !GateReachable(s)) continue;
                if(s.Kind==Kind.Bakery && (oven<0 || i==Priority)) oven=i;
                if(s.Kind==Kind.Windmill && (mill<0 || i==Priority)) mill=i;
                if(s.Kind==Kind.Sawmill && (saw<0 || i==Priority)) saw=i;
            }

            int food=-1;
            if(oven>0 || mill>0)
            {
                int target=WorkSupperTarget();
                if(RehearseSuppers(Villagers,true,target,out _)<target && !BatchPending(Kind.Bakery,Good.Bread))
                {
                    if(oven>0) food=oven;
                    else if(Available(Good.Flour)==0 && !BatchPending(Kind.Windmill,Good.Flour) &&
                        Sites.Exists(s=>s.Kind==Kind.Bakery && s.Observation==SiteActivity.Flour))
                        food=mill;
                }
            }
            if(saw>0 && (food<0 || saw==Priority) && ProjectShortage()==Good.Plank &&
                !BatchPending(Kind.Sawmill,Good.Plank))
                Assign(saw,carriers,helper:helper);
            else if(food>0) Assign(food,carriers,helper:helper);
        }

        // A paused or already staffed extractor cannot take a farmer's turn.
        // Leave collection of finished output in its original place too.
        bool ExtractionNeedsHand(int index,WorkerScheduler scheduler)
        {
            var site=Sites[index];
            if(site.Suspended || site.HutFace>=0 || site.Ready!=Good.None || TargetMet(site) ||
                scheduler.Staff(site,index,this).Candidate==null) return false;
            if(site.Kind==Kind.Woodcutter)
                return site.Logs<Site.LogCapacity && CutTarget(site.X,site.Z)!=null;
            var product=site.Output;
            return (product!=Good.Copper || CopperLeft) && !Stocked(index,product) &&
                DeliveryRoom(product)>0 && Supply.HasSpace(product);
        }

        public WorkshopStop ConstructionStop(int index)
        {
            var site=Sites[index];
            if(site.Complete || SoloJourney || site.PersonalHome) return WorkshopStop.None;
            if(site.Suspended) return WorkshopStop.Suspended;
            if(site.Clearing || ConstructionWork.Staged(site)) return WorkshopStop.None;
            // Until the carrier arrives this site cannot dispatch another load.
            var road=Claims.Materials(index);
            if(road.Planks+road.Stone>0) return WorkshopStop.None;
            var bill=new BuildingCost(site.Kind)-new BuildingCost(site.Planks,site.Stones);
            return MissingSupply(index,bill)==Good.None ? WorkshopStop.None : WorkshopStop.Blocked;
        }

        // Only the next undelivered material of a committed project can
        // change the order. Reuse the bill that already deducts outbound loads.
        Good ProjectShortage()
        {
            int first=-1;
            BuildingCost bill=default;
            for(int i=1;i<Sites.Count;i++)
            {
                var site=Sites[i];
                if(site.Complete || site.Suspended || site.Clearing ||
                    first>0 && site.BuildPriority<=Sites[first].BuildPriority) continue;
                var remaining=Supply.Remaining(i);
                if(remaining.Planks+remaining.Stone==0 || !GateReachable(site)) continue;
                first=i;
                bill=remaining;
            }
            return first<0 ? Good.None : MissingSupply(first,bill);
        }

        Good MissingSupply(int index,BuildingCost bill)
        {
            if(bill.Planks>0) return Supply.CanDispatchPlank(index) ? Good.None : Good.Plank;
            int stone=Sites[index].Kind==Kind.Sawmill ? Available(Good.Stone) : Supply.SpareStone;
            return stone>0 ? Good.None : Good.Stone;
        }

        bool NeedsFirewoodCut => Haulers>0 && NeedsHeatDelivery && HallLogSource()==null;

        int MaterialJob(int after,WorkerScheduler scheduler)
        {
            if(!HallReady) return -1;
            var competing=Sites[after].Kind;
            Good need=NeedsFirewoodCut ? Good.Log : ProjectShortage();
            if(need==Good.None || need==Good.Log && competing==Kind.Woodcutter ||
                need==Good.Stone && competing==Kind.Quarry) return -1;

            if(need!=Good.Log)
            {
                if(DeliveryRoom(need)<=0 || !Supply.HasSpace(need)) return -1;
                foreach(var worker in Workers)
                    if(worker.Task==Work.Back && worker.Cargo==need ||
                        worker.Product==need && worker.Task is Work.Out or Work.Processing) return -1;
            }
            if(need==Good.Plank)
            {
                bool emptyMill=false;
                for(int i=1;i<Sites.Count;i++)
                {
                    var mill=Sites[i];
                    if(mill.Kind!=Kind.Sawmill || !mill.Complete || mill.Suspended ||
                        !GateReachable(mill)) continue;
                    if(mill.Ready==Good.Plank) return -1;
                    if(Stocked(i,Good.Plank)) continue;
                    // Only staffed saws can fetch unreserved logs from the hall.
                    if(mill.Logs==0 && (mill.Feeder || WorkshopLogs==0)) { emptyMill=true; continue; }
                    if(mill.Feeder || mill.HutFace>=0 || i<=after || i==Priority) continue;
                    if(scheduler.Staff(mill,i,this).Candidate!=null) return i;
                }
                if(!emptyMill || Haulers==0 || competing==Kind.Woodcutter || HallLogSource()!=null ||
                    Workers.Exists(w=>w.Task is Work.FetchLog or Work.HaulLog)) return -1;
            }
            return ExtractorJob(after+1,need==Good.Stone ? Kind.Quarry : Kind.Woodcutter,scheduler);
        }

        int ExtractorJob(int start,Kind kind,WorkerScheduler scheduler)
        {
            for(int i=start;i<Sites.Count;i++)
            {
                var site=Sites[i];
                if(i!=Priority && site.Complete && site.Kind==kind &&
                    (kind!=Kind.Quarry || site.Output==Good.Stone) &&
                    ExtractionNeedsHand(i,scheduler) && GateReachable(site)) return i;
            }
            return -1;
        }

        int SupperJob(int after,bool urgent,WorkerScheduler scheduler)
        {
            // In a shortage the ovens have already had first refusal this tick.
            if(urgent)
                return Sites.Exists(s=>s.Kind==Kind.Bakery && s.Observation==SiteActivity.Flour)
                    ? SupperMill(after) : -1;

            if(!Sites.Exists(s=>s.Kind==Kind.Bakery && s.Complete && !s.Suspended)) return -1;
            int target=WorkSupperTarget();
            int covered=RehearseSuppers(Villagers,true,target,out _);
            if(covered>=target || Carried(Good.Bread)>0 || !Supply.HasSpace(Good.Bread)) return -1;

            // Only the optional third supper yields to an actionable heating gap.
            if(covered==2 && NeedsFirewoodCut)
            {
                int cutter=ExtractorJob(after,Kind.Woodcutter,scheduler);
                if(cutter>=after) return cutter==after ? -1 : cutter;
            }

            int oven=-1,stocked=-1;
            for(int i=1;i<Sites.Count;i++)
            {
                var site=Sites[i];
                if(site.Kind!=Kind.Bakery || !site.Complete || site.Suspended) continue;
                if(site.Ready==Good.Bread || Claims.FoodReceiverBusy(i)) return -1;
                if(site.HutFace>=0 || Stocked(i,Good.Bread) || !GateReachable(site)) continue;
                if(oven<0) oven=i;
                if(stocked<0 && site.Stores[(int)Good.Flour]>0) stocked=i;
            }
            if(oven<0) return -1;
            if(stocked>0) oven=stocked;
            else if(Available(Good.Flour)==0) return SupperMill(after);
            return oven>after && oven!=Priority ? oven : -1;
        }

        int SupperMill(int after)
        {
            if(Carried(Good.Flour)>0) return -1;
            int fromHall=-1,stocked=-1;
            for(int i=1;i<Sites.Count;i++)
            {
                var mill=Sites[i];
                if(mill.Kind!=Kind.Windmill || !mill.Complete || mill.Suspended) continue;
                // Do not accelerate a second batch while flour is on its way.
                if(mill.Ready==Good.Flour || Claims.FoodReceiverBusy(i)) return -1;
                if(i<=after || i==Priority || mill.HutFace>=0 || TargetMet(mill) || !GateReachable(mill)) continue;
                if(mill.Stores[(int)Good.Grain]>0)
                {
                    if(stocked<0) stocked=i;
                }
                else if(fromHall<0) fromHall=i;
            }
            if(stocked>0) return stocked;
            return fromHall>0 && Available(Good.Grain)>0 ? fromHall : -1;
        }

        // Never move a mill or bakery ahead of an earlier construction order.
        int FirstBreadProjectNeedingStone()
        {
            int first=Sites.FindIndex(s=>!s.Complete);
            if(first<=0 || first==Priority) return -1;
            var site=Sites[first];
            if(site.Kind is not (Kind.Windmill or Kind.Bakery) || site.Planks==0) return -1;
            return site.Stones<StoneCost(site.Kind) ? first : -1;
        }

        // A capturing predicate here allocates even on sites with no output.
        bool BeingFetched(Site source)
        {
            foreach(var worker in Workers) if(Fetching(worker,source)) return true;
            return false;
        }

        WorkerScheduler Roster(bool reserveCrew,bool fixedCrew=false) =>
            new WorkerScheduler(Workers, Adults, Controlled, reserveCrew ? CrewSize : 0,fixedCrew);

        WorkerScheduler DispatchRoster() => Roster(ReserveHaulers);

        bool ReserveHaulers => Haulers > 0 && WorkingPopulation > 1 &&
            (Machines.Exists(m=>!m.Suspended && m.Ordered>0) ||
            Sites.Exists(s=>s.Feeder && !s.Suspended && (s.Ready!=Good.None || s.Logs<MillSlots)) ||
            Sites.Exists(s => s.Kind == Kind.Woodcutter && s.Complete && !s.Suspended) &&
            (HallPriority || NeedsHeatDelivery || NeedsBenchLog || Sites.Exists(s => s.Kind == Kind.Sawmill && s.Complete && !s.Suspended)));

        int FreeLogs(Site shed) => Claims.FreeLogs(shed);

        // Visit the preferred stop once, then the remaining stops in their original order.
        int DeliveryIndex(int order) => order==0 ? HaulPriority : order<=HaulPriority ? order-1 : order;

        public Site UnclaimedFlour()
        {
            foreach(var s in Sites)
                if(s.Kind==Kind.Windmill && s.Complete && !s.Suspended && s.Ready==Good.Flour && !BeingFetched(s))
                    return s;
            return null;
        }

        public bool WaitingForFlour(int index)
        {
            var oven=Sites[index];
            return oven.Kind==Kind.Bakery && oven.Complete && !oven.Suspended && oven.Ready==Good.None &&
                oven.Stores[(int)Good.Flour]<ProductionCatalog.Batch(Good.Bread).Amount &&
                !Claims.FoodReceiverBusy(index) && Supply.HasSpace(Good.Bread) && !Stocked(index,Good.Bread);
        }

        bool Stocked(int index,Good good)
        {
            var s=Sites[index];
            if(s.StockTarget>0) return TargetMet(s);
            return Priority!=index && Available(good)>=2*ProductionCatalog.Item(good).Stack;
        }

        Site TimberRack(int gateX,int gateZ)
        {
            Site source=null;
            int distance=int.MaxValue;
            for(int j=1;j<Sites.Count;j++)
            {
                var shed=Sites[j];
                if(shed.Kind!=Kind.Woodcutter || !shed.Complete || shed.Suspended || shed.Logs==0) continue;
                int available=FreeLogs(shed);
                int trip=Math.Abs(shed.GateX-gateX)+Math.Abs(shed.GateZ-gateZ);
                if(available<=0 || !GateReachable(shed)) continue;
                if(j==HaulPriority) { source=shed; break; }
                if(trip<distance) { source=shed; distance=trip; }
            }
            return source;
        }

        public (Kind source,int distance) LogDistance(int x,int z,int facing)
        {
            int gx=GateX(x,facing),gz=GateZ(z,facing);
            var source=WorkshopLogs>0 ? Sites[0] : TimberRack(gx,gz);
            return source==null ? (Kind.Woodcutter,-1) :
                (source.Kind,Math.Abs(source.GateX-gx)+Math.Abs(source.GateZ-gz));
        }

        void DispatchTimber(WorkerScheduler carriers)
        {
            if(Haulers==0 || !Supply.HasSpace(Good.Plank)) return;
            // Deliver finished boards and first loads before topping up spare racks.
            for(int pass=0;pass<2;pass++)
            for(int order=0;order<Sites.Count;order++)
            {
                int i=DeliveryIndex(order);
                var mill=Sites[i];
                if(mill.Kind!=Kind.Sawmill || !mill.Complete || mill.Suspended) continue;
                bool boards=mill.Feeder && mill.Ready==Good.Plank;
                bool topUp=mill.Logs>0 && !boards;
                if(topUp!=(pass==1)) continue;
                if(boards ? DeliveryRoom(Good.Plank)<=0 :
                    mill.Logs>=MillCapacity || Stocked(i,Good.Plank) || NeedsHeatDelivery) continue;
                if(Claims.TimberStopBusy(i) || !GateReachable(mill)) continue;
                bool hall=!boards && WorkshopLogs>0;
                if(hall && !mill.Feeder) continue; // Staffed operators carry their own hall input.
                var (porter,slot)=FreePorter(carriers,excludeHuts:false);
                if(porter==null) return;
                if(boards)
                {
                    porter.Task=Work.Out;
                    porter.Product=Good.Plank;
                    porter.Status="Collecting planks";
                }
                else if(hall)
                {
                    Supply.Withdraw(Good.Log,1);
                    porter.Cargo=Good.Log;
                    porter.Task=Work.HaulLog;
                    porter.Status="Log to sawmill";
                }
                else
                {
                    var source=TimberRack(mill.GateX,mill.GateZ);
                    if(source==null) continue;
                    // A working saw has its next load. Leave a small rack for the
                    // resident's two mine braces and fuel before prefetching more.
                    if(!mill.Feeder && (mill.Logs>=ProductionCatalog.Batch(Good.Plank).Amount ||
                        mill.Ready!=Good.None) && FreeLogs(source)<=4) continue;
                    porter.Task=Work.FetchLog;
                    porter.PickupX=source.X;
                    porter.PickupZ=source.Z;
                    porter.Status="Collecting a log";
                }
                porter.HaulTrip=slot;
                porter.SiteIndex=i;
                porter.Revision=-1;
                mill.Status=porter.Status;
            }
        }

        void ObserveFeeder(Site s,int index)
        {
            if(s.Observation.HasValue) return;
            if(s.Ready!=Good.None) { s.Observation=SiteActivity.Pickup; s.Status="Boards ready"; }
            else if(s.Logs==0) { s.Observation=SiteActivity.Logs; s.Status="Needs logs"; }
            else if(s.FeedTicks==0 && Stocked(index,Good.Plank))
            { s.Observation=SiteActivity.Target; s.Status="Stocked"; }
            else if(s.FeedTicks==0 && DeliveryRoom(Good.Plank)<FeedYield)
            { s.Observation=SiteActivity.Full; s.Status="Make room for planks"; }
            else { s.Observation=SiteActivity.Paused; s.Status="Waiting for power"; }
        }

        void Assign(int index, WorkerScheduler scheduler,bool appointment=false,bool search=true,Worker helper=null,bool advanced=false)
        {
            Site s = Sites[index];
            if(s.Complete && !appointment && (s.Kind==Kind.Forager || s.Kind!=Kind.Farm && s.HutFace>=0)) return;
            if (s.Suspended) { s.Observation=SiteActivity.Paused; return; }
            if(s.Feeder) { ObserveFeeder(s,index); return; }
            if(s.Kind==Kind.School && s.Complete)
            {
                s.Status=Scholar<0 ? "Awaiting scholar" : ScholarPresent ? "Studying" : "Scholar en route";
                return;
            }
            if(s.Kind==Kind.Sauna && s.Complete)
            {
                s.Status="Open for social time";
                return;
            }
            if(s.Kind==Kind.Warehouse && s.Complete)
            {
                s.Status="Village storage";
                return;
            }
            if (s.IsHome && s.Complete)
            {
                s.Status=s.HomeBeds switch { 6=>"Six beds", 4=>"Four beds", _=>"Two beds" };
                return;
            }
            if(s.Complete && FoodSite(s))
            {
                if(!GateReachable(s)) { s.Observation=SiteActivity.Route; s.Status="No path to gate"; return; }
                if(s.Ready!=Good.None && (s.Kind!=Kind.Farm || !s.HasRootOrder))
                {
                    if(BeingFetched(s)) s.Observation=SiteActivity.Collection;
                    return;
                }
            }
            var (free, assigned, occupant) = search ? scheduler.Staff(s, index, this) : default;
            if (occupant != null)
            {
                if(appointment && s.Kind!=Kind.Farm && occupant.Face!=s.HutFace) s.Status="Waiting for "+occupant.Name;
                if(Tracked(s)) s.Observation=AtWork(s,occupant);
                return;
            }
            free ??= helper;
            if(s.Complete && s.Ready==Good.None && s.Kind!=Kind.Bakery && TargetMet(s) && !s.HasRootOrder)
            {
                s.Observation=SiteActivity.Target;
                s.Status="Target reached";
                return;
            }
            if(s.Complete && s.Kind==Kind.Farm) { AssignField(s,index,free,appointment); return; }
            if(appointment)
            {
                var named=HutWorker(s);
                free=named?.Task==Work.Idle ? named : null;
                if(s.Kind==Kind.Woodcutter && s.Logs>=Site.LogCapacity) { s.Observation=SiteActivity.Rack; s.Status="Rack full"; return; }
                if(free==null)
                {
                    s.Observation=SiteActivity.Labour;
                    s.Status=named?.Task is Work.Rest or Work.Sleeping ? "Resting" : "Finishing another job";
                    return;
                }
            }
            if(s.Complete && s.Kind==Kind.Forester) { StaffGrove(s,index,free); return; }
            if(s.Complete && s.Kind==Kind.Carpenter) { s.Status=free==null?"Waiting for a worker":"Ready for an order"; return; }
            if(s.Complete && s.Kind==Kind.HaulingPost) { s.Status=s.SupplyHall?"Hall first":"Sawmills first"; return; }
            if(s.Complete && s.Kind==Kind.Tavern) { s.Status=s.Furnished?"Tables ready":"Order furniture at carpenter"; return; }
            if(s.Complete && Furnace(s.Kind)) { StaffFurnace(s,index,free); return; }
            if(s.Complete && s.Kind==Kind.Fishery) { StaffHut(s,index,free); return; }
            Good product = Good.None, load = Good.None;
            if (!s.Complete)
            {
                if(s.Clearing)
                {
                    if(assigned>0) return;
                }
                else if (s.Planks < new BuildingCost(s.Kind).Planks) load = Good.Plank;
                else if (s.Stones < StoneCost(s.Kind)) load = Good.Stone;
                if(load==Good.Stone && s.Kind!=Kind.Sawmill && Supply.SpareStone==0 && Available(load)>0)
                {
                    s.Status="Stone protected for sawmill";
                    return;
                }
                if (load == Good.Plank && !Supply.CanDispatchPlank(index))
                {
                    s.Status = Available(load) == 0 ? "Needs plank" : "Planks protected for timber";
                    return;
                }
            }
            else
            {
                product = s.Ready!=Good.None ? s.Ready : s.Output;
                if(product==Good.Copper && s.Ready==Good.None && !CopperLeft)
                {
                    s.Observation=SiteActivity.Ore;
                    s.Status=Veins[0]==0 ? "First seam empty" : "Last ore claimed";
                    return;
                }
                if(s.Kind==Kind.Quarry && DeliveryRoom(product)<=0)
                {
                    s.Observation=SiteActivity.Full;
                    s.Status="Store full";
                    return;
                }
                if (s.Ready == Good.None)
                {
                    if(product==Good.Bread && TargetMet(s))
                    {
                        s.Status="Target reached";
                        s.Observation=SiteActivity.Target;
                        return;
                    }
                    bool full=product!=Good.Log && !Supply.HasSpace(product);
                    if (product!=Good.Log && (full || Stocked(index,product)) &&
                        (product!=Good.Flour || Customer(s,product)<0))
                    {
                        s.Observation=full ? SiteActivity.Full : SiteActivity.Stocked;
                        s.Status = full ? "Store full" : "Well stocked";
                        return;
                    }
                    var batch = ProductionCatalog.Batch(product);
                    if (s.Stores[(int)batch.Input] < batch.Amount) load = batch.Input;
                }
            }
            if (load != Good.None && (load==Good.Log ? WorkshopLogs : Available(load)) == 0)
            {
                s.Observation=load==Good.Log ? SiteActivity.Logs : load==Good.Grain ? SiteActivity.Grain : SiteActivity.Flour;
                s.Status = load switch
                {
                    Good.Log => Available(load)>0 ? "Logs for heating" : "Needs Log",
                    Good.Grain => "Needs Grain",
                    Good.Flour => "Needs Flour",
                    Good.Stone => "Needs Stone",
                    Good.Plank => "Needs Plank",
                    _ => "Needs " + load
                };
                return;
            }
            if(!s.Complete && BuilderLimit>0 && ActiveBuilders>=BuilderLimit)
            {
                if(assigned==0) s.Status="Village crew busy";
                return;
            }
            if (free == null)
            {
                if(assigned>0) return;
                s.Observation=SiteActivity.Labour;
                s.Status = !s.Complete && load==Good.None ? "Waiting for builder" : "Waiting for carrier";
                return;
            }
            if(!s.Complete && index!=0 && !GateReachable(s))
            {
                s.Observation=SiteActivity.Route; s.Status="No path to gate";
                return;
            }
            if(product==Good.Log && s.Logs>=Site.LogCapacity) { s.Observation=SiteActivity.Rack; s.Status="Rack full"; return; }
            if (product == Good.Log && !ForestJob(s, free))
            {
                s.Observation=SiteActivity.Trees;
                s.Status = Trees.Count > 0 ? "Waiting for mature trees" :
                    "Plant a grove at a forester’s lodge";
                return;
            }
            // Only the last delivery stays to build. Loans leave the stockyard with workers.
            if(!s.Clearing && ConstructionWork.Staged(s,load)) SiteWork.BorrowHammer(this,free);
            if(Tracked(s)) s.Observation=load!=Good.None ? SiteActivity.Delivery : SiteActivity.Collection;
            if (load != Good.None) Take(load, 1);
            if (product != Good.Log) free.Task = Work.Out;
            // Capture the decision once. Later deliveries can change the
            // live forecast before this worker reaches the destination.
            free.Purpose=helper==free ? WorkPurpose.Help : !advanced ? WorkPurpose.None : s.Kind switch
            {
                Kind.Windmill or Kind.Bakery => WorkSupperTarget()==3 && LoavesShortForTwo()==0 ?
                    WorkPurpose.Winter : WorkPurpose.Supper,
                Kind.Woodcutter when NeedsFirewoodCut => WorkPurpose.Heat,
                _ => WorkPurpose.Build
            };
            free.Cargo = load;
            free.Product = product;
            free.SiteIndex = index;
            free.Revision = -1;
            if (product == Good.Log) return;
            if(s.Clearing) { s.Status=free.Status="Heading to clear "+s.Kind+" site"; return; }
            free.Status = load == Good.None ? "Walking to " + s.Kind : "Delivering " + load;
            s.Status = !s.Complete && load!=Good.None ? free.Name+" bringing "+load : free.Name+" en route";
        }
    }
}
