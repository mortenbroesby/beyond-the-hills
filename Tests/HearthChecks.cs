using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class HearthChecks
{
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Town Copy(Town t) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,Fields),Fields);
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static void Dawn(Town t)
    {
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
    }

    public static void Run()
    {
        var t=Town.NewValley(7,mode:Difficulty.Easy);
        t.SetPlanning(false);
        t.Trees.Clear();
        t.PackedSupper=false;
        t.DayTick=1200;
        var inn=new Site{Kind=Kind.Tavern,X=5,Z=0,Complete=true,Furnished=true};
        inn.Furnish();
        t.Sites.Add(inn);
        foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            t.Sites.Add(new Site{Kind=Kind.Cottage,X=x,Z=z,Complete=true});
        t.FillHomes();
        var room=new RoomVisit(inn);
        t.SetStock(Good.Bread,t.SupperCost+1);
        Check(!t.LeadToast(room) && t.Invite(1),"Invite before a toast");
        var aborted=Copy(t);
        aborted.SetStock(Good.Bread,aborted.SupperCost);
        aborted.Tick(10);
        Check(aborted.Workers.All(w=>w.SharedDay==0) && aborted.Sites[1].Gatherings==0,"No phantom comfort");
        for(int i=0;i<600 && inn.Gatherings==0;i++) t.Tick(.05f);
        var guests=t.Workers.Where(w=>w.SharedDay==1).ToArray();
        Check(guests.Length==2 && !t.LeadToast(room) && guests.All(w=>t.WorkSaving(w)==20),"No remote toast");
        var runa=t.Workers[t.Player];
        runa.X=inn.GateX;
        runa.Z=inn.GateZ;
        var guest=guests[0];
        var home=t.HomeOf(guest);
        home.Furnished=true;
        Check(t.WorkSaving(guest)==25 && t.LeadToast(room) && !t.LeadToast(room) &&
            t.Available(Good.Bread)==t.SupperCost && t.ValidTrades(),"One toast and one spare loaf");
        t.Tick(9);
        Check(t.InsideAtWork(inn)==null && t.WorkSaving(guest)==25,"Share lasts until supper");
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
        Check(t.WorkSaving(guest)==20 && t.LastSupper==8,"Table bonus expires");
        home.Furnished=false;
        Check(t.WorkSaving(guest)==15,"Plain cottage remains viable");
        int seat=t.Workers.IndexOf(guest);
        guest.MissedMeals=1;
        guest.Warnings=2;
        var supported=Copy(t);
        supported.Workers[seat].Warnings=Town.WarningLimit;
        supported.Workers[seat].Task=Work.Idle;
        var alone=Copy(supported);
        alone.Workers[seat].Toasted=false;
        Dawn(supported);
        Dawn(alone);
        Check(supported.Villagers==8 && alone.Villagers==7 &&
            supported.Workers[seat].Warnings==Town.WarningLimit,"Toast defers departure without clearing warnings");
        var replay=Copy(t);
        Dawn(t);
        Dawn(replay);
        Check(guest.Warnings==2 && guest.MissedMeals==1 && guest.ReliefUsed &&
            JsonSerializer.Serialize(t,Fields)==JsonSerializer.Serialize(replay,Fields),"One hard dawn and replay");
        Check(replay.Workers[seat].ReliefUsed,"Stable resident");
        guest.Toasted=true;
        guest.SharedDay=t.FestivalDay=t.Day;
        Dawn(t);
        Check(guest.Warnings==3,"No repeated relief");
        guest.MissedMeals=0;
        Dawn(t);
        Check(!guest.ReliefUsed && guest.Warnings==0,"Recovery restores eligibility");
        guest.SharedDay=t.Day+1;
        Check(!t.ValidTrades(),"Reject future comfort");
        Console.WriteLine("Passed tavern service, hosted toast, work, warning relief and recovery.");
    }
}
