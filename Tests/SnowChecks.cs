using System;
using Hills;

static class SnowChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Snowstead "+detail);
    }

    static void Growth(Town t,int rate)
    {
        t.Day=43;
        t.DayTick=0;
        var plot=new Plot {Kind=PlotKind.Plant,Crop=Crop.Turnip};
        t.Plots.Add(plot);
        var farm=new Site {Kind=Kind.Farm,X=-5,Complete=true,Suspended=true,
            Field=FieldOrderChecks.Prepared(-5,3),Beds=new[]{1,1}};
        t.Sites.Add(farm);
        farm.Field[1].Crop=Crop.Barley;
        Check(t.CurrentSeason==Season.Winter && t.WinterRate==rate &&
            Math.Abs(t.CropSeconds(30)-3000f/rate)<.01f,"forecast");
        if(rate==60)
            foreach(var crop in new[]{Crop.Turnip,Crop.Wheat,Crop.Potato})
                Check(Math.Ceiling(t.CropSeconds(crop.Seconds())/SimulationClock.ClockRate)==Math.Ceiling(crop.Seconds()*35d/6),"display "+crop);
        int wheat=t.FieldTicks(farm,0), barley=t.FieldTicks(farm,1);
        t.Tick(4);
        int grown=rate*80/100;
        Check(plot.Age==grown && farm.Beds[0]==grown+1 && farm.Beds[1]==grown/2+1,"winter rates");
        Check(t.FieldTicks(farm,0)==wheat-80 && t.FieldTicks(farm,1)==barley-80,"countdown");
        t.Day=56;
        t.DayTick=Town.DaySeconds*20-200;
        Check(Math.Abs(t.CropSeconds(30)-(40-rate*.1f))<.01f,"thaw estimate");
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(1);
        Check(t.CurrentSeason==Season.Spring && plot.Age==grown+20,"spring");
    }

    public static void Run()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool village in new[]{false,true})
        {
            var t=Town.RiverMeadow(9,mode,village);
            if(village) Check(t.TakeControl(t.Player),"guide");
            var c=t.SecretAt(Secret.Snowstead);
            Check(!t.Known(c.X,c.Z) && !t.VisitSnowstead(SnowOffer.Logs),"remote");
            var bad=BreadRouteChecks.Copy(t);
            bad.SnowGift=SnowOffer.Straw;
            bad.SnowDay=t.Day;
            Check(!SettlementCheckpoint.Accepts(bad,false),"unseen");
            for(int x=c.X-3;x<=c.X+3;x++)
            {
                Check(t.Occupied(Town.StepArea(x,c.Z+1)) && t.Occupied(Town.StepArea(x,c.Z)),"reserved");
                Check(!t.Water(x,c.Z) && t.Rise(x,c.Z)==t.Rise(c.X,c.Z),"ground");
            }
            Check(t.MoveTo(c.X,c.Z+1)=="","route");
            for(int i=0;i<2400 && t.HasTarget;i++) t.Tick(.05f);
            Check(t.AtSecret(c.Kind) && !t.Discover(c.Kind) && !t.VisitSnowstead((SnowOffer)99),"inspect");
            foreach(int offset in new[]{-3,3,0})
            {
                Check(t.MoveTo(c.X+offset,c.Z+1)=="","frontage");
                for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
                Check(!t.HasTarget && t.AtSecret(c.Kind) && t.SnowDay==0,"reach "+offset);
            }
            bad=BreadRouteChecks.Copy(t);
            Array.Fill(bad.Workers[bad.Player].Slots,new PackSlot {Good=Good.Stone,Count=1});
            Check(!bad.VisitSnowstead(SnowOffer.Logs) && bad.SnowDay==0 && bad.VisitSnowstead(SnowOffer.Straw),"full");
            foreach(var offer in new[]{SnowOffer.Logs,SnowOffer.Straw})
            {
                var branch=BreadRouteChecks.Copy(t);
                int logs=branch.Workers[branch.Player].Count(Good.Log);
                Check(branch.VisitSnowstead(offer) && branch.SnowDay==t.Day &&
                    branch.Workers[branch.Player].Count(Good.Log)==logs+(offer==SnowOffer.Logs ? 2 : 0),"gift");
                branch=BreadRouteChecks.Copy(branch);
                Check(SettlementCheckpoint.Accepts(branch,false) && !branch.VisitSnowstead(SnowOffer.Logs) &&
                    !branch.VisitSnowstead(SnowOffer.Straw),"restore");
                bad=BreadRouteChecks.Copy(branch);
                bad.SnowDay=0;
                Check(!SettlementCheckpoint.Accepts(bad,false),"missing day");
                bad.SnowDay=t.Day+1;
                Check(!SettlementCheckpoint.Accepts(bad,false),"future");
                bad.SnowDay=t.Day;
                bad.SnowGift=(SnowOffer)99;
                Check(!SettlementCheckpoint.Accepts(bad,false),"invalid offer");
                Growth(branch,(mode==Difficulty.Easy ? 75 : 50)+(offer==SnowOffer.Straw ? 10 : 0));
            }
        }
        Console.WriteLine("Passed Snowstead, both starts, winter gardens, wheat, barley, forecasts and recovery.");
    }
}
