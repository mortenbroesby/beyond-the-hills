using System;
using System.Linq;
using Hills;

static class VillageScenarioChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Scenario: "+detail);
    }

    public static void CheckFarmSpace(Town t)
    {
        const int gap=Town.Subdivisions;
        foreach(var farm in t.Sites.Where(s=>s.Kind==Kind.Farm))
        foreach(var other in t.Sites.Where(s=>s!=farm))
        {
            Check(other.Kind!=Kind.Farm || farm.Field.All(p=>other.Field.All(q=>
                Math.Abs(p.X-q.X)>1 || Math.Abs(p.Z-q.Z)>1)),"keep neighbouring farm plots distinct");
            var yard=Town.Yard(other.X,other.Z,other.Kind,other.Facing);
            var border=new GridFootprint(yard.GX-gap,yard.GZ-gap,yard.Width+2*gap,yard.Height+2*gap);
            Check(!border.Overlaps(Town.Yard(farm.X,farm.Z,farm.Kind,farm.Facing)) &&
                farm.Field.All(p=>!border.Overlaps(Town.StepArea(p.X,p.Z))),
                $"farm {farm.X},{farm.Z} needs room beside {other.Kind} {other.X},{other.Z}");
        }
    }

    static void CheckInhabitedStart()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool mayor in new[]{false,true})
        foreach(int seed in new[]{0,9,17,24519})
        {
            var village=Town.InhabitedVillage(seed,mode);
            Check(village.CanPlace(Kind.Woodcutter,-5,0) && village.CanPlace(Kind.Cottage,-4,-3) &&
                village.CanPlace(Kind.Cottage,-7,1),"clear first project choices");
            var frame=village.Sites.Single(s=>!s.Complete);
            Check(frame.Kind==Kind.Cottage && frame.Stage==2 && frame.Planks==1 &&
                village.Available(Good.Plank)==4,"one frame with staged wood, four planks free");
            Check(village.Villagers==6 && village.Beds==6 && village.ValidHomes() &&
                village.Sites.Count(s=>s.Occupants>0)==2,"six neighbours in two cottages");
            Check(village.Plots.Any(p=>p.Crop==Crop.Turnip && p.Ripe) && village.ValidCrops() &&
                village.CanPlace(Kind.Woodcutter,-5,0),"garden and timber site");
            Check(village.Steward==-1 && village.SquareOpen && village.BedGoal==32 && SettlementCheckpoint.Accepts(village,true),"planner pending");
            var restored=BreadRouteChecks.Copy(village);
            Check(restored.SetPlanning(mayor) && restored.TakeControl(restored.Player),"choose planner and guide Runa");
            restored=BreadRouteChecks.Copy(restored);
            Check(restored.Planning==mayor && restored.GuidingHero,"planner survives recovery");
            restored.Tick(Town.DaySeconds-restored.DayTick/20,busy:true);
            Check(restored.Sites.Any(s=>s.X==frame.X && s.Z==frame.Z && s.Complete) &&
                restored.Beds>=8 && SettlementCheckpoint.Accepts(restored,false),"builders finish the frame");
            Check(restored.Yesterday.Diners==6 && restored.Yesterday.Fed==6 && restored.ValidHomes() &&
                restored.ValidEconomy(),"six served on first night away");
            var solo=Town.NewJourney(seed,mode);
            Check(solo.Villagers==0 && solo.Sites.Count==0 && solo.GuidingHero,"solo remains independent");
        }
    }

    static void CheckPublicSpaces()
    {
        for(int facing=0;facing<4;facing++)
        {
            var t=Town.NewVillage(9,Difficulty.Easy);
            t.Trees.Clear();
            t.SetStock(Good.Plank,5);
            t.Sites[0].Facing=facing;
            int x=t.Sites[0].GateX*3,z=t.Sites[0].GateZ*3;
            Check(!t.BuildSquare(-x,-z) && !t.BuildSquare(x+z/3,z+x/3) && !t.BuildSquare(3,3) &&
                t.BuildSquare(x,z),"centred gate only "+facing);
        }
        var field=Town.NewVillage(9,Difficulty.Normal);
        field.Trees.Clear();
        field.SetStock(Good.Plank,9);
        Check(field.Place(Kind.Farm,-6,3),"farm before square");
        field.Sites[1].Complete=true;
        var edge=new CropSquare(-2,3);
        Check(field.CanBuildSquare(0,3) && field.MarkField(1,edge) && !field.BuildSquare(0,3) &&
            field.ClearField(1) && field.BuildSquare(0,3) && !field.MarkField(1,edge) &&
            field.MarkField(1,new CropSquare(-3,3)),"field clearance in both orders");
        var separate=Town.NewVillage(9,Difficulty.Normal);
        separate.Trees.Clear();
        separate.SetStock(Good.Plank,9);
        Check(separate.BuildBonfire(-5,0) && !separate.BuildSquare(-5,3) &&
            separate.BuildSquare(-5,4) && !separate.CanPlace(Kind.Farm,-5,6) &&
            !separate.CanPlace(Kind.Cottage,-7,7) && separate.CanPlace(Kind.Cottage,-9,4),"separate yards");
        separate.BonfireZ=1;
        Check(!separate.ValidSquare(),"reject crowded restore");
        var village=Town.InhabitedVillage(9,Difficulty.Normal);
        village.Tick(88);
        var guests=village.Workers.Where(w=>w.Task==Work.Bonfire).ToArray();
        Check(guests.Length==2 && guests.All(w=>w.X==village.BonfireX && w.Z==village.BonfireZ) &&
            SettlementCheckpoint.Accepts(village,true),"walk to the evening fire");
        village=BreadRouteChecks.Copy(village);
        village.Tick(2);
        Check(village.Hour==18 && !village.Workers.Any(w=>w.Task==Work.Bonfire) &&
            village.Workers.Count(w=>w.Task==Work.Square)==2,"outward travel leaves games free to start at six");
        village.Tick(18);
        Check(village.Friendships.Any(p=>p.ByFire && p.Times==1) &&
            !village.Workers.Any(w=>w.Task==Work.Bonfire) && village.ValidFriendships(),"remember shared stories");
    }

    static void CheckRestorations()
    {
        var choices=new[]{Restoration.Mill,Restoration.Field,Restoration.Crossing};
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(var first in choices)
        foreach(var second in choices.Where(c=>c!=first))
        {
            bool delegated=second==Restoration.Crossing;
            var t=Town.InhabitedVillage(9,mode,delegated);
            int bridges=t.Bridges.Count;
            Check(t.RestorationAdvice().Pick==Restoration.Mill,"Marta suggests mill");
            foreach(var order in new[]{first,second,choices.Single(c=>c!=first && c!=second)})
            {
                string issue=t.RestorationIssue(order);
                Check(t.RestoreWorks(order),$"{mode} {first}/{second} cannot restore {order}: {issue}");
                Check(SettlementCheckpoint.Accepts(t,true),"restoration checkpoint "+order);
                t=BreadRouteChecks.Copy(t);
                Check(!t.RestoreWorks(order),"one recovered board per project");
            }
            Check(t.Available(Good.Plank)==2 && t.Available(Good.Stone)==0 && t.CanPlace(Kind.Woodcutter,-5,0),
                "woodcutter reserve and yard");
            if(!delegated) Check(t.Place(Kind.Woodcutter,-5,0),"order timber supply");
            t.Tick(Town.DaySeconds-t.DayTick/20);
            Check(t.Bridges.Count==bridges+1 && t.Sites.Any(s=>s.Kind==Kind.Farm && s.Complete && s.Extended) &&
                t.Sites.Any(s=>s.Kind==Kind.Sawmill && s.Complete && t.MillBank(s.X,s.Z)!=0) &&
                t.Yesterday.Goods[(int)Good.Grain].Made>0 && t.Yesterday.Goods[(int)Good.Plank].Made>0 &&
                SettlementCheckpoint.Accepts(t,true),"working farm, river mill and extra crossing "+mode);
        }
        var poor=Town.InhabitedVillage(17,Difficulty.Normal,true);
        poor.SetStock(Good.Stone,0);
        Check(choices.All(c=>!poor.RestoreWorks(c)) && poor.OldWorks==Restoration.All &&
            poor.Available(Good.Plank)==4 && poor.BridgeBuilder==null,"no charge without stone");
        poor.OldWorks=(Restoration)32;
        Check(!SettlementCheckpoint.Accepts(poor,true),"reject unknown work");
        Check(Town.NewJourney().RestorationAdvice().Pick==Restoration.None,"solo has no orders");
    }

    static void ReachFrontDoor(int seed)
    {
        var t=Town.RiverMeadow(seed,Difficulty.Normal,true,false);
        t.Tick(Town.DaySeconds-t.DayTick/20+65);
        Check(t.OfferLodging(false),"offer shelter");
        t=BreadRouteChecks.Copy(t);
        var home=t.SharedHome;
        Check(t.SettlePair(false),"start the move-in walk");
        var pair=new[]{t.Workers[6],t.Workers[7]};
        Check((pair[0].OffsetX,pair[0].OffsetZ)==Town.CarpenterSpot &&
            (pair[1].OffsetX,pair[1].OffsetZ)==Town.ApprenticeSpot,"keep both waiting places");
        var walls=t.Sites.Select(s=>Town.Body(s.X,s.Z,s.Facing,s.Kind)).ToArray();
        for(int tick=0;tick<200;tick++)
        {
            t.Tick(.05f);
            foreach(var w in pair)
            {
                float dx=w.FootX-w.PreviousFootX, dz=w.FootZ-w.PreviousFootZ;
                Check(dx*dx+dz*dz<.28f*.28f,"continuous move-in stride");
                Check(!walls.Any(body=>body.CrowdsWall(w.FootX,w.FootZ)),"walk outside the walls");
            }
        }
        Check(t.Meetings(pair[0],pair[1])==1,"same meeting deadline");
        foreach(var w in pair)
            Check(Math.Abs(w.FootX-home.GateX)<1 && Math.Abs(w.FootZ-home.GateZ)<1,
                $"seed {seed} {w.Name} still at {w.FootX}, {w.FootZ} during the meeting");
    }

    static void SettleTogether()
    {
        var t=Town.InhabitedVillage(9,Difficulty.Easy);
        var cottage=t.Sites.Single(s=>s.IsHome && !s.Complete);
        Check(t.SharedHome==null,"no offer while the cottage is a frame");
        t.Tick(Town.DaySeconds-t.DayTick/20+65);
        Check(t.VisitingPair && t.SharedHome==cottage && cottage.Occupants==0,"preview an empty finished cottage");
        cottage.Suspended=true;
        Check(t.SharedHome==null && !t.SettlePair(false),"withdrawn bed cancels admission");
        cottage.Suspended=false;
        int first=t.Adults;
        Check(t.SettlePair(false) && t.SharedHome==null,"offer consumed once");
        var a=t.Workers[first];
        var b=t.Workers[first+1];
        Check(t.HomeOf(a)==cottage && t.HomeOf(b)==cottage && t.Companion(a)==b &&
            a.Task==Work.Visit && a.Timer==0 && a.X==t.SquareX && a.Z==t.SquareZ,"set off from the square together");
        int stone=t.Inventory(Good.Stone), plank=t.Inventory(Good.Plank);
        Check(a.Add(Good.Stone,2) && b.Add(Good.Plank),"separate personal packs");
        t.Tick(10);
        Check(a.X==cottage.GateX && a.Z==cottage.GateZ && b.X==a.X && b.Z==a.Z &&
            t.Meetings(a,b)==1,"one real meeting at the shared door");
        var copy=BreadRouteChecks.Copy(t);
        var lead=copy.Workers.Single(w=>w.Face==a.Face);
        var junior=copy.Workers.Single(w=>w.Face==b.Face);
        Check(SettlementCheckpoint.Accepts(copy,true) && copy.HomeOf(lead).Number==cottage.Number &&
            copy.HomeOf(lead)==copy.HomeOf(junior) && copy.Meetings(lead,junior)==1 &&
            lead.Count(Good.Stone)==2 && junior.Count(Good.Stone)==0 && lead.Count(Good.Plank)==0 &&
            junior.Count(Good.Plank)==1 && copy.Inventory(Good.Stone)==stone && copy.Inventory(Good.Plank)==plank,
            "restore the pair without pooling or swapping their possessions");
    }

    static void CheckTravellingHousehold()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool mayor in new[]{false,true})
        {
            var t=Town.InhabitedVillage(9,mode,mayor);
            t.Tick(Town.DaySeconds-t.DayTick/20+5);
            Check(t.VisitingPair && t.VisitorName!=t.ApprenticeName && !t.WelcomeVisitor(false) &&
                t.Villagers==6 && t.Household(true).People==8 && SettlementCheckpoint.Accepts(t,true),"travelling household");
            var leave=BreadRouteChecks.Copy(t);
            int bread=leave.Available(Good.Bread);
            Check(leave.Farewell(false) && !leave.VisitorWaiting && leave.Villagers==6 &&
                leave.Available(Good.Bread)==bread,"no-cost farewell");
            var scarce=BreadRouteChecks.Copy(t);
            scarce.SetStock(Good.Bread,0);
            scarce.Fish=scarce.SmokedFish=scarce.Berries=0;
            Check(!scarce.SettlePair(false) && scarce.VisitingPair,"wait for food before settling");
            var full=BreadRouteChecks.Copy(t);
            full.Sites.Single(s=>s.Kind==Kind.Cottage && s.Occupants==0).Suspended=true;
            Check(!full.SettlePair(false) && full.OfferLodging(false),"offer shelter without a shared home");
            var pass=BreadRouteChecks.Copy(t);
            pass.Tick(Town.DaySeconds);
            Check(!pass.VisitingPair && !pass.Workers.Any(w=>w.Carpenter),"no automatic welcome");
            var visit=BreadRouteChecks.Copy(t);
            Check(visit.OfferLodging(false) && !visit.OfferLodging(false),"offer shelter just once");
            visit.Tick(Town.DaySeconds*2);
            Check(visit.Lodging && !visit.OfferLodging(false) && SettlementCheckpoint.Accepts(visit,true),"sheltered");
            visit.Tick(Town.DaySeconds);
            Check(!visit.VisitingPair && !visit.Workers.Any(w=>w.Carpenter),"leave after two extra nights");
            var invalid=BreadRouteChecks.Copy(t);
            invalid.ApprenticeFace=invalid.WaitingFace;
            Check(!SettlementCheckpoint.Accepts(invalid,true),"reject duplicate guests");
            string apprentice=t.ApprenticeName;
            Check(t.SettlePair(false) && !t.SettlePair(false) && t.Villagers==8 && t.ValidHomes() &&
                SettlementCheckpoint.Accepts(t,true),"settle together "+t.WelcomeIssue);
            t=BreadRouteChecks.Copy(t);
            var lead=t.Workers.Single(w=>w.Carpenter);
            var junior=t.Workers.Single(w=>w.Name==apprentice);
            Check(lead.WorkTicks(Gear.Hammer,100)==80 && junior.Practice[(int)Gear.Hammer]==1 &&
                t.HomeOf(lead)==t.HomeOf(junior),"trained pair in one home");
        }
    }

    static void RainyBreak()
    {
        var t=Town.InhabitedVillage(9,Difficulty.Easy);
        t.SetHaulers(0);
        t.SetFreeTime(true,4);
        t.SetFreeTime(false,0);
        t.SetStock(Good.Bread,20);
        t.SetFamilyTrial(true);
        t.Tick(30);
        long moved=(1L<<t.Workers[2].Face)|(1L<<t.Workers[3].Face);
        t.Sites[2].ResidentFaces&=~moved;
        t.Sites[3].ResidentFaces|=moved;
        t.Tick(600);
        t.Fish=t.Berries=0;
        t.Tick(159);
        Check(t.Day==4 && t.WeatherToday==Weather.Rain && t.Children.Count==1,"rainy fourth day with a child");
        var busy=BreadRouteChecks.Copy(t);
        var tied=BreadRouteChecks.Copy(t);
        var brief=BreadRouteChecks.Copy(t);
        var late=BreadRouteChecks.Copy(t);
        var lead=t.Workers[4];
        var friend=t.Workers[3];
        int meetings=t.Meetings(lead,friend);
        t.Tick(2);
        Check(meetings>=2 && lead.Task==Work.Recreation && friend.Task==Work.Recreation &&
            lead.PickupX==t.InnX && friend.PickupX==t.InnX && t.InnGuest==null,
            "seek a friend at the Lantern in rain");
        var restored=BreadRouteChecks.Copy(t);
        Check(SettlementCheckpoint.Accepts(restored,true) && restored.Workers[4].Timer==lead.Timer,
            "restore rainy outing in progress");
        restored.Tick(18);
        Check(restored.Workers[4].X==t.InnX && restored.Workers[4].Z==t.InnZ+1 &&
            restored.Meetings(restored.Workers[4],restored.Workers[3])==meetings+1 &&
            restored.InnGuest==null,"finish a real conversation outside before doors open");
        restored.Tick(1);
        Check(restored.Hour==18 && !restored.Workers.Any(w=>w.TimedOuting),"original deadline after restore");
        restored.Tick(21);
        Check(restored.LastSupper==restored.Villagers && restored.Children.Single().Fed,"supper includes the child");

        // A friend is already carrying a plank from the far side of the village.
        var carrier=busy.Workers[3];
        int stock=busy.Available(Good.Plank);
        carrier.X=busy.InnX;
        carrier.Z=busy.InnZ+1;
        carrier.Cargo=Good.Plank;
        carrier.GoHome();
        busy.Tick(2);
        Check(carrier.Task==Work.Back && carrier.Cargo==Good.Plank && busy.Available(Good.Plank)==stock &&
            busy.Workers[5].TimedOuting && busy.Workers[4].TimedOuting,"free pair leaves the carrier alone");
        busy.Tick(20);
        Check(carrier.Cargo==Good.None && busy.Available(Good.Plank)==stock+1,"the load arrives once");

        tied.Memory(tied.Workers[4],tied.Workers[5]).Times=meetings;
        tied.Tick(2);
        Check(tied.Workers[4].TimedOuting && tied.Workers[5].TimedOuting,"rotation breaks a friendship tie");
        brief.SetFreeTime(true,1);
        brief.Tick(17);
        Check(brief.Workers.Count(w=>w.Task==Work.Bonfire)==2,"short break stays near the hall");

        foreach(int i in new[]{2,3,5}) Check(late.AssignBuilder(i==5 ? 3 : i-1,i),"reserve free hands");
        late.Tick(1);
        Check(late.Workers[4].TimedOuting && late.Workers.Count(w=>w.TimedOuting)==1,"one free neighbour");
        late.AssignBuilder(1,-1);
        late.AssignBuilder(2,-1);
        late.Tick(1);
        Check(late.Workers[3].TimedOuting && late.Workers[3].Timer==late.Workers[4].Timer,
            "late friend joins on the original deadline");
    }

    static void CheckSauna()
    {
        var t=Town.NewVillage(9,Difficulty.Easy);
        const int x=7,z=1,facing=3;
        Check(!t.SaunaShore(0,0,facing) && !t.SaunaShore(x,2,facing),"inland or bent bank");
        for(int turn=0;turn<4;turn++)
            Check(t.SaunaShore(x,z,turn)==(turn==facing),"face the water "+turn);
        Check(!t.CanPlace(Kind.Sauna,x,z,facing),"unlearned sauna");
        t.Knowledge[(int)Study.Sauna]=true;
        t.SetStock(Good.Plank,8);
        t.SetStock(Good.Stone,4);
        Check(!t.CanPlace(Kind.Sauna,x,z,1) && !t.CanPlace(Kind.Sauna,x+1,z,facing) &&
            !t.CanPlace(Kind.Cottage,x,z,facing),"only a dry shore-facing sauna");
        Check(t.FishingSpot(x+1,z),"bank available before construction");
        var fishing=BreadRouteChecks.Copy(t);
        fishing.Workers[0].Task=Work.Fishing;
        fishing.Workers[0].PickupX=x+1;
        fishing.Workers[0].PickupZ=z;
        Check(!fishing.CanPlace(Kind.Sauna,x,z,facing),"protect pending casts");
        Check(t.Place(Kind.Sauna,x,z,facing),"order riverside sauna");
        Check(!t.FishingSpot(x+1,z) && !t.FishingSpot(x+1,z-1),"fish outside the deck");
        int index=t.Sites.Count-1;
        Check(SettlementCheckpoint.Accepts(t,true),"unfinished sauna checkpoint");
        for(int i=0;i<800 && !t.Sites[index].Complete;i++) t.Tick(.05f);
        var sauna=t.Sites[index];
        Check(sauna.Complete && sauna.Outdoor && !sauna.Enterable,"finish outdoor deck");
        Check(t.SocialTime==2 && t.SetFreeTime(false,0),"default social time");
        t.DayTick=2400;
        t.Tick(19.95f);
        var alternate=BreadRouteChecks.Copy(t);
        alternate.SquareOpen=true;
        alternate.SquareX=-6;
        alternate.SquareZ=2;
        alternate.RegisterSite(new Site {Kind=Kind.Sauna,Complete=true,X=7,Z=-2,Facing=facing});
        foreach(int day in new[]{1,2,3})
        {
            var outing=BreadRouteChecks.Copy(alternate);
            outing.Day=day;
            outing.Tick(.05f);
            var guest=outing.Workers.First(w=>w.TimedOuting);
            Check(day==2 ? guest.Task==Work.Square :
                guest.Task==Work.Recreation && guest.PickupZ==(day==1 ? z : -2),"rotate social venues "+day);
        }
        t.Tick(.05f);
        Check(t.Workers.All(w=>t.SaunaSeat(w,sauna)<0),"empty while en route");
        for(int i=0;i<199 && t.Workers.Count(w=>t.SaunaSeat(w,sauna)>=0)<2;i++) t.Tick(.05f);
        Check(t.Workers.Count(w=>t.SaunaSeat(w,sauna)>=0)==2,"two guests on the jetty");
        t=BreadRouteChecks.Copy(t);
        sauna=t.Sites[index];
        Check(SettlementCheckpoint.Accepts(t,true) && t.Workers.Any(w=>t.SaunaSeat(w,sauna)==0) &&
            t.Workers.Any(w=>t.SaunaSeat(w,sauna)==1),"seats survive recovery");
        sauna.Facing=1;
        Check(!SettlementCheckpoint.Accepts(t,true),"reject inland-facing deck on recovery");
        sauna.Facing=facing;
        var close=BreadRouteChecks.Copy(t);
        close.Suspend(index);
        Check(!close.Workers.Any(w=>w.Task==Work.Recreation) && SettlementCheckpoint.Accepts(close,true),
            "suspension recalls guests");
        var remove=BreadRouteChecks.Copy(t);
        Check(remove.Demolish(index) && !remove.Workers.Any(w=>w.Task==Work.Recreation) &&
            SettlementCheckpoint.Accepts(remove,true),"dismantling recalls guests");
        Check(!remove.FishingSpot(x+1,z),"protect dismantling deck");
        remove.Tick(45);
        Check(remove.FishingSpot(x+1,z),"fishing returns after demolition");
        t.Tick(22);
        Check(!t.Workers.Any(w=>w.Task==Work.Recreation),"social time ends");
    }

    static void CheckFreeTime()
    {
        var t=Town.InhabitedVillage(9,Difficulty.Normal);
        int trees=t.Trees.Count, finds=t.Finds.Count;
        t.Tick(4);
        var picker=t.Workers.First(w=>w.Task==Work.WildBerries);
        Check(t.Berries==0 && SettlementCheckpoint.Accepts(t,true),"no berries on departure");
        for(int i=0;i<500 && !picker.Basket;i++) t.Tick(.05f);
        Check(picker.Basket && t.Berries==0,"carry home first");
        t=BreadRouteChecks.Copy(t);
        t.Tick(6);
        Check(t.Berries>0 && trees==t.Trees.Count && finds==t.Finds.Count,"deliver without cutting or taking finds");
        var late=Town.InhabitedVillage(9,Difficulty.Normal,true);
        late.Tick(89);
        Check(late.Workers.Count(w=>w.Task==Work.Bonfire && w.Steps==0)==2,"a late finisher joins the fire");
        late=BreadRouteChecks.Copy(late);
        late.Tick(1);
        Check(late.Hour==18 && late.Workers.All(w=>w.Task!=Work.Bonfire),"late visitors finish together");
        late.Tick(1);
        Check(late.Workers.Any(w=>w.Task==Work.Square && w.Timer==80),"late games use only remaining time");
        late.Tick(4);
        Check(!late.Workers.Any(w=>w.TimedOuting),"half-hour games include the outward walk");
        foreach(int venue in new[]{0,1,2,3})
        {
            t=Town.InhabitedVillage(9,Difficulty.Easy);
            t.Tick(60);
            t.BonfireOpen=venue==0;
            t.SquareOpen=venue<=1;
            Check(t.SetFreeTime(true,venue==3 ? 0 : venue==2 ? 4 : 2) && t.SetFreeTime(false,0),"direct rule");
            t.Tick(22);
            var expected=venue==0 ? Work.Bonfire : venue==1 ? Work.Square : Work.Recreation;
            Check(t.Workers.Count(w=>w.Task==expected)==(venue==3 ? 0 : 2),"evening venue "+venue);
            if(venue==2)
            {
                t.Tick(7);
                Check(t.Workers.Count(w=>w.Task==Work.Recreation && w.X==t.InnX && w.Z==t.InnZ+1 &&
                    w.Steps==0)==2,"a two-hour outing includes time to chat outside the distant inn");
            }
        }
        t=Town.InhabitedVillage(9,Difficulty.Normal);
        t.RegisterSite(new Site {Kind=Kind.Tavern, X=-4,Z=0,Complete=true});
        Check(t.SocialTime==2 && t.FunTime==1 && t.SetFreeTime(true,0) && t.SetFreeTime(false,4),"default and override");
        t.Tick(94);
        Check(t.Workers.Any(w=>w.Task==Work.Recreation && w.Status.Contains("tavern")),"games at the tavern");
        t=BreadRouteChecks.Copy(t);
        Check(t.SocialTime==0 && t.FunTime==4,"save preferences");
        t.Tick(18);
        Check(!t.Workers.Any(w=>w.Task==Work.Recreation),"finish for supper");
        Check(t.Appoint(0) && !t.SetFreeTime(true,3) && t.SocialTime==2 && t.FunTime==1,"mayor decides");
        t.Fish=t.SmokedFish=t.Roots=t.Berries=0;
        t.PackedSupper=false;
        t.SetStock(Good.Bread,0);
        Check(t.PausePlanning() && !t.SetFreeTime(false,2) && t.SocialTime==1 && t.FunTime==0,"mayor conserves food");
        Check(t.SetPlanning(false) && t.SocialTime==0 && t.FunTime==4 && !t.SetFreeTime(false,5),"resume preferences");
        t.PreferredFunTime=5;
        Check(!t.ValidSquare(),"reject invalid duration");
    }

    public static void CheckSteam()
    {
        var t=Town.SteamVillage();
        Check(t.Temporary && t.OpenMeadow && t.FoundedVillage && t.ValidHomes() && t.Villagers==t.Beds,
            "staffed steam demonstration");
        Check(SettlementCheckpoint.Accepts(t,true),"steam checkpoint");
        t=BreadRouteChecks.Copy(t);
        var windmill=t.Sites.Single(s=>s.Kind==Kind.Windmill);
        Check(!windmill.Adapter && t.EngineFor(windmill)==null && !t.ChangeAdapter(windmill,false),
            "windmill stays independent of steam");
        Check(t.Sites.Count(s=>s.Adapter && t.EngineFor(s)!=null)==5 && t.Machines.Any(m=>m.Twin && m.Logs>0),
            "connected workshops and a supplied twin boiler");
        var saw=t.Sites.Single(s=>s.Kind==Kind.Sawmill && s.Adapter);
        var quarry=t.Sites.Single(s=>s.Kind==Kind.Quarry && s.Adapter);
        var dynamo=t.Machines.Single(m=>m.Kind==Machine.Dynamo);
        var feeder=t.Sites.Single(s=>s.Feeder);
        Check(t.AdapterRunning(saw) && t.AdapterRunning(quarry) && t.SteamRunning(dynamo) &&
            t.PowerAt(dynamo.X,dynamo.Z).Used>0,"steam drives are active on arrival");
        int a=saw.MadeToday,b=quarry.MadeToday,c=feeder.MadeToday;
        t.Tick(30);
        Check(saw.MadeToday>a && quarry.MadeToday>b && feeder.MadeToday>c &&
            SettlementCheckpoint.Accepts(t,true),"steam village production and recovery");
        Console.WriteLine($"Passed steam village with {t.Villagers} villagers.");
    }

    public static void Run()
    {
        CheckSteam();
        RainyBreak();
        CheckFreeTime();
        CheckSauna();
        CheckPublicSpaces();
        foreach(int seed in new[]{3,0,1,2,4,5}) ReachFrontDoor(seed);
        SettleTogether();
        CheckTravellingHousehold();
        CheckRestorations();
        CheckInhabitedStart();
        var small=Town.EstablishedVillage();
        var busy=Town.BuildingRush();
        foreach(var full in new[]{busy,Town.CrowdedValley()})
        {
            var homes=full.Sites.Where(s=>s.IsHome).ToArray();
            Check(homes.Count(s=>s.Kind==Kind.Cottage)==2 && homes.Count(s=>s.Kind==Kind.FamilyCottage)==4 &&
                homes.Count(s=>s.Kind==Kind.Longhouse)==2 && homes.Length==8 && full.Beds==32 &&
                homes.All(s=>s.Occupants==s.HomeBeds),"mixed occupied homes for 32");
            Check(full.ValidRoads() && full.Road(full.HomeX,full.HomeZ) && full.ValidSquare() && full.BonfireOpen &&
                homes.All(s=>full.Road(s.GateX,s.GateZ) && full.TravelTime(full.HomeX,full.HomeZ,s.GateX,s.GateZ)>=0),
                "streets reach every home");
        }
        var city=Town.ElectricVillage();
        CheckDistrict(Town.ElectricVillage());
        foreach(var village in new[]{small,busy,city})
            Check(village.OpenMeadow && village.FoundedVillage && village.ValidSquare() &&
                village.ValidHomes(),"founded River Meadow with valid homes and square");
        CheckHarvest(Town.EstablishedVillage());
        CheckHarvest(Town.BuildingRush());
        Check(small.Steward==-1 && !small.Planning && small.Villagers==4 && small.Beds==6 && small.ValidHomes() && small.ValidSquare() &&
            small.Sites.Exists(s=>s.Kind==Kind.Farm && s.Complete) &&
            small.Sites.Exists(s=>s.Kind==Kind.Sawmill && s.Complete),"established suppliers before any mayor choice");
        Check(small.Appoint(0),"appoint after entry");
        small.Tick(120);
        Check(small.SquareOpen && small.BedGoal==32,"planning continues");
        var orders=busy.Sites.Where(s=>!s.Complete).ToArray();
        Check(!busy.StressTest && busy.Planning && busy.Villagers==busy.Capacity && busy.Beds==32 &&
            busy.ValidHomes() && orders.Length==12 && busy.Workers.Count(w=>w.Task==Work.Out)>1,"construction load");
        busy.Tick(120);
        Check(orders.All(s=>s.Complete) && busy.ValidEconomy(),"finish twelve orders");
        var saw=city.Sites.Single(s=>s.Feeder);
        var battery=city.Machines.First(m=>m.Kind==Machine.Battery);
        Check(city.Machines.Count(m=>m.Kind==Machine.Battery && m.Cells==2)==4 && city.LinkedCells(battery,1,0)==2,"Connected two-level block");
        var grid=city.PowerGrid();
        Check(!city.StressTest && city.Villagers==12 && !city.Planning && grid.Groups==1 && grid.Leads.Count==9 &&
            city.Sites.Count(s=>s.Kind==Kind.Sawmill && s.Motor)==2 && city.Machines.All(m=>grid.GroupAt(m.X,m.Z)==grid.GroupAt(saw.X,saw.Z) && grid.GroupAt(m.X,m.Z)>=0) &&
            city.Turbines.Count==3 && city.MotorRunning(saw) && saw.FeedTicks>0 && saw.Logs==5 &&
            city.ValidPoles() && city.ValidMachines() && city.ValidPower(),"connected and drawing power");
        int charge=battery.Charge, gears=city.Gears;
        city.Tick(1.75f);
        Check(saw.MadeToday==2 && battery.Charge>charge,"produce boards and bank surplus");
        Check(SettlementCheckpoint.Accepts(city,true),"checkpoint with boards awaiting collection");
        city=BreadRouteChecks.Copy(city);
        city.Tick(60);
        Check(city.Gears>gears && city.ValidMachines() && city.ValidEconomy(),"workshop completes gear");
        Check(city.Machines.Exists(m=>m.Protected && m.Cells==2) && city.Sites.Single(s=>s.Feeder).MadeToday>2 &&
            city.Sites.Single(s=>s.Motor && !s.Feeder).MadeToday>0 && city.Available(Good.Plank)>13,
            "both mills produce and porters collect on restore");
        city.Tick(150);
        Check(city.Available(Good.Plank)>40 && SettlementCheckpoint.Accepts(city,true),"endgame stock beyond ordinary stopping point");
        Console.WriteLine("Passed established, construction and electric scenarios.");
    }

    static void CheckDistrict(Town city)
    {
        var hydro=city.HydroSite;
        var grid=city.PowerGrid();
        Check(city.District && hydro.Suspended && city.MillBank(hydro.X,hydro.Z,hydro.Facing)!=0 &&
            city.Sites.Where(s=>s.Kind==Kind.FamilyCottage).Concat(new[]{hydro,city.GrainDrive,city.OvenDrive,city.ColdStore})
                .All(s=>s.Complete && grid.GroupAt(s.X,s.Z)==grid.GroupAt(hydro.X,hydro.Z)) && city.HydroRunning,
            "river wheel and district connections");
        foreach(var site in new[]{city.GrainDrive,city.OvenDrive})
        {
            int index=city.Sites.IndexOf(site);
            Worker worker=null;
            for(int i=0;i<1200 && worker==null;i++)
            {
                city.Tick(.05f);
                worker=city.Workers.Find(w=>w.SiteIndex==index && w.Task==Work.Processing && w.Timer>6);
            }
            Check(worker!=null,"staffed "+site.Kind);
            int timer=worker.Timer;
            city.Tick(.05f);
            Check(city.DriveRunning(site) && worker.Timer==timer-2,"powered "+site.Kind);
            city.Poles.Clear();
            city.Tick(.05f);
            Check(!city.DriveRunning(site) && worker.Timer==timer-3,"manual "+site.Kind);
            city.Poles.AddRange(grid.Poles);
            city.Tick(.05f);
            Check(city.DriveRunning(site) && worker.Timer==timer-5,"restart "+site.Kind);
            for(int i=0;i<100 && site.MadeToday==0;i++) city.Tick(.05f);
            var batch=ProductionCatalog.Batch(site.Output);
            Check(site.MadeToday==batch.Yield && city.Flow(0,batch.Input).Used==batch.Amount,
                "unchanged inputs and yield "+site.Kind);
        }
    }

    static void CheckHarvest(Town t)
    {
        CheckFarmSpace(t);
        Check(t.ValidFields() && t.ValidForaging(),"valid starting land orders");
        foreach(var farm in t.Sites.Where(s=>s.Kind==Kind.Farm))
        {
            Check(farm.Field.Length>=6 && farm.Field.All(p=>!t.CanRoad(p.X,p.Z)),"protect the plot including pending construction");
            Check(!farm.Complete || farm.Beds.Any(b=>b==Site.Ripe) && farm.Beds.Any(b=>b>0 && b<Site.Ripe),"staggered crop");
        }
        var hut=t.Sites.Single(s=>s.Kind==Kind.Forager);
        Check(hut.Patches.Count>=6 && hut.Patches.Any(p=>p.Ripe),"bushes ready for picking");
        bool sow=false, harvest=false, sheaf=false, picking=false, delivered=false;
        for(int i=0;i<480;i++)
        {
            t.Tick(.25f);
            delivered|=t.Berries>0; // Supper can consume the whole delivery.
            foreach(var w in t.Workers)
            {
                sow|=w.Task==Work.Sow;
                harvest|=w.Task==Work.Harvest;
                sheaf|=w.Task==Work.CarrySheaf;
                picking|=w.Task==Work.Forage && w.Basket;
            }
        }
        Check(sow && harvest && sheaf && t.Sites.Any(f=>f.Kind==Kind.Farm && f.MadeToday>0),"plant and bring grain to the gate");
        Check(picking && delivered && hut.Patches.Any(p=>!p.Pending && p.Age>0 && !p.Ripe),"pick, deliver and regrow berries");
        Check(t.ValidFields() && t.ValidForaging(),"working field and bush orders");
    }
}
