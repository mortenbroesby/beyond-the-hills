using System;
using System.Collections.Generic;

namespace Hills
{
    public enum HousingSpace { None, Bridge, Building, Explore }

    public partial class Town
    {
        public int LayoutSeed, PlanningRound;
        // Blocked reviews change the wait, but never reroll a proposed yard.
        public int PlanningReview;
        public const int MinReviewTicks=SettlementPolicy.MinReviewTicks, MaxReviewTicks=SettlementPolicy.MaxReviewTicks;
        public int PlanningInterval => SettlementPolicy.ReviewInterval(LayoutSeed,PlanningReview,Mode,FoundedVillage);

        partial void ObserveCommunity();
        partial void ObserveOrder(Kind project,int site,int x,int z,bool ready);

        void PlanConstruction(ref TickChanges changes)
        {
            if (!Planning || DayTick >= NightTick) return;
            // Founding uses the same daylight review clock as every later order.
            if (++PlanningTicks < PlanningInterval) return;
            PlanningTicks = 0;
            PlanningReview++;
            if (!HallReady && Sites[0].Suspended)
            {
                changes.HallOrdered |= FoundHall();
                return;
            }
            ObserveCommunity();
            if(GrowCommunity(ref changes)) return;
            var order = NextOrder(out _,atReview:true);
            ObserveOrder(order.Project,order.Site,order.X,order.Z,order.Ready);
            if (order.Ready && Place(order.Project,order.X,order.Z,StewardFacing(order.Project,order.X,order.Z)))
            {
                PlanningRound++;
                var site=Sites[Sites.Count-1];
                if(order.Project==Kind.Farm)
                {
                    site.MayorField=true;
                    if(FoundedVillage) ReserveGrain(site);
                }
                if(order.Project is Kind.Forager or Kind.Forester) site.MayorField=true;
                // Staff the first homes and bread chain while the camp has few beds.
                if(order.Project==Kind.Sawmill || (!FoundedVillage && Beds<=2)) SetCrew(Sites.Count-1,3);
                changes.FirstProject ??= order.Project;
            }
        }

        public HousingSpace GrowthSpace()
        {
            if(!Planning || Beds!=Villagers || !CanExpand || PlannedBeds()>0) return HousingSpace.None;
            var order=NextOrder(out bool noYard);
            if(!noYard || order.Project!=Kind.Cottage) return HousingSpace.None;
            if(BridgeBuilder!=null) return HousingSpace.Building;
            return Bridges.Count==0 && BridgeSiteIssue(SuggestBridge())==null ?
                HousingSpace.Bridge : HousingSpace.Explore;
        }

        public (Kind Project, int Site, int X, int Z, bool Ready, string Detail) NextOrder() => NextOrder(out _);

