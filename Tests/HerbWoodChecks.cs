using System;
using Hills;

static class HerbWoodChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Violet Wood: "+detail);
    }

    static void Arrive(Town t,string issue)
    {
        Check(issue=="","travel "+issue);
        for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget,"arrival");
    }

    static void Harvest(Town t,int yield)
    {
        Arrive(t,t.MoveTo(0,1));
        int seeds=t.MixedSeeds;
        Arrive(t,t.Tend(12,12,PlotKind.Plant,crop:Crop.Herbs));
        Check(t.MixedSeeds==seeds-1,"planting");
        t.Tick(26,busy:true);
        int pending=t.MixedSeeds, stock=t.Remedies;
        Arrive(t,t.Tend(12,12,PlotKind.Harvest));
        Check(t.MixedSeeds==pending && t.Remedies==stock && t.Loads().Remedies==yield,"in transit");
        t=BreadRouteChecks.Copy(t);
        for(int i=0;i<400 && t.Workers[t.Player].Produce!=Crop.None;i++) t.Tick(.05f);
        Check(t.MixedSeeds==pending+1 && t.Remedies==stock+yield && t.Loads().Remedies==0,"delivery");
    }

    public static void Run()
    {
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,Difficulty.Normal,village);
            if(village) Check(t.TakeControl(t.Player),"guide");
            var clue=t.SecretAt(Secret.HerbWood);
            Check(!t.ChooseHerbs(HerbChoice.Study),"remote");
            int[] unseen=(int[])t.Discovered.Clone();
            Arrive(t,t.MoveTo(clue.X,clue.Z+1));
            Check(!t.Discover(clue.Kind) && !t.ChooseHerbs((HerbChoice)99) && t.HerbDay==0,"inspect");
            var bad=BreadRouteChecks.Copy(t);
            bad.MixedSeeds=int.MaxValue;
            Check(!bad.ChooseHerbs(HerbChoice.Seeds),"overflow");
            foreach(var choice in new[]{HerbChoice.Seeds,HerbChoice.Study})
            {
                var branch=BreadRouteChecks.Copy(t);
                bool study=choice==HerbChoice.Study;
                Check(branch.ChooseHerbs(choice) && branch.MixedSeeds==t.MixedSeeds+(study ? 0 : 3) &&
                    branch.Remedies==t.Remedies && branch.HerbDay==t.Day,"choose");
                var later=BreadRouteChecks.Copy(branch);
                later.Day+=later.DaysToChange;
                Check(later.HerbSeason==Season.Spring && later.CurrentSeason==Season.Summer &&
                    later.HerbLesson==choice && !later.ChooseHerbs(HerbChoice.Seeds) && !later.ChooseHerbs(HerbChoice.Study),"once");
                if(village) Harvest(BreadRouteChecks.Copy(branch),study ? 2 : 1);
                else
                {
                    var founding=BreadRouteChecks.Copy(branch);
                    Arrive(founding,founding.MoveTo(0,1));
                    Check(founding.OrderVillage(-5,0,0),"found");
                    founding.Tick(5);
                    for(int i=0;i<2400 && !founding.HallReady;i++) founding.Tick(.05f);
                    Check(founding.FoundedVillage && founding.HallReady,"finish hall");
                    later=BreadRouteChecks.Copy(founding);
                }
                later.ReleaseControl();
                Check(later.HerbLesson==choice && later.HerbDay==branch.HerbDay &&
                    later.CropUse(Crop.Herbs)==(study ? "2 remedies" : "1 remedy") &&
                    later.CropUse(Crop.Carrot)==Crop.Carrot.Use() && SettlementCheckpoint.Accepts(later,false),"handoff");
                branch.HerbDay=0;
                Check(!SettlementCheckpoint.Accepts(branch,false),"missing day");
                branch.HerbDay=t.Day+1;
                Check(!SettlementCheckpoint.Accepts(branch,false),"future day");
                branch.HerbDay=t.Day;
                branch.Discovered=unseen;
                Check(!SettlementCheckpoint.Accepts(branch,false),"unseen");
                branch.HerbLesson=HerbChoice.None;
                branch.HerbDay=0;
                Check(SettlementCheckpoint.Accepts(branch,false),"same map without a claim");
            }
            t.HerbLesson=(HerbChoice)99;
            t.HerbDay=t.Day;
            Check(!SettlementCheckpoint.Accepts(t,false),"invalid choice");
        }
        Console.WriteLine("Passed Violet Wood choices, herb deliveries and recovery.");
    }
}
