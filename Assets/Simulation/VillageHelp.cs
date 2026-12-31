namespace Hills
{
    public partial class Town
    {
        public const int IdleDelay=8*20;
        public int IdleTicks;
        // A joined line remembers its origin across role changes. The player owns it while guiding Runa.
        public bool VillageJob;
        public bool HelpingVillage => VillageJob && !GuidingHero;

        public void ResumeRuna()
        {
            IdleTicks=0;
            if(!VillageJob) return;
            VillageJob=false;
            ReelTicks=ReelAttempt=0;
            var w=Workers[Player];
            if(w.Task is not (Work.Fishing or Work.Chop) || w.Catch || w.Cargo!=Good.None) return;
            w.SiteIndex=-1;
            w.Product=Good.None;
            w.Timer=0;
            w.Steps=w.Cursor=0;
            w.Path.Clear();
            if(GuidingHero) BeginManual(w);
            else w.StandBy();
        }

        public bool ValidHelp()
        {
            if(IdleTicks<0 || IdleTicks>=IdleDelay) return false;
            if(!FoundedVillage) return IdleTicks==0 && !VillageJob;
            if(GuidingHero && (IdleTicks!=0 || VillageJob && !Reeling)) return false;
            var w=Workers[Player];
            if(!VillageJob) return w.Task!=Work.Chop;
            if(!w.Adventurer || IdleTicks!=0 || HasTarget || Independent ||
                Depth!=0 || Cave.Active || w.Cargo!=Good.None || w.Timer<=0) return false;
            if(w.Task==Work.Fishing) return w.SiteIndex==-1;
            if(ReelTicks!=0) return false;
            return w.Task==Work.Chop && w.Product==Good.Log && w.SiteIndex>0 &&
                w.SiteIndex<Sites.Count && Sites[w.SiteIndex].Kind==Kind.Woodcutter &&
                Sites[w.SiteIndex].Complete && TreeAt(w.PickupX,w.PickupZ)?.Ripe==true;
        }

        bool HelpTimber(Worker w,int x,int z)
        {
            bool mill=Sites.Exists(s=>s.Kind==Kind.Sawmill && !s.Suspended && s.Logs<2 && !TargetMet(s));
            bool opening=Planning && !Sites.Exists(s=>s.Kind==Kind.Sawmill) &&
                RebuildAfter[(int)Kind.Sawmill]<=VillageTime;
            if(!mill && !opening && !NeedsHeatDelivery && !NeedsBenchLog) return false;
            for(int i=1;i<Sites.Count;i++)
            {
                var shed=Sites[i];
                if(shed.Kind!=Kind.Woodcutter || !shed.Complete || shed.Suspended ||
                    shed.HutFace>=0 || TargetMet(shed) || !GateReachable(shed)) continue;
                int incoming=Workers.FindAll(a=>a.SiteIndex==i && (a.Task==Work.Chop || a.Cargo==Good.Log)).Count;
                if(FreeLogs(shed)+incoming>=2 || shed.Logs+incoming>=Site.LogCapacity ||
                    shed.StockTarget>0 && shed.Logs+incoming>=shed.StockTarget) continue;
                var tree=CutTarget(shed.X,shed.Z);
                if(tree==null) continue;
                int tx=Parent(tree.GX),tz=Parent(tree.GZ);
                if(!Known(tx,tz) || TravelTime(x,z,tx,tz)<0 || TravelTime(tx,tz,shed.GateX,shed.GateZ)<0) continue;
                w.SiteIndex=i;
                w.Product=Good.Log;
                SendToCut(shed,w,tx,tz);
                VillageJob=true;
                return true;
            }
            return false;
        }

        void IdleHelp()
        {
            var w=Workers[Player];
            if(VillageJob)
            {
                if(w.Task is Work.Chop or Work.Fishing) return;
                VillageJob=false;
            }
            if(GuidingHero || (PassOpen && PassWalker!=null && AtPassEnd(w)) || !HallReady || DayTick>=NightTick || !w.Adventurer || w.Steps!=0 ||
                w.Task!=Work.Standby || HasTarget || Independent ||
                Health<70 || CareTicks>0 || Care==CareAction.Home || KitchenTicks>0 ||
                Cave.Active || Depth>0 || Contract==ContractState.Carrying || w.Catch)
            { IdleTicks=0; return; }
            if(++IdleTicks<IdleDelay) return;
            IdleTicks=0;
            int x=Parent(Fine(w.X)),z=Parent(Fine(w.Z));
            var order=SettlementPolicy.Assistance(Villagers,Fish+SmokedFish+Berries,FullSuppers());
            if(order!=HelpOrder.FishThenTimber && HelpTimber(w,x,z)) return;
            if(order==HelpOrder.TimberOnly) return;
            if(!Shore(x,z,14,out int sx,out int sz) || TravelTime(x,z,sx,sz)<0 ||
                TravelTime(sx,sz,HomeX,HomeZ)<0)
            {
                if(order==HelpOrder.FishThenTimber) HelpTimber(w,x,z);
                return;
            }
            StartCast(w,-1,sx,sz);
            VillageJob=true;
        }

        // Use the ordinary cost, terrain checks and visitor admission rules.
        partial void ObserveWelcome();

        bool GrowCommunity(ref TickChanges changes)
        {
            if(!HallReady) return false;
            if(Learned(Study.Nursery)) PlanGrove();
            if(!FoundedVillage || SquareOpen)
            {
                if(SchoolIndex>=0 && !ManualLearning && (FoundedVillage && Adults>=6 || !Learned(Study.Nursery)))
                {
                    Study? need=!Learned(Study.Nursery) ? Study.Nursery :
                        !Learned(Study.Practice) ? Study.Practice :
                        !Learned(Study.Sawing) && Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Complete) ? Study.Sawing :
                        !Learned(Study.Milling) && Sites.Exists(s=>s.Kind==Kind.Windmill && s.Complete) ? Study.Milling :
                        !Learned(Study.Handcarts) && Adults>=10 ? Study.Handcarts : (Study?)null;
                    if(need is Study goal)
                    {
                        if(BuyKnowledge(goal))
                        {
                            changes.LearnedStudy=goal;
                            if((!FoundedVillage || Adults<6) && Scholar>=0) Workers[Scholar].GoHome();
                        }
                        else if(Scholar<0) StaffSchool(true);
                    }
                    else if(Scholar>=0) Workers[Scholar].GoHome();
                }
                if(FoundedVillage && VisitorWaiting && Villagers<BedGoal)
                {
                    ObserveWelcome();
                    WelcomeVisitor(false);
                }
                return false;
            }
            if(Beds<2 || SparePlanks<1 || Sites.Exists(s=>!s.Complete || s.Suspended)) return false;
            var (frontX,frontZ)=HallForecourt();
            if(BuildSquare(frontX,frontZ)) { SetBedGoal(32); return true; }
            var square=new ConstructionPlanner(LayoutSeed,PlanningRound,Supply)
                .FindYard(Kind.Hall,Parcel+1,Sites,(_,x,z)=>CanBuildSquare(x,z));
            if(!square.HasValue || !BuildSquare(square.Value.X,square.Value.Z)) return false;
            SetBedGoal(32);
            return true;
        }
    }
}