        (Kind Project, int Site, int X, int Z, bool Ready, string Detail) NextOrder(out bool noYard,bool atReview=false)
        {
            noYard=false;
            if (Temporary) return (Kind.Hall,-1,0,0,false,"Planning is paused. Current jobs continue.");
            if (Steward < 0) return (Kind.Hall,-1,0,0,false,"You decide what to build and when.");
            if (DayTick >= NightTick) return (Kind.Hall,-1,0,0,false,"New orders resume in the morning.");
            if(!HallReady)
            {
                if(!Sites[0].Suspended) return (Kind.Hall,0,HallX,HallZ,false,Sites[0].Status);
                bool ready=CanSpendPlank(Kind.Hall);
                return (Kind.Hall,0,HallX,HallZ,ready,ready ? "Hall · 1 plank" : "Hall needs one spare plank.");
            }

            var planner = new ConstructionPlanner(LayoutSeed, PlanningRound, Supply);
            int delayed=0;
            for(Kind k=Kind.Woodcutter;k<=Kind.Cottage;k++)
                if(RebuildAfter[(int)k]>VillageTime) delayed|=1<<(int)k;
            bool delegated=FoundedVillage && SquareOpen;
            int demand=!delegated && CanExpand ? Math.Max(Villagers,BedGoal) : Villagers;
            var choice=planner.Choose(Sites,Beds,demand,Day,delayed);
            if(!Sites.Exists(s=>s.Suspended || !s.Complete) &&
                choice.Project!=Kind.Woodcutter && choice.Project!=Kind.Sawmill)
            {
                bool AvailableYard(Kind kind) => RebuildAfter[(int)kind]<=VillageTime &&
                    Unlocked(kind) && !Sites.Exists(s=>s.Kind==kind);
                bool forestry=(delegated || (!FoundedVillage && Beds>0 && Sites.Exists(s=>s.Kind==Kind.Bakery))) && Sites.Exists(s=>s.Kind==Kind.Sawmill);
                if(forestry && !ManualLearning && !Learned(Study.Nursery) && AvailableYard(Kind.School))
                {
                    if(delegated && AvailableYard(Kind.Bakery) && TrySupperYard(planner,atReview,out var oven))
                        return (Kind.Bakery,-1,oven.X,oven.Z,true,"Bake before supper · Bakery");
                    choice=planner.Propose(Kind.School,"Learn forestry");
                }
                else if(forestry && AvailableYard(Kind.Forester))
                    choice=planner.Propose(Kind.Forester,"Renew the woodland");
                else if(forestry && !ManualLearning && !Learned(Study.Nursery) && SchoolIndex>=0 &&
                    SparePlanks<new BuildingCost(Kind.Longhouse).Planks+new BuildingCost(Kind.Forester).Planks)
                    return (Kind.Forester,-1,0,0,false,"Saving a plank for the forester");
                else if(choice.Project==Kind.Hall && NeedsSecondBakery() &&
                    planner.Propose(Kind.Bakery,"Feed the next household").Ready &&
                    planner.FindYard(Kind.Bakery,Definition.Spacing+1,Sites,ClearForSteward,null,NeighbourhoodCost) is { } bakery)
                    return (Kind.Bakery,-1,bakery.X,bakery.Z,true,"Feed the next household · Bakery");
                else if(delegated && CanExpand && Beds<=Villagers && RebuildAfter[(int)Kind.Cottage]<=VillageTime)
                {
                    foreach(var home in new[]{Kind.Longhouse,Kind.FamilyCottage})
                    {
                        int capacity=Beds+Site.CapacityOf(home);
                        if(capacity>BedGoal || FullSuppers(capacity,false)==0 ||
                            RebuildAfter[(int)home]>VillageTime || !planner.Propose(home,"").Ready) continue;
                        var lot=planner.FindYard(home,Definition.Spacing+1,Sites,ClearForSteward,
                            HeatingTrial && Beds>=8 ? Sheltered : null,NeighbourhoodCost);
                        if(lot.HasValue) return (home,-1,lot.Value.X,lot.Value.Z,true,$"Room for neighbours · {home}");
                    }
                    choice=planner.Propose(Kind.Cottage,"Room for neighbours");
                }
                else if(FoundedVillage && AvailableYard(Kind.Forager) && SettlementPolicy.NeedsForager(Adults,SquareOpen,FullSuppers()))
                    choice=planner.Propose(Kind.Forager,"Berries for supper");
                else if(delegated && Adults>=6 && choice.Project==Kind.Hall)
                {
                    if(!Learned(Study.Practice) && AvailableYard(Kind.School))
                        choice=planner.Propose(Kind.School,"Learn to fish");
                    else if(AvailableYard(Kind.Fishery))
                        choice=planner.Propose(Kind.Fishery,"Fish for supper");
                    else choice=(Kind.Hall,-1,false,BedGoal>Beds ? "Waiting for neighbours or supper." : "Homes and food workshops ready.");
                }
            }
            if (choice.Site >= 0)
            {
                var site = Sites[choice.Site];
                return (choice.Project, choice.Site, site.X, site.Z, false, choice.Detail);
            }
            if (!choice.Ready) return (choice.Project, -1, 0, 0, false, choice.Detail);

            int spacing = choice.Project==Kind.Sawmill && Mode!=Difficulty.Easy ? Town.Parcel : Definition.Spacing+1;
            bool winterHomes=choice.Project==Kind.Cottage && HeatingTrial && Beds>=8;
            var yard = planner.FindYard(choice.Project, spacing, Sites, ClearForSteward,
                winterHomes ? Sheltered : null,NeighbourhoodCost);
            noYard=!yard.HasValue;
            if (noYard)
                return (choice.Project,-1,0,0,false,$"No clear yard for a {choice.Project}. Choose a site manually.");
            return (choice.Project,-1,yard.Value.X,yard.Value.Z,true,$"{choice.Detail} · {choice.Project}");
        }

