using System;
using Hills;

static class ResearchChecks
{
    static void Check(bool success,string message)
    {
        if(!success) throw new Exception(message);
    }

    public static void Run()
    {
        var town=new Town();
        Check(StudyRules.Prerequisite(Study.Practice)==null && Town.RequiredStudy(Kind.School)==null &&
            ResearchCatalog.Reward(Study.Milling)==null,"No phantom prerequisite or building");
        Check(Enum.GetValues<Study>().Length==StudyRules.Count,"Every study has a progress slot");
        foreach(var goal in Enum.GetValues<Study>())
        {
            Check(ResearchCatalog.Name(goal)!=null && ResearchCatalog.Cost(goal)>0,"Missing study definition");
            Check(town.PlanStudy(goal).Next==Study.Practice,"Every goal starts at practice");
        }
        Check(town.PlanStudy(Study.BatchBaking).Seconds==120 && town.PlanStudy(Study.TimberFraming).Seconds==144,
            "Full staffed paths for optional production studies");
        Check(Town.RequiredStudy(Kind.Tavern)==Study.Hospitality && town.PlanStudy(Study.Hospitality).Seconds==168 &&
            StudyRules.OnPath(Study.Hospitality,Study.Joinery) && !StudyRules.OnPath(Study.Hospitality,Study.Milling),
            "Tavern path");
        Check(town.AccessToStudy(Study.Practice)==Town.StudyAccess.School &&
            town.AccessToStudy(Study.Hospitality)==Town.StudyAccess.Prerequisite,"Different blockers");
        void Finish(Study s) => town.StudyProgress[(int)s]=town.StudyCost(s);
        Finish(Study.Practice);
        Finish(Study.Sawing);
        town.StudyProgress[(int)Study.Joinery]=200;
        var plan=town.PlanStudy(Study.Hospitality);
        Check(plan.Next==Study.Joinery && plan.Seconds==84 && !town.Unlocked(Kind.Tavern),"Preserve partial work");
        Finish(Study.Joinery);
        Finish(Study.Hospitality);
        Check(town.PlanStudy(Study.Hospitality).Next==null && town.PlanStudy(Study.Hospitality).Seconds==0 &&
            town.Unlocked(Kind.Tavern),"Completed path");
        Finish(Study.Handcarts);
        Check(town.PlanStudy(Study.Rivercraft).NeedsDiscovery &&
            town.AccessToStudy(Study.Rivercraft)==Town.StudyAccess.Discovery,"Discovery is separate from cost");
        var school=new Site { Kind=Kind.School };
        town.Sites.Add(school);
        Check(town.AccessToStudy(Study.Milling)==Town.StudyAccess.Construction,"Finish school first");
        school.Complete=true;
        school.Suspended=true;
        Check(town.AccessToStudy(Study.Milling)==Town.StudyAccess.Suspended,"Resume school first");
        school.Suspended=false;
        Check(town.StartStudy(Study.Milling) && !town.CanQueue(Study.Rivercraft) &&
            town.QueueStudy(Study.Smoking),"Queue needs discovery or a valid follow-up");
        town.PlanStudy(Study.Nursery);
        Check(town.Topic==Study.Milling && town.QueuedStudy==(int)Study.Smoking,"Browsing cannot change work");
        var oven=new Site { Kind=Kind.Bakery, Complete=true };
        town.RegisterSite(oven);
        int index=town.Sites.IndexOf(oven);
        Town.GuestOrder Forecast(int gap) => new Town.GuestOrder(town,index,null,gap);
        Check(Forecast(5).Flour==3,"Untrained bread forecast");
        Finish(Study.Milling);
        Finish(Study.BatchBaking);
        Check(Forecast(5).Flour==2 && Forecast(3).Loaves==5,"Count the second batch bonus");
        oven.NextBreadBonus=true;
        Check(Forecast(3).Flour==1 && Forecast(3).Loaves==3 && oven.NextBreadBonus,"Forecast preserves cadence");
    }
}
