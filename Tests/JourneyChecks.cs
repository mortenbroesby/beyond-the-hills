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

    static void FirstHour()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(int planner in new[]{-1,0,1})
        {
            var t=Town.RiverMeadow(9,mode,planner>=0);
            if(planner==1) Check(t.Appoint(0),"meadow mayor");
            Check(t.GatheringDay==0 && !t.ChooseDirection(Pathway.Craft),"wait for ten");
            int first=0,guests=0;
            int seconds=(int)(3600*SimulationClock.ClockRate);
            // Retain the original growth window even when one real hour ends earlier.
            int window=planner==1 ? Math.Max(2000,seconds) : seconds;
            for(int i=1;i<=window;i++)
            {
                t.Tick(1);
                if(t.GatheringDay!=0 && first==0)
                {
                    Check(t.Villagers>=10 && t.SquareOpen,"ten residents");
                    first=i;
                }
                if(t.Gathering) guests=Math.Max(guests,t.Workers.FindAll(t.Dances).Count);
                if(i==seconds/2 || i==seconds)
                {
                    t=Restore(t);
                    Check(SettlementCheckpoint.Accepts(t,planner>=0),"hour checkpoint "+mode+" "+planner);
                    if(i==seconds)
                        Console.WriteLine($"First hour {mode} plan {planner} day {t.Day} residents {t.Villagers} fed {t.LastSupper} gathering {t.GatheringDay} after {SimulationClock.NormalSeconds(first*20)}s guests {guests}");
                }
            }
            if(planner<0) Check(t.SeekingHome && t.Workers.Count==1 && t.GatheringDay==0,"independent hour");
            if(planner!=1) continue;
            Check(first>0 && guests==2 && !t.Gathering,"first gathering pair");
            foreach(var path in new[]{Pathway.Trade,Pathway.Farming,Pathway.Craft,Pathway.Exploration})
            {
                var village=Restore(t);
                int startCoins=village.Coins,startSeeds=village.MixedSeeds,startSets=village.SpareFurniture;
                Check(village.ChooseDirection(path) && !village.ChooseDirection(Pathway.Trade),"choose one direction");
                village=Restore(village);
                Check(village.Direction==path && village.Coins==startCoins+(path==Pathway.Trade ? 3 : 0) &&
                    village.MixedSeeds==startSeeds+(path==Pathway.Farming ? 2 : 0) &&
                    village.SpareFurniture==startSets+(path==Pathway.Craft ? 1 : 0) &&
                    SettlementCheckpoint.Accepts(village,true),"direction held "+path);
                if(path==Pathway.Exploration)
                    Check(village.TakeControl(village.Player) && village.ScoutRange(village.Workers[village.Player])>=10,"scout farther");
                if(path==Pathway.Trade)
                {
                    village.Tick(Town.DaySeconds*3);
                    Check(village.Coins==startCoins+6 && village.GatheringDay==t.GatheringDay,"recurring gift, no second feast");
                }
            }
        }
    }

    static void VillageFavours()
    {
        foreach(bool planning in new[]{true,false})
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            var solo=Town.NewJourney(9,mode);
            solo.Day=4;
            Check(solo.Request==Favour.None && !solo.Respond(Favour.Roof,Answer.First),"no solo requests");
            var t=Town.InhabitedVillage(9,mode,planning);
            Check(t.Request==Favour.None,"quiet first day");
            t.Tick(3*Town.DaySeconds);
            Check(t.Request==Favour.Roof && t.Reply==Answer.Waiting,"leaking roof");
            int mixed=t.MixedSeeds;
            var refuse=Restore(t);
            Check(refuse.Respond(Favour.Roof,Answer.Declined) && refuse.MixedSeeds==mixed &&
                !refuse.Respond(Favour.Roof,Answer.Second),"respect refusal");
            var board=Restore(t);
            board.SetStock(Good.Plank,0);
            Check(!board.Respond(Favour.Roof,Answer.First),"no board");
            board.SetStock(Good.Plank,6);
            Check(board.Respond(Favour.Roof,Answer.First) && board.Available(Good.Plank)==5,"patch roof");
            t.FirSeeds=1;
            Check(t.Respond(Favour.Roof,Answer.Second) && t.FirSeeds==0 && t.MixedSeeds==mixed+3 &&
                !t.Respond(Favour.Roof,Answer.Second),"trade for turf once");
            t=Restore(t);
            Check(t.Reply==Answer.Second && SettlementCheckpoint.Accepts(t,true),"roof response recovery");
            t.Tick(5*Town.DaySeconds);
            Check(t.Request==Favour.Traveller && !t.Respond(Favour.Roof,Answer.Second),"later visit");
            int coins=t.Coins;
            var broth=Restore(t);
            broth.Fish=broth.SmokedFish=broth.Berries=0;
            broth.SetStock(Good.Bread,0);
            broth.Roots=1;
            Check(!broth.Respond(Favour.Traveller,Answer.Second),"protect supper");
            broth.Roots+=broth.Villagers;
            Check(broth.Respond(Favour.Traveller,Answer.Second) && broth.Coins==coins+4,"spare broth");
            t.Remedies=1;
            Check(t.Respond(Favour.Traveller,Answer.First) && t.Coins==coins+4 && t.Remedies==0 &&
                Restore(t).Reply==Answer.First,"medicine for a traveller");
            t.Tick(2*Town.DaySeconds);
            Check(t.Request==Favour.None && !t.Respond(Favour.Traveller,Answer.First),"requests expire");
        }
    }

    internal static void Angling()
    {
        Town Cast(int hour,bool fly,bool rain,bool village=false,bool accurate=true)
        {
            var t=village ? Town.InhabitedVillage(9,Difficulty.Normal,true) : Town.NewJourney(9);
            if(village) Check(t.TakeControl(t.Player),"play fisher");
            if(rain) t.Tick(Town.DaySeconds);
            t.DayTick=(hour-3)*200;
            if(fly)
            {
                var falls=t.SecretAt(Secret.Falls);
                Check(t.MoveTo(falls.X,falls.Z+1)=="","visit falls for the fly");
                t.Tick(18);
                Check(t.Discover(Secret.Falls) && t.MoveTo(0,1)=="","tie fly");
                t.Tick(18);
            }
            Check(t.FishFromShore(),"walk to long cast");
            for(int i=0;i<500 && (!t.Reeling || accurate && t.FloatPosition!=t.ReelTarget);i++) t.Tick(.05f);
            var preview=t.CastPreview;
            Check(t.LongCast() && t.Hook==preview && !t.LongCast() && !t.Reel(),"forecast and hook once");
            return t;
        }
        foreach(var t in new[]{Cast(6,false,false),Cast(18,false,false),Cast(12,true,true),Cast(9,false,false,true)})
        {
            var hook=t.Hook;
            Check(hook==(t.FoundedVillage ? FishKind.Perch : t.SilverFly ? FishKind.SilverTrout :
                t.Hour<8 ? FishKind.Trout : FishKind.Pike),"seasonal fish "+hook);
            var held=Restore(t);
            Check(SettlementCheckpoint.Accepts(held,false) && held.Hook==hook,"restore line");
            held.CatchProgress=1000;
            Check(!SettlementCheckpoint.Accepts(held,false),"invalid progress");
            held=Restore(t);
            held.ZoneSpeed=100;
            Check(!held.ValidReel(),"invalid speed");
            held=Restore(t);
            held.Pulling=true;
            held.Tick(.35f);
            Check(held.ZoneSpeed>0 && held.ZoneHeight>500,"lift accelerates");
            held.Pulling=false;
            int height=held.ZoneHeight;
            held.Tick(.05f);
            Check(held.ZoneHeight>height,"momentum after release");
            var resumed=Restore(held);
            held.Tick(.4f);
            resumed.Tick(.4f);
            Check(held.FishHeight==resumed.FishHeight && held.ZoneHeight==resumed.ZoneHeight &&
                held.CatchProgress==resumed.CatchProgress && held.ZoneSpeed<0,"resume in motion");
            foreach(bool hold in new[]{true,false})
            {
                held=Restore(t);
                held.Pulling=hold;
                held.Tick(10);
                Check(!held.FightingFish && held.PersonalFish==0 && held.Workers[held.Player].FishingSkill==0 &&
                    !held.Workers[held.Player].Catch && held.ValidReel(),"constant input loses");
            }
            var expired=Restore(t);
            expired.LineTicks=Town.FightLimit-1;
            expired.Tick(.05f);
            Check(!expired.FightingFish && expired.LastLength==0 && expired.ValidReel() &&
                !expired.Workers[expired.Player].Catch && expired.PersonalFish==0,"timeout clears the hook");
            int ticks=0;
            for(;ticks<Town.FightLimit && t.FightingFish;ticks++)
            {
                // Correct only five times per simulated second, allowing for the zone's momentum.
                if(ticks%4==0) t.Pulling=t.ZoneHeight+6*t.ZoneSpeed<t.FishHeight;
                t.Tick(.05f);
            }
            Check(ticks>100,"tracking takes sustained input");
            Check(t.LastFish==hook && t.LastLength>0 && t.Workers[t.Player].FishingSkill==1 &&
                (t.SoloJourney ? t.PersonalFish==1 : t.Workers[t.Player].Catch),"land "+hook);
            var saved=Restore(t);
            Check(saved.FishRecords[(int)hook-1]==t.LastLength && SettlementCheckpoint.Accepts(saved,false),"personal record");
        }
        var stop=Cast(18,true,false,accurate:false);
        Check(stop.Hook==FishKind.Perch && stop.StopFishing() && stop.ValidReel() && stop.LastLength==0,"short cast and cancel");
    }

    static void Market()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(int plan in new[]{-1,0,1})
        {
            var t=plan<0 ? Town.NewJourney(9,mode) : Town.InhabitedVillage(9,mode,plan==1);
            t.Tick(2*Town.DaySeconds-t.DayTick*.05f+39);
            Check(t.Day==3 && !t.MarketOpen,"before market");
            t.Tick(1);
            if(plan>=0) Check(t.TakeControl(t.Player),"guide shopper");
            // A longer fishing trip can leave Runa carrying a catch at opening.
            // Selection lets her finish the delivery before taking a walk order.
            for(int i=0;i<500 && !t.CanArrangePack;i++) t.Tick(.05f);
            Check(t.MarketOpen && (t.AtMarket || !t.Barter(3,0)) && t.MoveTo(t.MarketX,t.MarketZ+1)=="","visit market");
            for(int i=0;i<500 && t.HasTarget;i++) t.Tick(.05f);
            var w=t.Workers[t.Player];
            Check(t.AtMarket && w.Add(Good.Log,6),"bring logs");
            int logs=w.Count(Good.Log),coins=t.Coins;
            var slots=w.Slots;
            w.Slots=(PackSlot[])slots.Clone();
            for(int i=0;i<w.Slots.Length;i++) if(w.Slots[i].Empty) w.Slots[i]=new PackSlot {Good=Good.Log,Count=1};
            Check(!t.Barter(3,1) && t.MarketSold==0,"full pack");
            w.Slots=slots;
            int seeds=t.FirSeeds;
            Check(t.Barter(3,0) && !t.Barter(3,0) && t.Barter(3,1) && t.Barter(3,2) &&
                w.Count(Good.Log)==logs-5 && t.FirSeeds==seeds+4 && t.Coins==coins &&
                w.Count(Good.Plank)>=2 && Array.Exists(w.Slots,s=>s.Fit==Fitting.Gold),"market day");
            t=Restore(t);
            Check(t.Sold(1) && SettlementCheckpoint.Accepts(t,false),"sold after reload");
            t.Tick(120);
            Check(!t.MarketOpen && !t.Barter(3,0),"market closes");
            t.MarketSold=8;
            Check(!SettlementCheckpoint.Accepts(t,false),"invalid stock");
        }
        var solo=Town.NewJourney(9);
        Check(solo.PitchCamp(0,0),"barter tent");
        solo.Tick(6);
        Check(solo.Workers[0].Add(Good.Log,8) && solo.BuildCabin(),"barter home");
        solo.Tick(5*Town.DaySeconds);
        Check(solo.MoveTo(solo.MarketX,solo.MarketZ+1)=="","second visit");
        solo.Tick(20);
        int before=solo.DiscoveryRevision;
        Check(!solo.Barter(3,0) && solo.Barter(6,0) && solo.Barter(6,1) && solo.Barter(6,2) &&
            solo.CoatTier==1 && solo.DiscoveryRevision>before,"second stock");
        solo.Tick(3*Town.DaySeconds);
        Check(!solo.Barter(9,0) && solo.Workers[0].Add(Good.Log) && solo.Barter(9,0),"third stock");
        solo=Restore(solo);
        Check(solo.MoveTo(0,1)=="","return to cabin");
        solo.Tick(20);
        Check(solo.DressCabin(solo.Sites[0],CabinStyle.Pine) && solo.StartHomestead(solo.Sites[0]) &&
            !solo.FurnitureKit && !solo.HenKit && SettlementCheckpoint.Accepts(solo,false),"barter kits");
    }

    static void SevenPlaces()
    {
        int longest=0;
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(int seed in new[]{9,17,7,23})
        foreach(int plan in new[]{-1,0,1})
        {
            var t=plan<0 ? Town.NewJourney(seed,mode) : Town.InhabitedVillage(seed,mode,plan==1);
            if(plan>=0) Check(t.TakeControl(t.Player),"guide Runa");
            var places=new System.Collections.Generic.HashSet<Secret>();
            for(int i=0;i<t.LeadCount;i++)
            {
                var clue=t.Lead(i);
                var kind=clue.Kind;
                Check(places.Add(kind) && !t.ClaimedSecret(kind) && t.MoveTo(clue.X,clue.Z+1)=="","start walk "+kind);
                int steps=0;
                while(t.HasTarget && steps<2400) { t.Tick(.05f); steps++; }
                longest=Math.Max(longest,steps);
                Check(t.AtSecret(kind) && !t.ClaimedSecret(kind),$"visit {kind} seed {seed} plan {plan}");
                if(kind==Secret.Cabin)
                {
                    var room=t.EnterRuin();
                    Check(room.HunterPresent && !room.Open(room.HostCell),"hunter by the hearth");
                    var survey=t.Survey;
                    t.Survey=SurveyState.Searching;
                    Check(room.SurveyorPresent && !room.HunterPresent,"surveyor has priority");
                    t.Survey=survey;
                    continue;
                }
                if(kind is Secret.Rune or Secret.Ruins or Secret.HerbWood or Secret.Netters or Secret.Ford or Secret.Abbey or Secret.Snowstead) continue;
                if(kind==Secret.Chest)
                {
                    Check(t.SearchSecret(kind,null),"open camp chest");
                    var w=t.Workers[t.Player];
                    var slots=w.Slots;
                    w.Slots=new PackSlot[Town.PackSize];
                    Array.Fill(w.Slots,new PackSlot {Good=Good.Log,Count=1});
                    Check(!t.Discover(kind) && !t.ToolSalvaged,"wait for tool space");
                    w.Slots=slots;
                }
                int revision=t.DiscoveryRevision;
                Check(t.Discover(kind) && !t.Discover(kind) && t.ClaimedSecret(kind),"one reward "+kind);
                if(kind==Secret.Lookout) Check(revision!=t.DiscoveryRevision,"lift the fog");
                if(kind==Secret.Falls) Check(t.CatchMargin==Town.ReelMargin+1,"fly benefit");
            }
            Check(places.Count==12 && SettlementCheckpoint.Accepts(t,false),"save twelve places");
            t=Restore(t);
            Check(t.SilverFly && t.AppleSeedling && t.LookoutSurveyed && t.ToolSalvaged &&
                Array.Exists(t.Workers[t.Player].Slots,s=>s.Tool==Gear.Hammer && s.Fit==Fitting.Brass),"bring discoveries home");
        }
        Console.WriteLine($"Twelve landmarks, 288 route legs, longest {longest/20f:F1}s.");
    }

    static void SoloTrails()
    {
        int longest=0;
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(int seed in new[]{9,17,7,23})
        foreach(var kind in new[]{Secret.Chest,Secret.Rune,Secret.Cabin,Secret.Ruins})
        {
            var t=Town.NewJourney(seed,mode);
            if(kind==Secret.Ruins && seed!=9)
            {
                Check(seed==17 ? t.LightFire(0,0) : t.PitchCamp(0,0),"prepare for a cave visit");
                t.Tick(6);
                if(seed==23) Check(t.Workers[0].Add(Good.Log,4) && t.BuildCabin(),"prepare cabin");
            }
            var clue=t.SecretAt(kind);
            Check(t.MoveTo(clue.X,clue.Z+1)=="","leave for "+kind);
            int steps=0;
            while(t.HasTarget && steps<2400) { t.Tick(.05f); steps++; }
            longest=Math.Max(longest,steps);
            Check(t.AtSecret(kind) && !t.Cave.Active && !t.ClaimedSecret(kind) &&
                SettlementCheckpoint.Accepts(t,false),$"reach {kind} in {steps} ticks on seed {seed}");
            if(kind==Secret.Chest) Check(t.SearchSecret(kind,null) && !t.SearchSecret(kind,null),"single cache");
            if(kind==Secret.Cabin) Check(t.SearchSecret(kind,t.EnterRuin()),"cabin search");
            if(kind==Secret.Rune) Check(t.ChooseRune(RuneGift.Sight),"accept sight");
            if(kind==Secret.Ruins)
            {
                int logs=t.Timber;
                Check(t.EnterCave() && SettlementCheckpoint.Accepts(t,false),"save inside cave");
                t=Restore(t);
                t.Tick(24);
                Check(t.Cave.Active && t.Cave.AtArrival && t.Cave.ExtractionTicks==0,"safe to idle in the mine");
                t.LeaveCave();
                Check((t.HasStop ? t.NearFire : t.Workers[0].X==0 && t.Workers[0].Z==1) && !t.Cave.Active && t.SoloJourney && !t.InvitationSent &&
                    t.Timber==logs && t.Workers[0].Gear==Gear.Axe,"return home with gear "+seed);
            }
            Check(SettlementCheckpoint.Accepts(Restore(t),false),"keep "+kind);
        }
        Console.WriteLine($"Solo discoveries on four seeds, longest approach {longest/20f:F1}s at 1x.");
    }

    static void SmithOrders()
    {
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        {
            foreach(var mayor in new[]{false,true})
            {
                var village=Town.InhabitedVillage(9,mode,mayor);
                Check(village.TakeControl(village.Player),"guide Runa to the smith");
                var runa=village.Workers[village.Player];
                runa.X=village.HomeX;
                runa.Z=village.HomeZ;
                Check(runa.Add(Good.Log) && runa.Add(Good.Stone) && village.Commission(Kit.Pack) &&
                    SettlementCheckpoint.Accepts(village,false),"village order with either planner");
                village.Tick(Town.DaySeconds);
                Check(village.CollectKit() && village.SnackLimit==4,"collect village bag");
            }
            var t=Town.NewJourney(9,mode);
            Check(!t.AtSmith && t.PitchCamp(0,0),"order by a stop");
            t.Tick(6);
            Check(!t.Commission(Kit.Rod),"no materials");
            foreach(var kit in new[]{Kit.Axe,Kit.Rod,Kit.Pack,Kit.Coat})
            {
                for(int price=1;price<=2;price++)
                {
                    var w=t.Workers[0];
                    Check(w.Add(Good.Log,price) && w.Add(Good.Stone,price) && t.Commission(kit) &&
                        !t.Commission(Kit.Coat) && !t.CollectKit() && w.Count(Good.Log)+w.Count(Good.Stone)==0 &&
                        SettlementCheckpoint.Accepts(t,false),"one job, exact payment "+kit);
                    t=Restore(t);
                    Check(t.SleepByFire() && t.SmithReady,"return overnight "+kit);
                    w=t.Workers[0];
                    if(kit==Kit.Axe)
                    {
                        Check(w.Gear==Gear.None && t.SubmittedAxe.Tool==Gear.Axe,"axe in custody");
                        var slots=w.Slots;
                        w.Slots=new PackSlot[Town.PackSize];
                        Array.Fill(w.Slots,new PackSlot {Good=Good.Stone,Count=1});
                        Check(!t.CollectKit() && t.SmithReady,"hold finished axe for space");
                        w.Slots=slots;
                    }
                    float x=w.X;
                    w.X+=7;
                    Check(!t.CollectKit(),"no remote pickup");
                    w.X=x;
                    Check(t.CollectKit() && !t.CollectKit() && t.KitTier(kit)==price &&
                        SettlementCheckpoint.Accepts(t,false),"receive once "+kit);
                }
                Check(!t.CanCommission(kit),"finish at tier three");
            }
            Check(t.Workers[0].IronTool && t.Workers[0].Fitted==Fitting.Brass && t.SnackLimit==6 &&
                t.CatchMargin==Town.ReelMargin+2,"pack, axe and rod effects");
            t.SmithDay=t.Day+1;
            Check(!SettlementCheckpoint.Accepts(t,false),"reject orphan order date");
        }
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
            var harvest=Restore(t);
            harvest.AppleSeedling=true;
            Check(harvest.EatSnack() && harvest.SleepByFire() && harvest.BakeFromGarden(harvest.Sites[0]) &&
                harvest.Snacks==2,"bake two with apples");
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
        SoloTrails();
        foreach(var mode in new[]{Difficulty.Normal,Difficulty.Easy})
        foreach(bool mayor in new[]{true,false})
        {
            var guest=Town.InhabitedVillage(9,mode,mayor);
            Check(guest.TakeControl(guest.Player) && guest.AcceptEvening() &&
                guest.MoveTo(guest.InnX,guest.InnZ+1)=="","visit the Lantern after work");
            for(int i=0;i<500 && guest.HasTarget;i++) guest.Tick(.05f);
            Check(guest.WaitForInn() && guest.AtInn && !guest.HelpingVillage &&
                guest.JoinEvening() && guest.Hour==18,"waiting is not idle time");
            guest.Tick(46,busy:true);
            Check(!guest.InnEvening && guest.Workers.Exists(w=>w.Task is Work.Rest or Work.Sleeping),
                "villagers head home");
        }
        FirstHour();
        VillageFavours();
        Angling();
        Market();
        SevenPlaces();
        SmithOrders();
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