        // Match the second oven used in the player-led growth run. A single
        // bakery can feed today's residents yet leave no food for arrivals.
        bool NeedsSecondBakery()
        {
            if(BedGoal!=32 || Villagers<24 || Villagers>=Beds || RebuildAfter[(int)Kind.Bakery]>VillageTime ||
                Available(Good.Flour)<ProductionCatalog.Batch(Good.Bread).Amount || GoalSuppers>0) return false;
            int oven=Sites.FindIndex(s=>s.Kind==Kind.Bakery);
            return oven>=0 && Sites[oven].StockTarget==0 && oven==Sites.FindLastIndex(s=>s.Kind==Kind.Bakery);
        }

        // A later review may still fit the bakery. Only defer forestry when this
        // is the last opportunity under a fixed crew and unchanged routes.
        bool TrySupperYard(ConstructionPlanner planner,bool atReview,out (int X,int Z) yard)
        {
            yard=default;
            var batch=ProductionCatalog.Batch(Good.Bread);
            if(DayTick>=SupperTick || Available(Good.Flour)<batch.Amount || FullSuppers()>0 ||
                Beds<Villagers || NeedsHeatDelivery || DeliveryRoom(Good.Bread)<batch.Yield ||
                Priority!=0 || HaulPriority!=0 || BuilderLimit!=0 || PostIndex>=0 ||
                !Sites.Exists(s=>s.Kind==Kind.Woodcutter) || !Sites.Exists(s=>s.Kind==Kind.Farm) ||
                !Sites.Exists(s=>s.Kind==Kind.Windmill)) return false;

            var bill=new BuildingCost(Kind.Bakery);
            var reserve=new BuildingCost(Kind.School)+new BuildingCost(Kind.Forester);
            var left=Projects(Kind.Bakery).Left;
            if(left.Planks<reserve.Planks || left.Stone<reserve.Stone) return false;

            // ScheduleWork visits earlier shops before the first plank leaves.
            // Budget a hand per active shop even when its inputs may run out.
            // An unpainted farm has no field job unless the mayor will sow it.
            int earlier=0;
            foreach(var site in Sites)
            {
                if(site.Suspended || site.IsHome || site.Kind==Kind.Hall) continue;
                if(site.Kind==Kind.Farm && !site.Extended && !site.MayorField) continue;
                earlier++;
            }
            Worker builder=null,baker=null;
            var roster=DispatchRoster();
            for(int i=0;i<Adults;i++)
            {
                var w=Workers[i];
                if(w.BuilderSlot!=0) return false;
                if(baker!=null || !roster.Available(w) || !AtHallForBatch(w) || !CanStaffHut(i)) continue;
                if(earlier>0) { earlier--; continue; }
                if(builder==null) builder=w;
                else baker=w;
            }
            if(baker==null) return false;

            var lot=planner.FindYard(Kind.Bakery,Definition.Spacing+1,Sites,ClearForSteward,null,NeighbourhoodCost);
            if(!lot.HasValue) return false;
            yard=lot.Value;
            int facing=StewardFacing(Kind.Bakery,yard.X,yard.Z);
            if(facing<0) return false;
            int x=GateX(yard.X,facing,Kind.Bakery),z=GateZ(yard.Z,facing,Kind.Bakery);
            // The new walls block walking as soon as the blueprint is placed.
            var body=Body(yard.X,yard.Z,facing,Kind.Bakery);
            var routes=navigation ??= new RouteSearch();
            int door=Cell(x,z),hall=Cell(HomeX,HomeZ);
            int outward=routes.Find(this,hall,door,null,false,body);
            int back=routes.Find(this,door,hall,null,false,body);
            if(outward<=0 || back<=0) return false;

            // One builder bringing successive materials, staying for the final
            // load. A separate baker leaves the Hall with the first flour.
            bool loan=SiteWork.NeedsLoan(this,builder);
            int work=VillageWork(builder,ConstructionWork.Duration(Kind.Bakery,builder,loan));
            int trips=bill.Planks+bill.Stone;
            int built=DayTick+trips*outward+(trips-1)*back+(loan ? Worker.PickupDuration : 0)+work;
            int first=built+outward+VillageWork(baker,batch.Ticks)+back;
            // Only the live review has already advanced PlanningReview.
            int wait=atReview ? PlanningInterval :
                SettlementPolicy.ReviewInterval(LayoutSeed,PlanningReview+1,Mode,FoundedVillage);
            return first<SupperTick && first+wait>=SupperTick;
        }

