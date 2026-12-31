using System;
using System.Linq;
using Hills;

static class FishingBankChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static int Survey(Valley map,int x,int z,bool sea)
    {
        var t=Town.FishingValley(map);
        Check(t.ValidBridges() && t.ValidEconomy() && t.ValidStudy() && t.ValidHomes() &&
            t.CanPlace(Kind.Fishery,x,z),"Legal site "+map);
        var plan=t.FishingTrip(x,z,0);
        Check(plan.Sea==sea && plan.WalkTicks>0,"Bank type "+map);
        for(int facing=3;facing>=0;facing--)
        {
            if(!t.CanPlace(Kind.Fishery,x,z,facing)) continue;
            var preview=t.FishingTrip(x,z,facing);
            Check(t.Place(Kind.Fishery,x,z,facing),"Place after preview");
            float walk=t.TravelTime(0,1,preview.X,preview.Z)+t.TravelTime(preview.X,preview.Z,0,1);
            Check(Math.Abs(walk*20-preview.WalkTicks)<.01,"Both legs with proposed walls");
            if(facing!=0) t.Sites.RemoveAt(t.Sites.Count-1);
        }
        Check(t.Sites.Count==2 && t.ValidBridges(),"Build for supper");
        int first=0,second=0,early=0;
        bool sent=false;
        for(int tick=1;t.DayTick<Town.SupperTick;tick++)
        {
            t.Tick(.05f);
            if(!sent && t.Workers.FirstOrDefault(p=>p.Task==Work.Fishing) is Worker w)
            {
                Check(w.PickupX==plan.X && w.PickupZ==plan.Z,"Preview matches the actual cast");
                sent=true;
            }
            if(first==0 && t.Fish>0) first=tick;
            if(second==0 && t.Fish>=2) second=tick;
            if(tick==1200) early=t.Fish;
        }
        int caught=t.Today.Fresh.Made;
        Check(sent && first>0 && caught==t.Fish+t.Today.Fresh.Used &&
            t.LastSupper==Math.Min(8,6+caught),"One portion per delivery");
        Console.WriteLine($"{map} {(sea?"sea":"river")} at {x},{z} shore {plan.X},{plan.Z} walk {plan.WalkTicks} ticks first {first} second {second} at 60s {early} got {caught} fed {t.LastSupper}");
        return caught;
    }

    static void ReelChecks()
    {
        Town Cast(bool founded=false)
        {
            var t=founded ? Town.NewVillage(9,Difficulty.Normal,appointMayor:true) : Town.NewJourney(9);
            if(founded) t.TakeControl(t.Player);
            Check(t.FishFromShore() && !t.Reel(),"No bonus en route");
            for(int i=0;i<500 && !t.Reeling;i++) t.Tick(.05f);
            Check(t.Reeling && t.ReelTicks==1,"At the bank");
            return t;
        }

        var passive=Cast();
        var miss=Cast();
        Check(!miss.Reel() && miss.ReelAttempt<0,"Miss leaves the timer alone");
        passive.Tick(7.9f);
        miss.Tick(7.9f);
        Check(passive.PersonalFish==0 && miss.PersonalFish==0,"No early fish");
        passive.Tick(.05f);
        miss.Tick(.05f);
        Check(passive.PersonalFish==1 && miss.PersonalFish==1 && !miss.Reeling,"Passive duration");

        var t=Cast();
        while(!t.ReelReady) t.Tick(.05f);
        int timer=t.Workers[t.Player].Timer;
        Check(t.Reel() && t.Workers[t.Player].Timer==timer-20 && !t.Reel(),"One bonus per pass");
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidReel() && !t.Reel() && t.ReelAttempt==1,"Cannot repeat after restore");
        Check(t.StopFishing() && t.PersonalFish==0 && !t.Reeling && t.ValidReel(),"Cancel");
        Check(t.FishFromShore() && t.Workers[t.Player].Timer==160 && !t.Reel(),"Clean next cast");

        foreach(bool village in new[]{false,true})
        {
            t=Cast(village);
            var w=t.Workers[t.Player];
            int ticks=1,hits=0;
            while(t.Reeling && ticks<160)
            {
                if(t.ReelReady && t.Reel()) hits++;
                t.Tick(.05f);
                ticks++;
            }
            Check(hits>=2 && ticks<=120 && w.FishingSkill==1 && !t.Reel() && t.ValidReel(),"Active catch");
            if(village) t.Tick(15);
            Check(village ? t.Fish==1 && t.PersonalFish==0 : t.PersonalFish==1 && t.Fish==0,"One fish sent to the correct place");
        }
    }

    static void AutomaticCasts()
    {
        foreach(bool repeat in new[]{false,true})
        {
            var t=Town.NewVillage(9,Difficulty.Normal);
            Check(t.AssignBuilder(1,0) && t.AssignBuilder(2,1),"isolate automatic casts from village fishing");
            if(repeat) Check(t.TakeControl(t.Player) && t.SetFocus(ResidentFocus.Fish),"Guide Runa");
            else
            {
                t.Tick(Town.IdleDelay/20f);
                var approaching=BreadRouteChecks.Copy(t);
                Check(approaching.HelpingVillage && approaching.TakeControl(approaching.Player,keepFishing:true) &&
                    !approaching.VillageJob && approaching.Workers[approaching.Player].Task==Work.Manual &&
                    approaching.Fish==0 && approaching.ValidHelp(),"Selection interrupts the walk to shore");
                approaching.IdleTicks=1;
                Check(!SettlementCheckpoint.Accepts(approaching,false),"Reject a personal idle countdown");
                var stale=BreadRouteChecks.Copy(t);
                stale.Controlled=stale.Player;
                Check(!SettlementCheckpoint.Accepts(stale,false),"Reject an automatic approach under player control");
                for(int i=0;i<800 && t.ReelTicks==0;i++) t.Tick(.05f);
                Check(t.HelpingVillage && t.TakeControl(t.Player,keepFishing:true),"Join at the bank");
            }
            for(int i=0;i<800 && !t.Reeling;i++) t.Tick(.05f);
            Check(t.Reeling && t.ReelTicks==1 && !t.HelpingVillage && t.VillageJob!=repeat,"Join automatic fishing");
            var idle=BreadRouteChecks.Copy(t);
            var missed=BreadRouteChecks.Copy(t);
            Check(!missed.Reel() && missed.ReelAttempt==-1,"Early automatic attempt");
            while(!t.ReelReady) t.Tick(.05f);
            int timer=t.Workers[t.Player].Timer;
            Check(t.Reel() && t.Workers[t.Player].Timer==timer-20 && t.Independent==repeat &&
                !t.HelpingVillage && t.VillageJob!=repeat,"Pull without taking over");
            t=BreadRouteChecks.Copy(t);
            Check(SettlementCheckpoint.Accepts(t,false) && !t.Reel(),"Restore spent attempt");
            if(!repeat)
            {
                t.ReleaseControl(keepFishing:true);
                t=BreadRouteChecks.Copy(t);
                Check(!t.Reeling && !t.Reel() && t.HelpingVillage && SettlementCheckpoint.Accepts(t,true),
                    "Village view has no active controls");
                Check(t.TakeControl(t.Player,keepFishing:true) && t.Reeling && !t.Reel() && t.ReelAttempt==1 &&
                    t.Workers[t.Player].Timer==timer-20,"Follow the same cast");
            }
            var cancelled=BreadRouteChecks.Copy(t);
            if(repeat) cancelled.Hold(); else cancelled.StopFishing();
            Check(cancelled.ValidReel() && cancelled.ReelTicks==0 && !cancelled.Reeling &&
                !cancelled.VillageJob && cancelled.Fish==0,"Clear interrupted automatic cast");
            t.Tick((timer-20)/20f);
            Check(t.Workers[t.Player].Catch && t.Workers[t.Player].FishingSkill==1 &&
                t.Fish==0 && !t.Reeling,"One faster catch, still in transit");
            foreach(var ordinary in new[]{idle,missed})
            {
                ordinary.Tick(7.9f);
                Check(ordinary.Reeling && ordinary.Workers[ordinary.Player].Timer==1,"Unassisted duration");
                ordinary.Tick(.05f);
                Check(ordinary.Workers[ordinary.Player].Catch,"Finish without timing");
            }
            for(int i=0;i<500 && t.Fish==0;i++) t.Tick(.05f);
            Check(t.Fish==1 && t.PersonalFish==0 && t.ValidReel(),"One automatic delivery");
            if(repeat)
            {
                for(int i=0;i<500 && !t.Reeling;i++) t.Tick(.05f);
                Check(t.Independent && t.Reeling && t.ReelAttempt==0,"Fish again without a new order");
            }
        }
    }

    public static void Run()
    {
        NearbyActionChecks.Run();
        ReelChecks();
        AutomaticCasts();
        Survey(Valley.Meadow,3,4,false);
        Survey(Valley.Meadow,4,-5,false);
        var hidden=Town.FishingValley();
        Array.Clear(hidden.Discovered);
        Check(hidden.FishingTrip(4,-5,0).WalkTicks<0 && !hidden.CanPlace(Kind.Fishery,4,-5),
            "No route through unknown banks");
        Console.WriteLine("Passed bank selection, paired trips, delivery and supper.");
    }
}
