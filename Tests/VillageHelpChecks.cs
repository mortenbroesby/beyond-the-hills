using System;
using Hills;

static class VillageHelpChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Village help: "+detail);
    }

    public static void Run()
    {
        JourneyAndReturn();
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var village=Town.NewVillage(17,mode,appointMayor:true);
            Check(village.TakeControl(village.Player),"control Runa");
            for(int day=1;day<=8;day++)
            {
                village.Tick(Town.DaySeconds-village.DayTick/20,busy:true);
                Check(village.GuidingHero && !village.HelpingVillage && village.Yesterday.Diners>=2 &&
                    village.Yesterday.Fed==village.Yesterday.Diners,"independent supper "+day);
                if(day==2) village=BreadRouteChecks.Copy(village);
            }
            Check(village.Villagers>2 && village.Beds>=village.Villagers && village.ValidEconomy(),
                "grow while occupied after restore");
        }
        Check(SettlementPolicy.NeedsForager(2,false,1) && !SettlementPolicy.NeedsForager(2,false,2) &&
            !SettlementPolicy.NeedsForager(3,false,0) && SettlementPolicy.NeedsForager(3,true,2),"hut timing");
        Check(SettlementPolicy.BerryReserve(2,3,true)==5 && SettlementPolicy.BerryReserve(2,2,true)==2 &&
            SettlementPolicy.BerryReserve(2,3,false)==2,"admission reserve");
        Check(SettlementPolicy.Assistance(2,3,0)==HelpOrder.FishThenTimber &&
            SettlementPolicy.Assistance(2,3,1)==HelpOrder.TimberThenFish &&
            SettlementPolicy.Assistance(2,4,1)==HelpOrder.TimberOnly,"assistance priority");
        int normal=SettlementPolicy.ReviewInterval(9,2,Difficulty.Normal);
        Check(normal>=200 && normal<=280 && SettlementPolicy.ReviewInterval(9,2,Difficulty.Easy)==normal+120,
            "early mill review");
        Timber();
        var solo=Town.NewJourney(9);
        solo.Tick(30);
        Check(!solo.HelpingVillage && solo.IdleTicks==0 && !solo.Planning,"leave the journey alone");
        Check(solo.OrderVillage(-5,0,0),"found personally");
        solo.Tick(90);
        Check(!solo.Planning && solo.Sites.Count==1 && solo.SetPlanning(true),"delegate later");
        solo.Tick(240*5);
        Check(solo.SquareOpen && solo.BedGoal==32,"later mayor grows the same village");
        var t=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        Check(t.AssignBuilder(1,1),"reserve the free founder to isolate Runa’s catch");
        t.Tick(7);
        Check(!t.HelpingVillage && t.IdleTicks==140,"grace period");
        t=BreadRouteChecks.Copy(t);
        t.Tick(1);
        Check(t.HelpingVillage && t.ValidHelp() && !t.GuidingHero,"help from overview");
        var resumed=BreadRouteChecks.Copy(t);
        resumed.Tick(22);
        Check(resumed.Fish==1 && resumed.PersonalFish==0,"deliver once after restore");
        Check(t.TakeControl(t.Player) && !t.HelpingVillage && t.Fish==0,"take over");
        t.Tick(10,busy:true);
        Check(!t.HelpingVillage && t.IdleTicks==0,"respect open actions");
        t=BreadRouteChecks.Copy(t);
        t.Tick(9);
        Check(!t.HelpingVillage && t.GuidingHero && t.IdleTicks==0 &&
            t.Workers[t.Player].Task==Work.Manual,"standing still keeps control after restore");
        t.Tick(.1f,1,0);
        Check(!t.HelpingVillage && t.Fish==0 && t.GuidingHero,"steer without reward");
        t.ReleaseControl();
        t.SetPlanning(false);
        t.Tick(90);
        Check(t.Sites.Count==1 && !t.SquareOpen && t.Fish>0,"pause orders independently of fishing");
        t=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        for(int i=0;i<2400 && !t.Sites.Exists(s=>s.Kind==Kind.Farm);i++) t.Tick(1);
        var planned=t.Sites.Find(s=>s.Kind==Kind.Farm);
        Check(planned!=null && !planned.Complete && planned.Field.Length>=6 && t.ValidFields(),"order farmland with a barn");
        VillageScenarioChecks.CheckFarmSpace(t);
        var first=planned.Field[0];
        Check(!t.CanRoad(first.X,first.Z) && !t.CanPlace(Kind.Cottage,first.X,first.Z),"reserve the field immediately");
        t=BreadRouteChecks.Copy(t);
        Check(t.ValidFields(),"recover a field before its barn opens");
        t.Tick(240*14);
        VillageScenarioChecks.CheckFarmSpace(t);
        Check(t.Sites.Exists(s=>s.Kind==Kind.Farm && s.Complete && Array.Exists(s.Field,p=>p.Tilled)) &&
            t.Sites.Exists(s=>s.Kind==Kind.Forager && s.Patches.Count>=6) && t.Berries>0,"mayor provides worked fields and fruit");
        Check(t.BedGoal==32 && t.Villagers>12 && t.Beds>=t.Villagers && t.SquareOpen &&
            t.Learned(Study.Practice) && t.Sites.Exists(s=>s.Kind==Kind.Fishery && s.Complete) &&
            t.Sites.Exists(s=>s.Kind==Kind.Longhouse && s.Complete),"sustain a growing settlement");
        int count=t.Villagers, beds=t.Beds;
        Check(t.SetBedGoal(0),"stop welcoming");
        t.Tick(480);
        Check(t.Villagers==count && t.Beds==beds && t.BedGoal==0,"honour manual goal");
        Console.WriteLine("Village help and delegated growth passed");
    }

    // Follow one journey and compare the same village with and without automatic help.
    static void JourneyAndReturn()
    {
        var t=Town.NewJourney(9);
        Check(t.LightFire(0,0),"temporary camp");
        t.Tick(3);
        Check(t.FishFromShore(),"fish alone");
        t.Tick(24);
        Check(t.MoveTo(0,1)=="","walk back to camp");
        t.Tick(10);
        Check(t.CookFish() && t.EatFish() && t.PackCamp() && t.ChopNearestFir()=="","replace firewood");
        t.Tick(15);
        Check(t.Timber==1 && t.AcceptEvening() && t.MoveTo(t.InnX,t.InnZ+1)=="","visit Edda");
        t.Tick(25);
        Check(t.WaitForInn() && t.JoinEvening() && t.ShareTale(Tale.Road) && t.SleepAtInn(),"evening at the inn");
        Check(t.MoveTo(-5,1)=="","walk to future home");
        t.Tick(24);
        Check(t.PitchCamp(-5,0),"pitch a home");
        t.Tick(6);
        Check(t.AtFire && !t.InvitationSent && t.SettleHere(true),"choose to invite and delegate");
        t.Tick(20,busy:true);
        Check(t.HallReady && t.GuidingHero && t.Planning && t.MoveTo(t.InnX,t.InnZ+1)=="","leave the mayor in charge");
        t.Tick(25,busy:true);
        Check(t.AtInn,"return to Edda");
        var helping=BreadRouteChecks.Copy(t);
        helping.ReleaseControl();
        string Observe(Town town,bool occupied)
        {
            int fed=0,diners=0;
            for(int i=0;i<1800;i++)
            {
                town.Tick(1,busy:occupied);
                if(town.DayTick!=Town.SupperTick) continue;
                fed+=town.LastSupper;
                diners+=town.LastDiners;
            }
            Check(diners>0 && fed==diners && town.Villagers>2 && town.Beds>=town.Villagers,"feed and house neighbours from the inn");
            return $"{town.Villagers} residents, {town.Sites.Count} sites, {fed}/{diners} portions";
        }
        string free=Observe(helping,false),away=Observe(t,true);
        Check(helping.Planning && helping.Villagers>2 && helping.ValidEconomy(),"growth with Runa free");
        t=BreadRouteChecks.Copy(t);
        Console.WriteLine($"30 minutes from the inn. Occupied {away}. Free {free}.");
        Check(t.AtInn && t.Visits==1 && t.ValidOpening() && t.Planning && t.Sites.Exists(s=>s.Complete && s.Kind==Kind.Sawmill) &&
            t.MoveTo(t.HomeX,t.HomeZ)=="","home grew while Runa was away");
        t.Tick(25,busy:true);
        Check(t.AtHall,"walk back to the same hall");
        // Exercise reclaiming Runa during help even when the new berry garden
        // has already supplied two full suppers and the timber racks are full.
        t.Berries=0;
        t.ReleaseControl();
        for(int i=0;i<Town.DaySeconds && !t.HelpingVillage;i++) t.Tick(1);
        Check(t.HelpingVillage && t.TakeControl(t.Player) && t.GuidingHero &&
            !t.HelpingVillage && t.Planning && t.ValidHelp(),"reclaim Runa without dismissing the mayor");
    }

    static void Timber()
    {
        var t=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        // Shore travel varies with the river. Stop on the first automatic cut.
        for(int i=0;i<120 && t.Workers[t.Player].Task!=Work.Chop;i++) t.Tick(1);
        var w=t.Workers[t.Player];
        Check(w.Task==Work.Chop && t.HelpingVillage && t.ValidHelp(),"low logs before extra fish");
        int shed=w.SiteIndex, trees=t.Trees.Count;
        var ordered=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        ordered.TakeControl(ordered.Player);
        ordered.Fish=2*ordered.Villagers;
        ordered.Tick(2);
        ordered.ReleaseControl(); // Align the idle check with the first cut, before the shed exhausts the stand.
        for(int i=0;i<120 && ordered.Workers[ordered.Player].Task!=Work.Chop;i++) ordered.Tick(1);
        var target=ordered.Workers[ordered.Player];
        int gx=Town.Fine(target.PickupX),gz=Town.Fine(target.PickupZ);
        Check(ordered.HelpingVillage && ordered.Workers[ordered.Player].Task==Work.Chop &&
            ordered.TakeControl(ordered.Player) && ordered.MoveTo(ordered.HomeX,ordered.HomeZ)=="" && ordered.HasTarget &&
            !ordered.HelpingVillage && ordered.ValidHelp(),"hall shortcut interrupts automatic timber");
        ordered=BreadRouteChecks.Copy(ordered);
        ordered.Tick(5);
        Check(ordered.AtHall && ordered.Trees.Exists(tree=>tree.GX==gx && tree.GZ==gz),"resume walking without cutting");
        var stopped=BreadRouteChecks.Copy(t);
        stopped.Suspend(shed);
        Check(!stopped.HelpingVillage && stopped.ValidHelp() && stopped.Trees.Count==trees,"suspend before cutting");
        var interrupted=BreadRouteChecks.Copy(t);
        Check(interrupted.TakeControl(interrupted.Player) && interrupted.Trees.Count==trees &&
            !interrupted.HelpingVillage && interrupted.Workers[interrupted.Player].Task==Work.Manual,"keep uncut tree");
        t=BreadRouteChecks.Copy(t);
        // The rotated gate changes how long the trip to the rack takes.
        // Another cutter may finish first. Count the change on Runa's own tick.
        for(int i=0;i<100 && t.Workers[t.Player].Cargo==Good.None;i++)
        {
            trees=t.Trees.Count;
            t.Tick(.05f);
        }
        Check(t.Workers[t.Player].Cargo==Good.Log && t.Trees.Count==trees-1,"earn one log");
        t=BreadRouteChecks.Copy(t);
        int logs=t.Sites[shed].Logs;
        Check(t.TakeControl(t.Player) && t.Workers[t.Player].Task==Work.Out,"finish delivery first");
        for(int i=0;i<160 && t.Workers[t.Player].Cargo==Good.Log;i++) t.Tick(.05f);
        Check(t.Sites[shed].Logs==logs+1 && t.Workers[t.Player].Cargo==Good.None &&
            t.Workers[t.Player].Task==Work.Manual && t.GuidingHero,"rack receives one log and returns control");
    }
}