        // Prefer related buildings within a few steps. Use the actual neighbourhood
        // (including player-built sites), so moving a workshop can start a new row.
        internal int NeighbourhoodCost(Kind kind,int x,int z)
        {
            bool home=Site.CapacityOf(kind)>0;
            // The first cutter has no neighbouring supplier. Score the actual
            // approach from the door rather than treating the back wall as a shortcut.
            int near=kind==Kind.Woodcutter && Sites.Count==1
                ? Math.Abs(x-HomeX)+Math.Abs(z-HomeZ) : 16;
            int noise=0;
            if(SquareOpen && kind is Kind.School or Kind.Tavern)
                near=Math.Min(near,Math.Abs(SquareX-x)+Math.Abs(SquareZ-z));
            foreach(var site in Sites)
            {
                int dx=Math.Abs(site.X-x), dz=Math.Abs(site.Z-z);
                if(home && site.Kind is Kind.Quarry or Kind.Sawmill ||
                    site.IsHome && kind is Kind.Quarry or Kind.Sawmill)
                    noise=Math.Max(noise,Math.Max(0,8-Math.Max(dx,dz)));
                bool neighbour=kind switch
                {
                    Kind.Sawmill => site.Kind==Kind.Woodcutter,
                    Kind.Windmill => site.Kind==Kind.Farm,
                    Kind.Bakery => site.Kind==Kind.Windmill,
                    _ => home && site.IsHome
                };
                if(neighbour) near=Math.Min(near,dx+dz+(dx==0 || dz==0 ? 0 : 2));
            }
            // Prefer a frontage on a lane the player already laid.
            for(int f=0;f<4;f++)
            {
                int gx=GateX(x,f,kind), gz=GateZ(z,f,kind);
                if(!Road(gx,gz) && !Road(GateX(gx,f),GateZ(gz,f))) continue;
                if(!home || StewardFacing(kind,x,z)==f) return Math.Max(0,near+noise-12);
            }
            return near+noise;
        }

        // A street at the door beats an inward-facing gate. Otherwise shorten the
        // approach to the hall, with the layout seed breaking symmetric choices.
        internal int StewardFacing(Kind kind,int x,int z)
        {
            int best=-1, bestScore=int.MaxValue;
            uint tie=0;
            for(int facing=0;facing<4;facing++)
            {
                int gx=GateX(x,facing,kind), gz=GateZ(z,facing,kind);
                int dx=Math.Abs(gx-HomeX), dz=Math.Abs(gz-HomeZ);
                int score=2*Math.Max(dx,dz)+Math.Min(dx,dz);
                if(Road(gx,gz)) score-=20;
                else if(Road(GateX(gx,facing),GateZ(gz,facing))) score-=10;
                if(score>bestScore) continue;
                uint rank=SettlementOrder.Preference(LayoutSeed,PlanningRound,Cell(x,z)*4+facing);
                if(score==bestScore && rank>=tie || !ClearForSteward(kind,x,z,facing)) continue;
                best=facing;
                bestScore=score;
                tie=rank;
            }
            return best;
        }

        bool ClearForSteward(Kind kind,int x,int z) => StewardFacing(kind,x,z)>=0;

