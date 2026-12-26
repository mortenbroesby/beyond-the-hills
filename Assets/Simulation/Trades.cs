namespace Hills
{
    public enum Firewood { Covered, Inbound, Space, Source, Crew, Collecting, PlanCrew }

    public partial class Town
    {
        public int PostIndex => Sites.FindIndex(s=>s.Kind==Kind.HaulingPost);
        bool HallPriority => Sites.Exists(s=>s.Kind==Kind.HaulingPost && s.Complete && !s.Suspended && s.SupplyHall);
        public int FurnishedHomes => Sites.FindAll(s=>s.Kind==Kind.Cottage && s.Furnished).Count;
        static bool FurnitureTrip(Worker w) => w.Task==Work.Joinery || w.Task==Work.DeliverFurniture;
        static bool ForHouse(Worker w,Site s) => FurnitureTrip(w) && w.PickupX==s.X && w.PickupZ==s.Z;

        void RecallFurniture(Site s)
        {
            foreach(var w in Workers) if(ForHouse(w,s)) w.GoHome();
        }

        static bool CanFit(Site s,bool bunks) => s.Complete && !s.Suspended && (bunks ?
            s.Kind==Kind.Cottage && !s.Bunks : (s.Kind==Kind.Cottage || s.Kind==Kind.Tavern) && !s.Furnished);

        public const int NewSetTicks=120;
        public int JoineryTicks(Worker w) => VillageWork(w,NewSetTicks);

        public bool NeedsFurniture(Site s) => CanFit(s,false) && !Workers.Exists(w=>ForHouse(w,s));

        public string BunkIssue(int target) => BunkIssue(target,out _);

        string BunkIssue(int target,out int shop)
        {
            shop=-1;
            if(target<=0 || target>=Sites.Count || !CanFit(Sites[target],true)) return "No upgrade available";
            if(Workers.Exists(w=>ForHouse(w,Sites[target]))) return "Delivery in progress";
            string issue=Unlocked(Kind.Carpenter) ? "Build a carpenter" : "Study Joinery";
            for(int i=1;i<Sites.Count;i++)
            {
                if(Sites[i].Kind!=Kind.Carpenter || !Sites[i].Complete) continue;
                if(Sites[i].Suspended) { if(shop<0) issue="Resume carpenter"; continue; }
                shop=i;
                issue=FurnitureIssue(i);
                if(issue=="") break;
            }
            return issue;
        }

        public bool OrderBunks(int target) => BunkIssue(target,out int shop)=="" && SendOrder(shop,target,true);

        public string FurnitureIssue(int index) => FurnitureIssue(index,out _);

        string FurnitureIssue(int index,out Worker free)
        {
            free=null;
            if(index<=0 || index>=Sites.Count || Sites[index].Kind!=Kind.Carpenter ||
                !Sites[index].Complete || Sites[index].Suspended) return "Shop closed";
            if(SpareFurniture==0 && SparePlanks<1) return "Need a spare plank";
            var staffing=DispatchRoster().Staff(Sites[index],index);
            if(staffing.Occupant!=null) return "Order in progress";
            free=staffing.Candidate;
            return free==null?"Need a free worker":"";
        }

        public bool OrderFurniture(int index,int target) =>
            target>0 && target<Sites.Count && NeedsFurniture(Sites[target]) && SendOrder(index,target,false);

        bool SendOrder(int index,int target,bool bunks)
        {
            if(FurnitureIssue(index,out var w)!="") return false;
            w.DeliverBunks=bunks;
            if(SpareFurniture>0) { SpareFurniture--; w.SalvagedSet=true; }
            else { Take(Good.Plank,1); w.Cargo=Good.Plank; }
            w.PickupX=Sites[target].X;
            w.PickupZ=Sites[target].Z;
            w.SiteIndex=index;
            w.Revision=-1;
            w.Timer=w.SalvagedSet ? 0 : JoineryTicks(w);
            w.Task=w.SalvagedSet ? Work.DeliverFurniture : Work.Joinery;
            Sites[index].Status=w.Status=w.SalvagedSet?"Delivering recovered set":"Bringing a plank";
            return true;
        }

        void Joinery(Worker w)
        {
            var shop=Sites[w.SiteIndex];
            if(w.Task==Work.Joinery)
            {
                if(!Walk(w,shop.GateX,shop.GateZ)) return;
                shop.Status=w.Status=w.DeliverBunks ? "Making bunk beds" : "Making a table and seats";
                if(--w.Timer>0) return;
                w.Task=Work.DeliverFurniture;
                w.Revision=-1;
                shop.Status=w.Status=w.DeliverBunks ? "Delivering bunk beds" : "Delivering furniture";
            }
            var house=Sites.Find(s=>ForHouse(w,s));
            if(house!=null && !Walk(w,house.GateX,house.GateZ)) return;
            if(house!=null && CanFit(house,w.DeliverBunks))
            {
                if(w.DeliverBunks)
                {
                    house.Bunks=true;
                    FillHomes();
                }
                else house.Furnished=true;
                w.SalvagedSet=false;
                if(w.Cargo==Good.Plank) Today.Consume(Good.Plank);
                w.Cargo=Good.None;
            }
            w.GoHome();
        }

        public int FestivalDay;

        public bool SharingBonus(Worker w) => w.SharedDay==Day && DayTick<SupperTick;

        public bool LeadToast(RoomVisit room)
        {
            if(!GuidingHero || FestivalDay==Day || room?.House?.Kind!=Kind.Tavern || !AtDoor(room.House)) return false;
            var first=InsideAtWork(room.House);
            if(first==null) return false;
            var second=InsideAtWork(room.House,first);
            if(second==null || first.SharedDay!=Day || second.SharedDay!=Day) return false;
            FestivalDay=Day;
            first.Toasted=second.Toasted=true;
            return true;
        }

        // All guests are off duty. Only the second arrival can start a meal.
        public string GatheringIssue(int index)
        {
            if(index<=0 || index>=Sites.Count) return "No tavern";
            var s=Sites[index];
            if(s.Kind!=Kind.Tavern || !s.Complete || s.Suspended) return "Tavern closed";
            if(!s.Furnished) return "Needs furniture";
            if(Workers.Exists(w=>w.SiteIndex==index && w.Task==Work.Gather)) return "Guests invited";
            if(DayTick>=SupperTick) return "Opens tomorrow";
            if(Available(Good.Bread)<=SupperCost) return "Need a spare loaf";
            var scheduler=DispatchRoster();
            int idle=0;
            foreach(var w in Workers) if(scheduler.Available(w) && ++idle==2) return "";
            return "Need two free villagers";
        }

        public bool Invite(int index)
        {
            if(GatheringIssue(index)!="") return false;
            var scheduler=DispatchRoster();
            int guests=0;
            foreach(var w in Workers)
            {
                if(!scheduler.Available(w)) continue;
                w.Task=Work.Gather;
                w.SiteIndex=index;
                w.Timer=0;
                w.Revision=-1;
                Sites[index].Status=w.Status="Walking to the tavern";
                if(++guests==2) break;
            }
            return true;
        }

        void Gather(Worker w)
        {
            var s=Sites[w.SiteIndex];
            if(w.Timer>0) { if(--w.Timer==0) w.GoHome(); return; }
            var other=Workers.Find(v=>v!=w && v.Task==Work.Gather && v.SiteIndex==w.SiteIndex);
            if(other==null || DayTick>=SupperTick || Available(Good.Bread)<=SupperCost)
            {
                w.GoHome();
                other?.GoHome();
                return;
            }
            if(!Walk(w,s.GateX,s.GateZ) || other.X!=s.GateX || other.Z!=s.GateZ || other.Steps!=0) return;
            Take(Good.Bread,1);
            Today.Consume(Good.Bread);
            s.Gatherings++;
            w.SharedDay=other.SharedDay=Day;
            w.Timer=other.Timer=FullRest;
            s.Status=w.Status=other.Status="Sharing a loaf";
        }

        int InboundLogs()
        {
            int logs=0;
            foreach(var w in Workers)
                if(w.Task==Work.FetchHall) logs++;
                else if(w.Task==Work.Back && w.Cargo==Good.Log) logs+=w.LoadCount;
            return logs;
        }

        int HallRoom() => SpaceFor(Good.Log)-InboundLogs();

        bool NeedsHeatDelivery => HeatingTrial && HallReady && HeatTarget>Available(Good.Log)+InboundLogs() && HallRoom()>0;

        Site HallLogSource()
        {
            for(int order=0;order<Sites.Count;order++)
            {
                var s=Sites[DeliveryIndex(order)];
                if(s.Kind==Kind.Woodcutter && s.Complete && !s.Suspended && FreeLogs(s)>0 && GateReachable(s)) return s;
            }
            return null;
        }

        public Firewood FirewoodStatus
        {
            get
            {
                int target=HeatTarget;
                int gap=target-Available(Good.Log);
                // A stocked reserve can still run out before spring. Staffing now
                // leaves dispatch and the three-night storage limit unchanged.
                if(target>0 && gap<=0 && Haulers==0 && HallReady &&
                    WinterOutlook().LogsMissing>InboundLogs() && HallLogSource()!=null)
                    return Firewood.PlanCrew;
                if(gap<=0) return Firewood.Covered;
                if(gap<=InboundLogs()) return Firewood.Inbound;
                if(!HallReady || HallRoom()<=0) return Firewood.Space;
                if(HallLogSource()==null) return Firewood.Source;
                return Haulers==0 ? Firewood.Crew : Firewood.Collecting;
            }
        }

        public bool RestoreFirewoodCrew() => (FirewoodStatus is Firewood.Crew or Firewood.PlanCrew) && SetHaulers(1);

        void DispatchHall()
        {
            if(Haulers==0) return;
            bool post=HallPriority;
            if(!post && !NeedsHeatDelivery && !NeedsBenchLog) return;
            int index=post ? PostIndex : 0;
            foreach(var w in Workers)
            {
                if(w.Task!=Work.Idle) continue;
                int slot=FreeHaulSlot(w);
                if(slot==0) continue;
                if(HallRoom()<=0 || (!post && !NeedsHeatDelivery && !NeedsBenchLog)) break;
                var source=HallLogSource();
                if(source==null) break;
                bool heating=NeedsHeatDelivery;
                w.HaulTrip=slot;
                w.Task=Work.FetchHall;
                w.SiteIndex=index;
                w.PickupX=source.X;
                w.PickupZ=source.Z;
                w.Revision=-1;
                if(post) Sites[index].Status=w.Status="Collecting for hall";
                else w.Status=heating ? "Fetching firewood" : "Fetching a hall log";
            }
        }

        void FetchHall(Worker w)
        {
            var shed=LogSource(w);
            if(shed==null || shed.Suspended || shed.Logs==0 || HallRoom()<0) { w.GoHome(); return; }
            if(!Walk(w,shed.GateX,shed.GateZ)) return;
            w.CartLog=Learned(Study.Handcarts) && FreeLogs(shed)>0 && HallRoom()>0 &&
                (w.SiteIndex!=0 || NeedsHeatDelivery);
            w.Cargo=Good.Log;
            shed.Stores[(int)Good.Log]-=w.LoadCount;
            w.GoHome();
            w.Status=w.CartLog?"Cart to hall":"Log to hall";
        }

        public bool ValidTrades()
        {
            if(FestivalDay<0 || FestivalDay>Day) return false;
            int toasted=0;
            if(PostIndex>=0 && Sites.FindIndex(PostIndex+1,s=>s.Kind==Kind.HaulingPost)>=0) return false;
            foreach(var s in Sites)
                if((s.Bunks && s.HomeBeds!=4) || (s.Furnished && (!s.Complete || (s.Kind!=Kind.Tavern && s.Kind!=Kind.Cottage))) ||
                    (s.SupplyHall && (!s.Complete || s.Kind!=Kind.HaulingPost)) ||
                    s.Gatherings<0 || (s.Gatherings>0 && (s.Kind!=Kind.Tavern || !s.Furnished))) return false;
            foreach(var w in Workers)
            {
                if(w.SharedDay<0 || w.SharedDay>Day || (w.Adventurer && (w.SharedDay!=0 || w.ReliefUsed)) ||
                    (w.Toasted && (w.SharedDay!=Day || FestivalDay!=Day || ++toasted>2))) return false;
                if(w.DeliverBunks && !FurnitureTrip(w)) return false;
                if(!FurnitureTrip(w) && w.Task!=Work.Gather && w.Task!=Work.FetchHall) continue;
                if(w.Task==Work.FetchHall && w.SiteIndex==0)
                {
                    if(w.Cargo!=Good.None || LogSource(w)==null) return false;
                    continue;
                }
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count) return false;
                var s=Sites[w.SiteIndex];
                if(!s.Complete || s.Suspended) return false;
                if(FurnitureTrip(w))
                {
                    if(s.Kind!=Kind.Carpenter || w.Cargo!=(w.SalvagedSet ? Good.None : Good.Plank) ||
                        (w.Task==Work.Joinery ? w.Timer<=0 || w.Timer>120 : w.Timer!=0) ||
                        Workers.Exists(v=>v!=w && FurnitureTrip(v) && (v.SiteIndex==w.SiteIndex ||
                            (v.PickupX==w.PickupX && v.PickupZ==w.PickupZ))) ||
                        !Sites.Exists(h=>ForHouse(w,h) && CanFit(h,w.DeliverBunks))) return false;
                }
                else if(w.Cargo!=Good.None || (w.Task==Work.FetchHall ? s.Kind!=Kind.HaulingPost :
                    s.Kind!=Kind.Tavern || !s.Furnished || w.Timer<0 || w.Timer>FullRest)) return false;
            }
            return true;
        }
    }
}
