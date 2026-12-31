using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class FamilyChecks
{
    public static void CompareGrowth()
    {
        foreach(var (map,mode) in new[]{(Valley.Meadow,Difficulty.Easy),(Valley.Meadow,Difficulty.Normal)})
        {
            var t=Town.NewValley(7,map,mode);
            t.DayTick=Town.DaySeconds*20/4;
            t.SetPlanning(false);
            t.ReleaseControl();
            if(!t.HallReady) t.FoundHall();
            while(t.Day<=25 && !t.Sites.Any(s=>s.Kind==Kind.Carpenter && s.Complete))
            {
                if(t.HallReady)
                {
                    if(!t.SquareOpen) GrowthChecks.PlaceSquare(t);
                    t.WelcomeVisitor(false);
                    if(t.Villagers<12) GrowthChecks.Build(t,12);
                    else if(t.SchoolIndex<0) GrowthChecks.Place(t,Kind.School);
                    else if(!t.Learned(Study.Joinery))
                    {
                        if(t.Scholar<0) t.AssignScholar();
                        if(t.BuyKnowledge(Study.Joinery)) t.PauseStudy();
                    }
                    else if(!t.Sites.Any(s=>s.Kind==Kind.Carpenter)) GrowthChecks.Place(t,Kind.Carpenter);
                }
                t.Tick(10);
            }
            Check(t.Day<=25 && t.Adults==12 && t.Beds==12 && t.Learned(Study.Joinery),"Reach carpenter");
            // Compare the same two founding couples across all invitation policies.
            // Build their new homes with real orders and preserve both pairs in the fixture.
            var pairs=t.Sites.Where(s=>s.HomeBeds==2 && s.Occupants==2).Take(2).ToArray();
            foreach(var old in pairs)
            {
                GrowthChecks.Place(t,Kind.FamilyCottage);
                var house=t.Sites.Last();
                Check(house.Kind==Kind.FamilyCottage,"Site for family");
                for(int sec=0;sec<Town.DaySeconds && !house.Complete;sec++) t.Tick(1);
                Check(house.Complete && house.Occupants==0,"Build before moving");
                house.ResidentFaces=old.ResidentFaces;
                old.ResidentFaces=0;
                Check(t.Demolish(t.Sites.IndexOf(old)) && t.ValidHomes(),"Move a founding couple");
            }
            Console.WriteLine($"{map} {mode} day {t.Day} with family cottages");
            foreach(var path in new[]{"visitors","families","mixed","immediate"}) ComparePath(Copy(t),path);
        }
    }

    static void ComparePath(Town t,string path)
    {
        int start=t.Day,welcomes=0,born=0,grown=0,missed=0;
        int guest=-1,firstBirth=0,firstWorker=0,fullTeam=0;
        bool restored=false;
        t.SetFamilyTrial(path!="visitors");
        while(t.Day<start+12)
        {
            bool invite=path=="visitors" || path=="immediate" || (path=="mixed" && born>0);
            if(invite && t.WelcomeVisitor(false)) welcomes++;
            if(t.Adults==16 && fullTeam==0) fullTeam=t.Day;
            int day=t.Day;
            bool replay=!restored && t.Children.Count>0 && t.DayTick>=Town.DaySeconds*20-200;
            var copy=replay ? Copy(t) : null;
            t.Tick(10);
            if(replay)
            {
                copy.Tick(10);
                Check(t.Day!=day && JsonSerializer.Serialize(t,Fields)==JsonSerializer.Serialize(copy,Fields),"Family dawn replay");
                restored=true;
                t=copy;
            }
            if(t.Day==day) continue;
            missed+=t.Yesterday.Diners-t.Yesterday.Fed;
            if(path=="families" && guest<0) guest=t.WaitingFace;
            if(guest>=0) Check(t.WaitingFace==guest && t.Villagers<t.Beds,"Keep guest and bed");
            foreach(var c in t.Children)
            {
                if(c.Born==t.Day) { born++; if(firstBirth==0) firstBirth=t.Day; }
                Check(t.ChildHome(c)!=null && !t.Workers.Any(w=>w.Face==c.Face),"Child has a bed and no job");
            }
            var forecast=t.FamilyForecast();
            if(t.Children.Count>0)
                Check(forecast.HasBed && forecast.NextChild.Nights==t.Children.Max(c=>c.Nights),"Forecast the next worker");
            grown=born-t.Children.Count;
            if(grown>0 && firstWorker==0) firstWorker=t.Day;
            Check(t.Adults==12+welcomes+grown && t.Villagers==12+welcomes+born,"Account for every arrival");
        }
        Console.WriteLine($"{path} day {t.Day} beds {t.Beds} welcomes {welcomes} births {born} grown {grown} first birth {firstBirth} first adult from family {firstWorker} team of 16 {fullTeam} missed {missed} guest {t.VisitorWaiting}");
        Check(t.Beds==16 && missed==0 && t.ValidHomes() && t.ValidSquare() && t.ValidEconomy(),"Sustainable households");
        if(path=="visitors") Check(born==0 && welcomes==4 && fullTeam>0,"Guests fill spare beds");
        else
        {
            Check(restored && firstWorker==firstBirth+Town.GrowingNights && grown==born,"Four fed nights");
            Check(path=="families" ? guest>=0 && born==3 && welcomes==0 : born==1 && welcomes==3 && fullTeam==firstWorker,"Mixed arrivals");
        }
    }

    static void Check(bool ok,string reason)
    {
        if(!ok) throw new Exception(reason);
    }
    static readonly JsonSerializerOptions Fields=new(){IncludeFields=true,IgnoreReadOnlyProperties=true};
    static Town Copy(Town t) => JsonSerializer.Deserialize<Town>(JsonSerializer.Serialize(t,Fields),Fields);
    static void Dawn(Town t)
    {
        t.DayTick=Town.DaySeconds*20-1;
        t.Tick(.05f);
    }
    static void Supper(Town t,int bread)
    {
        t.SetStock(Good.Bread,bread);
        t.DayTick=Town.SupperTick-1;
        t.Tick(.05f);
    }
    static void Succession(Town t)
    {
        t.SetPlanning(false);
        var elder=t.Workers[0];
        var next=t.Workers[9];
        elder.Task=next.Task=Work.Idle;
        elder.SiteIndex=next.SiteIndex=-1;
        Check(t.AssignBuilder(2,0),"Reserve the old builder's post");
        t.Day=elder.AdultSince+Town.SeasonDays-1;
        Check(t.AssignBuilder(next.BuilderSlot,-1) && !t.RetireBuilder(elder,next),"Too early");
        t.Day++;
        Check(t.AssignBuilder(1,9) && !t.RetireBuilder(elder,next),"Successor already holds a post");
        Check(t.AssignBuilder(next.BuilderSlot,-1),"Release the apprentice");
        next.Task=Work.Back;
        Check(!t.RetireBuilder(elder,next),"Wait for the last trip");
        next.Task=Work.Idle;
        Check(!t.RetireBuilder(elder,t.Workers[1]),"No first building");
        elder.SharedDay=3;
        next.BuildingTeacher=elder.Face+1;
        Check(t.SetHaulers(t.HaulerLimit) && !t.RetireBuilder(elder,next) && t.SetHaulers(1),"Protect reserved carriers");
        var small=Copy(t);
        var third=small.Workers[1];
        small.Workers.RemoveRange(1,8);
        small.Controlled=small.Player=2;
        Check(!small.RetireBuilder(small.Workers[0],small.Workers[1]),"Keep two active workers");
        small.Workers.Insert(2,third);
        small.Controlled=small.Player=3;
        small.SetHaulers(0);
        foreach(var job in new[]{Work.Studying,Work.Explore,Work.PassWalk})
        {
            small.Workers[2].Task=job;
            Check(!small.RetireBuilder(small.Workers[0],small.Workers[1]),"One hand away "+job);
        }
        small.Workers[2].Task=Work.Idle;
        Check(small.RetireBuilder(small.Workers[0],small.Workers[1]),"Two active hands left");
        var homeless=Copy(t);
        homeless.HomeOf(homeless.Workers[9]).ResidentFaces&=~(1L<<next.Face);
        Check(!homeless.RetireBuilder(homeless.Workers[0],homeless.Workers[9]),"A bed for each builder");
        int food=t.Available(Good.Bread), diners=t.Villagers, limit=t.HaulerLimit;
        var home=t.HomeOf(elder);
        Check(t.RetireBuilder(elder,next) && t.Builder(2)==next && elder.Retired && t.Villagers==diners &&
            t.HaulerLimit==limit-1 && t.HomeOf(elder)==home && t.Available(Good.Bread)==food,"Hand over only the post");
        Check(!t.RetireBuilder(elder,next) && !t.AssignBuilder(2,0) && !t.Appoint(0) && !t.CanStaffHut(0),"Leave the labour pool");
        t=Copy(t);
        Check(t.Workers[0].Successor==next.Face+1 && t.Workers[9].Predecessor==elder.Face+1 &&
            t.Workers[0].SharedDay==3 && t.Workers[9].BuildingTeacher==elder.Face+1 &&
            t.Workers[9].Practice[(int)Gear.Hammer]==next.Practice[(int)Gear.Hammer],"Personal history and experience retained");
        Supper(t,10);
        Check(t.ValidSquare() && t.ValidHomes() && t.LastDiners==diners && t.LastSupper==diners &&
            t.Workers[0].Meals.Latest==Plate.Bread && t.Workers[9].Meals.Latest==Plate.Bread &&
            t.Available(Good.Bread)==5,"Both still eat after restore");
        t.Tick(12);
        Check(t.Workers[0].Retired && t.HaulerAt(1)!=t.Workers[0] && t.ValidSquare(),"No dispatch");
        t.Workers[0].Successor=elder.Face+1;
        Check(!t.ValidSquare(),"Reject self succession");
    }

    static void RetirementDay()
    {
        var t=Town.RiverMeadow(9,Difficulty.Normal,true);
        t.Day=1+Town.SeasonDays;
        t.SetPlanning(false);
        var elder=t.Workers[0];
        var next=t.Workers[1];
        next.Born=2;
        next.AdultSince=6;
        next.FirstBuildDay=7;
        next.Practice[(int)Gear.Hammer]=1;
        elder.Slots[0]=new PackSlot{Tool=Gear.Hammer,Count=1};
        elder.Equipped=0;
        next.Chest[0]=new PackSlot{Good=Good.Log,Count=2};
        Check(t.TakeControl(t.Player) && t.AssignBuilder(1,0),"Prepare River Meadow");
        Check(t.Appoint(0) && !t.RetireBuilder(elder,next),"Keep the mayor on duty");
        t.SetPlanning(false);
        Check(t.RetireBuilder(elder,next),"Retire in River Meadow "+t.HandoverIssue(elder,next));
        int diners=t.Villagers;
        bool square=false, asleep=false;
        for(int i=0;i<Town.DaySeconds;i++)
        {
            t.Tick(1);
            if(i%20==0) t=Copy(t);
            elder=t.Workers[0];
            square|=elder.Task==Work.Retired && elder.X==t.SquareX && elder.Z==t.SquareZ;
            asleep|=elder.Task==Work.Sleeping;
            Check(elder.Retired && t.ValidSquare() && t.Builder(1)==t.Workers[1],"Stay retired "+elder.Task);
            if(i%20==0) Check(SettlementCheckpoint.Accepts(t,false),"Restore at "+t.DayTick+" "+elder.Task);
        }
        Check(square && asleep && elder.Task==Work.Retired && t.LastSupper==diners && t.LastDiners==diners &&
            elder.Gear==Gear.Hammer && t.Workers[1].Chest[0].Count==2 && t.Workers[1].Gear==Gear.None,
            "Square, bed, supper and separate tools through dawn");
        var later=Copy(t);
        later.ReviewRoofDeparture(elder.Face);
        Check(later.Workers.All(w=>w.Face!=elder.Face) && SettlementCheckpoint.Accepts(later,false),
            "The named successor remembers an elder who left");
        later.Workers.Insert(0,new Worker {Name=elder.Name,Face=elder.Face,AdultSince=later.Day});
        later.Player++;
        later.Controlled++;
        later.FillHomes();
        Check(later.Workers[1].Predecessor==elder.Face+1 && SettlementCheckpoint.Accepts(later,false),
            "A later resident in a reused slot does not inherit the retirement");
        var broken=Copy(t);
        broken.Workers[1].Predecessor=broken.Workers[2].Face+1;
        Check(!SettlementCheckpoint.Accepts(broken,false),"Contradictory transfer");
        elder.Task=Work.Idle;
        Check(!SettlementCheckpoint.Accepts(t,false),"Refuse working retiree");
    }

    public static void Run()
    {
        RetirementDay();
        var preview=Town.HouseholdValley();
        Check(preview.VisitorWaiting && preview.FamilyForecast().Birth && preview.Adults==8 &&
            preview.DayTick==(Town.DaySeconds-15)*20,"Playable dawn forecast");
        foreach(string rule in new[]{"stop","food","beds","secure"})
        {
            var play=Copy(preview);
            if(rule=="stop") play.SetFamilyTrial(false);
            if(rule=="food") play.SetStock(Good.Bread,0);
            if(rule=="beds") play.Sites[1].Kind=Kind.Cottage;
            for(int i=0;i<300;i++) play.Tick(.05f);
            Check(play.VisitorWaiting && play.Adults==8 && play.Children.Count==(rule=="secure"?1:0),
                "Automatic dawn with "+rule);
        }

        var t=Town.NewValley(mode:Difficulty.Easy);
        t.SetPlanning(false);
        t.Trees.Clear();
        t.PackedSupper=false;
        Check(GrowthChecks.PlaceSquare(t),"Family square");
        foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            t.RegisterSite(new Site{Kind=Kind.Cottage,X=x,Z=z,Complete=true});
        t.FillHomes();
        t.Sites[1].Kind=Kind.FamilyCottage;
        var guest=Copy(t);
        guest.SetStock(Good.Bread,5);
        Check(guest.WelcomeIssue=="" && guest.VisitorLoafGap==4 && !guest.FamilyForecast().Guest,
            "Tonight consumes four of the five loaves");
        guest.PackedSupper=true;
        Check(guest.VisitorLoafGap==0 && guest.FamilyForecast().Guest,"Packed supper");
        guest.PackedSupper=false;
        guest.Fish=1;
        guest.Roots=1;
        Check(guest.VisitorLoafGap==3,"Mixed food is served only once");
        Supper(guest,5);
        Check(guest.VisitorLoafGap==3,"After supper");
        Dawn(guest);
        Check(!guest.VisitorWaiting,"Two loaves left");
        guest.SetStock(Good.Bread,9);
        Check(guest.VisitorLoafGap==0,"Two meals at different headcounts");
        Supper(guest,9);
        Dawn(guest);
        Check(guest.VisitorWaiting && guest.VisitorLoafGap==0 && guest.WelcomeVisitor(false),
            "Five loaves can welcome a waiting guest immediately");
        t.SetStock(Good.Bread,10);
        var control=Copy(t);
        t.SetFamilyTrial(true);
        Dawn(t);
        Check(t.VisitorWaiting && t.SecureDawns==1 && t.Children.Count==0,"Visitor gets first claim");
        var forecast=Copy(t);
        string before=JsonSerializer.Serialize(forecast,Fields);
        var shortfall=forecast.FamilyForecast();
        Check(shortfall.Missing==4 && !shortfall.Birth && shortfall.Diners==8 &&
            JsonSerializer.Serialize(forecast,Fields)==before,"Tonight needs four loaves before the reserve");
        forecast.PackedSupper=true;
        Check(forecast.FamilyForecast().Birth,"Packed supper leaves both meals");
        forecast.PackedSupper=false;
        forecast.Fish=1;
        forecast.SetStock(Good.Bread,14);
        var ready=forecast.FamilyForecast();
        Check(ready.Birth && ready.Home.Number==2 && ready.Diners==9 && ready.Adults==8 &&
            ready.Guest && ready.Margin==0,"A child adds a diner and the guest keeps a bed");
        Supper(forecast,14);
        Check(forecast.FamilyForecast().Birth && forecast.Available(Good.Bread)==10,"Do not charge twice");
        Dawn(forecast);
        Check(forecast.Villagers==ready.Diners && forecast.Adults==ready.Adults &&
            forecast.ChildHome(forecast.Children.Single())==ready.Home,"Forecast matches actual dawn");
        var lastBed=Copy(t);
        Check(lastBed.WelcomeVisitor(false) && lastBed.Beds-lastBed.Villagers==1,"Exactly one bed left");
        lastBed.SetStock(Good.Bread,20);
        var claim=lastBed.FamilyForecast();
        Check(claim.Guest && claim.Margin==-1 && !claim.Birth && claim.Adults==9,"Anticipate next invitation");
        Dawn(lastBed);
        Check(lastBed.VisitorWaiting && lastBed.Children.Count==0 && lastBed.SecureDawns==0 &&
            lastBed.WelcomeVisitor(false) && lastBed.Villagers==10,"A new guest keeps the last place");
        var scarce=Copy(t);
        scarce.Fish=1;
        scarce.SetStock(Good.Bread,9);
        Check(scarce.Household(true).Suppers==2,"Two meals for nine but not ten");
        Dawn(scarce);
        Check(scarce.Children.Count==0 && scarce.SecureDawns==0 && scarce.VisitorWaiting,"Protect the guest's second meal");
        scarce.SetStock(Good.Bread,10);
        Dawn(scarce);
        Check(scarce.SecureDawns==1 && scarce.Children.Count==0,"Restart the two dawn count");
        scarce.Sites[1].Kind=Kind.Cottage;
        Dawn(scarce);
        Check(scarce.SecureDawns==0 && scarce.Children.Count==0,"No room without a family cottage");
        Dawn(control);
        Dawn(control);
        Dawn(t);
        var c=t.Children.Single();
        int face=c.Face;
        string name=t.ChildName(c);
        Check(t.ValidHomes() && t.ValidSquare() && t.ChildHome(c)==t.Sites[1] && t.VisitorName=="Astrid" &&
            c.Face!=t.WaitingFace && t.Adults==control.Adults && control.Children.Count==0 &&
            t.Villagers==9 && t.Workers.Count==9 && !t.Appoint(t.Adults),"One child and eight adults plus Runa");
        Check(t.TableBenefit(t.Sites[1]).adults==2,"A child is not a third worker");
        // The first home only qualifies once its child comes of age.
        var comingOfAge=Copy(t);
        comingOfAge.Day+=Town.GrowingNights-1;
        comingOfAge.Children.Single().Nights=Town.GrowingNights-1;
        var first=comingOfAge.Sites[1];
        var second=comingOfAge.Sites[2];
        second.Kind=Kind.FamilyCottage;
        long moved=1L<<comingOfAge.Workers.First(w=>comingOfAge.HomeOf(w)==first).Face;
        first.ResidentFaces&=~moved;
        second.ResidentFaces|=moved;
        comingOfAge.SecureDawns=1;
        Supper(comingOfAge,20);
        var both=comingOfAge.FamilyForecast();
        Check(both.Home==first && both.Adults==9 && both.Diners==10 && both.Birth,"Choose home after maturity");
        Dawn(comingOfAge);
        Check(comingOfAge.Adults==both.Adults && comingOfAge.ChildHome(comingOfAge.Children.Single())==both.Home,
            "The same home receives the next child");
        var lastPortion=Copy(t);
        lastPortion.Fish=1;
        Supper(lastPortion,0);
        Check(lastPortion.Children.Single().Meals.Latest==Plate.Fish &&
            lastPortion.Workers.Take(lastPortion.Adults).All(w=>w.Meals.Latest==Plate.Missed),
            "Child gets the last portion before adults");
        var trial=Copy(t);
        var replay=Copy(t);
        // Keep the adult invitation waiting. Compare one full day with identical stores.
        foreach(var village in new[]{trial,replay,control})
        {
            village.SetStock(Good.Bread,10);
            village.Tick(Town.DaySeconds);
        }
        Check(control.LastDiners==8 && trial.LastDiners==9 && control.Yesterday.Supper==4 &&
            trial.Yesterday.Supper==5 && trial.Adults==control.Adults && trial.Children.Single().Nights==1 &&
            JsonSerializer.Serialize(trial,Fields)==JsonSerializer.Serialize(replay,Fields),
            "A growing child adds a loaf at supper with no extra labour and deterministic replay");
        Check(t.WelcomeVisitor(true) || t.WelcomeVisitor(false),"Guest still fits");
        Check(t.Villagers==10 && t.Adults==9 && t.Household(false).Workers==9 && t.ValidHomes(),"Child is not a worker");
        var duplicate=Copy(t);
        duplicate.Children[0].Face=duplicate.Workers[0].Face;
        Check(!duplicate.ValidSquare(),"Reject duplicate child");
        var lost=Copy(t);
        Check(lost.Demolish(1) && lost.ChildHome(lost.Children[0])==null && lost.ValidHomes(),"Keep unhoused child");
        Check(lost.FamilyForecast().NextChild==lost.Children[0] && !lost.FamilyForecast().HasBed,"Show a missing bed");
        Supper(lost,10);
        Dawn(lost);
        Check(lost.Children[0].Nights==0 && lost.ValidHomes(),"No growth without a bed");
        lost.RegisterSite(new Site{Kind=Kind.Cottage,X=-5,Z=-5,Complete=true});
        lost.FillHomes();
        Check(lost.ChildHome(lost.Children[0])!=null && lost.ValidHomes(),"Rehouse a child");
        t.SetFamilyTrial(false);
        Supper(t,0);
        Dawn(t);
        Check(c.Nights==0 && c.Missed==1 && t.LastDiners==10,"Missed meal delays growth");
        for(int i=1;i<=Town.GrowingNights;i++)
        {
            if(i==Town.GrowingNights)
            {
                t.DayTick=0;
                t.SetStock(Good.Bread,0);
                var hungry=t.FamilyForecast();
                Check(hungry.Adults==9 && hungry.NextChild==t.Children.Single() && hungry.HasBed &&
                    !hungry.GrowsTonight,"No growth without tonight's meal");
                t.Fish=1;
                Check(t.FamilyForecast().Adults==10 && t.FamilyForecast().GrowsTonight,"Last portion goes to the growing child");
                t.Fish=0;
            }
            Supper(t,10);
            t=Copy(t);
            Check(t.ValidSquare() && t.ValidHomes() && t.LastSupper==10 && t.Available(Good.Bread)==5,"Feed a saved household");
            var next=t.FamilyForecast();
            Dawn(t);
            Check(t.Adults==next.Adults && t.Villagers==next.Diners,"Forecast maturity after restore");
            if(i<Town.GrowingNights) Check(t.Children.Single().Nights==i && t.Adults==9,"Wait for adulthood");
        }
        Check(t.Villagers==10 && t.Adults==10 && t.Children.Count==0 && t.GuidingHero && t.ValidSquare() &&
            t.Workers[9].Meals.Latest==Plate.Bread && t.Workers[9].Face==face && t.Workers[9].Name==name && t.HomeOf(t.Workers[9])==t.Sites[1] && t.ValidHomes(),
            "One new worker in the same home with Runa still controlled");
        t=Copy(t);
        var graduate=t.Workers[9];
        Check(graduate.Born==c.Born && graduate.AdultSince==t.Day && t.Day-c.Born==Town.GrowingNights+1,
            "The missed supper counts towards age, not nights of growth");
        Check(t.AssignBuilder(1,9) && graduate.FirstBuildDay==0,"An appointment is not a finished job");
        graduate.SiteIndex=1;
        graduate.Task=Work.Out;
        ConstructionWork.Release(t.Workers,1,t.Day);
        Check(graduate.FirstBuildDay==0,"Still walking when others finished");
        int firstDay=t.Day;
        for(int i=0;i<2;i++)
        {
            graduate.SiteIndex=1;
            graduate.Task=Work.Processing;
            ConstructionWork.Release(t.Workers,1,t.Day);
            t.Day++;
            t=Copy(t);
            graduate=t.Workers[9];
            Check(t.ValidSquare() && graduate.FirstBuildDay==firstDay && t.HomeOf(graduate)==t.Sites[1] &&
                graduate.Meals.Latest==Plate.Bread,"First hammer day survives another job and restore");
        }
        Succession(Copy(t));
        graduate.FirstBuildDay=t.Day+1;
        Check(!t.ValidSquare(),"Reject future building");
        graduate.FirstBuildDay=firstDay;
        graduate.AdultSince=c.Born+Town.GrowingNights-1;
        Check(!t.ValidSquare(),"Reject impossible growth");
        Console.WriteLine("Passed family trial, reserved visitor, hunger, housing, restore and adulthood.");
    }
}
