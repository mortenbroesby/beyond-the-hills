using System;
using Hills;

static class MillQueueChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Mill queue "+detail);
    }

    public static void Run()
    {
        var start=Town.RiverMeadow(9,Difficulty.Normal,true);
        start.PrepareMillQueue();
        MillShift RunShift(string mode)
        {
            var t=BreadRouteChecks.Copy(start);
            var rack=t.Sites[^2];
            var mill=t.Sites[^1];
            if(mode=="Cart") t.Knowledge[(int)Study.Handcarts]=true;
            if(mode=="Road") Check(t.BuildRoad(rack.GateX,rack.GateZ,mill.GateX,mill.GateZ),"lay road");
            if(mode=="Skill") t.Workers[0].Practice[(int)Gear.Axe]=Worker.Trained;
            if(mode=="Full") t.FillMillStore();
            var uninterrupted=new MillShift();
            uninterrupted.Advance(BreadRouteChecks.Copy(t),MillShift.Window);
            var shift=new MillShift();
            shift.Advance(t,180);
            if(mode!="Full") Check(t.Workers[2].Task==Work.HaulLog,"rolling");
            t=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(t,false),mode+" reload");
            shift.Advance(t,MillShift.Window);
            Check(shift.SameRoute(uninterrupted),mode+" interrupted");
            Console.WriteLine(mode+" "+shift);
            if(mode=="Full")
            {
                Check(shift.Full==MillShift.Window && shift.Waiting>0 && shift.Pickups==0 && shift.Boards==0,"full");
                Check(t.TakeControl(t.Player) && t.MoveTo(t.PostX,Town.PostZ+1)=="","post");
                for(int i=0;i<1000 && t.HasTarget;i++) t.Tick(.05f,busy:true);
                Check(t.Trade(Good.Copper,false) && t.SpaceFor(Good.Plank)==20,"free slot");
                t=BreadRouteChecks.Copy(t);
                Check(SettlementCheckpoint.Accepts(t,false),"freed reload");
                var released=new MillShift();
                released.Advance(t,900);
                Console.WriteLine("Released "+released);
                Check(released.Waiting<shift.Waiting && released.Full==0 && released.Boards>0 && released.Sawing>0,"restart");
            }
            return shift;
        }
        var walk=RunShift("Walk");
        var road=RunShift("Road");
        var cart=RunShift("Cart");
        var skill=RunShift("Skill");
        RunShift("Full");
        Check(walk.Load==1 && walk.Boards>0 && walk.Cutting>0 && walk.Sawing>0,"baseline");
        Check(road.SameRoute(walk),"road changed work");
        Check(cart.Load==2 && cart.Pickup==walk.Pickup && cart.LoadedWalk==walk.LoadedWalk && cart.LogsDelivered>walk.LogsDelivered &&
            cart.Boards>walk.Boards && cart.Trips<walk.Trips,"cart");
        Check(skill.Cutting>0 && skill.Cutting<walk.Cutting && skill.CutterWalk>0 && skill.CutterWalk==walk.CutterWalk,"practice");
    }
}
