using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        const int ShortRest = 60;
        public const int FullRest = 140;

        // A search node describes the predicted facts after an action. Gate and
        // Pause retain the chosen actions, even after the simulated return.
        readonly struct Outing
        {
            public readonly int At, Gate, Pause, Elapsed, Cost;
            public Outing(int at, int gate, int pause, int elapsed, int cost)
            {
                At = at;
                Gate = gate;
                Pause = pause;
                Elapsed = elapsed;
                Cost = cost;
            }
        }

        // Uniform-cost forward search. Travel costs time and effort. A brief
        // stop is less restorative, but may be the only way to fit supper in.
        // Each action advances a fact exactly once, so depth is at most three.
        Outing PlanVisit(Worker guest, int atGate = -1,int sharedHome=0,Worker companion=null)
        {
            // A map edit must not split companions already on their way to one gate.
            if(FoundedVillage && atGate<0 && sharedHome==0 && guest.Task==Work.Visit &&
                Workers.Exists(w=>w!=guest && w.Task==Work.Visit && w.SiteIndex==guest.SiteIndex))
                sharedHome=guest.SiteIndex;
            int budget = SupperTick - DayTick - 1;
            var open = new List<Outing> { new Outing(atGate,atGate,0,0,0) };
            var home = HomeOf(guest);
            while (open.Count != 0)
            {
                int best = 0;
                for (int i=1; i<open.Count; i++)
                    if (open[i].Cost < open[best].Cost) best = i;
                Outing p = open[best];
                open.RemoveAt(best);
                if (p.At == 0 && p.Pause > 0) return p;
                if (p.At < 0)
                {
                    // Travel to an unclaimed gate. Residents favour their own
                    // cottage when it's within two seconds of the cheaper trip.
                    int start = Cell((int)guest.X,(int)guest.Z);
                    for (int i=1; i<Sites.Count; i++)
                    {
                        Site s = Sites[i];
                        if (!s.Complete || s.Suspended || Math.Abs(s.X-HallX)+Math.Abs(s.Z-HallZ) > 14 ||
                            (sharedHome!=0 ? i!=sharedHome :
                                Workers.Exists(w => w != guest && w.Task == Work.Visit && w.SiteIndex == i))) continue;
                        int walk = Route(start,Cell(s.GateX,s.GateZ),null,stroll:true);
                        if (walk < 0 || walk + ShortRest > budget) continue;
                        // Rank paired destinations first, then compare actual travel costs within a rank.
                        int penalty=companion!=null ? WalkPreference(guest,companion,s)*(SupperTick+FullRest) :
                            home!=null && home!=s ? 40 : 0;
                        open.Add(new Outing(i,i,0,walk,walk+penalty));
                    }
                }
                else if (p.Pause == 0)
                {
                    if (p.Elapsed + FullRest <= budget)
                        open.Add(new Outing(p.At,p.Gate,FullRest,p.Elapsed+FullRest,p.Cost));
                    if (p.Elapsed + ShortRest <= budget)
                        open.Add(new Outing(p.At,p.Gate,ShortRest,p.Elapsed+ShortRest,p.Cost+40));
                }
                else
                {
                    // Road costs depend on the tile entered, so price the
                    // return independently, including any detour around a yard.
                    int back = ReturnTicks(Sites[p.At]);
                    if (back >= 0 && p.Elapsed + back <= budget)
                        open.Add(new Outing(0,p.Gate,p.Pause,p.Elapsed+back,p.Cost+back));
                }
            }
            return default;
        }

        int ReturnTicks(Site s) => Route(Cell(s.GateX,s.GateZ),Cell(HomeX,HomeZ),null,stroll:true);
    }
}
