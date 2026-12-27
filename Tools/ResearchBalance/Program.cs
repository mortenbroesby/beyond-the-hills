using System;
using System.Linq;
using Hills;

// Compare deliberate research orders. Every village buys the same base plans.
if(args.Length>1 || (args.Length==1 && args[0]!="--stock-up"))
    throw new ArgumentException("Expected no arguments or --stock-up");
Console.WriteLine("seed,days,target,bakingDay,framingDay,people,completed,meals,diners,winterMeals,winterDiners,coldNights,baked,bonus,stored");
if(args.Length==0)
{
    foreach(int seed in new[]{9,17})
    foreach(bool framing in new[]{false,true})
    foreach(bool baking in new[]{false,true})
        Run(seed,0,baking,framing);
}
else
{
    // A fully stocked bakery earns no bonus. Compare the next higher order.
    foreach(bool baking in new[]{false,true}) Run(9,32,baking,false);
}

static void Run(int seed,int target,bool baking,bool framing)
{
    var t=Town.NewVillage(seed,Difficulty.Normal,appointMayor:true);
    t.ShortFirstYear=true;
    t.HeatingTrial=true;
    int days=4*t.SeasonLength;
    int fed=0,diners=0,winterFed=0,winterDiners=0,cold=0,baked=0,flour=0;
    int bakingDay=0,framingDay=0;
    bool orderedBaking=false,orderedFraming=false;
    void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception($"Seed {seed}, target {target}, day {t.Day}, baking={baking}, framing={framing}: {detail}");
    }

    Check(t.Planning && t.HallReady,"Expected a founded village with a mayor");
    for(int day=1;day<=days;day++)
    {
        bool winter=t.CurrentSeason==Season.Winter;
        if(target>0 && t.CurrentSeason==Season.Autumn && t.SeasonDay==1)
        {
            var oven=t.Sites.Find(s=>s.Kind==Kind.Bakery && s.Complete);
            Check(oven!=null,"Missing bakery at autumn");
            oven.StockTarget=target;
        }
        while(t.Day==day)
        {
            // Let the mayor establish fishing, then take control of school spending.
            if(t.Learned(Study.Practice))
            {
                t.ManualLearning=true;
                Study? next=!t.Learned(Study.Milling) ? Study.Milling :
                    !t.Learned(Study.Joinery) ? Study.Joinery : (Study?)null;
                if(!next.HasValue && baking && !t.Learned(Study.BatchBaking)) next=Study.BatchBaking;
                if(!next.HasValue && framing && !t.Learned(Study.TimberFraming)) next=Study.TimberFraming;
                if(next.HasValue)
                {
                    if(t.Scholar<0) t.AssignScholar();
                    if(t.BuyKnowledge(next.Value))
                    {
                        if(next==Study.BatchBaking) orderedBaking=true;
                        if(next==Study.TimberFraming) orderedFraming=true;
                    }
                }
                else if(t.Scholar>=0) t.PauseStudy();
            }

            t.Tick(10);
            Check(orderedBaking || !t.Learned(Study.BatchBaking),"Automatic baking");
            Check(orderedFraming || !t.Learned(Study.TimberFraming),"Automatic framing");
            if(bakingDay==0 && t.Learned(Study.BatchBaking)) bakingDay=day;
            if(framingDay==0 && t.Learned(Study.TimberFraming)) framingDay=day;
            if(winter && t.DayTick==Town.SupperTick && t.ColdWork) cold++;
        }
        Check(t.DayTick==0 && t.Day==day+1 && t.Yesterday.Diners>0,"Missed a daily ledger");
        Check(SettlementCheckpoint.Accepts(t,false),"Invalid dawn settlement");
        var ledger=t.Yesterday;
        fed+=ledger.Fed;
        diners+=ledger.Diners;
        baked+=ledger.Baked;
        flour+=ledger.Goods[(int)Good.Flour].Used;
        if(winter)
        {
            winterFed+=ledger.Fed;
            winterDiners+=ledger.Diners;
        }
    }

    var recipe=ProductionCatalog.Batch(Good.Bread);
    int bonus=baked-flour/recipe.Amount*recipe.Yield;
    int completed=t.Sites.Count(s=>s.Complete);
    Console.WriteLine($"{seed},{days},{target},{bakingDay},{framingDay},{t.Villagers},{completed},{fed},{diners},"+
        $"{winterFed},{winterDiners},{cold},{baked},{bonus},{t.Available(Good.Bread)}");
    Check(t.Year==2 && t.CurrentSeason==Season.Spring && winterDiners>0 && fed==t.MealsServed,"Incomplete winter");
    Check(t.Learned(Study.Milling) && t.Learned(Study.Joinery),"Base plans unfinished");
    Check((bakingDay>0)==baking && (framingDay>0)==framing,"Unexpected study completion");
    Check(baking ? bonus>=0 : bonus==0,"Unexpected bonus loaves");
    if(target>0 && baking) Check(bonus>0,"Higher order did not exercise baking");
}
