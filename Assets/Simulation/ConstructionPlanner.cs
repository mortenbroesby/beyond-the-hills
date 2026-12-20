using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        public int LayoutSeed, PlanningRound;
        public bool Brisk;
        public int PlanningInterval => (Brisk ? 5 : 35)*20;

        public void TogglePace()
        {
            int interval = PlanningInterval;
            Brisk = !Brisk;
            PlanningTicks = PlanningTicks * PlanningInterval / interval;
        }

        // Stable tie breaks for one valley. Opening the council, looking ahead
        // and restoring a checkpoint never consume random numbers.
        uint Preference(int key)
        {
            unchecked
            {
                uint h = (uint)LayoutSeed + (uint)PlanningRound * 0x85ebca6bu + (uint)key * 0x9e3779b9u;
                h = (h ^ (h >> 16)) * 0x7feb352du;
                h = (h ^ (h >> 15)) * 0x846ca68bu;
                return h ^ (h >> 16);
            }
        }

        static int Fact(Kind kind) => 1 << (int)kind;

        // A state records working suppliers and whether the current housing
        // target is met. Search the cheapest sequence of builds, then execute
        // only its first order. Actual deliveries stay with the carriers.
        Kind PlanBuild(int start, int goal)
        {
            int wood=Fact(Kind.Woodcutter), timber=wood|Fact(Kind.Sawmill);
            var open = new List<(int Facts,int Cost,Kind First)> { (start,0,Kind.Hall) };
            var costs = new Dictionary<int,int> { [start]=0 };
            while(open.Count>0)
            {
                int best=0;
                for(int i=1;i<open.Count;i++)
                    if(open[i].Cost<open[best].Cost) best=i;
                var p=open[best];
                open.RemoveAt(best);
                if(p.Cost!=costs[p.Facts]) continue;
                if((p.Facts & goal)==goal) return p.First;
                for(Kind kind=Kind.Woodcutter;kind<=Kind.Cottage;kind++)
                {
                    int bit=Fact(kind);
                    if((p.Facts & bit)!=0) continue;
                    int needs=kind switch
                    {
                        Kind.Woodcutter => 0,
                        Kind.Sawmill => wood,
                        Kind.Cottage => SparePlanks>0 ? 0 : timber,
                        Kind.Windmill => timber|Fact(Kind.Farm),
                        Kind.Bakery => timber|Fact(Kind.Windmill),
                        _ => timber
                    };
                    if((p.Facts & needs)!=needs) continue;
                    int stone=Available(Good.Stone);
                    if((p.Facts & ~start & Fact(Kind.Windmill))!=0) stone-=StoneCost(Kind.Windmill);
                    if(StoneCost(kind)>0 && stone<StoneCost(kind) && (p.Facts & Fact(Kind.Quarry))==0) continue;
                    int next=p.Facts|bit;
                    // Independent projects may trade places, but no tie break
                    // is worth an extra building.
                    int cost=p.Cost+100+(int)(Preference(next)%10);
                    if(costs.TryGetValue(next,out int seen) && seen<=cost) continue;
                    costs[next]=cost;
                    open.Add((next,cost,p.First==Kind.Hall ? kind : p.First));
                }
            }
            return Kind.Hall;
        }

        void PlanConstruction()
        {
            if (Steward < 0 || Temporary || DayTick >= NightTick) return;
            // Found the camp on the first live tick, after the player has chosen
            // a role. The workshop clock then runs while the crew builds the hall.
            if (!HallReady && Sites[0].Suspended) { FoundHall(); return; }
            if (++PlanningTicks < PlanningInterval) return;
            PlanningTicks = 0;
            var order = NextOrder();
            if (order.Ready && Place(order.Project,order.X,order.Z)) PlanningRound++;
        }

        // The council reads the same decision the steward will execute. Looking
        // ahead never reserves supplies or advances the planning clock.
        public (Kind Project, int Site, int X, int Z, bool Ready, string Detail) NextOrder()
        {
            if (Steward < 0) return (Kind.Hall,-1,0,0,false,"Appoint a steward to plan construction.");
            if (Temporary) return (Kind.Hall,-1,0,0,false,"Planning paused until you return to personal play.");
            if (DayTick >= NightTick) return (Kind.Hall,-1,0,0,false,"New orders resume in the morning.");
            if(!HallReady)
            {
                if(!Sites[0].Suspended) return (Kind.Hall,0,0,0,false,Sites[0].Status);
                bool ready=CanSpendPlank(Kind.Hall);
                return (Kind.Hall,0,0,0,ready,ready ? "Build the hall now · 1 plank" : "Hall needs one spare plank.");
            }
            int facts=0, pending=0;
            for(int i=1;i<Sites.Count;i++)
            {
                Site s=Sites[i];
                if(s.Suspended) return (s.Kind,i,s.X,s.Z,false,$"{s.Kind} paused");
                if(!s.Complete)
                {
                    if(pending==0) pending=i;
                }
                else if(s.Kind!=Kind.Cottage) facts|=Fact(s.Kind);
            }
            int timber=Fact(Kind.Woodcutter)|Fact(Kind.Sawmill);
            int food=timber|Fact(Kind.Farm)|Fact(Kind.Windmill)|Fact(Kind.Bakery)|Fact(Kind.Quarry);
            int goal=Beds==0 ? timber|Fact(Kind.Cottage) : food;
            if(pending>0)
            {
                // A manual blueprint can be waiting on the very supplier we
                // need to order. Never duplicate an existing or paused yard.
                Site s=Sites[pending];
                bool plank=s.Planks==0 && !CanSpendPlank(s.Kind);
                bool stone=s.Planks>0 && s.Stones<StoneCost(s.Kind) && Available(Good.Stone)==0;
                Kind supplier=plank ? PlanBuild(facts,timber) : stone ? Kind.Quarry : Kind.Hall;
                if(supplier!=Kind.Hall && !Sites.Exists(site=>site.Kind==supplier))
                    return OrderNearHall(supplier,$"For {s.Kind}");
                return (s.Kind,pending,s.X,s.Z,false,$"{s.Kind} · {s.Status}");
            }
            if((facts & food)==food && Beds>0)
            {
                if(Beds>=Workers.Count) return (Kind.Hall,-1,0,0,false,"Everyone is housed. All workshops are open.");
                if(Beds>=2*Day) return (Kind.Cottage,-1,0,0,false,"Next cottage tomorrow. Two beds per home.");
                goal|=Fact(Kind.Cottage);
            }
            Kind project=PlanBuild(facts,goal);
            if(project==Kind.Hall) return (project,-1,0,0,false,"No feasible construction plan.");
            string purpose=project==Kind.Cottage ? "Two beds" : (facts & timber)!=timber ? "Timber" : "Supper";
            return OrderNearHall(project,purpose);
        }

        (Kind Project, int Site, int X, int Z, bool Ready, string Detail) OrderNearHall(Kind kind,string purpose)
        {
            if (!CanSpendPlank(kind)) return (kind,-1,0,0,false,Available(Good.Plank)==0 ?
                $"{kind} needs one hall plank." : $"{kind} waits while planks are saved for timber.");
            int stones = StoneCost(kind);
            if (Available(Good.Stone)<stones)
                return (kind,-1,0,0,false,$"{kind} needs stone · {Available(Good.Stone)}/{stones} at hall");
            // Each mountain shelf has room for workshops four steps apart.
            int spacing=Map==Valley.Meadow ? 5 : 4;
            for(int ring=spacing;ring<34;ring+=spacing)
            {
                int bx=0,bz=0;
                long best=long.MaxValue;
                for(int z=-ring;z<=ring;z+=spacing)
                    for(int x=-ring;x<=ring;x+=spacing)
                    {
                        if(Math.Abs(x)!=ring && Math.Abs(z)!=ring) continue;
                        // Vary the setback and lane on each order. Keep the
                        // original anchor as a fallback beside roads and crops.
                        int key=(x+34+(z+34)*69)*8+(int)kind;
                        long rank=Preference(key);
                        if(rank>=best) continue;
                        uint offset=Preference(-key);
                        int left=x+(int)(offset%3)-1, top=z+(int)(offset/3%3)-1;
                        bool Clear(int a,int b) => (!HasTarget || !Yard(a,b).Contains(TargetGX,TargetGZ)) &&
                            CanPlace(kind,a,b);
                        if(!Clear(left,top))
                        {
                            if(!Clear(x,z)) continue;
                            left=x;
                            top=z;
                        }
                        best=rank;
                        bx=left;
                        bz=top;
                    }
                if(best<long.MaxValue)
                    return (kind,-1,bx,bz,true,$"{purpose} · {kind} in {(PlanningInterval-PlanningTicks+19)/20}s");
            }
            return (kind,-1,0,0,false,$"No clear yard for a {kind}. Choose a site manually.");
        }
    }
}
