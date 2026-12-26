using Hills;
using System;

static class RunaPaceChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    internal static void Run()
    {
        foreach(var t in new[]{Town.NewJourney(),Town.NewValley()})
        {
            var runa=t.Workers[t.Player];
            int now=t.DayTick;
            t.Tick(.25f,-1,0);
            Check(Math.Abs(runa.X+1.1f)<.001f && t.DayTick==now+5,"Run 1.1 tiles in five world ticks");
            t.Tick(.45f,-Town.WalkInput,0);
            Check(Math.Abs(runa.X+2.1f)<.001f,"Walk deliberately in nine ticks");
            t.Tick(.05f,-.2f,0);
            float stop=runa.X;
            t.Tick(.5f);
            Check(stop< -2.1f && stop> -2.15f && runa.X==stop,"Feather the stick and brake");
        }
        var diagonal=Town.NewJourney();
        diagonal.Tick(.25f,-1,1);
        var w=diagonal.Workers[0];
        Check(Math.Abs(w.X*w.X+(w.Z-1)*(w.Z-1)-1.21f)<.001f,"Clamp diagonal steering");
        var path=Town.NewJourney();
        Check(path.MoveTo(-4,1)=="","Choose a destination");
        path.Tick(.15f);
        path=BreadRouteChecks.Copy(path);
        path.Tick(.7f);
        Check(path.HasTarget && path.Workers[0].Steps==1,"Keep running after a checkpoint");
        path.Tick(.05f);
        Check(!path.HasTarget && path.Workers[0].X==-4 && path.Timber==1,"Arrive without working");
        Check(path.MoveTo(-3,2)=="","Diagonal route");
        path.Tick(.3f);
        Check(!path.HasTarget && path.Workers[0].Z==2,"Six ticks diagonally");
        var returning=Town.NewJourney();
        var runner=returning.Workers[0];
        Check(returning.MoveTo(returning.PostX,Town.PostZ+1)=="","Visit Signe");
        returning.Tick(30);
        Check(returning.MoveTo(-4,1)=="","Run home from the post");
        returning.Tick(20);
        Check(Math.Abs(runner.FootX+4)<.01f && Math.Abs(runner.FootZ-1)<.01f &&
            returning.PitchCamp(-4,0),"Visible arrival leaves the shelter yard clear");
        var routine=Town.NewValley();
        routine.CarryOn();
        Check(!routine.RunningPace(routine.Workers[routine.Player]),"Leave autonomous chores at walking pace");
        routine.ReleaseControl();
        Check(!routine.RunningPace(routine.Workers[routine.Player]),"Hand back ordinary travel");
        var village=Town.NewSettlement();
        Check(village.MoveTo(-1,1)=="","Guide an ordinary villager");
        village.Tick(.25f);
        Check(village.HasTarget && village.Workers[village.Controlled].Steps==4,"Keep villagers walking");
        village.Tick(.2f);
        Check(!village.HasTarget,"Nine ticks to walk");
        var bank=Town.NewJourney();
        bank.Tick(12,1,0);
        Check(bank.Workers[0].X<bank.RiverX(1) && bank.Sites.Count==0,"No running through the river");
        Console.WriteLine("Passed Runa running, walking, routes, restore and ordinary villager pace.");
    }
}
