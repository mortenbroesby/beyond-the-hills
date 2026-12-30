using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum HouseholdMark { Packed, Bread, Fish, Smoked, Berries, Roots, Child, Bell, Bowl }
        Texture2D householdArt;

        void HouseholdIcon(HouseholdMark mark,float x,float y,float side)
        {
            if(!householdArt) householdArt=Resources.Load<Texture2D>("Household");
            float pitch=householdArt.width/3f;
            int id=(int)mark;
            Sprite(new Rect(x,y,side,side),householdArt,new Rect(id%3*pitch,id/3*pitch,pitch,pitch));
        }

        void HouseholdBook()
        {
            float width=Min(W-16,470),height=Min(H-16,580);
            float x=(W-width)/2,y=(H-height)/2;
            float banner=height-478;
            Outline(new Rect(x,y,width,height),Binding,JournalBrass,20,2);
            Panorama(panel==Panel.Suppers ? Vista.Inn : Vista.Meadow,new Rect(x+6,y+6,width-12,banner));
            if(Dismiss(new Rect(x+width-54,y+9,44,44),"×")) { Back(); return; }
            string title=panel switch {
                Panel.Daily=>page==HeatPage ? "Winter fires" : page==ReadinessPage ? "Readiness" :
                    page==1 ? "Seasons" : "Daily life",
                Panel.Families=>page==1 ? "Households" : "Families", Panel.Growth=>"Housing goals",
                Panel.Suppers=>benefitWorker!=null ? "Work benefits" : showComfort ? "Home & table" : "Suppers",
                _=>"Village mayor"
            };
            float top=y+banner-9;
            Outline(new Rect(x+width/2-111,top,222,39),FjordInk,Brass,18,1);
            Label(x,top,width,38,title,23,true,Cream,titleFont);
            if(panel==Panel.Families && page==0 && Button(x+10,y+10,134,"Households",size:16))
            {
                ReadHouseholds();
                page=1;
                return;
            }
            if(panel==Panel.Daily)
            {
                Outline(new Rect(x+10,y+9,143,33),FjordInk,Brass,14,1);
                Label(x+10,y+9,143,33,$"Day {town.Day} · {town.CurrentSeason}",15,true,Gold,titleFont);
            }
            x+=13; width-=26; y=top+48;
            switch(panel)
            {
                case Panel.Families: FamilyReport(x,y,width); break;
                case Panel.Growth: GrowthReport(x,y,width); break;
                case Panel.Daily: DayReport(x,y,width); break;
                case Panel.Suppers: SupperReport(x,y,width); break;
                case Panel.Mayor: MayorProfile(x,y,width); break;
            }
        }

        readonly System.Collections.Generic.List<(Site home,int index,bool child)> householdMembers=new();
        float householdOffset;

        // Reports pause play. Snapshot the occupants only when entering the directory.
        void ReadHouseholds()
        {
            householdOffset=0;
            householdMembers.Clear();
            void ReadHome(Site home)
            {
                int start=householdMembers.Count;
                for(int i=0;i<town.Workers.Count;i++)
                {
                    var w=town.Workers[i];
                    if(!w.Adventurer && town.HomeOf(w)==home) householdMembers.Add((home,i,false));
                }
                for(int i=0;i<town.Children.Count;i++)
                    if(town.ChildHome(town.Children[i])==home) householdMembers.Add((home,i,true));
                if(home!=null && householdMembers.Count==start) householdMembers.Add((home,-1,false));
            }
            ReadHome(null);
            foreach(var s in town.Sites) if(s.HomeBeds>0) ReadHome(s);
        }

        void Households(float x,float y,float width)
        {
            Label(x,y,width,32,$"{town.Villagers} villagers · {town.Beds} beds",18,true,Gold,titleFont);
            var area=new Rect(x,y+38,width,316);
            const int stride=59;
            float limit=Max(0,householdMembers.Count*stride-area.height);
            householdOffset=Clamp(householdOffset,0,limit);
            ScrollBar(area,limit,householdOffset);
            BeginList(area,limit);
            int first=FloorToInt(householdOffset/stride);
            float span=width-17;
            for(int i=first;i<Min(first+7,householdMembers.Count);i++)
            {
                var (home,index,child)=householdMembers[i];
                float top=i*stride-householdOffset;
                bool vacant=index<0;
                Outline(new Rect(0,top,span,55),FjordInk,home==null ? Brass : Line,12,1);
                if(vacant) ManagementIcon(ManagementArt.Bed,6,top+6,43);
                else if(child) HouseholdIcon(HouseholdMark.Child,6,top+6,43);
                else Portrait(index,5,top+5,45);
                string name=vacant ? "Vacant" : child ? town.ChildName(town.Children[index]) : town.Workers[index].Name;
                string detail=vacant ? "Beds available" : child ? $"Child · {town.Children[index].Nights}/{Town.GrowingNights} nights" :
                    town.Profession(town.Workers[index]) ?? town.Mood(town.Workers[index]);
                float right=span*.53f;
                Label(51,top+2,right-52,26,name,17,true,Cream,titleFont);
                Label(51,top+26,right-52,25,detail,14);
                Label(right,top+2,span-right-4,26,home==null ? "Hall floor" : SiteName(home),15,true,Gold,titleFont);
                Label(right,top+26,span-right-4,25,home==null ? "Needs a bed" :
                    $"{home.Occupants}/{home.HomeBeds} beds taken",14);
            }
            EndList();
            if(Button(x,y+367,width,"Back to families",size:16)) Back();
        }

        void FamilyReport(float x,float y,float width)
        {
            if(page==1) { Households(x,y,width); return; }
            var next=town.FamilyForecast();
            var child=next.NextChild;
            if(!ledgerArt) ledgerArt=Resources.Load<Texture2D>("LedgerArt");
            LedgerPicture(0,new Rect(x+2,y,68,58));
            if(child==null)
            {
                Label(x+73,y,width-76,29,$"{town.Villagers} villagers · {town.Beds} beds",19,true,Cream,titleFont);
                Label(x+73,y+28,width-76,26,"No children growing up yet",15);
            }
            else HouseholdIcon(HouseholdMark.Child,x+44,y+27,33);
            if(child!=null)
            {
                string progress=!next.HasBed ? "Needs a bed to grow" :
                    !next.GrowsTonight ? "No supper · Growth delayed" :
                    child.Nights+1==Town.GrowingNights ? "Can work at dawn" :
                    $"{Town.GrowingNights-child.Nights} fed nights until work";
                Label(x+73,y,width-76,28,$"{town.ChildName(child)} · {child.Nights}/{Town.GrowingNights} nights",17,true,Gold);
                Label(x+73,y+28,width-76,26,progress,15,true);
            }
            float half=(width-6)/2;
            void Population(float left,string when,int diners,int adults)
            {
                Outline(new Rect(left,y+62,half,53),FjordInk,Line,12,1);
                Label(left,y+62,half,25,when,16,true,Gold,titleFont);
                Label(left,y+86,half,26,$"{diners} diners · {adults} adults",15);
            }
            Population(x,"Now",town.Villagers,town.Adults);
            Population(x+half+6,"At dawn",next.Diners,next.Adults);
            Label(x,y+116,width,24,temporary ? "Temporary valley · Resets on exit" : "With today’s homes and stores",14);
            Outline(new Rect(x,y+145,width,94),FjordInk,Line,14,1);
            ManagementIcon(ManagementArt.Bed,x+8,y+172,36);
            HouseholdIcon(HouseholdMark.Bread,x+8,y+202,34);
            string home=next.Home==null ? "Plan for a child" : $"Plan for a child in #{next.Home.Number}";
            string guest=next.Guest ? (town.VisitorWaiting ? town.VisitorName : "a guest") : "";
            Label(x,y+154,width,26,guest=="" ? home : home+" + "+guest,16,true,Gold);
            string beds=next.Margin switch { -1=>"1 bed short", 1=>"1 bed left",
                <0=>$"{-next.Margin} beds short", _=>$"{next.Margin} beds left" };
            Label(x+42,y+180,width-46,26,$"{beds} · Two suppers for {next.ReserveFor}",15);
            string food=next.Missing==0 ? "Food covered" :
                next.Missing==1 ? "Need 1 more loaf" : $"Need {next.Missing} more loaves";
            Label(x+42,y+206,width-46,26,food+(town.DayTick<Town.SupperTick ? " · including tonight" : " · after supper"),15);

            string state=!town.FamilyTrial ? "Births paused" : next.Birth ? "Child expected at dawn" :
                town.SecureDawns==1 && next.Issue!="" ? "Secure dawns would reset" :
                $"Secure dawns · {town.SecureDawns}/2";
            Label(x,y+245,width,32,state,19,true,Gold,titleFont);
            Label(x,y+279,width,36,next.Issue!="" ? next.Issue : next.Birth ? "A child eats but cannot work yet." :
                "One child after two secure dawns.",15,true);
            Label(x,y+319,width,42,Personal ? "Village manages family growth." :
                $"Children grow up after {Town.GrowingNights} fed nights at home.\n"+
                (town.FamilyTrial ? "Pausing resets the count. Children still grow." : "Allow births to start counting secure dawns."),14);
            if(Button(x,y+371,64,"Back",size:15)) { Back(); return; }
            if(Button(x+70,y+371,82,"Growth",false,!Personal && town.SquareOpen,15)) { Open(Panel.Growth); return; }
            if(Button(x+158,y+371,width-158,town.FamilyTrial ? "Pause births" : "Allow births",
                true,!Personal && town.SquareOpen,16)) town.SetFamilyTrial(!town.FamilyTrial);
        }

        static readonly int[] bedGoals={12,16,24,32};

        // Reports pause play. Search once on entry or a change of goal.
        HousingSpace growthSpace;

        string WelcomeAdvice(int beds,int planned)
        {
            if(town.Villagers==town.Capacity) return "Village full · keep a supper in reserve.";
            int next=town.Villagers+1;
            if(beds>=next)
            {
                int gap=town.VisitorLoafGap;
                if(!town.VisitorWaiting) return gap>0 ? $"Guest at dawn · {Loaves(gap)} short" : "Ready for a guest at dawn.";
                if(gap>0 && next==town.GoalDiners) return "Bed ready · store food before inviting.";
                if(gap>0) return gap==1 ? "Next guest needs 1 more loaf." : $"Next guest needs {gap} more loaves.";
                return $"Meet {town.VisitorName} at the hall.";
            }
            if(beds+planned>=next) return "Wait for a bed to be finished.";
            if(!town.Planning) return "Place a cottage for the next guest.";
            if(beds<town.Villagers) return "Mayor houses current neighbours first.";
            if(beds>=town.BedGoal) return "Raise the goal for another home.";
            if(growthSpace==HousingSpace.Building) return "Wait for the new crossing.";
            if(growthSpace!=HousingSpace.None) return "No clear cottage site nearby.";
            return town.CanExpand ? "Mayor plans homes after workshops." :
                $"Store a supper for {Min(beds+2,town.BedGoal)} first.";
        }

        void GrowthReport(float x,float y,float width)
        {
            int goal=town.BedGoal, beds=town.Beds, planned=town.PlannedBeds();
            ManagementIcon(ManagementArt.Bed,x+3,y,46);
            Label(x+47,y,width-47,32,$"{town.Villagers} people · {beds} beds · {planned} planned",17,true,Gold,titleFont);
            Label(x,y+37,width,30,"Choose a bed goal for the village",16);
            float slot=(width+6)/4;
            for(int i=0;i<bedGoals.Length;i++)
            {
                int target=bedGoals[i];
                if(Button(x+i*slot,y+76,slot-6,target.ToString(),goal==target,!Personal,18))
                {
                    if(town.SetBedGoal(target)) growthSpace=town.GrowthSpace();
                    return;
                }
            }
            Rule(x,y+136,width);
            var oven=goal>0 && !Personal ? town.VisitorBakery() : null;
            bool review=!Personal && town.VisitorWaiting;
            bool ReviewGuest(float top)
            {
                if(!Button(x,top,width,"Review guest at square",true,size:16,h:48)) return false;
                SelectSite(0,true);
                ExecuteMap(MapCommand.ReviewGuest,0);
                return true;
            }
            if(goal==0)
            {
                if(!ledgerArt) ledgerArt=Resources.Load<Texture2D>("LedgerArt");
                LedgerPicture(0,new Rect(x+width/2-51,y+150,102,88));
                Label(x,y+242,width,32,"No housing goal",18,true,Gold);
                if(review) { if(ReviewGuest(y+274)) return; }
                else Label(x,y+280,width,30,"You still decide who joins.",16);
            }
            else
            {
                int diners=town.GoalDiners, gap=town.MissingLoaves(diners);
                string missing=gap==1 ? "1 more loaf" : $"{gap} more loaves";
                Label(x,y+139,width,32,gap>0 ? $"For {diners} · {missing}" :
                    $"Stored suppers for {diners} · {town.GoalSuppers}",18,true,Gold);
                Label(x,y+171,width,28,WelcomeAdvice(beds,planned),15);
                var skill=town.GrowthStudy();
                int points=town.StudyCost(skill);
                Rule(x,y+204,width);
                if(growthSpace==HousingSpace.Bridge && !Personal)
                {
                    if(Button(x,y+210,width,"Preview bridge · 1 plank",true,size:16,h:48))
                    { BridgeMode(homes:true); return; }
                }
                else if(oven is { } order)
                {
                    var bakery=town.Sites[order.Site];
                    string last=bakery.Shift.Observed>0 ? "Last · "+ActivityName(bakery.Shift.Last) : "No work recorded yet";
                    string action=order.Low ? $"View bakery orders\nTarget {order.Target} · Need {Loaves(order.Needed)}" :
                        $"Trace {SiteName(bakery)}\n{last}";
                    if(Button(x,y+210,width,action,true,size:15,h:50))
                    {
                        if(order.Low) { SelectSite(order.Site,true); editingOrders=true; }
                        else { OpenBreadChain(0,bakery); breadOrigin=Panel.Growth; }
                        return;
                    }
                }
                else if(review)
                {
                    if(ReviewGuest(y+210)) return;
                }
                else
                {
                    Label(x,y+209,width,26,town.Learned(skill) ? StudyName(skill)+" learned" :
                        $"{points} points · {town.KnowledgePoints} saved",15,true,Gold);
                    Label(x,y+235,width,26,skill switch {
                        Study.Milling=>"Windmill · "+MillingRate,
                        Study.Joinery=>"Carpenter · tables and seats",
                        Study.Handcarts=>"Hauling post · Hall first for logs",
                        _=>"Tavern · 2 guests share a spare loaf"},15);
                }
                float half=(width-6)/2;
                if(Button(x,y+266,half,"Bread report",gap>0,size:15,h:52))
                { OpenBread(); breadOrigin=Panel.Growth; return; }
                if(Button(x+half+6,y+266,half,"Explore\n"+StudyName(skill),size:15,h:52))
                { OpenKnowledge(); inspected=skill; return; }
            }
            Label(x,y+323,width,35,growthSpace switch {
                HousingSpace.Bridge=>"The far bank may have room for homes.",
                HousingSpace.Explore=>"Scout level ground for a home.",
                HousingSpace.Building=>"The mayor can check again after delivery.",
                _ when oven is { } cost=>$"{cost.Flour} flour → {Loaves(cost.Loaves)} · {town.Available(Good.Flour)} flour stored",
                _=>town.Planning ? "Mayor plans homes. You welcome guests." :
                    "You place cottages and welcome guests."
            },15);
            if(Button(x,y+371,(width-6)/2,"Back",size:16)) { Back(); return; }
            if(Button(x+(width+6)/2,y+371,(width-6)/2,"Clear goal",false,goal>0 && !Personal,16))
            { town.SetBedGoal(0); growthSpace=HousingSpace.None; }
        }

        const int HeatPage=5, ReadinessPage=6; // Pages 2–4 hold additional diners.

        bool nextThree;

        static string Logs(int n) => n==1 ? "1 log" : $"{n} logs";
        static string Loaves(int n) => n==1 ? "1 loaf" : $"{n} loaves";

        static string SupplyGap(Town.WinterPlan plan)
        {
            string gap=plan.LoavesMissing>0 ? Loaves(plan.LoavesMissing) : "";
            if(plan.LogsMissing>0) gap+=(gap=="" ? "" : " · ")+Logs(plan.LogsMissing);
            return gap;
        }

        void ReadinessReport(float x,float y,float width)
        {
            bool compare=town.SuppersUntilSpring>3;
            int days=town.SuppersUntilSpring+(town.DayTick>=Town.SupperTick ? 1 : 0);
            if(compare)
            {
                float half=(width-6)/2;
                if(Button(x,y,half,"Next 3 suppers",nextThree,size:16)) nextThree=true;
                if(Button(x+half+6,y,half,"Until spring",!nextThree,size:16)) nextThree=false;
            }
            else Label(x,y,width,32,days==1 ? "Spring tomorrow" : $"Spring in {days} days",20,true,Gold);
            var plan=town.WinterOutlook(compare && nextThree);
            string stock=$"Stores for {town.Villagers} · No future deliveries";
            if(compare && town.CurrentSeason is Season.Autumn or Season.Winter)
                stock=$"Stores only · {town.Villagers} diners · Spring in {days} days";
            Label(x,y+(compare?44:33),width,24,stock,15);

            void Meter(int row,string label,int have,int need)
            {
                float top=y+65+row*57;
                Label(x,top,width,31,label,17,true,need>0 && have<need ? new Color(1,.73f,.56f) : Cream);
                if(need==0) return;
                Box(new Rect(x,top+34,width,6),Walnut,2);
                if(have>0) Box(new Rect(x,top+34,width*Min(have,need)/need,6),Gold,2);
            }
            Meter(0,plan.Suppers==0 ? "Last supper served" : $"Food · {plan.Fed} of {plan.Suppers} {(plan.Suppers==1 ? "supper" : "suppers")}",
                plan.Fed,plan.Suppers);
            string fires=!town.HeatingTrial ? "Winter heating off" : plan.Nights==0 && town.CurrentSeason!=Season.Winter ? "Heat · Fires start in winter" : plan.Nights==0 ? "No more fires before spring" :
                town.HeatDemand==0 ? "Heat · No occupied homes" :
                $"Heat · {plan.Warm} of {plan.Nights} winter {(plan.Nights==1 ? "night" : "nights")}";
            Meter(1,fires,plan.Warm,plan.LogsMissing>0 || plan.Warm>0 ? plan.Nights : 0);
            Meter(2,$"Shelter · {town.Beds} beds for {town.Villagers}",town.Beds,town.Villagers);
            Label(x,y+234,width,28,plan.GrainEstimate>0 ? $"Harvest estimate · {plan.GrainEstimate} grain if tended" :
                "No standing farm crop",15);
            string gap=SupplyGap(plan);
            Label(x,y+262,width,30,gap!="" ? "Still needed · "+gap :
                town.Beds<town.Villagers ? "Build a home with enough beds." : "Current needs covered.",16,true,Gold);
            float third=(width-8)/3;
            if(Personal)
            {
                var w=town.Workers[town.Controlled];
                int bread=w.Count(Good.Bread), logs=w.Count(Good.Log);
                Label(x,y+302,width,40,$"In your pack · {Loaves(bread)} · {Logs(logs)}",16);
                if(Button(x,y+366,third,"Seasons",size:15)) { Back(); return; }
                if(!town.AtHall)
                {
                    WalkToStores(x+third+4,y+366,width-third-4);
                    return;
                }
                if(Button(x+third+4,y+366,third,"Give 1 loaf",true,bread>0,15)) town.Transfer(Good.Bread,false);
                if(Button(x+2*third+8,y+366,third,"Give 1 log",true,logs>0,15)) town.Transfer(Good.Log,false);
                return;
            }
            if(Button(x,y+303,width,"Bread report",true,size:16))
            { OpenBread(); breadOrigin=Panel.Daily; return; }
            if(Button(x,y+366,third,"Seasons",size:15)) { Back(); return; }
            if(Button(x+third+4,y+366,third,"Winter fires",size:14)) page=HeatPage;
            if(Button(x+2*third+8,y+366,third,"Build cottage",false,town.HallReady,14))
                RequestVillage(()=>PlaceMode(Kind.Cottage));
        }

        void HeatingReport(float x,float y,float width)
        {
            int need=town.HeatDemand, logs=town.Available(Good.Log), goal=town.HeatTarget;
            bool on=town.HeatingTrial;
            Label(x,y,width,32,on ? "Winter heating on" : "Winter heating off",20,true,Gold);
            Label(x,y+36,width,34,need==0 ? "No occupied homes yet" :
                goal>0 ? $"{need} per night · Reserve {Min(logs,goal)} / {goal} logs" :
                $"{need} {(need==1 ? "log" : "logs")} per winter supper",17,true);
            Label(x,y+73,width,48,"Each occupied home uses half a log. Shelter and furniture each halve its share.",15);
            Rule(x,y+127,width);
            var plan=town.WinterOutlook();
            Label(x,y+134,width,34,goal>0 ? $"{logs} logs · {plan.Warm} of {plan.Nights} nights warm" :
                $"{logs} logs in shared stores",18,true,Gold);
            var status=town.FirewoodStatus;
            if(!on) Label(x,y+171,width,49,"No logs are reserved for winter fires.",15);
            else if(status==Firewood.PlanCrew && !Personal)
            {
                if(Button(x,y+173,width,"Plan 1 shared hauler",true,size:16)) town.RestoreFirewoodCrew();
            }
            else if(status==Firewood.Crew && !Personal)
            {
                if(Button(x,y+173,width,"Assign 1 shared hauler",true,size:16)) town.RestoreFirewoodCrew();
            }
            else Label(x,y+171,width,49,status switch {
                Firewood.Crew=>"Village needs a hauler to collect logs.",
                Firewood.Space=>"Make room for logs in shared stores.",
                Firewood.Source=>"No spare logs at a reachable, active woodcutter.",
                Firewood.Inbound=>"Haulers have claimed the remaining logs. They still need to arrive.",
                Firewood.Collecting=>$"Shared haulers · {town.Haulers} · Logs ready to collect",
                Firewood.PlanCrew=>"Village needs a hauler for later fires.",
                _ when goal>0 && plan.LogsMissing==0=>"Enough until spring if the logs stay here.",
                _ when goal>0 && town.Haulers==0=>"No haulers. Check the woodcutter before the reserve runs out.",
                _=>goal>0 ? "Reserve full. Refills need logs at an active woodcutter." :
                    "From autumn, haulers set aside up to three nights before milling."
            },15);
            Rule(x,y+227,width);
            Label(x,y+234,width,31,town.LastHeatNeed>0 ?
                $"Last supper · {town.LastHeatUsed} / {town.LastHeatNeed} logs burned" : on ? "Winter fires burn at supper" : "No logs will burn at supper",16,true,Gold);
            Label(x,y+268,width,50,!on ? "With heating off, cold nights carry no penalty." :
                town.Mode==Difficulty.Easy ? "Easy · Cold nights carry no penalty." :
                town.ColdWork ? "Cold night · Heat the next supper to restore the work bonus." :
                "A cold night pauses the happy work bonus until homes are warm.",15);
            Label(x,y+322,width,34,Personal ? "Village manages the reserve." : !town.HallReady ? "Finish the village hall first." :
                on ? (goal>0 ? "Stop to release logs for workshops." : "Stop to cancel future reserves.") :
                "Reserve up to 3 nights of logs from autumn.",14);
            if(Button(x,y+366,96,"Seasons",size:15)) { Back(); return; }
            if(Button(x+102,y+366,width-102,on ? "Stop heating" : "Start heating",
                true,!Personal && town.HallReady,16)) town.HeatingTrial=!on;
        }

        bool showComfort;
        Worker benefitWorker;

        void WorkReport(float x,float y,float width,Worker w)
        {
            var gain=town.Savings(w);
            var home=town.HomeOf(w);
            Portrait(town.Workers.IndexOf(w),x+6,y,48);
            Label(x+57,y,width-57,26,w.Name+" · "+(home==null ? "No bed" : "Home #"+home.Number),18,true,Gold);
            string reason=w.MissedMeals>0 ? "Hungry" : home==null ? "No bed" : "Cold night";
            Label(x+57,y+25,width-57,25,gain.Total==0 ? reason+" · Bonus paused" :
                $"{gain.Total}% less work time",16,true);
            void Part(int line,string label,int points)
            {
                float top=y+55+line*30;
                if(line%2==0) Box(new Rect(x,top+2,width,27),FjordInk,9);
                Label(x,top,width-80,30,label,15);
                Label(x+width-80,top,80,30,points>0 ? $"{points}%" : "—",16,true,points>0 ? Gold : Cream);
            }
            Part(0,"Bed and supper",gain.Basic);
            Part(1,"New food group",gain.Variety);
            Part(2,"Smoked fish",gain.Smoked);
            Part(3,"Furnished home",gain.Furniture);
            Part(4,"Shared loaf until supper",gain.Sharing);
            Part(5,gain.Hall>5 ? "Great hall and bell" : "Great Stave Hall",gain.Hall);
            float Seconds(int ticks) => ticks/(20f*SimulationClock.ClockRate);
            Label(x,y+239,width,29,$"New furniture · {Seconds(Town.NewSetTicks):0.0}s → {Seconds(town.JoineryTicks(w)):0.0}s",18,true,Gold);
            Label(x,y+267,width,27,"Work at 1× · Walking time unchanged",14);
            if(Button(x,y+366,width,"Back to "+(showComfort ? "comfort" : "meals"),size:16)) { Back(); return; }
            if(Personal) return;

            bool Follow(string text) => Button(x,y+310,width,text+"  ›",true,size:16);
            if(w.MissedMeals>0)
            {
                if(Follow("Check supper")) Open(Panel.Overview);
            }
            else if(!town.HallReady)
            {
                if(Follow("View village hall")) Open(Panel.Construct);
            }
            else if(home==null)
            {
                if(Follow("Plan a cottage")) PlaceMode(Kind.Cottage);
            }
            else if(town.ColdWork)
            {
                if(Follow("Check winter fires")) { Open(Panel.Daily); page=HeatPage; }
            }
            else if(town.NeedsFurniture(home))
            {
                int shop=town.Sites.FindIndex(s=>s.Kind==Kind.Carpenter && s.Complete && !s.Suspended);
                if(shop<0) shop=town.Sites.FindIndex(s=>s.Kind==Kind.Carpenter);
                if(shop>=0)
                {
                    if(Follow("View "+SiteName(town.Sites[shop])))
                    {
                        SelectSite(shop,true);
                        furnitureTarget=town.Sites.FindAll(town.NeedsFurniture).IndexOf(home);
                    }
                }
                else if(!town.Unlocked(Kind.Carpenter))
                {
                    if(Follow("Explore Joinery")) { OpenKnowledge(); inspected=Study.Joinery; }
                }
                else if(Follow("Plan a carpenter")) PlaceMode(Kind.Carpenter);
            }
            else if(Follow(town.Learned(Study.Smoking) ? "View smoking recipe" : "Explore fish smoking"))
            {
                OpenKnowledge();
                inspected=Study.Smoking;
                if(town.Learned(Study.Smoking)) OpenSmoking();
            }
        }

        void SupperReport(float x,float y,float width)
        {
            if(benefitWorker!=null)
            {
                if(town.Workers.Contains(benefitWorker)) { WorkReport(x,y,width,benefitWorker); return; }
                benefitWorker=null;
            }
            string Dish(Plate food) => food switch {
                Plate.None=>"—", Plate.Smoked=>"Smoked fish", Plate.Missed=>"Hungry", _=>food.ToString()
            };
            int last=(town.Villagers-1)/4;
            page=Clamp(page,0,last);
            if(Button(x+width-104,y,104,showComfort ? "Meals" : "Comfort",true,size:15))
                showComfort=!showComfort;
            string section=showComfort ? "Home comfort" : "Earlier → Latest";
            Label(x,y,width-110,43,$"{section}   ·   {page+1} / {last+1}",16,true,Gold);
            for(int i=page*4;i<Min(page*4+4,town.Villagers);i++)
            {
                float top=y+49+i%4*60;
                Outline(new Rect(x,top,width,57),FjordInk,Line,12,1);
                Worker w=i<town.Adults ? town.Workers[i] : null;
                var child=w==null ? town.Children[i-town.Adults] : null;
                var home=w==null ? town.ChildHome(child) : town.HomeOf(w);
                var meals=w==null ? child.Meals : w.Meals;
                string bed=home==null ? "No bed" : "Home #"+home.Number;
                string name=w==null ? town.ChildName(child) : w.Name;
                if(w!=null) Portrait(i,x+4,top+6,44);
                else HouseholdIcon(HouseholdMark.Child,x+4,top+6,44);
                Label(x+50,top+2,width-150,25,$"{name} · {bed}",16,true,Gold,titleFont);
                string dishes=meals.Latest==Plate.None ? "Awaiting supper" :
                    $"{Dish(meals.Earlier)} → {Dish(meals.Latest)}";
                if(showComfort)
                {
                    dishes=home==null ? "Hall floor" : home.Furnished ? "Furnished" : "Plain home";
                    if(w!=null && town.SharingBonus(w)) dishes+=" · Shared loaf";
                }
                if(showComfort) ManagementIcon(ManagementArt.Bed,x+50,top+27,27);
                else
                {
                    var mark=meals.Latest switch {
                        Plate.Packed=>HouseholdMark.Packed, Plate.Bread=>HouseholdMark.Bread,
                        Plate.Fish=>HouseholdMark.Fish, Plate.Smoked=>HouseholdMark.Smoked,
                        Plate.Berries=>HouseholdMark.Berries, Plate.Roots=>HouseholdMark.Roots,
                        _=>HouseholdMark.Bowl
                    };
                    HouseholdIcon(mark,x+50,top+27,27);
                }
                Label(x+78,top+25,width-176,30,dishes,Measure(dishes,14,width-176).y>25 ? 13 : 14,
                    true,!showComfort && meals.Latest==Plate.Missed ? Gold : Cream);
                int saving=w==null ? 0 : town.WorkSaving(w);
                string reason=w==null ? "Growing" : w.MissedMeals>0 ? "Hungry" : home==null ? "No bed" :
                    town.ColdWork ? "Cold night" : meals.Varied && meals.Latest==Plate.Smoked ? "New + smoked" :
                    meals.Varied ? "Variety" : meals.Latest==Plate.Smoked ? "Smoked" : "Basic";
                if(showComfort && w!=null)
                    reason=w.ReliefUsed ? "Help used" : w.Toasted ? "Toast" :
                        w.MissedMeals>0 ? "Hungry" : home==null ? "No bed" :
                        town.ColdWork ? "Cold night" : town.LastHeatNeed>0 ? "Warm" : "Settled";
                if(w!=null)
                {
                    var r=new Rect(x+width-94,top+3,92,53);
                    Outline(r,r.Contains(pointer) ? Moss : Pine,saving>15 ? Brass : Line);
                    if(ActionAt(r,"Work · "+w.Name)) { benefitWorker=w; return; }
                }
                Label(x+width-96,top+3,94,25,w==null ? "Child" : $"{saving}% less ›",15,true,saving>15 ? Gold : Cream);
                Label(x+width-96,top+27,94,25,reason,Measure(reason,14,94).y>22 ? 12 : 14);
            }
            Label(x,y+291,width,28,town.ColdWork ? "Cold night · Work bonus paused" :
                showComfort ? "Furniture +5% · Shared loaf +5% until supper" :
                "Bed and supper · 15% less job time",15,true,Gold);
            Label(x,y+319,width,40,showComfort ? "A tavern toast can delay one warning or departure at dawn." :
                "New food group +5% · Smoked fish +5%",15);
            float third=(width-12)/3;
            if(Button(x,y+366,third,"Daily life",size:15)) { Back(); return; }
            if(Button(x+third+6,y+366,third,"Previous",false,page>0,15)) page--;
            if(Button(x+width-third,y+366,third,"Next",true,page<last,15)) page++;
        }

        void DayReport(float x,float y,float width)
        {
            if(page==ReadinessPage) { ReadinessReport(x,y,width); return; }
            if(page==HeatPage) { HeatingReport(x,y,width); return; }
            if(page==1) { SeasonReport(x,y,width); return; }
            bool smoking=town.Learned(Study.Smoking);
            string food=town.PackedSupper ? $"Packed supper · {town.Fish} fish" : $"{town.Fish} fish · Bread {town.Available(Good.Bread)} / {town.SupperCost}";
            if(smoking) food=$"{town.Fish} fish · {town.SmokedFish} smoked · "+
                (town.PackedSupper ? "Packed" : $"Bread {town.Available(Good.Bread)}/{town.SupperCost}");
            if(town.Berries>0) food=$"{town.Berries} foraged · {town.Fish+town.SmokedFish} fish · "+(town.PackedSupper?"Packed":$"Bread {town.Available(Good.Bread)}/{town.SupperCost}");
            HouseholdIcon(town.PackedSupper ? HouseholdMark.Packed : HouseholdMark.Bread,x,y+3,34);
            Label(x+36,y,width-131,35,food,Measure(food,15,width-131).y>30 ? 13 : 15,true,Cream);
            ManagementIcon(ManagementArt.Bed,x+width-91,y+2,35);
            Label(x+width-55,y,55,35,$"{town.Beds}/{town.Villagers}",16,true,Gold,titleFont);
            int remaining=SimulationClock.NormalSeconds(Town.SupperTick-town.DayTick);
            string meal=town.DayTick<Town.SupperTick ? $"Supper in {remaining/60}:{remaining%60:00}" : "Supper served";
            if(town.Day>1 || town.DayTick>=Town.SupperTick) meal+=$"   ·   Last meal {town.LastSupper}/{town.LastDiners} fed";
            Label(x,y+34,width,30,meal,16,true,Gold,titleFont);
            float col=(width-6)/2;
            bool paged=town.Villagers>8;
            int first=paged && page>=2 && (page-1)*8<town.Villagers ? (page-1)*8 : 0;
            int rowHeight=46;
            int end=paged ? Min(first+8,town.Villagers) : town.Villagers;
            for(int i=first;i<end;i++)
            {
                float left=x+(i%2)*(col+6), top=y+69+((i-first)/2)*rowHeight;
                if(end-first==1 && i>=town.Adults)
                {
                    var only=town.Children[i-town.Adults];
                    var house=town.ChildHome(only);
                    Outline(new Rect(x,top+6,width,163),FjordInk,Line,14,1);
                    HouseholdIcon(HouseholdMark.Child,x+14,top+12,76);
                    Label(x+92,top+17,width-101,34,town.ChildName(only),22,true,Gold,titleFont);
                    Label(x+92,top+49,width-101,31,house==null ? "No bed" : SiteName(house),17,true);
                    Label(x,top+84,width,32,only.Missed>0 ? "Child · Hungry" :
                        $"Growing up · {only.Nights} of {Town.GrowingNights} fed nights",16,true);
                    float step=(width-32)/Town.GrowingNights;
                    for(int n=0;n<Town.GrowingNights;n++)
                        Outline(new Rect(x+18+n*step,top+126,step-4,14),n<only.Nights ? Gold : Ink,Brass,7,1);
                    continue;
                }
                Outline(new Rect(left,top,col,rowHeight-2),FjordInk,Line,12,1);
                if(i>=town.Adults)
                {
                    var child=town.Children[i-town.Adults];
                    var cottage=town.ChildHome(child);
                    string place=cottage==null ? "Floor" : "#"+cottage.Number;
                    HouseholdIcon(HouseholdMark.Child,left+4,top+4,36);
                    Label(left+41,top+2,col-42,20,$"{town.ChildName(child)} · {place}",15,true,Gold,titleFont);
                    Label(left+41,top+21,col-42,21,child.Missed>0 ? "Child · Hungry" :
                        $"Child · {child.Nights}/{Town.GrowingNights} nights",14);
                    continue;
                }
                Worker w=town.Workers[i];
                Portrait(i,left+2,top+(rowHeight-44)/2,42);
                Site home=town.HomeOf(w);
                string bed=home==null?"Floor":"#"+home.Number;
                Label(left+43,top+2,col-44,23,w.Name+" · "+bed,15,true,Gold,titleFont);
                string state=w.Warnings>0 ? $"! {w.Warnings}/{Town.WarningLimit}" : w.Task==Work.Sleeping ? "Asleep" : w.MissedMeals>0 ? "Hungry" : town.Profession(w) ?? town.Mood(w);
                string mood=$"{town.Happiness(w)}% · {state}";
                Label(left+41,top+20,col-42,24,mood,Measure(mood,14,col-42).y>24 ? 12 : 14,true,w.Warnings>0 ? Gold : Cream);
            }
            float third=(width-12)/3;
            if(Button(x,y+255,paged ? third : width-third-6,"Families",size:16)) { Open(Panel.Families); return; }
            if(Button(x+(paged ? third+6 : width-third),y+255,third,"Suppers",true,size:16))
            { Open(Panel.Suppers); showComfort=false; page=first/4; return; }
            if(paged)
            {
                int last=Min(end+8,town.Villagers);
                string next=end==town.Villagers ? "First · 1–8" :
                    end+1==last ? $"Next · {last}" : $"Next · {end+1}–{last}";
                if(Button(x+width-third,y+255,third,next,size:14)) page=end==town.Villagers ? 0 : end/8+1;
            }
            string news=town.FarmNeedsMixedSeed ? "No mixed seeds. Gather a wild patch or bring in ripe roots." :
                town.FarmNeedsSeed ? (town.Finds.Count>0 ? "No seed at the farm. Deliver grain or gather wild seeds." :
                "Out of seed. Return fresh grain or check for wild seeds at dawn.") :
                town.ColdWork ? "Cold homes. Open Seasons to restore the work bonus." :
                "A bed and supper shorten jobs by 15%. Vary meals for a bigger bonus.";
            if(town.DepartureDay==town.Day) news=town.LastDeparture+". Belongings returned.";
            else if(town.Workers.Exists(w=>w.Warnings>0)) news="Give them beds and supper. After 3 warnings, one may leave at dawn.";
            bool routine=town.NeighboursOpen;
            if(routine && Button(x+width-third,y+307,third,"Free time",size:15)) { Open(Panel.FreeTime); return; }
            Label(x+4,y+302,width-8-(routine ? third+4 : 0),56,news,routine ? 14 : 15);
            if(Button(x,y+366,third,"Tutorials",size:15)) Open(Panel.Tutorials);
            if(Button(x+third+6,y+366,third,"Seasons",true,size:15)) page=1;
            if(Button(x+width-third,y+366,third,"Build cottage",true,true,14))
                RequestVillage(()=>PlaceMode(Kind.Cottage));
        }

        void SeasonReport(float x,float y,float width)
        {
            Label(x,y,width,32,$"Year {town.Year}   ·   {town.CurrentSeason} {town.SeasonDay} of {town.SeasonLength}",19,true,Gold);
            float slot=width/town.SeasonLength;
            for(int i=1;i<=town.SeasonLength;i++)
            {
                float left=x+(i-1)*slot;
                var cell=new Rect(left+1,y+38,slot-2,26);
                if(i==town.SeasonDay) Outline(cell,Selected,Gold);
                else Inset(cell,Walnut);
                Label(left,y+38,slot,26,i.ToString(),13,true,i<town.SeasonDay ? Brass : Cream);
            }
            int days=town.DaysToChange;
            Label(x,y+69,width,28,days==1 ? $"{town.NextSeason} tomorrow" : $"{town.NextSeason} in {days} days",16);
            Rule(x,y+105,width);
            Label(x,y+111,width,30,$"Today · {town.WeatherToday}     Tomorrow · {town.WeatherTomorrow}",16,true,Gold);
            Label(x,y+143,width,27,$"Sunrise {town.SunriseHour:00}:00    Sunset {town.SunsetHour:00}:00",16);
            Rule(x,y+180,width);
            int meals=town.FullSuppers();
            string count=meals==Town.SeasonDays ? $"{meals}+" : meals.ToString();
            Label(x,y+185,width,32,$"{count} full {(meals==1 ? "supper" : "suppers")} for {town.Villagers} villagers",18,true,meals==0 ? new Color(1,.69f,.52f) : Gold);
            Label(x,y+216,width,29,$"{town.Available(Good.Bread)} bread · {town.Fish+town.SmokedFish} fish · {town.Berries} foraged · {town.Roots} roots",15);
            Label(x,y+244,width,32,town.PackedSupper ? "Includes the packed first supper" : "Shared food only · No future harvests",14);
            Rule(x,y+280,width);
            Label(x,y+287,width,26,$"Winter growth · {town.WinterRate}% of normal",16,true,Gold);
            Label(x,y+313,width,45,meals<2 ? "Fish or bake bread to build reserves. Crops survive the cold." :
                "Crops survive the cold. Keep tending fields and collect ripe food.",15);
            float third=(width-8)/3;
            if(Button(x,y+366,third,"Daily life",size:15)) page=0;
            if(Button(x+third+4,y+366,third,"Readiness",true,size:15)) { nextThree=town.CurrentSeason is Season.Spring or Season.Summer; page=ReadinessPage; }
            if(Button(x+2*third+8,y+366,third,"Winter fires",size:14)) page=HeatPage;
        }

        // Guide the player to a useful spot. The normal tools still confirm every order.
        void ShowPatch()
        {
            if(town.Finds.Count==0) return;
            var f=town.Finds.Find(p=>town.Known(p.X,p.Z) && !town.AcrossRiver(p.X,p.Z));
            if(f==null) { Choose(PlotKind.Walk); Notice("Walk into the mist to discover new patches."); return; }
            Choose(PlotKind.Gather);
            world.Focus(f.X,f.Z);
        }

        static readonly Vector2Int[] Neighbours={Vector2Int.right,Vector2Int.down,Vector2Int.left,Vector2Int.up};

        void SuggestPlot(PlotKind kind=PlotKind.Plant)
        {
            Choose(kind);
            var worker=town.Workers[town.Controlled];
            int x=Town.Fine(worker.X), z=Town.Fine(worker.Z);
            // Continue a nearby row only on an explicit sow preview.
            if(kind==PlotKind.Plant && town.Seeds(seed)>0)
            {
                for(int n=town.Plots.Count-1;n>=0;n--)
                {
                    var p=town.Plots[n];
                    if(p.Kind!=PlotKind.Plant || Max(Abs(x-p.GX),Abs(z-p.GZ))>3) continue;
                    foreach(var offset in Neighbours)
                    {
                        var cell=new Vector2Int(p.GX,p.GZ)+offset;
                        if(town.SpotIssue(cell.x,cell.y,PlotKind.Plant,seed)!=null) continue;
                        world.Focus(Town.FineCentre(cell.x),Town.FineCentre(cell.y));
                        SelectSpot(cell);
                        return;
                    }
                }
            }
            // Leave room to see the soil beside the villager's boots.
            for(int ring=2;ring<=6;ring++)
                for(int j=-ring;j<=ring;j++)
                    for(int i=-ring;i<=ring;i++)
                    {
                        if(Max(Abs(i),Abs(j))!=ring || town.SpotIssue(x+i,z+j,kind,seed)!=null) continue;
                        world.Focus(Town.FineCentre(x+i),Town.FineCentre(z+j));
                        SelectSpot(new Vector2Int(x+i,z+j));
                        return;
                    }
            Notice("Walk to open ground to start a garden.");
        }

        void ValleyLesson()
        {
            if(town.HasTarget || town.Workers[town.Controlled].Task!=Work.Manual || gardenCell.HasValue) return;
            var w=town.Workers[town.Controlled];
            Plot ripe=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.Ripe);
            Plot growing=town.Plots.Find(p=>p.Kind==PlotKind.Plant);
            bool gathered=town.FoundSeeds || town.Finds.Count==0;
            bool needSeed=town.GrainSeeds==0 && town.Finds.Count>0;
            bool delivered=town.DeliveredGrain && !town.FarmNeedsSeed;
            if(gardenTool!=PlotKind.Walk && gardenTool!=PlotKind.Gather &&
                gardenTool!=PlotKind.Harvest && gardenTool!=PlotKind.Plant) return;

            bool Offer(string hint,string action)
            {
                float width=Min(W-24,narrow ? 510 : 368), left=narrow ? (W-width)/2 : 8;
                if(town.Tutorial==Lesson.Harvest)
                {
                    int stage=delivered ? 5 : w.FreshGrain>0 || ripe!=null ? 4 : growing!=null ? 3 :
                        gathered && !needSeed ? 2 : town.Walked || gardenTool==PlotKind.Gather ? 1 : 0;
                    Card(left,72,width,94);
                    int host=town.Steward>=0 ? town.Steward : town.Player;
                    Portrait(host,left+6,77,38);
                    Label(left+47,76,width-90,26,town.Workers[host].Name+"  ·  First harvest  "+stage+"/5",16,true,Gold);
                    float part=(width-96)/5;
                    for(int i=0;i<5;i++)
                        Box(new Rect(left+48+i*part,104,part-4,4),i<stage ? Gold : Walnut,2);
                    if(Dismiss(new Rect(left+width-45,73,44,44))) { town.SetLesson(Lesson.Off); return false; }
                    Label(left+7,111,width-127,50,hint,15,true);
                    return Button(left+width-114,114,106,action,true,true,15);
                }
                Card(left,72,width,58);
                Label(left+6,74,width-158,54,hint,15,true);
                if(Dismiss(new Rect(left+width-45,78,44,44))) { town.SetLesson(Lesson.Off); return false; }
                return Button(left+width-151,79,104,action,true,true,15);
            }

            if(town.Tutorial==Lesson.Iron)
            {
                if(gardenTool!=PlotKind.Walk) return;
                if(w.IronTool)
                {
                    if(Offer("Iron tool ready. See who can use it.","Skills"))
                    {
                        town.SetLesson(Lesson.Off);
                        neighbour=town.Controlled;
                        Open(Panel.Trades);
                    }
                    return;
                }
                if(w.Gear!=Gear.Pickaxe && System.Array.Exists(w.Slots,s=>s.Tool==Gear.Pickaxe) && w.Ore==0 && town.Iron==0 && town.Ore<2)
                {
                    if(Offer("Tap your pickaxe to equip it.","Pack")) Open(Panel.Pack);
                    return;
                }
                bool needsHall=w.Ore>0 || town.Ore>=2 || town.Iron>0 || w.Gear!=Gear.Pickaxe || w.OreRoom==0;
                if(needsHall && !town.AtHall)
                {
                    if(Offer("Bring your pack to the hall.","Go home")) Notice(town.MoveTo(town.HomeX,town.HomeZ));
                }
                else if(w.Ore>0)
                {
                    if(Offer("Unload your ore at the hall.","Metalwork")) { Open(Panel.Forge); ChooseMetal(Metal.Iron); }
                }
                else if(town.Iron>0 && w.Gear!=Gear.None && w.Gear!=Gear.Lantern)
                {
                    if(Offer("Spend one iron to upgrade your tool.","Metalwork")) { Open(Panel.Forge); ChooseMetal(Metal.IronTool); }
                }
                else if(town.Ore>=2 && town.Iron==0)
                {
                    if(town.Available(Good.Log)>0)
                    {
                        if(Offer("Smelt two ore with one hall log.","Metalwork")) { Open(Panel.Forge); ChooseMetal(Metal.Iron); }
                    }
                    else if(w.Count(Good.Log)>0)
                    {
                        if(Offer("Give a log to the hall for fuel.","Pack")) FocusGood(Good.Log);
                    }
                    else if(Offer("Deliver a fir log to fuel the forge.","Fell fir")) Choose(PlotKind.Fell);
                }
                else if(w.Gear==Gear.None)
                {
                    string tip=town.Iron>0 ? "Craft a tool for your iron upgrade." :
                        town.CanEquip(Gear.Pickaxe) ? "Craft a pickaxe with a plank and stone." : "Check spare planks and stone at the hall.";
                    if(Offer(tip,"Craft")) { Open(Panel.Forge); ChooseRecipe(Gear.Pickaxe); }
                }
                else if(w.Gear!=Gear.Pickaxe)
                {
                    if(Offer("Craft a pickaxe to carry alongside your tool.","Craft")) { Open(Panel.Forge); ChooseRecipe(Gear.Pickaxe); }
                }
                else if(town.Entrance==null)
                {
                    if(Offer("Mining needs an open quarry. Who’s building?","Mayor")) Open(Panel.Mayor);
                }
                else if(town.Veins[0]+town.Veins[1]+town.Veins[2]==0)
                {
                    if(Offer("Seams empty. Check stored ore and tools.","Pack")) Open(Panel.Pack);
                }
                else if(Offer(w.OreRoom==0?"Give supplies to the hall to make room." :
                    "Mine two ore. Pack logs to go deeper.","Pack")) Open(Panel.Pack);
                return;
            }

            if(w.FreshGrain>0)
            {
                if(town.AtHall)
                {
                    if(!Offer("Give grain to the hall to return its seed.","Pack")) return;
                    FocusGood(Good.Grain);
                }
                else if(Offer("Bring your grain home.","Go home"))
                {
                    Choose(PlotKind.Walk);
                    town.MoveTo(town.HomeX,town.HomeZ);
                }
            }
            else if(delivered)
            {
                if(!Offer("First harvest delivered! See who you helped.","Village life")) return;
                town.SetLesson(Lesson.Off);
                Open(Panel.Daily);
            }
            else if(ripe!=null)
            {
                if(!Offer($"{ripe.Crop} ready. Harvest for the hall.","Show crop")) return;
                PreviewCrop(ripe);
            }
            else if(needSeed || (!gathered && growing==null))
            {
                if(!town.Walked && gardenTool==PlotKind.Walk && !needSeed)
                {
                    string move=Input.touchSupported ? "Drag the stick to walk." : "Walk with WASD or arrow keys.";
                    if(Offer("Hi, "+w.Name+"! "+move,"Show patch")) ShowPatch();
                }
                else if(gardenTool==PlotKind.Gather)
                {
                    if(Offer("Tap Seeds in the meadow, then Gather.","Find again")) ShowPatch();
                }
                else if(Offer(needSeed ? "No seed left. Find a wild patch." : "Let's find wild grain for our first harvest.","Show patch")) ShowPatch();
            }
            else if(growing!=null)
            {
                int seconds=GrowSeconds(growing.Crop,1-growing.Growth);
                if(Offer($"{growing.Crop} in {seconds}s. Check the bed.","View crop")) PreviewCrop(growing);
            }
            else if(town.GrainSeeds>0)
            {
                if(Offer($"You have {town.GrainSeeds} grain seeds. Sow one nearby.","Find soil")) ChooseCrop(Crop.Wheat);
            }
            else if(Offer("No seeds. Return grain or explore at dawn.","Pack")) Open(Panel.Pack);
        }
    }
}
