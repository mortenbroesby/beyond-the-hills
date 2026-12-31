using System;

namespace Hills
{
    // Validate untrusted settlement data in dependency order before resuming the simulation.
    public static class SettlementCheckpoint
    {
        public static bool Accepts(Town t,bool overview)
        {
            try
            {
                return t!=null && ValidOpening(t,overview) && ValidWorld(t) &&
                    ValidSites(t) && ValidWorkers(t) && ValidActivities(t,overview);
            }
            // Nested data may be absent or point outside a collection in a damaged slot.
            catch(NullReferenceException) { return false; }
            catch(IndexOutOfRangeException) { return false; }
            catch(ArgumentException) { return false; }
        }

        static bool ValidOpening(Town t,bool overview)
        {
            if(!Enum.IsDefined(typeof(Valley),t.Map) || t.Sites==null || t.Workers==null ||
                !Enum.IsDefined(typeof(ResidentFocus),t.Focus) || !Enum.IsDefined(typeof(Lesson),t.Tutorial) || t.LessonPage<0 ||
                t.LessonPage>=(t.Tutorial is Lesson.Resident or Lesson.Village ? Town.RolePages : 1) ||
                t.Children==null || t.Coins<0 || t.Loose?.Length!=ProductionCatalog.GoodSlots || Array.Exists(t.Loose,n=>n<0) ||
                t.Recoveries==null || t.Plots==null || t.Controlled < -1 || t.Controlled>=t.Workers.Count ||
                t.Trees==null || t.Finds==null || t.GrainSeeds<0 || t.FirSeeds<0 || t.Fish<0 ||
                t.Day<1 || t.DayTick<0 || t.DayTick>=Town.DaySeconds*20 || t.MealsServed<0 ||
                (t.PackedSupper && (t.Day!=1 || t.DayTick>=Town.SupperTick)) ||
                t.LastHeatNeed<0 || t.LastHeatNeed>(t.Capacity+1)/2 || t.LastHeatUsed<0 || t.LastHeatUsed>t.LastHeatNeed ||
                t.LastDiners<0 || t.LastDiners>t.Capacity || t.LastSupper<0 || t.LastSupper>t.LastDiners ||
                t.PlanningRound<0 || t.DepartureDay<0 || t.DepartureDay>t.Day ||
                t.ChopTicks<0 || t.ChopTicks>=Town.ChopDuration ||
                (t.ChopTicks>0 && (!t.HasTarget || t.Controlled<0 || t.Tool is not (PlotKind.Fell or PlotKind.Break))) ||
                t.Veins?.Length!=3 || t.Depth<0 || t.Depth>3 || t.Ore<0 || t.Iron<0 || t.CopperIngots<0 ||
                t.GoldIngots<0 || t.BrassIngots<0 || (t.MiningOre!=Good.None && t.MiningTicks==0) ||
                t.MiningTicks<0 || (t.Depth==0 && t.MiningTicks!=0) ||
                t.Adventurer>=0 && (t.Player!=t.Adventurer || t.Controlled>=0 && !t.GuidingHero) ||
                t.Player<0 || t.Player>=t.Workers.Count || (t.Temporary && t.Steward<0) ||
                t.Steward < -1 || t.Steward>=t.Workers.Count || (t.Independent && t.Controlled<0) || t.GardenSeeds<0 || t.GardenSeeds>t.GrainSeeds ||
                t.PlanningReview<0 || t.PlanningReview==int.MaxValue || t.PlanningTicks<0 || t.PlanningTicks>=t.PlanningInterval ||
                t.Priority < 0 || (!t.SeekingHome && t.Priority>=t.Sites.Count)) return false;
            if(!t.ValidHelp() || !t.ValidReel() || !t.ValidOpening() || (t.SoloJourney && overview) || !Enum.IsDefined(typeof(Difficulty),t.Mode) ||
                (t.Mode==Difficulty.Hard && t.PackedSupper) ||
                (!t.HallReady && ((!t.SeekingHome && t.Sites.Count!=1 && !(t.InvitationSent && t.Sites.Count==2 && t.Sites[1].PersonalHome)) || t.Bridges.Count!=(t.Ford==FordChoice.Repair ? 1 : 0) || t.BridgeBuilder!=null)) ||
                (!t.OpenMeadow && t.Mode==Difficulty.Easy && (!t.HallReady || !t.Bridges.Contains(t.CrossingZ)))) return false;
            return true;
        }

