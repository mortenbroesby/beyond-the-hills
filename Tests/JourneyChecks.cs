using System;
using Hills;

static class JourneyChecks
{
    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }

    static Town Restore(Town valley)
    {
        var t=BreadRouteChecks.Copy(valley);
        Check(t.ValidOpening() && t.ValidSiteNumbers() && t.ValidEconomy() && t.ValidHauling() &&
            t.ValidHomes() && t.ValidSquare() && t.ValidGardenWork() && t.ValidJourney(),"Restore the solo opening");
        return t;
    }

    static void Homestead()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var t=Town.NewJourney(9,mode);
            Check(t.PitchCamp(0,0),"homestead tent");
            t.Tick(6);
            var home=t.Sites[0];
            Check(t.Workers[0].Add(Good.Log,8) && t.BuildCabin() && !t.StartHomestead(home) &&
                t.DressCabin(home,CabinStyle.Pine) && t.PlaneBoard(home) && !t.StartHomestead(home) &&
                t.PlaneBoard(home) && t.StartHomestead(home) && !t.StartHomestead(home) &&
                t.Workers[0].Count(Good.Plank)==0,"two personal boards, once");
            Check(!t.BakeFromGarden(home) && t.SleepUntilMorning(new RoomVisit(home),18),"wait until morning");
            t=Restore(t);
            home=t.Sites[0];
            Check(home.GardenReady(t.Day) && !t.BakeFromGarden(home) && t.EatSnack(),"keep produce while full");
            var runa=t.Workers[0];
            float x=runa.X;
            runa.X+=8;
            Check(!t.BakeFromGarden(home),"cannot collect from afar");
            runa.X=x;
            Check(t.BakeFromGarden(home) && t.Snacks==2 && t.ValidRunaCare() && t.EatSnack() &&
                !t.BakeFromGarden(home),"one oatcake a day");
            home.GardenDay++;
            Check(!SettlementCheckpoint.Accepts(t,false),"reject future garden");
            home.GardenDay--;
            Check(t.OrderVillage(-5,0,0),"invite from homestead");
            t.Tick(6);
            t=Restore(t);
            home=t.Sites[1];
            Check(home.Homestead && !home.GardenReady(t.Day) && t.RunaSheltered && SettlementCheckpoint.Accepts(t,false),
                "keep garden, shelter and harvest history when founding");
        }
    }

    static void TimberCabin()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var t=Town.NewJourney(9,mode);
            Check(t.PitchCamp(0,0),"choose the cabin site");
            t.Tick(6);
            Check(t.AtTent && !t.BuildCabin() && t.Workers[t.Player].Add(Good.Log,8),"save up for timber walls");
            int timber=Array.FindIndex(t.Workers[t.Player].Slots,s=>s.Good==Good.Log);
            Check(t.TransferChest(true,timber,false) && t.Workers[t.Player].Add(Good.Log),"leave timber in the tent");
            Check(t.BuildCabin() && !t.BuildCabin() && !t.PackCamp() && t.Timber==4 && !t.HallReady &&
                t.SoloCabin && t.Beds==0 && t.ValidOpening(),"permanent personal home");
            var home=t.Sites[0];
            Check(t.AtCabin(home) && RoomVisit.Valid(home) && SettlementCheckpoint.Accepts(t,false),"valid cabin");
            var room=new RoomVisit(home);
            room.SelectChest(79);
            int slot=Array.FindIndex(t.Workers[t.Player].Slots,s=>s.Good==Good.Log);
            Check(room.ChestSlots[0].Good==Good.Log && t.Workers[t.Player].Chest[0].Empty,"move tent contents exactly once");
            Check(!room.Shared && t.TransferChest(true,slot,false,room) && !room.Toggle(79) && !room.Place(25,Furnishing.Store),"private goods");
            Check(!t.PlaneBoard(home) && t.DressCabin(home,CabinStyle.Pine) && t.Timber==1 &&
                t.DressCabin(home,CabinStyle.Fjord) && t.PlaneBoard(home) && t.Timber==0 &&
                t.Workers[t.Player].Count(Good.Plank)==1,"furnish once, redecorate and craft");
            Check(t.CookPorridge() && t.SleepUntilMorning(room,18),"use stove and bed");
            t=Restore(t);
            Check(!t.OrderVillage(0,0,0) && t.OrderVillage(-5,0,0) && t.ValidOpening() &&
                SettlementCheckpoint.Accepts(t,false),"found separately");
            t=Restore(t);
            t.Tick(6);
            home=t.Sites[1];
            Check(t.FoundedVillage && t.Villagers==2 && t.Beds==0 && !t.Demolish(1) &&
                home.Cabin==CabinStyle.Fjord && home.Chests[0].Slots[0].Good==Good.Log && home.Chests[0].Slots[0].Count==2 &&
                SettlementCheckpoint.Accepts(t,false),"keep cabin and belongings after founding");
        }
    }

    static void TentStorage()
    {
        var t=Town.NewJourney();
        Check(!t.AddTent() && t.LightFire(0,0),"start a fire before adding canvas");
        t.Tick(3);
        Check(!t.AddTent() && t.Workers[t.Player].Add(Good.Log,2) && t.AddTent(),"tent requires extra timber");
        t.Tick(2);
        Check(!t.PackCamp() && !t.AddTent(),"no overlapping camp actions");
        t=Restore(t);
        t.Tick(4);
        Check(t.AtTent && t.Timber==1 && t.CampGrain==3 && !t.AddTent(),"keep food and spend one log");
        int slot=Array.FindIndex(t.Workers[t.Player].Slots,s=>s.Good==Good.Log);
        Check(t.TransferChest(true,slot,false) && t.Timber==0 && t.PackCamp() && t.Timber==1 &&
            !t.CanOpenChest(null),"recover the tent but not its fuel");
        t=Restore(t);
        Check(t.PitchCamp(0,0),"pitch again");
        t.Tick(6);
        Check(t.AtTent && t.TransferChest(false,0,false) && t.Timber==1 &&
            !t.TransferChest(false,0,false) && t.CampGrain==3,"carry stored possessions between stops");
    }

    static void Supper()
    {
        var t=Town.NewJourney();
        Check(t.Workers[t.Player].Gear==Gear.Axe && t.Workers[t.Player].Count(Good.Log)==1 &&
            t.Workers[t.Player].ValidPack(),"Runa carries a log and her equipped axe");
        Check(t.CarriedGrain==3 && !t.HasStop && !t.CookPorridge() && !t.SleepByFire(),"No fire on arrival");
        Check(!t.LightFire(0,1) && t.CarriedGrain==3 && t.LightFire(0,0),"Light a fire on suitable ground");
        t.Tick(3);
        Check(!t.PitchCamp(1,0) &&
            !t.LightFire(0,0) && t.TemporaryFire && t.SeekingHome && t.Sites.Count==0 &&
            t.CarriedGrain==0 && t.CampGrain==3 && t.AtFire,"Light one fire without settling");
        t=Restore(t);
        Check(!t.CookFish() && t.FishFromShore() && !t.CookPorridge() && !t.PackCamp(),"Leave supplies behind");
        t.Tick(4);
        t=Restore(t);
        t.Tick(20);
        var runa=t.Workers[t.Player];
        Check(runa.Task==Work.Manual && t.FishingSpot((int)runa.X,(int)runa.Z) && t.PersonalFish==1 &&
            !runa.Catch && t.Fish==0 && !t.AtFire && !t.CookFish() && !t.SleepByFire(),"Keep the catch on shore");
        Check(t.MoveTo(t.StopX,t.StopZ)!="" && t.MoveTo(t.StopX,t.StopZ+1)=="","Return beside the fire");
        t.Tick(10);
        Check(t.CookFish() && !t.CookFish() && t.CookPorridge() && t.CampGrain==2 &&
            t.GrilledFish==1 && t.PersonalFish==0 && t.Porridge==1,"One input per meal");
        t=Restore(t);
        Check(t.EatFish() && !t.EatFish() && t.EatPorridge() && !t.EatPorridge() && t.MealsEaten==2,
            "Eat each portion exactly once");
        int wake=t.WakeHour;
        Check(t.SleepByFire() && t.Day==2 && t.Hour==wake && t.Minute==0 && t.SeekingHome,"Wake still on the road");
        t=Restore(t);
        Check(t.PackCamp() && t.CarriedGrain==2 && t.CampGrain==0 && !t.HasStop && !t.AtFire &&
            t.Timber==0 && t.ChopNearestFir()=="","Pack only remaining grain and seek more fuel");
        t.Tick(12);
        var sapling=t.Trees.Find(tree=>!tree.Ripe);
        Check(t.Timber==1 && sapling!=null && sapling.Age>0,"A new fir grows after harvesting");
        t.Tick((899-sapling.Age)*.05f);
        Check(!sapling.Ripe && sapling.Age==899,"The replacement takes time");
        t.Tick(.05f);
        Check(sapling.Ripe && t.MoveTo(-4,1)=="","The fir matures again");
        t.Tick(8);
        Check(t.PitchCamp(-4,0),"Build a home elsewhere");
        t.Tick(6);
        Check(!t.TemporaryFire && t.HasStop && t.CarriedGrain==0 &&
            t.CookPorridge() && t.CookPorridge() && !t.CookPorridge() && t.Porridge==2 &&
            t.SleepByFire() && !t.HallReady,"Cook and sleep at home without duplicating grain");
        t=Restore(t);
        Check(!t.LightFire(-3,0) && t.PackCamp() && t.CarriedGrain==0 && t.Porridge==2 &&
            t.Timber==1 && t.Wakes==2,"Prepared food travels and shelter yields one log");
        t.CarriedGrain=3;
        Check(!t.ValidOpening(),"Reject duplicated cargo");
    }

    internal static void Run()
    {
        TimberCabin();
        Homestead();
        TentStorage();
        Supper();
        var t=Town.NewJourney(13);
        Check(t.SeekingHome && t.Hour==9 && t.Map==Valley.Meadow && t.Mode==Difficulty.Normal &&
            t.Workers.Count==1 && t.GuidingHero && t.Villagers==0 && t.Sites.Count==0 && !t.AtHall &&
            !t.HallReady && !t.FoundHall() && !t.SetPlanning(true),"An unclaimed meadow with Runa alone");
        t.Tick(Town.DaySeconds*3);
        Check(t.Day==4 && t.LastDiners==0 && !t.Planning && t.Sites.Count==0,"Waiting never starts a village");
        t=Restore(t);
        Check(t.CampIssue(0,0)=="" && !t.PitchCamp(0,1) && !t.PitchCamp(t.RiverX(0),0) &&
            !t.PitchCamp(-100,0) && !t.PitchCamp(int.MaxValue,0) && t.SeekingHome,"Preview, obstruction and reach");
        Check(t.MoveTo(-4,1)=="" && !t.PitchCamp(0,0),"Walking cannot settle");
        t=Restore(t);
        t.Tick(8);
        Check(t.SeekingHome && t.CampIssue(-4,0)=="","Reach another clearing");
        var obstacle=new Plot {Kind=PlotKind.Stone,GX=Town.Fine(-4),GZ=Town.Fine(0)};
        t.Plots.Add(obstacle);
        Check(!t.PitchCamp(-4,0) && t.Sites.Count==0,"Revalidate a preview before confirming");
        t.Plots.Remove(obstacle);
        Check(t.PitchCamp(-4,0),"Confirm placement at a chosen site");
        t.Tick(6);
        Check(t.AtHall && !t.PitchCamp(-4,0) && !t.FoundHall(),"Pitch once at the chosen site");
        t=Restore(t);
        Check(t.MoveTo(0,1)=="","Leave camp");
        t.Tick(Town.DaySeconds);
        Check(t.Sites.Count==1 && t.Sites[0].X==-4 && !t.AtHall && !t.PackCamp() && !t.HallReady &&
            !t.NextOrder().Ready,"Home stays put without activating the old gate or hall");
        Check(t.MoveTo(-4,1)=="","Return to camp");
        t.Tick(8);
        Check(t.PackCamp() && !t.PackCamp() && t.SeekingHome && !t.AtHall,"Pack in person");
        t=Restore(t);
        Check(t.PitchCamp(-3,0),"Choose a new home");
        t.Tick(6);
        Check(t.ValidOpening() && t.Sites.Count==1,"Only one home remains");
        t=Restore(t);
        t.Sites[0].Suspended=false;
        Check(!t.ValidOpening(),"Reject an active hall order in a solo checkpoint");
        var ordinary=Town.NewValley();
        Check(ordinary.ValidOpening() && !ordinary.PitchCamp(1,0) && !ordinary.PackCamp(),"Ordinary opening");
        ordinary.Sites.Clear();
        Check(!ordinary.ValidOpening(),"An ordinary village still requires a hall site");
        Console.WriteLine("Passed solo travel, fire, supper, rest, fir renewal, relocation and recovery");
    }
}
