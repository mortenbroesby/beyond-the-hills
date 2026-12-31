using System;
using System.Text.Json;
using Hills;

static class TimberPlanChecks
{
    static void Winters()
    {
        var autumn=Town.RiverMeadow(9,Difficulty.Normal,true);
        TwoWinters.Prepare(autumn);
        foreach(bool trade in new[]{false,true})
        foreach(bool recover in new[]{false,true})
        {
            var t=BreadRouteChecks.Copy(autumn);
            void Reload()
            {
                if(!recover) return;
                t=BreadRouteChecks.Copy(t);
                Check(SettlementCheckpoint.Accepts(t,false),"winter reload day "+t.Day);
            }
            for(int day=42;day<=56;day++)
            {
                if(day==45 && trade)
                {
                    Check(t.MoveTo(t.PostX,Town.PostZ+1)=="","winter visit");
                    for(int i=0;i<1000 && t.HasTarget;i++) t.Tick(.05f);
                    for(int sold=0;sold<2;sold++)
                    {
                        TwoWinters.Post(t,sold,false);
                        Check(!t.Trade(Good.Bread,true) && t.Trade(Good.Log,false),"winter sale");
                        Reload();
                    }
                    TwoWinters.Post(t,2,false);
                    Check(t.Trade(Good.Bread,true),"buy bread");
                    Reload();
                    Check(!t.Trade(Good.Bread,true),"spent purse");
                    TwoWinters.Post(t,2,true);
                }
                TwoWinters.ToSupper(t);
                if(day==56) Reload();
                TwoWinters.Supper(t,day,trade && day>=45);
                t.Tick(Town.DaySeconds-t.DayTick/20f,busy:true);
                Check(t.SalesLeft==4 && t.TradePrice(Good.Log,false)==(t.OrderGood==Good.Log ? 2 : 1),"new bid");
            }
            TwoWinters.Thaw(t,trade);
        }
        Console.WriteLine("Passed two winters through thaw with and without recovery.");
    }
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Timber comparison "+detail);
    }

    public static void Run()
    {
        Winters();
        var t=Town.RiverMeadow(9,Difficulty.Normal,true);
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        string before=JsonSerializer.Serialize(t,options);
        var plan=t.TimberPlan();
        Check(plan.Stock.Planks==4 && plan.Stock.Stone==3 && plan.CottageLeft.Planks==-1 &&
            plan.MillLeft.Planks==0 && plan.MillLeft.Stone==2 && !plan.SpareBridgePlank &&
            plan.BridgeLeft.Planks==-1,"retain timber safeguards");
        Check(before==JsonSerializer.Serialize(t,options),"preview altered save");
        Check(t.Workers[t.Player].Add(Good.Log,2) && t.TimberPlan().Logs==plan.Logs,"private pack");
        t.SetStock(Good.Plank,6);
        Check(t.Place(Kind.Cottage,-5,0),"cottage");
        for(int i=0;i<600 && t.Carried(Good.Plank)==0;i++) t.Tick(.05f);
        Check(t.Carried(Good.Plank)==1 && t.TimberPlan().BridgeLeft.Planks==0,"carried plank");
        for(int i=0;i<600 && t.Sites[^1].Planks==0;i++) t.Tick(.05f);
        Check(t.Sites[^1].Planks==1 && t.TimberPlan().CottageLeft.Planks==0,"staged plank");
        t=Town.WinterValley();
        t.SetStock(Good.Log,6);
        t.Day=45;
        plan=t.TimberPlan();
        Check(plan.Demand==2 && plan.Nights==12 && plan.Warm==3 && plan.AfterSale==2 &&
            plan.WorkLogs==0 && plan.WorkWithHeat==0 && plan.WorkWithoutHeat==6 && plan.Logs==6,"three fires, rack excluded");
        Check(plan.Price==2 && plan.Sales==4 && !t.Trade(Good.Log,false),"bid requires visit");
        t.HeatingTrial=false;
        Check(t.TimberPlan().WorkLogs==6 && t.TimberPlan().WorkWithHeat==0,"release reserve");
        t.Knowledge[(int)Study.Sawing]=true;
        t.MillGifts=1;
        Check(plan.BoardsPerLog==2 && t.TimberPlan().BoardsPerLog==4,"mill output");
        t=Town.RiverMeadow(9,Difficulty.Normal,true);
        t.Day=9;
        t.SetStock(Good.Log,5);
        Check(t.TakeControl(t.Player) && t.MoveTo(t.PostX,Town.PostZ+1)=="","post");
        for(int i=0;i<1000 && t.HasTarget;i++) t.Tick(.05f);
        int coins=t.Coins;
        for(int i=0;i<4;i++)
        {
            plan=t.TimberPlan();
            Check(plan.Price==(i<2 ? 2 : 1) && plan.Sales==4-i && t.Trade(Good.Log,false),"live bid");
            coins+=plan.Price;
            t=BreadRouteChecks.Copy(t);
            Check(t.Coins==coins && t.Available(Good.Log)==4-i && SettlementCheckpoint.Accepts(t,false),"sale recovery");
        }
        Check(t.TimberPlan().Sales==0 && !t.Trade(Good.Log,false),"closed");
        t.Tick(Town.DaySeconds,busy:true);
        Check(t.TimberPlan().Sales==4 && t.TimberPlan().Price==1,"tomorrow");
        Console.WriteLine("Passed five timber choices, current commitments, heat, sale quota and recovery.");
    }
}