        static bool ValidWorld(Town t)
        {
            if(t.Discovered?.Length!=Town.SightWords || !t.Known(0,0) || !t.ValidHighlands() || !t.ValidBoulders() || !t.ValidBridges() || !t.ValidHarbour() || !t.ValidMillGround() || !t.ValidInnGround() || !t.ValidRoads()) return false;
            for(int i=1;i<=3;i++)
                if(t.Veins[i-1]<0 || t.Veins[i-1]>6*i) return false;
            if(t.Depth>0 || t.HeadingUnderground)
            {
                if(t.Controlled<0 || t.Workers[t.Controlled].Gear!=Gear.Pickaxe ||
                    t.Workers[t.Controlled].Task!=Work.Manual || t.MiningTicks>t.MiningDuration ||
                    (t.HeadingUnderground && (!t.HasTarget || t.Depth!=0 || t.Tool!=PlotKind.Walk)) ||
                    (t.Depth>0 && t.HasTarget) || (t.MiningTicks>0 && t.MiningYield==0)) return false;
            }
            if((uint)t.SnowGift>(uint)SnowOffer.Straw ||
                (t.SnowGift==SnowOffer.None ? t.SnowDay!=0 : !t.OpenMeadow || t.SnowDay<1 || t.SnowDay>t.Day)) return false;
            if(!Enum.IsDefined(typeof(NetOffer),t.NetGift) ||
                (t.NetGift==NetOffer.None ? t.NetDay!=0 : !t.OpenMeadow || t.NetDay<1 || t.NetDay>t.Day)) return false;
            if(!Enum.IsDefined(typeof(HerbChoice),t.HerbLesson) ||
                (t.HerbLesson==HerbChoice.None ? t.HerbDay!=0 : !t.OpenMeadow || t.HerbDay<1 || t.HerbDay>t.Day)) return false;
            if(!t.OpenMeadow && (t.ToolSalvaged || t.LookoutSurveyed || t.AppleSeedling || t.SilverFly) ||
                t.ToolSalvaged && !t.TreasureTaken || !Enum.IsDefined(typeof(RuneGift),t.Rune) ||
                (t.Rune==RuneGift.None ? t.RuneDay!=0 : t.RuneDay<1 || t.RuneDay>t.Day || !t.Known(t.RuneX,t.RuneZ))) return false;
            for(int i=0;i<t.LeadCount;i++)
            {
                var clue=t.Lead(i);
                if(t.ClaimedSecret(clue.Kind) && !t.Known(clue.X,clue.Z)) return false;
            }
            foreach(var tree in t.Trees)
                if(tree==null || tree.Kind!=PlotKind.Sapling || !t.Inside(Town.Parent(tree.GX),Town.Parent(tree.GZ))) return false;
            foreach(var find in t.Finds)
                if(find==null || !t.Inside(find.X,find.Z)) return false;
            return true;
        }

        static bool ValidSites(Town t)
        {
            foreach(var s in t.Sites)
                if(s==null || (uint)s.Facing>3 || (s.Kind==Kind.Hall && s.Facing!=0 && !t.InvitationSent) || !RoomVisit.Valid(s) ||
                    !t.YardInBounds(s.X,s.Z,t.PlotKindFor(s),s.Facing) ||
                    !t.LevelYard(s.X,s.Z,t.PlotKindFor(s),s.Facing) || s.Beds==null || s.Stores?.Length!=ProductionCatalog.GoodSlots || !Enum.IsDefined(typeof(Kind),s.Kind)) return false;
            if(!t.ValidCabin() || !t.ValidSiteNumbers()) return false;
            if(t.LanternCount()>(t.CabinSearched ? 1 : 0)) return false;
            if(t.FreeHammers<0) return false;
            for(int i=0;i<t.Sites.Count;i++)
            {
                var site=t.Sites[i];
                if(!t.ValidClearing(site) || !t.ValidRoof(site)) return false;
                if(site.Kind==Kind.Sauna && (!t.SaunaShore(site.X,site.Z,site.Facing) ||
                    t.AcrossRiver(site.X,site.Z) || !t.Known(site.GateX,site.GateZ))) return false;
                if(site.Kind==Kind.Woodcutter && (site.Logs<0 || site.Logs>(site.Complete ? Site.LogCapacity : 0))) return false;
                if(site.CrewLimit<1 || site.CrewLimit>3 || (!site.Complete && t.Crew(i)>site.CrewLimit)) return false;
            }
            return true;
        }

