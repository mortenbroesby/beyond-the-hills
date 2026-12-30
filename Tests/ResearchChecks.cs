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
        var spa=new Town { KnowledgeTicks=399 };
        Check(!spa.Unlocked(Kind.Sauna) && !spa.BuyKnowledge(Study.Sauna),"Sauna needs 40 points");
        spa.KnowledgeTicks=404;
        Check(spa.BuyKnowledge(Study.Sauna) && spa.Unlocked(Kind.Sauna) && !spa.Unlocked(Kind.Tavern)
            && spa.KnowledgeTicks==4 && !spa.BuyKnowledge(Study.Sauna),"Independent sauna plan");
        var plan=ProductionCatalog.Building(Kind.Sauna);
        Check(plan.Planks==1 && plan.Stone==1,"Sauna materials");
        var t=new Town();
        Check(t.ValidStudy() && t.KnowledgePoints==0 && !t.BuyKnowledge(Study.Practice),"No starting grant");
        foreach(var goal in Enum.GetValues<Study>())
            Check(ResearchCatalog.Name(goal)!=null && ResearchCatalog.Cost(goal)>0,"Missing study definition");
        t.KnowledgeTicks=809;
        Check(!t.BuyKnowledge((Study)99) && !t.BuyKnowledge(Study.Rivercraft) &&
            !t.BuyKnowledge(Study.Hospitality) && !t.BuyKnowledge(Study.Joinery) &&
            t.KnowledgeTicks==809,"Blocked purchase leaves all points");
        Check(t.BuyKnowledge(Study.Milling) && !t.Learned(Study.Practice) &&
            !t.BuyKnowledge(Study.Milling) && t.KnowledgeTicks==9,"Independent purchase keeps fraction");
        var shop=new Site { Kind=Kind.Sawmill };
        t.Sites.Add(shop);
        t.KnowledgeTicks=1609;
        Check(!t.BuyKnowledge(Study.Joinery),"Wait for construction");
        shop.Complete=true;
        Check(t.BuyKnowledge(Study.Joinery) && t.Unlocked(Kind.Carpenter) &&
            !t.BuyKnowledge(Study.Hospitality),"Unlocking does not build the workshop");
        t.Sites.Add(new Site {Kind=Kind.Carpenter,Complete=true});
        Check(t.BuyKnowledge(Study.Hospitality) && t.KnowledgeTicks==9 && !t.Unlocked(Kind.Sauna),"Tavern unlock");
        t.Sites.RemoveRange(1,2);
        Check(t.Unlocked(Kind.Tavern) && t.ValidStudy(),"Retain plans after demolition");
        t.KnowledgeTicks=-1;
        Check(!t.ValidStudy(),"Reject negative points");

        var village=Town.InhabitedVillage(9,Difficulty.Normal,appointMayor:true);
        village.SquareOpen=true;
        village.RegisterSite(new Site {Kind=Kind.School,Complete=true,X=-5});
        village.ManualLearning=true;
        village.KnowledgeTicks=400;
        village.PlanningTicks=village.PlanningInterval;
        village.Tick(.05f);
        Check(village.KnowledgePoints==40 && !village.Learned(Study.Practice),"Respect manual saving");
        village.ManualLearning=false;
        village.PlanningTicks=village.PlanningInterval;
        Check(village.Tick(.05f).LearnedStudy==Study.Nursery && village.KnowledgePoints==10 &&
            !village.Learned(Study.TimberFraming),"Mayor spends only for delegated plans");

        var town=new Town();
        var oven=new Site { Kind=Kind.Bakery, Complete=true };
        town.RegisterSite(oven);
        int index=town.Sites.IndexOf(oven);
        Town.GuestOrder Forecast(int gap) => new Town.GuestOrder(town,index,null,gap);
        Check(Forecast(5).Flour==3,"Untrained bread forecast");
        town.Knowledge[(int)Study.Milling]=true;
        town.Knowledge[(int)Study.BatchBaking]=true;
        Check(Forecast(5).Flour==2 && Forecast(3).Loaves==5,"Count the second batch bonus");
        oven.NextBreadBonus=true;
        Check(Forecast(3).Flour==1 && Forecast(3).Loaves==3 && oven.NextBreadBonus,"Forecast preserves cadence");
    }
}