        bool ClearForSteward(Kind kind,int x,int z,int facing)
        {
            var yard=Yard(x,z,kind,facing);
            if(HasTarget && yard.Contains(TargetGX,TargetGZ) || !CanPlace(kind,x,z,facing)) return false;
            if(!FoundedVillage) return true;
            // Leave a walkable strip between the fields and later yards.
            var margin=WithVerge(yard);
            if(CrowdsFarm(margin,kind) || PatchIn(margin) || FieldIn(margin)) return false;
            return kind is not (Kind.Farm or Kind.Forager) ||
                FoodPlot(new Site {Kind=kind,X=x,Z=z,Facing=facing})!=null;
        }
    }

    // Home reviews and construction use the same deterministic tie breaker.
    internal static class SettlementOrder
    {
        // Stable tie breaks for one valley. Opening Mayor, looking ahead
        // and restoring a checkpoint never consume random numbers.
        public static uint Preference(int seed, int round, int key)
        {
            unchecked
            {
                uint h = (uint)seed + (uint)round * 0x85ebca6bu + (uint)key * 0x9e3779b9u;
                h = (h ^ (h >> 16)) * 0x7feb352du;
                h = (h ^ (h >> 15)) * 0x846ca68bu;
                return h ^ (h >> 16);
            }
        }
    }