        static bool ValidBankFisher(Town t,Worker w)
        {
            if(t.NeighboursOpen && !w.Adventurer) return t.Controlled<0 || t.Workers[t.Controlled]!=w;
            return t.HelpingVillage ? t.Workers[t.Player]==w : t.Controlled>=0 && t.Workers[t.Controlled]==w;
        }

        static bool ValidWorkers(Town t)
        {
            long faces=0;
            foreach(var w in t.Workers)
            {
                if((!w.Adventurer && !t.InRoster(w.Face)) || (faces & (1L<<w.Face))!=0 || w.Warnings<0 || w.Warnings>Town.WarningLimit) return false;
                if(!w.ValidPack()) return false;
                if(w.Adventurer && (t.Adventurer<0 || t.Workers[t.Adventurer]!=w || t.Steward==t.Adventurer ||
                    w.Task==Work.Idle || w.MissedMeals!=0 || w.Warnings!=0)) return false;
                if(w.Task==Work.Standby && (!w.Adventurer || w.Cargo!=Good.None)) return false;
                bool stacking=w.Task==Work.Out && w.Product==Good.Log && w.Cargo==Good.Log &&
                    w.SiteIndex>0 && w.SiteIndex<t.Sites.Count && t.Sites[w.SiteIndex].Complete &&
                    t.Sites[w.SiteIndex].Kind==Kind.Woodcutter && t.Sites[w.SiteIndex].Logs<Site.LogCapacity;
                if(w.Task==Work.FetchLog || w.Task==Work.HaulLog)
                {
                    if(w.SiteIndex<=0 || w.SiteIndex>=t.Sites.Count ||
                        t.Sites[w.SiteIndex].Kind!=Kind.Sawmill || !t.Sites[w.SiteIndex].Complete ||
                        w.Cargo!=(w.Task==Work.FetchLog ? Good.None : Good.Log)) return false;
                }
                bool construction=w.SiteIndex>=0 && w.SiteIndex<t.Sites.Count && !t.Sites[w.SiteIndex].Complete;
                if(w.HammerPickup<0 || w.HammerPickup>Worker.PickupDuration ||
                    (w.HammerPickup>0 && (!w.BorrowedHammer || (w.Task!=Work.Out && w.Task!=Work.Dismantle)))) return false;
                if(w.BorrowedHammer && (w.Gear==Gear.Hammer || (w.Task!=Work.Back && w.Task!=Work.Dismantle &&
                    !(construction && (w.Task==Work.Out || w.Task==Work.Processing))))) return false;
                if(construction && t.Sites[w.SiteIndex].Clearing &&
                    (w.Task!=Work.Out || w.Cargo!=Good.None || w.BorrowedHammer)) return false;
                if(construction && w.Task==Work.Processing)
                {
                    if(w.Timer<1 || w.Timer>w.BuildTicks ||
                        w.BuildTicks>ConstructionWork.MaximumDuration(t.Sites[w.SiteIndex].Kind,t.FoundedVillage)) return false;
                }
                else if(w.BuildTicks!=0) return false;
                faces|=1L<<w.Face;
                if(!Enum.IsDefined(typeof(Work),w.Task) || w.FishingSkill<0 || w.FishingSkill>Worker.Trained ||
                    (w.Catch && (w.Task!=Work.Back || w.Cargo!=Good.None)) ||
                    (w.Task==Work.Fishing && (w.Timer<=0 || w.Timer>160 || w.Cargo!=Good.None || !t.FishingSpot(w.PickupX,w.PickupZ) ||
                        (w.SiteIndex==-1 ? !ValidBankFisher(t,w) :
                            w.SiteIndex<=0 || w.SiteIndex>=t.Sites.Count || t.Sites[w.SiteIndex].Kind!=Kind.Fishery))) ||
                    (w.Task==Work.Visit && (w.SiteIndex==0 || w.SiteIndex< -1 || w.Cargo!=Good.None || w.Timer<0 || w.Timer>Town.FullRest)) ||
                    (w.Task==Work.StrollHome && (w.SiteIndex!=-1 || w.Cargo!=Good.None || w.Timer!=0)) ||
                    w.MissedMeals<0 || (w.Task is Work.Rest or Work.Sleeping &&
                        (w.SiteIndex<0 || t.DayTick<Town.NightTick && (!t.NeighboursOpen || t.DayTick>=Town.WakeWindow))) ||
                    (w.PersonalGrain && (!w.CarriesSeed || w.Cargo!=Good.Grain)) ||
                    w.Practice?.Length!=4 ||
                    (w.BuildingTeacher!=0 && (w.Adventurer || !t.InRoster(w.BuildingTeacher-1) ||
                        w.BuildingTeacher-1==w.Face || w.Practice[(int)Gear.Hammer]<2)) ||
                    (w.ShingleTeacher!=0 && (!t.FoundedVillage || !t.OpenMeadow || !t.WelcomedNeighbour || w.BuildingTeacher==0 ||
                        w.ShingleTeacher!=w.BuildingTeacher && w.Practice[(int)Gear.Hammer]<Worker.Trained ||
                        !t.InRoster(w.ShingleTeacher-1) || w.ShingleTeacher-1==w.Face)) ||
                    (w.Carpenter && (!t.WelcomedNeighbour || w.Adventurer || w.Practice[(int)Gear.Hammer]!=Worker.Trained)) ||
                    w.Practice[0]!=0 || Array.Exists(w.Practice,n=>n<0 || n>Worker.Trained) ||
                    (w.CarriesSeed && !stacking && w.Task!=Work.DeliverFood && w.Task!=Work.CarrySheaf && (w.Task!=Work.Back || (w.Cargo!=Good.Log && w.Cargo!=Good.Grain))) ||
                    w.RunRemainder<0 || w.RunRemainder>=11 ||
                    w.Path==null || w.SiteIndex>=t.Sites.Count || w.Cursor<0 || w.Cursor>w.Path.Count ||
                    w.Path.Exists(c=>c<0||c>=Town.Cells)) return false;
            }
            return true;
        }

