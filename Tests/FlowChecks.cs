using System;
using System.Text.Json;
using Hills;

static class FlowChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    public static void Run()
    {
        var t=new Town();
        t.Workers.RemoveRange(3,t.Workers.Count-3);
        Check(t.History.Count==0 && t.Yesterday==null,"No invented history");
        t.Sites.Add(new Site { Kind=Kind.Bakery, Complete=true, X=-5 });
        t.SetStock(Good.Flour,1);
        t.OpenDay();
        for(int i=0;i<2000 && t.Carried(Good.Bread)==0;i++) t.Tick(.05f);
        Check(t.Carried(Good.Bread)>0 && t.Flow(0).Made==4 && t.Flow(0).Other==0 &&
            t.Flow(0,Good.Flour).Used==1,"Baked portions count while on the road");
        void Dawn()
        {
            t.DayTick=Town.DaySeconds*20-1;
            t.Tick(.05f);
        }
        Dawn();
        for(int i=0;i<2000 && t.Available(Good.Bread)<2;i++) t.Tick(.05f);
        Check(t.Flow(1).Closing==4 && t.Flow(0).Made==0 && t.Flow(0).Net==0 &&
            t.Available(Good.Bread)==2,"Delivery after dawn is not new food");
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
        Check(t.LastSupper==3 && t.Flow(0).Used==4 && t.Flow(0).Other==0,"Odd supper uses two loaves");
        for(int i=2;i<=9;i++)
        {
            t.SetStock(Good.Stone,i+1);
            Dawn();
        }
        var options=new JsonSerializerOptions{IncludeFields=true,IgnoreReadOnlyProperties=true};
        t=JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,options),options);
        string before=JsonSerializer.Serialize(t,options);
        Check(t.ValidEconomy() && t.History.Count==7 && t.Flow(0,Good.Stone).Opening==10,"Bounded restored history");
        for(int i=1;i<=7;i++)
        {
            var row=t.Flow(i,Good.Stone);
            Check(row.Closing==11-i && row.Other==1 && row.Made==0,"Unclassified stock remains visible in order");
        }
        Check(JsonSerializer.Serialize(t,options)==before,"Inspection is read only");
        t.History.Add(new EconomyDay());
        Check(!t.ValidEconomy(),"Reject eighth day");
        t.History.RemoveAt(7);
        t.History[6].Goods[1].Made=-1;
        Check(!t.ValidEconomy(),"Reject negative production");
        t.History[6].Goods=null;
        Check(!t.ValidEconomy(),"Reject missing counts");
        Console.WriteLine("Passed seven-day material and food accounts.");
    }
}
