using System;
using System.Collections.Generic;

namespace Hills
{
    public partial class Town
    {
        const int ShortRest = 60;
        public const int FullRest = 140;

        bool GateClaimed(Worker guest,int gate)
        {
            foreach(var w in Workers)
                if(w!=guest && w.Task==Work.Visit && w.SiteIndex==gate) return true;
            return false;
        }

        static int RestFor(int remaining) => remaining>=FullRest ? FullRest : remaining>=ShortRest ? ShortRest : 0;

        // Only outbound choices need a queue. Like Route, planning is serial on each thread.
        [ThreadStatic] static List<(int Cost,int Gate,int Walk)> visitChoices;

        (int Gate,int Pause) PlanVisit(Worker guest,int atGate=-1,int sharedHome=0,Worker companion=null)
        {
            int budget=SupperTick-DayTick-1;
            if(budget<ShortRest) return default;
            if(atGate>=0)
            {
                int back=ReturnTicks(Sites[atGate]);
                int pause=back<0 ? 0 : RestFor(budget-back);
                return pause==0 ? default : (atGate,pause);
            }

            // A map edit must not split companions already on their way to one gate.
            if(FoundedVillage && sharedHome==0 && guest.Task==Work.Visit && GateClaimed(guest,guest.SiteIndex))
                sharedHome=guest.SiteIndex;
            var choices=visitChoices ??= new List<(int Cost,int Gate,int Walk)>();
            choices.Clear();
            var home=HomeOf(guest);
            int start=Cell((int)guest.X,(int)guest.Z);
            for(int i=1;i<Sites.Count;i++)
            {
                Site s=Sites[i];
                if(!s.Complete || s.Suspended || Math.Abs(s.X-HallX)+Math.Abs(s.Z-HallZ)>14 ||
                    (sharedHome!=0 ? i!=sharedHome : GateClaimed(guest,i))) continue;
                int walk = Route(start,Cell(s.GateX,s.GateZ),null,stroll:true);
                if(walk<0 || walk+ShortRest>budget) continue;
                int penalty=companion!=null ? WalkPreference(guest,companion,s)*(SupperTick+FullRest) :
                    home!=null && home!=s ? 40 : 0;
                choices.Add((walk+penalty,i,walk));
            }

            (int Gate,int Pause) best=default;
            var rank=(Total:int.MaxValue,BeforeReturn:int.MaxValue,Outbound:int.MaxValue,Gate:int.MaxValue);
            choices.Sort();
            foreach(var trip in choices)
            {
                if(trip.Cost>rank.Total) break;

                // Roads and slopes are directional. Both rests use this same walk home.
                int back=ReturnTicks(Sites[trip.Gate]);
                if(back<0) continue;
                int pause=RestFor(budget-trip.Walk-back);
                if(pause==0) continue;
                int cost=trip.Cost+(pause==ShortRest ? 40 : 0);
                // Preserve stable search order through the return, rest and outbound steps.
                var candidate=(cost+back,cost,trip.Cost,trip.Gate);
                if(candidate.CompareTo(rank)>=0) continue;
                rank=candidate;
                best=(trip.Gate,pause);
            }
            return best;
        }

        int ReturnTicks(Site s) => Route(Cell(s.GateX,s.GateZ),Cell(HomeX,HomeZ),null,stroll:true);
    }
}