        static bool ValidActivities(Town t,bool overview)
        {
            if((t.OldWorks&~Restoration.All)!=0 || t.OldWorks!=Restoration.None &&
                (!t.FoundedVillage || !t.SquareOpen || !t.HallReady)) return false;
            return t.ValidGathering() && t.ValidRequests() && t.ValidMarket() && t.ValidSmith() && t.ValidSquare() && t.ValidLanternDay() && t.ValidInnGuests() && t.ValidFriendships() &&
                t.ValidHomes() && t.ValidCrops() && t.ValidFields() && t.ValidBreadRoutes() &&
                t.ValidBuilders() && t.ValidRoomOrders() && t.ValidDismantling() && t.ValidSalvage() &&
                t.ValidHauling() && t.ValidForaging() && t.ValidGardenWork() && t.ValidEconomy() &&
                t.ValidStudy() && t.ValidIndustry() && t.ValidBench() && t.ValidPoles() &&
                t.ValidPower() && t.ValidMachines() && t.ValidTrades() && t.ValidGroves() &&
                t.ValidJourney() && t.ValidHall() && t.ValidPickup() && t.SnowTrade!=null && t.SnowTrade.Valid(t) && t.ValidPassWalk() && t.ValidContract() &&
                t.ValidRuin() && t.ValidCave() && !(t.Cave.Active && overview);
        }
    }
}
