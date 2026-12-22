using System;
using System.Linq;
using System.Text.Json;
using Hills;

static class FamilyChecks
{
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
    public static void Run()
    {
        var t=Town.NewValley(mode:Difficulty.Easy);
        t.SetPlanning(false);
        t.Trees.Clear();
        t.PackedSupper=false;
        Check(t.BuildSquare(),"Family square");
        foreach(var (x,z) in new[]{(-5,-5),(0,-5),(5,-5),(-5,0)})
            t.RegisterSite(new Site{Kind=Kind.Cottage,X=x,Z=z,Complete=true});
        t.FillHomes();
        t.Sites[1].Bunks=true;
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
        scarce.Sites[1].Bunks=false;
        Dawn(scarce);
        Check(scarce.SecureDawns==0 && scarce.Children.Count==0,"No room without bunks");
        Dawn(control);
        Dawn(control);
        Dawn(t);
        var c=t.Children.Single();
        int face=c.Face;
        string name=t.ChildName(c);
        Check(t.ValidHomes() && t.ValidSquare() && t.ChildHome(c)==t.Sites[1] && t.VisitorName=="Astrid" &&
            c.Face!=t.WaitingFace && t.Adults==control.Adults && control.Children.Count==0 &&
            t.Villagers==9 && t.Workers.Count==9 && !t.Appoint(t.Adults),"One child and eight adults plus Runa");
        // The first home only qualifies once its child comes of age.
        var comingOfAge=Copy(t);
        comingOfAge.Day+=Town.GrowingNights-1;
        comingOfAge.Children.Single().Nights=Town.GrowingNights-1;
        var first=comingOfAge.Sites[1];
        var second=comingOfAge.Sites[2];
        second.Bunks=true;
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
                Check(t.FamilyForecast().Adults==9,"No growth without tonight's meal");
                t.Fish=1;
                Check(t.FamilyForecast().Adults==10,"Last portion goes to the growing child");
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
        Console.WriteLine("Passed family trial, reserved visitor, hunger, housing, restore and adulthood.");
    }
}
