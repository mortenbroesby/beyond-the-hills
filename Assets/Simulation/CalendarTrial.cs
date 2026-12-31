#if VALLEY_PROFILE || !UNITY_5_3_OR_NEWER
using System;
using System.Text;

namespace Hills
{
    public static class CalendarTrial
    {
        public static readonly string[] Routes={"week","crowd","winter"};

        public static void Require(bool ok,string detail)
        {
            if(!ok) throw new InvalidOperationException("Calendar "+detail);
        }

        public static Town Begin(string route)
        {
            if(route=="winter")
            {
                var autumn=Town.RiverMeadow(9,Difficulty.Normal,true);
                TwoWinters.Prepare(autumn);
                return autumn;
            }
            Require(route=="week" || route=="crowd","unknown route");
            bool week=route=="week";
            var t=Town.MayorTrial(week ? 8 : 32,0);
            t.SetPlanning(false);
            t.SetStock(Good.Bread,32);
            if(week)
            {
                t.Day=Town.SeasonDays+1;
                // The successor grew up here and has completed a first building.
                var next=t.Workers[1];
                next.Born=2;
                next.AdultSince=6;
                next.FirstBuildDay=7;
                next.Practice[(int)Gear.Hammer]=1;
                Require(t.AssignBuilder(1,0),"appoint");
                t.OpenDay();
            }
            Require(SettlementCheckpoint.Accepts(t,false),"opening "+route);
            return t;
        }

        static void Winter(Town t,int last)
        {
            for(int day=t.Day;day<=last;day++)
            {
                TwoWinters.ToSupper(t);
                TwoWinters.Supper(t,day,false);
                t.Tick(Town.DaySeconds-Town.SupperTick/20,busy:true);
            }
        }

        static void Week(Town t,int days)
        {
            for(int i=0;i<days;i++)
            {
                t.Tick(Town.DaySeconds,busy:true);
                var elder=t.Workers[0];
                var next=t.Workers[1];
                Require(t.Adults==8 && t.LastDiners==8 && t.LastSupper==8 && elder.Retired &&
                    t.Builder(1)==next && next.Born==2 && next.AdultSince==6 && next.FirstBuildDay==7 &&
                    next.InheritedDay==15 && elder.RetirementDay==15 && elder.Successor==next.Face+1 && next.Predecessor==elder.Face+1 &&
                    t.HomeOf(elder)!=null && t.HomeOf(next)!=null,"succession on "+t.Day+" fed "+t.LastSupper);
            }
        }

        public static void FirstHalf(string route,Town t)
        {
            if(route=="week")
            {
                Require(t.RetireBuilder(t.Workers[0],t.Workers[1]),"handover "+t.HandoverIssue(t.Workers[0],t.Workers[1]));
                Week(t,3);
                Require(t.Day==18,"third dawn");
            }
            else if(route=="crowd")
            {
                t.Tick(Town.SupperTick/20,busy:true);
                Require(t.Adults==32 && t.LastDiners==32 && t.LastSupper==32,"crowded supper "+t.LastSupper);
            }
            else
            {
                Winter(t,49);
                Require(t.Day==50,"midwinter");
            }
        }

        public static void Finish(string route,Town t)
        {
            if(route=="week")
            {
                Week(t,4);
                Require(t.Day==22 && t.History.Count==7,"seven days");
            }
            else if(route=="crowd")
            {
                t.Tick(Town.DaySeconds-Town.SupperTick/20,busy:true);
                Require(t.Day==2 && t.Adults==32 && t.LastSupper==32,"crowded dawn");
            }
            else
            {
                Winter(t,56);
                TwoWinters.Thaw(t,false);
                Require(t.LastSupper==5,"last winter plate");
            }
        }

        public static string Record(string route,Town t)
        {
            Require(SettlementCheckpoint.Accepts(t,false),"checkpoint "+route+" day "+t.Day);
            var line=new StringBuilder($"{route} {t.Day}/{t.DayTick} fed={t.LastSupper}/{t.LastDiners} heat={t.LastHeatUsed}/{t.LastHeatNeed} bread={t.Available(Good.Bread)} logs={t.Available(Good.Log)}");
            for(int i=0;i<t.Adults;i++)
            {
                var w=t.Workers[i];
                int home=t.Sites.IndexOf(t.HomeOf(w));
                Require(home>=0,"bed "+w.Name);
                if(w.Retired || w.Predecessor!=0)
                    line.Append($" [{w.Name}:{w.Born}:{w.AdultSince}:{w.FirstBuildDay}:{w.Practice[(int)Gear.Hammer]}:{w.Predecessor}:{w.Successor}]");
                line.Append($" {w.Face}:{home}:{w.Task}:{w.Meals.Latest}:{w.BuilderSlot}:{w.RetirementDay}:{w.InheritedDay}");
            }
            return line.ToString();
        }
    }
}
#endif
