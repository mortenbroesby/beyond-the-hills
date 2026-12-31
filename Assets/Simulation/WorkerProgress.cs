using System;

namespace Hills
{
    public partial class Town
    {
        // The scheduler chooses jobs separately. A transition here never runs
        // the next task in the same tick, even when both gates coincide.
        void Step(Worker w,float steerX,float steerZ,ref TickChanges changes)
        {
            switch(w.Task)
            {
                case Work.Idle or Work.Sleeping or Work.Standby: return;
                case Work.Retired:
                    w.Status=Walk(w,SquareX,SquareZ) ? "Retired · In the square" : "Retired · Walking to the square";
                    return;
                case Work.Manual: StepManual(w,steerX,steerZ); return;
                case Work.Back or Work.StrollHome or Work.Homeward: ReturnToHall(w); return;
                case Work.Out: ArriveAtSite(w,Sites[w.SiteIndex]); return;
                case Work.Processing:
                    var site=Sites[w.SiteIndex];
                    if(site.Complete) ProcessBatch(w,site);
                    else BuildAtSite(w,site,ref changes);
                    return;

                case Work.Chop or Work.Replant: WorkGrove(w,Sites[w.SiteIndex]); return;
                case Work.FetchLog: FetchLogs(w,Sites[w.SiteIndex]); return;
                case Work.HaulLog: DeliverLogs(w,Sites[w.SiteIndex]); return;
                case Work.FetchFood or Work.DeliverFood: CarryFood(w); return;
                case Work.FetchHall: FetchHall(w); return;
                case Work.Recover: CollectRecovery(w); return;
                case Work.FitRoom: StepRoomOrder(w); return;
                case Work.Dismantle: StepDismantling(w); return;
                case Work.Joinery or Work.DeliverFurniture: Joinery(w); return;
                case Work.Bench: WorkBench(w); return;
                case Work.Fire: FireBatch(w); return;
                case Work.Bridge: FitBridge(w,ref changes); return;
                case Work.Studying: StudyAtSchool(w); return;

                case Work.Forage: Forage(w); return;
                case Work.Garden: SharedGarden(w); return;
                case Work.Gather: Gather(w); return;
                case Work.KitchenHarvest: PickRoots(w); return;
                case Work.WildBerries: PickWildBerries(w); return;
                case Work.Fishing: Cast(w); return;
                case Work.PassWalk: WalkToPass(w); return;
                case Work.PassHome: ReturnToHall(w); return;
                case Work.Explore: ExploreValley(w); return;
                case Work.Recreation: Recreation(w); return;
                case Work.Square or Work.Bonfire: AttendSquare(w); return;
                case Work.Visit: Visit(w); return;
                case Work.Rest: WalkToBed(w); return;
                case var job when FieldJob(job): WorkField(w,Sites[w.SiteIndex]); return;
                case var _ when w.YardJob: StepYard(w); return;
                default: throw new InvalidOperationException("Unhandled worker task "+w.Task);
            }
        }

        void StepManual(Worker w,float steerX,float steerZ)
        {
            if(Cave.Active && w.Adventurer) return;
            if (steerX == 0 && steerZ == 0) FocusWork(w);
            if(w.Task==Work.Manual) StepControl(w,steerX,steerZ);
        }

        void StudyAtSchool(Worker w)
        {
            Site school=Sites[w.SiteIndex];
            if (!school.Complete || school.Suspended) { w.GoHome(); return; }
            if (!Walk(w,school.GateX,school.GateZ)) return;
            w.Status="Studying";
            if(AbbeyGift==AbbeyOffer.Manuscript && !ManuscriptRead && KnowledgeTicks<=int.MaxValue-ManuscriptPoints*TicksPerPoint-1)
            {
                KnowledgeTicks+=ManuscriptPoints*TicksPerPoint;
                ManuscriptRead=true;
            }
            if(KnowledgeTicks<int.MaxValue) KnowledgeTicks++;
        }

        void AttendSquare(Worker w)
        {
            if(DayTick>=SupperTick) { w.GoHome(); return; }
            bool fire=w.Task==Work.Bonfire;
            // Scheduled windows include the walk. Celebration visits count time on site.
            if(Walk(w,fire ? BonfireX : SquareX,fire ? BonfireZ : SquareZ))
                w.Status=AtFair(w) ? Specialty(FairHost).Activity : fire ? "Telling stories by the fire" : Gathering ? "Dancing at the first gathering" : VisitorWaiting ? "Meeting "+VisitorName : "Chatting in the square";
            else if(!w.TimedOuting) return;
            if(--w.Timer<=0) w.GoHome();
        }

        void WalkToBed(Worker w)
        {
            Site home = Sites[w.SiteIndex];
            if (Walk(w,home.GateX,home.GateZ))
            {
                w.Task = Work.Sleeping;
                w.Status = w.SiteIndex == 0 ? "Sleeping on the hall floor" : "Asleep at home";
            }
        }

        void ArriveAtSite(Worker w,Site s)
        {
            if(w.HammerPickup>0) { w.HammerPickup--; return; }
            if (!Walk(w, s.GateX, s.GateZ)) return;
            if(s.Complete && s.Kind==Kind.Woodcutter)
            {
                s.Stores[(int)Good.Log]++;
                s.MadeToday++;
                w.Cargo=Good.None;
                if(w.CarriesSeed) FirSeeds++;
                w.CarriesSeed=false;
                w.GoHome();
                if(GuidingHero && w==Workers[Player]) BeginManual(w);
                return;
            }
            if (!s.Complete)
            {
                if(s.Clearing) { ClearPlant(s,w); return; }
                if(ConstructionWork.Deliver(s,w))
                    ConstructionWork.Start(s,w,VillageWork(w,ConstructionWork.Duration(s,w,FoundedVillage)),Learned(Study.TimberFraming));
                return;
            }
            StartBatch(w,s);
        }
    }
}
