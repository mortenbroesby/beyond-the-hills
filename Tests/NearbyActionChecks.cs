using System;
using System.Collections.Generic;
using System.Linq;
using Hills;

static class NearbyActionChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    static void Timber()
    {
        var t=Town.NewJourney(9);
        var w=t.Workers[t.Player];
        w.X=-3; w.Z=3;
        var fir=t.Trees.First(p=>Town.Parent(p.GX)==-3 && Town.Parent(p.GZ)==3);
        var other=t.Trees.First(p=>Town.Parent(p.GX)==-5 && Town.Parent(p.GZ)==3);
        t.Trees.Clear();
        t.Trees.Add(fir);
        var choices=new List<NearbyActionTarget>();
        t.NearbyActions(choices);
        var pick=choices.Single();
        Check(pick.Ready && pick.ToPack && pick.Tree==fir && pick==t.PreviewTree(fir) &&
            !t.HasTarget && t.Timber==1,"One exact tree, no preview side effects");
        t.NearbyActions(choices,(x,z)=>false);
        Check(choices.Count==0 && t.StartNearbyAction(pick,false,(x,z)=>false)!="","Hide offscreen targets");
        t.Trees.Add(other);
        t.NearbyActions(choices);
        Check(choices.Count==2 && t.StartNearbyAction(pick,false)!="" && !t.HasTarget,
            "Do not switch to a cut when another tree arrives");
        var selected=t.PreviewTree(other);
        t.Trees.Reverse();
        Check(t.StartNearbyAction(selected,true)=="" && t.TargetGX==other.GX && t.TargetGZ==other.GZ &&
            t.StartNearbyAction(selected,true)!="","Explicit choice survives reorder but cannot repeat");
        Check(t.StopCutting() && !t.StopCutting() && t.Timber==1 && t.Trees.Contains(other) &&
            t.StartNearbyAction(selected,true)=="","Stop the approach, then order that tree again");
        t.Tick(6);
        Check(t.Timber==2 && !t.Trees.Contains(other) && t.Trees.Contains(fir),"One log to the pack");
        t.Trees.Remove(fir);
        t.Trees.Add(new Plot {GX=fir.GX,GZ=fir.GZ,Kind=PlotKind.Sapling,Ripe=true});
        Check(t.StartNearbyAction(pick,true)!="" && !t.HasTarget,"Replacement tree needs fresh consent");
        t.Trees.RemoveAll(p=>!p.Ripe);
        w.X=-3; w.Z=3;
        var tree=t.Trees.Single();
        var offer=t.PreviewTree(tree);
        tree.Species=WoodOrder.Birch;
        Check(t.StartNearbyAction(offer,true)!="" && !t.HasTarget,"Changed tree needs fresh consent");
        tree.Species=WoodOrder.Fir;
        t.TimberMarks.Add(new Woodland(-3,3,WoodOrder.Protect));
        Check(!t.PreviewTree(tree).Ready && t.StartNearbyAction(offer,true)!="","Protect woodland on release");
        t.TimberMarks.Clear();
        Array.Fill(w.Slots,new PackSlot {Good=Good.Bread,Count=10});
        t.NearbyActions(choices);
        Check(choices.Single().Issue=="Pack full" && t.StartNearbyAction(offer,true)!="" && !t.HasTarget,
            "Explain a full pack and reject an old press");
    }

    static void Banks()
    {
        var t=Town.NewJourney(9);
        var w=t.Workers[t.Player];
        var nearest=BreadRouteChecks.Copy(t);
        Check(nearest.FishFromShore(),"General cast remains available");
        var auto=nearest.Workers[nearest.Player];
        var bank=(from z in Enumerable.Range(-4,10) from x in Enumerable.Range(1,14)
            where t.FishingSpot(x,z) && (x!=auto.PickupX || z!=auto.PickupZ)
            select t.PreviewBank(x,z)).First(p=>p.Ready);
        Check(!t.FishFromShore(0,1) && !t.FishFromShore(t.RiverX(0),0) && !t.PersonalCast,
            "Reject invalid land and water without a fallback cast");
        Check(nearest.StopFishing() && nearest.StartNearbyAction(bank,true)!="","No order for a different Runa");
        Check(t.StartNearbyAction(bank,true)=="" && w.PickupX==bank.X && w.PickupZ==bank.Z &&
            t.StartNearbyAction(bank,true)!="","Walk to the selected bank exactly once");
        var saved=BreadRouteChecks.Copy(t);
        saved.Tick(25);
        Check(saved.PersonalFish==1 && saved.Fish==0,"Recover the exact cast and pack one fish");
        Check(t.StopFishing(),"Cancel an approach");
        w.X=bank.X; w.Z=bank.Z;
        var choices=new List<NearbyActionTarget>();
        t.NearbyActions(choices);
        Check(!choices.Any(c=>c.IsFish),"Standing on a bank does not suggest fishing");
        int waterX=bank.X+1;
        Check(t.Water(waterX,bank.Z) && t.BankByWater(waterX,bank.Z)==t.PreviewBank(bank.X,bank.Z) &&
            t.BankByWater(waterX,bank.Z,(x,z)=>false)==null,"Water previews only a visible legal bank");
        var selected=t.PreviewBank(bank.X,bank.Z);
        w.X-=3;
        Check(t.StartNearbyAction(selected,false)!="" && !t.PersonalCast,"Walking out of reach cancels a press");
        w.X=bank.X;
        Check(t.SetFocus(ResidentFocus.Fish) && t.StartNearbyAction(selected,true)!="" && t.Independent,
            "An automatic focus takes precedence");
        t.Hold();
        Check(t.StartNearbyAction(selected,false)!="" && !t.PersonalCast,"No implicit bank press");
        Check(t.StartNearbyAction(selected,true)=="" && t.PersonalCast && t.StopFishing(),
            "An explicit bank press casts then permits cancellation");
        w.X-=15;
        Check(!t.PreviewBank(bank.X,bank.Z).Ready && !t.FishFromShore(bank.X,bank.Z),"Keep the shore range");
        w.X=bank.X;
        Array.Clear(t.Discovered);
        Check(t.StartNearbyAction(selected,true)!="" && !t.PersonalCast,"Do not redirect an unknown bank");
    }

    static void VillageBank()
    {
        var t=Town.NewVillage(9,Difficulty.Easy,appointMayor:true);
        Check(t.TakeControl(t.Player) && t.FishFromShore(),"Guide the village fisher");
        var w=t.Workers[t.Player];
        int x=w.PickupX,z=w.PickupZ;
        Check(t.StopFishing(),"Cancel the general order");
        var bank=t.PreviewBank(x,z);
        Check(bank.Ready && !bank.ToPack,"Explain village delivery");
        // Simulate the route being blocked between preview and release.
        t.RegisterSite(new Site {Kind=Kind.Cottage,X=x,Z=z,Complete=true});
        Check(t.FishingSpot(x,z) && !t.PreviewBank(x,z).Ready && t.StartNearbyAction(bank,true)!="" &&
            !t.PersonalCast,"Never redirect an unreachable bank to another stretch");
        t.Sites.RemoveAt(t.Sites.Count-1);
        t.ReleaseControl();
        Check(t.StartNearbyAction(bank,true)!="" && !t.PersonalCast,"No order after giving up control");
        Check(t.TakeControl(t.Player) && t.FishFromShore(x,z) && !t.FishFromShore(x,z),
            "Exact cast accepts a single order");
        for(int i=0;i<600 && !w.Catch;i++) t.Tick(.05f);
        Check(w.Catch && t.PersonalFish==0,"Carry the catch home in a village");
    }

    static void Crops()
    {
        var t=Town.InhabitedVillage(9,Difficulty.Normal,true);
        Check(t.TakeControl(t.Player),"Visit the village garden");
        var w=t.Workers[t.Player];
        var ripe=t.Plots.Where(p=>p.Communal && p.Ripe).Take(2).ToArray();
        var crop=ripe[0];
        int x=Town.Parent(crop.GX),z=Town.Parent(crop.GZ);
        w.X=x; w.Z=z;
        var choices=new List<NearbyActionTarget>();
        t.NearbyActions(choices);
        var selected=choices.Single(c=>c.CropPlot==crop);
        Check(!selected.ToPack && !selected.IsFish && selected.Ready && !t.HasTarget &&
            choices.All(c=>c.CropPlot==null || c.CropPlot.Ripe) &&
            choices.Any(c=>c.CropPlot==ripe[1] && c.X==selected.X && c.Z==selected.Z && c!=selected),
            "Distinguish two ripe crops on the same tile");
        Check(t.StartNearbyAction(selected,false)!="" && !t.HasTarget,"Require a choice between ripe crops");
        crop.Ripe=false;
        Check(!t.PreviewCrop(crop).Ready && t.StartNearbyAction(selected,true)!="","Wait for a ripe crop");
        crop.Ripe=true;
        crop.Communal=false;
        Check(t.StartNearbyAction(selected,true)!="","Recheck garden ownership");
        crop.Communal=true;
        t.Plots.Reverse();
        Check(t.StartNearbyAction(selected,true)=="" && !t.PackHarvest && t.TargetGX==crop.GX &&
            t.TargetGZ==crop.GZ && t.Tool==PlotKind.Harvest,"Harvest the selected fine cell for the hall");
        t.Tick(.05f);
        Check(!t.Plots.Contains(crop) && w.Produce==Crop.Turnip && t.Plots.Contains(ripe[1]),
            "Bring the turnip home without taking the next one");
    }

    static void Grain()
    {
        var t=Town.InhabitedVillage(9,Difficulty.Easy);
        Check(t.TakeControl(t.Player),"Visit a single grain bed");
        var w=t.Workers[t.Player];
        var crop=t.Plots.First(p=>p.Communal && p.Ripe);
        t.Plots.RemoveAll(p=>p!=crop);
        crop.Communal=false;
        crop.Crop=Crop.Wheat;
        crop.Age=20*crop.Crop.Seconds();
        w.X=Town.Parent(crop.GX); w.Z=Town.Parent(crop.GZ);
        Array.Fill(w.Slots,new PackSlot {Good=Good.Bread,Count=10});
        var choices=new List<NearbyActionTarget>();
        t.NearbyActions(choices);
        var selected=choices.Single();
        Check(selected.CropPlot==crop && selected.Ready && !selected.ToPack &&
            t.StartNearbyAction(selected,false)=="" && !t.PackHarvest,
            "An ordinary grain harvest can still go to the hall when the pack is full");
        t.Tick(.05f);
        Check(w.Cargo==Good.Grain && w.CarriesSeed && w.Count(Good.Grain)==0,"Carry grain and seed home");
    }

    static void Seeds()
    {
        var solo=Town.NewJourney(9);
        var choices=new List<NearbyActionTarget>();
        var patch=solo.FindAt(-3,4);
        solo.Workers[solo.Player].X=patch.X;
        solo.Workers[solo.Player].Z=patch.Z;
        solo.NearbyActions(choices);
        Check(!solo.PreviewPatch(patch).Ready && choices.All(c=>c.Patch==null),
            "Respect the village garden boundary");
        var t=Town.NewVillage(9,Difficulty.Easy);
        Check(t.TakeControl(t.Player),"Guide Runa to a seed patch");
        patch=t.FindAt(-3,4);
        t.Trees.Clear(); // Isolate the patch for the single-target shortcut.
        var w=t.Workers[t.Player];
        w.X=patch.X; w.Z=patch.Z;
        int grain=t.GrainSeeds,mixed=t.MixedSeeds,fir=t.FirSeeds;
        t.NearbyActions(choices);
        var pick=choices.Single();
        Check(pick.Patch==patch && !pick.IsFish && !pick.ToPack && pick==t.PreviewPatch(patch),
            "Identify one seed patch");
        t.Finds.Remove(patch);
        var replacement=new WildFind { X=patch.X,Z=patch.Z };
        t.Finds.Add(replacement);
        Check(t.StartNearbyAction(pick,true)!="" && !t.HasTarget,"Reject a replacement patch");
        Check(t.StartNearbyAction(t.PreviewPatch(replacement),false)=="" && t.Tool==PlotKind.Gather,
            "One press gathers seeds");
        t.Tick(.05f);
        Check(t.FindAt(patch.X,patch.Z)==null && t.GrainSeeds==grain+patch.GrainSeeds &&
            t.MixedSeeds==mixed+2 && t.FirSeeds==fir+patch.FirSeeds && t.StartNearbyAction(pick,true)!="",
            "Collect the existing seed yield exactly once");
    }

    static void Assistance()
    {
        var t=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        Check(t.AssignBuilder(1,1) && t.TakeControl(t.Player),"Leave automatic fishing available");
        var normal=BreadRouteChecks.Copy(t);
        var choices=new List<NearbyActionTarget>();
        for(int tick=0;tick<Town.IdleDelay;tick++)
        {
            t.NearbyActions(choices);
            t.Tick(.05f);
            normal.Tick(.05f);
        }
        Check(!t.HelpingVillage && !normal.HelpingVillage && t.IdleTicks==0 && normal.IdleTicks==0,
            "Standing still with or without suggestions keeps control");
        t.ReleaseControl();
        t.Tick(Town.IdleDelay/20f);
        Check(t.HelpingVillage && !t.PersonalCast,"Village starts the trip to shore");
        for(int i=0;i<800 && t.ReelTicks==0;i++) t.Tick(.05f);
        Check(t.HelpingVillage && t.TakeControl(t.Player,keepFishing:true) && t.Reeling,
            "Join the line once it reaches the water");
        t.NearbyActions(choices);
        Check(choices.Count==0 && !t.HelpingVillage && t.Reeling,"Suggestions leave the player in control of the line");
    }

    public static void Run()
    {
        Timber();
        Banks();
        VillageBank();
        Crops();
        Grain();
        Seeds();
        Assistance();
        Console.WriteLine("Passed nearby tree choice, exact fishing, ripe crops, wild seeds and passive assistance.");
    }
}