    // Only the caller can validate a footprint, advance time or commit an order.
    internal readonly struct ConstructionPlanner
    {
        readonly int seed, round;
        readonly HallSupply supply;

        public ConstructionPlanner(int seed, int round, HallSupply supply)
        {
            this.seed = seed;
            this.round = round;
            this.supply = supply;
        }

        uint Preference(int key) => SettlementOrder.Preference(seed, round, key);

        static int Fact(Kind kind) => 1 << (int)kind;

        Kind PlanBuild(int start,int goal,int delayed)
        {
            if((start & goal)==goal) return Kind.Hall;
            // Deliveries and reservations can change between reviews, never
            // while comparing hypothetical projects in the same review.
            var search=new ProjectSearch(seed,round,supply.SparePlanks>0,
                supply.Available(Good.Stone),supply.SpareStone);
            return search.FirstOrder(start,goal,delayed);
        }

        public (Kind Project, int Site, bool Ready, string Detail) Choose(
            IReadOnlyList<Site> sites, int beds, int population, int day, int delayed=0)
        {
            int facts=0, pending=0;
            for(int i=1;i<sites.Count;i++)
            {
                Site s=sites[i];
                if(s.Suspended) return (s.Kind,i,false,$"{s.Kind} paused");
                if(!s.Complete)
                {
                    if(pending==0) pending=i;
                }
                else if(!s.IsHome) facts|=Fact(s.Kind);
            }
            int timber=Fact(Kind.Woodcutter)|Fact(Kind.Sawmill);
            int food=timber|Fact(Kind.Farm)|Fact(Kind.Windmill)|Fact(Kind.Bakery)|Fact(Kind.Quarry);
            int goal=beds==0 ? timber|Fact(Kind.Cottage) : food;
            if(pending>0)
            {
                // A manual blueprint can be waiting on the very supplier we
                // need to order. Never duplicate an existing or paused yard.
                Site s=sites[pending];
                bool needsPlanks=s.Planks<new BuildingCost(s.Kind).Planks;
                bool plank=needsPlanks && !supply.CanSpendPlank(s.Kind);
                bool stone=!needsPlanks && s.Stones<Town.StoneCost(s.Kind) && (s.Kind==Kind.Sawmill ? supply.Available(Good.Stone) : supply.SpareStone)==0;
                Kind supplier=plank ? PlanBuild(facts,timber,delayed) : stone && (delayed & Fact(Kind.Quarry))==0 ? Kind.Quarry : Kind.Hall;
                if(supplier!=Kind.Hall && !HasSite(sites,supplier))
                    return Propose(supplier,$"For {s.Kind}");
                return (s.Kind,pending,false,$"{s.Kind} · {s.Status}");
            }
            if((facts & food)==food && beds>0)
            {
                if(beds>=population) return (Kind.Hall,-1,false,"Everyone is housed. All workshops are open.");
                if(beds>=2*day) return (Kind.Cottage,-1,false,"Next cottage tomorrow.");
                goal|=Fact(Kind.Cottage);
            }
            Kind project=PlanBuild(facts,goal,delayed);
            if(project==Kind.Hall) return (project,-1,false,delayed!=0 ? "Waiting a day before replacing removed buildings." : "No feasible construction plan.");
            string purpose=project==Kind.Cottage ? "Two beds" : (facts & timber)!=timber ? "Timber" : "Supper";
            return Propose(project,purpose);
        }

        static bool HasSite(IReadOnlyList<Site> sites, Kind kind)
        {
            for (int i=1; i<sites.Count; i++)
                if (sites[i].Kind==kind) return true;
            return false;
        }

        internal (Kind Project, int Site, bool Ready, string Detail) Propose(Kind kind, string purpose)
        {
            var bill=new BuildingCost(kind);
            if(!supply.CanSpendPlank(kind,bill.Planks))
                return (kind,-1,false,supply.Available(Good.Plank)<bill.Planks ?
                    $"{kind} needs {bill.Planks} hall plank{(bill.Planks==1 ? "" : "s")}." :
                    $"{kind} waits while planks are saved for timber.");
            int stone=kind==Kind.Sawmill ? supply.Available(Good.Stone) : supply.SpareStone;
            if(stone<bill.Stone)
                return (kind,-1,false,$"{kind} needs stone · {stone}/{bill.Stone} available");
            return (kind, -1, true, purpose);
        }

        public (int X, int Z)? FindYard(Kind kind, int spacing, IReadOnlyList<Site> sites,
            Func<Kind,int,int,bool> clear, Func<int,int,bool> sheltered=null,
            Func<Kind,int,int,int> neighbourhood=null)
        {
            // Prefer shorter supply trips for the bread chain. A bakery gives up
            // its last gap only when it saves at least four steps from the hall.
            int gapCost=kind==Kind.Bakery ? 4 : 3;
            (int X,int Z)? best=null;
            int preferred=kind switch
            {
                Kind.Cottage => Town.Parcel+3,
                Kind.Windmill => Town.Parcel+2,
                Kind.Bakery => Town.Parcel+1,
                _ => spacing
            };
            int bestCost=int.MaxValue, bestArea=int.MaxValue;
            uint tie=0;
            for(int ring=Town.Parcel; ring<34 && ring<=bestCost; ring++)
                for(int dz=-ring; dz<=ring; dz++)
                    for(int dx=-ring; dx<=ring; dx++)
                    {
                        if(Math.Abs(dx)!=ring && Math.Abs(dz)!=ring) continue;
                        int x=sites[0].X+dx, z=sites[0].Z+dz;
                        int shortfall=0;
                        for(int i=0;i<sites.Count;i++)
                        {
                            var site=sites[i];
                            int distance=Math.Max(Math.Abs(site.X-x),Math.Abs(site.Z-z));
                            shortfall=Math.Max(shortfall,preferred-distance);
                        }
                        int cost=ring+gapCost*shortfall;
                        // Prefer a straight delivery run over a corner of the same ring.
                        if(kind==Kind.Sawmill) cost+=Math.Min(Math.Abs(dx),Math.Abs(dz));
                        if(cost>bestCost) continue;
                        // A cottage four tiles from the hall costs 4 + 2×3.
                        // Let it beat an exposed site at six, keeping a tile of garden.
                        if(sheltered!=null && (shortfall>2 || !sheltered(x,z))) cost+=5;
                        if(cost>bestCost) continue;
                        uint rank=Preference((dx+34+(dz+34)*69)*8+(int)kind);
                        int area=neighbourhood?.Invoke(kind,x,z) ?? 0;
                        // Allow up to three extra steps for a better neighbourhood,
                        // less than the winter shelter penalty. Keep the ring bound valid.
                        cost+=Math.Min(3,Math.Max(0,area-5)/3);
                        if(cost>bestCost || cost==bestCost && (area>bestArea || area==bestArea && rank>=tie)) continue;
                        if(!clear(kind,x,z)) continue;
                        best=(x,z);
                        bestCost=cost;
                        bestArea=area;
                        tie=rank;
                    }
            return best;
        }
    }
}
