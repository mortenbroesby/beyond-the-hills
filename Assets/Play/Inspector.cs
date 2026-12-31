using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool workplacePage,editingOrders;
        int benchPart=-1;

        void ManagementGauge(float x,float y,float width,float fraction)
        {
            Outline(new Rect(x,y,width,14),Ink,Brass,7,1);
            float fill=Clamp01(fraction)*(width-4);
            if(fill>0) Box(new Rect(x+2,y+2,fill,10),new Color32(80,198,168,255),5);
        }

        void WorkshopOrders(Site s,float x,float y)
        {
            Good output=s.Output;
            bool first=town.Priority==site, haul=town.HaulPriority==site;
            int stock=town.OrderStock(s);
            string where=s.Kind==Kind.Woodcutter ? "on rack" : "in stores";
            SiteButton(MapCommand.Priority,x,y+169,s.SharedRoute ? 155 : 316,first ? "Work first · On" : "Work first",first,size:16);
            if(s.SharedRoute)
                SiteButton(MapCommand.HaulFirst,x+161,y+169,155,haul ? "Haul first · On" : "Haul first",haul,size:16);

            int goal=s.StockTarget;
            int limit=s.Kind==Kind.Woodcutter ? Site.LogCapacity : 2*ProductionCatalog.Item(output).Stack;
            bool unlimited=goal==0 && first && s.Kind!=Kind.Woodcutter;
            string target=goal>0 ? goal.ToString() : unlimited ? "Until full" : "Auto · "+limit;
            SupplyIcon(x+3,y+99,60,output);
            Label(x+67,y+93,246,30,$"{output} · {stock} {where}",18,true,Cream,titleFont);
            if(!unlimited) ManagementGauge(x+71,y+125,238,(float)stock/(goal>0 ? goal : limit));
            string detail=s.Kind==Kind.Quarry ? $"{town.Carried(output)} carried" : $"{s.MadeToday} made today";
            Label(x+67,y+140,246,24,unlimited ? "Until full · "+detail : detail,15,true,Gold);
            // Step to either side of the displayed amount, including non-power-of-two defaults.
            int shown=goal>0 ? goal : unlimited ? s.MaxTarget+1 : limit;
            int lower=1;
            while(lower*2<shown) lower*=2;
            int higher=lower*2;
            if(higher==shown) higher*=2;
            SiteButton(MapCommand.StockTarget,x,y+220,48,"−",enabled:shown>1,arg:lower);
            Label(x+50,y+220,216,44,"Target · "+target,16,true);
            SiteButton(MapCommand.StockTarget,x+268,y+220,48,"+",enabled:shown<s.MaxTarget,arg:Min(s.MaxTarget,higher));
            SiteButton(MapCommand.StockTarget,x,y+271,155,"Auto target",enabled:goal>0,size:16);
            SiteButton(MapCommand.DoneOrders,x+161,y+271,155,"Done",true);
        }

        string DeliveryStatus(Site s)
        {
            if(s.Suspended) return s.Kind==Kind.Bakery || !s.Complete ? "Suspended" : null;
            if(!s.Complete)
            {
                if(site<=0 || s.Clearing || s.PersonalHome) return null;
                var incoming=town.ProjectIncoming(site);
                var left=new BuildingCost(s.Kind)-new BuildingCost(s.Planks,s.Stones)-incoming;
                if(incoming.Planks+incoming.Stone==0 && left.Planks+left.Stone==0) return null;
                string material=incoming.Planks>0 ? "1 plank" : "1 stone";
                string source=s.Status;
                if(incoming.Planks+incoming.Stone>0) source=material+" from stores";
                else if(town.ConstructionStop(site)==WorkshopStop.Blocked)
                {
                    bool timber=left.Planks>0;
                    source=town.Available(timber ? Good.Plank : Good.Stone)==0 ?
                        (timber ? "No planks in stores" : "No stone in stores") :
                        (timber ? "Timber reserve" : "Sawmill reserve");
                }
                string due=left.Planks>0 && left.Stone>0 ? left.ToString() :
                    left.Planks>0 ? left.Planks+(left.Planks==1 ? " plank" : " planks") :
                    left.Stone>0 ? left.Stone+" stone" : "";
                return source+"\n"+(due=="" ? "Last load on the way" : "To send · "+due);
            }
            if(s.Kind!=Kind.Bakery) return null;
            foreach(var w in town.Workers)
                if(w.SiteIndex==site && DeliveryLines(w) is { } trip)
                    return w.Name+(w.Task==Work.FetchFood ? " collecting flour" : " · 1 flour sack")+"\n"+trip.route;
            if(!town.WaitingForFlour(site)) return null;
            if(town.Available(Good.Flour)>0) return "Needs 1 flour sack\nWaiting for stores";
            var mill=town.UnclaimedFlour();
            return "Needs 1 flour sack\n"+(mill==null ? "Awaiting milling" : "Ready at "+SiteName(mill));
        }

        string OrderActivity(Site s)
        {
            var current=town.Workers.Find(w=>w.SiteIndex==site && w.Task is not (Work.Rest or Work.Sleeping or Work.Visit));
            var pickup=town.Workers.Find(w=>w.Task==Work.FetchFood && w.PickupX==s.X && w.PickupZ==s.Z);
            var staff=current ?? pickup ?? town.HutWorker(s) ?? town.HutWorker(s,true);
            string state=s.Suspended ? "Suspended" : current!=null ? current.Status :
                pickup!=null ? pickup.Status : s.ReadyCount>0 ? s.Status :
                town.TargetMet(s) ? "Target reached" : s.Status;
            return (staff?.Name ?? "Auto staff")+"\n"+state;
        }

        void CloseInspector()
        {
            if(workplacePage && SelectedSite!=null) SelectSite(site,false);
            else Deselect();
        }

        void BenchPanel()
        {
            float x=W/2-177,y=H-480;
            HudPanel(x-5,y,364,458,68);
            if(benchPart>=0)
            {
                string name=benchPart switch { 0=>"Copper ore",1=>"Copper ingot",2=>"Copper wire",_=>"Wooden gear" };
                string source=benchPart switch {
                    0=>$"Quarry · {town.Veins[0]} left in the first seam",
                    1=>"2 copper ore + 1 log make 1 ingot",
                    2=>"1 copper ingot makes 4 wire",
                    _=>"1 spare plank makes 1 gear"
                };
                Label(x+10,y+6,334,30,name,23,true,Gold);
                Label(x+10,y+35,334,27,$"In store · {world.SampleCount(benchPart)}",16);
                Picture(new Rect(x+31,y+72,292,292),world.BenchPicture(benchPart,292*scale>512));
                Label(x+5,y+365,344,32,source,17);
                SiteButton(MapCommand.InspectPart,x+5,y+406,62,"‹",size:24,arg:(benchPart+3)%4);
                SiteButton(MapCommand.InspectPart,x+73,y+406,208,"Back to bench",true,arg:-1);
                SiteButton(MapCommand.InspectPart,x+287,y+406,62,"›",size:24,arg:(benchPart+1)%4);
                return;
            }
            Label(x+10,y+6,334,30,"Hall bench",23,true,Gold);
            bool idle=town.Bench==HandBatch.None;
            Label(x+10,y+35,334,27,idle ? "Tap a batch to order" : town.BenchStatus,16);
            if(Dismiss(new Rect(x+300,y+6,48,44))) { editingOrders=false; return; }
            var muted=new Color32(184,204,217,255);
            var prior=alignment;
            for(int i=0;i<4;i++)
            {
                float top=y+71+i*82;
                bool active=!idle && (int)town.Bench==i;
                string item=i switch { 0=>"Copper ore",1=>"Smelt 1 ingot",2=>"Draw 4 wire",_=>"Carve 1 gear" };
                string detail=i switch { 0=>$"Quarry · {town.Veins[0]} left in seam",1=>"2 copper ore + 1 log",
                    2=>"1 copper ingot",_=>"1 spare plank" };
                if(i>0) Box(new Rect(x+12,top,330,1),Moss,0);
                if(active) Box(new Rect(x+3,top+9,3,64),Gold,0);
                Picture(new Rect(x+10,top+6,70,70),world.BenchPicture(i));
                alignment=TextAnchor.MiddleLeft;
                Label(x+93,top+13,186,29,item,20,true,i==0 || active ? Cream : idle ? Gold : muted);
                Label(x+93,top+42,186,24,detail,15,false,muted);
                alignment=TextAnchor.MiddleRight;
                Label(x+269,top+13,68,29,world.SampleCount(i).ToString(),19);
                Label(x+269,top+42,68,24,"in store",14,false,muted);
                SiteButton(i==0 ? MapCommand.InspectPart : MapCommand.HandOrder,x+5,top,344,
                    item,enabled:i==0 || idle,arg:i,benchRow:true);
            }
            alignment=prior;
            if(town.Bench!=HandBatch.None && town.BenchTicks==0)
                SiteButton(MapCommand.CancelHand,x+5,y+406,167,"Cancel order",size:16);
            else SiteButton(MapCommand.InspectPart,x+5,y+406,167,"Inspect parts",size:16);
            SiteButton(MapCommand.DoneOrders,x+179,y+406,168,"Done",true);
        }

        void MillFlow(Site mill,float x,float y)
        {
            int operatorIndex=town.Workers.FindIndex(w=>w.SiteIndex==site && w.Task==Work.Processing && w.Product==Good.Plank);
            float progress=(float)mill.FeedTicks/Town.FeedDuration;
            string state=mill.Suspended ? "Suspended" : mill.Feeder ? "Automatic feeder" :
                mill.ReadyCount>0 ? "Awaiting collection" : mill.Logs==0 ? "Waiting for logs" : "Ready to cut";
            if(operatorIndex>=0)
            {
                var worker=town.Workers[operatorIndex];
                int ticks=town.SawTicks(mill.X,mill.Z,mill.Facing);
                progress=1-Clamp01((float)worker.Timer/Max(1,ticks-ticks*town.WorkSaving(worker)/100));
                Portrait(operatorIndex,x+92,y+24,36);
                state=worker.Name;
            }
            ActionIcon(x+9,y+2,64,MarkArt.Logs);
            SupplyIcon(x+240,y+2,64,Good.Plank);
            Label(x,y+64,84,24,$"Logs {mill.Logs}/{town.MillCapacity}",15,true,Cream);
            Label(x+228,y+64,88,24,"Planks "+mill.ReadyCount,15,true,Cream);
            Label(x+86,y,144,26,operatorIndex>=0 ? "Cutting planks" : state,15,true,Gold);
            if(operatorIndex>=0) Label(x+130,y+26,98,32,state,16,true,Cream);
            else Label(x+86,y+23,144,34,"→",24,true,Gold);
            Outline(new Rect(x+92,y+64,132,13),Ink,Brass,7);
            Box(new Rect(x+94,y+66,128*progress,9),new Color32(66,196,175,255),5);
        }

        void Inspector()
        {
            if(atlas) { AdventureMap(); return; }
            if(motorPage && !Personal && SelectedSite!=null && Town.SupportsAdapter(SelectedSite.Kind)) { MotorPanel(SelectedSite); return; }
            if(site==0 && town.HallReady && editingOrders && !Personal) { BenchPanel(); return; }
            float x=W/2-158,y=H-286;
            if(!narrow && site>0 && town.Sites[site].Clearing) x=24;
            if(!narrow && site>0 && town.Sites[site].Complete &&
                (town.Sites[site].Kind is Kind.Farm or Kind.Woodcutter || Personal && town.Sites[site].Outdoor))
                x=24;
            if(!narrow && follow>=0 && !town.Workers[follow].Adventurer) x=24;
            int extra=editingField && SelectedSite?.Kind==Kind.Farm ? 125 :
                editingOrders && SelectedSite?.HasOrders==true ? 72 : 0;
            bool villager=follow>=0 && !town.Workers[follow].Adventurer && !Town.Travelling(town.Workers[follow]);
            if(follow>=0 && !town.Workers[follow].Adventurer && town.NeighboursOpen) extra=48;
            if(follow<0 && (builderPosition>0 || staffingWorkshop || staffingFarm || crewSlot>0 ||
                SelectedSite is { Complete:true, Suspended:false, Kind:Kind.Forager or Kind.Fishery })) extra+=RosterHeight;
            if(follow<0 && site>0 && builderPosition==0 && SelectedSite is { Complete:false, Clearing:false }) extra+=69;
            y-=extra;
            bool mill=follow<0 && SelectedSite is { Kind:Kind.Sawmill,Complete:true } && !editingOrders && builderPosition==0;
            bool report=WorkplaceOpen;
            bool recipe=report && SelectedSite.Kind is Kind.Bakery or Kind.Windmill;
            bool credit=report && SelectedSite.GreenShingles;
            int footer=(report ? 24 : 0)+(credit ? 48 : 0);
            y-=footer;
            float header=y-(mill ? 104 : 0)-(report ? 62 : 0)-(recipe ? 44 : 0);
            float height=260+extra+footer+y-header;
            HudPanel(x-10,header-5,336,height);
            Outline(new Rect(x-10,header-5,336,height),Color.clear,Brass,19,1.6f);
            Rule(x+1,header+89,314);
            if(Dismiss(new Rect(x+264,header+2,50,44))) { CloseInspector(); return; }

            var badge=new Rect(x+53,header+50,34,34);
            bool hasDoor=follow<0 && !Personal && SelectedSite?.Enterable==true;
            float textLeft=hasDoor ? badge.xMax+12 : x+87;
            float statusWidth=x+309-textLeft;

            void Heading(string name,string status,int size=22)
            {
                var old=alignment;
                alignment=TextAnchor.MiddleLeft;
                float titleWidth=x+263-textLeft;
                int fontSize=report && name.Length<=12 ? 24 : name.Length>15 ? Min(size,16) : size;
                if(hasDoor)
                {
                    float unit=Measure(name,20,500).x/20;
                    fontSize=Clamp(FloorToInt(titleWidth/Max(1,unit)),14,fontSize);
                }
                Label(textLeft,header+(report ? 2 : 7),titleWidth,35,name,fontSize,true,Cream,titleFont);
                if(report) Label(textLeft,header+35,statusWidth,51,status,Measure(status,16,statusWidth).y>45 ? 14 : 17,true,Cream,titleFont);
                else Label(textLeft,header+40,statusWidth-8,44,status,hasDoor && Measure(status,16,statusWidth-8).y>44 ? 14 : 16);
                alignment=old;

            }

            void Detail(Good good,string text,MarkArt fallback=MarkArt.Tools)
            {
                if(good==Good.None) ActionIcon(x+22,y+96,42,fallback);
                else SupplyIcon(x+22,y+96,42,good);
                Label(x+71,y+94,235,46,text,17,true);
            }

            if(follow>=0)
            {
                Worker worker=town.Workers[follow];
                if(villager) { VillagerCard(worker,x,y); return; }
                Portrait(follow,x+1,y+5,79);
                Heading(worker.Name+(worker.Adventurer?" · Hero":follow==town.Player?" · You":follow==town.Steward?" · Mayor":town.Profession(worker) is string job?" · "+job:town.IsHauler(worker)?" · Hauler":""),
                    town.Companion(worker) is Worker companion ? CompanyLine(worker,companion) :
                    worker.FishingSkill>0 ? $"{worker.Status} · Fishing {worker.FishingSkill}/3" : worker.Status);
                if(worker.Adventurer) Label(x,y+94,316,46,"Hero · Lodging at the trading post",16,true);
                else if(worker.Task==Work.CarrySheaf && worker.Produce.FieldRoot())
                    Label(x,y+94,316,46,$"{worker.Produce} to the farm gate\n{worker.Produce.Use()} · 1 mixed seed",16,true,Gold);
                else if(worker.Cargo==Good.None) Label(x,y+94,316,46,$"{town.Happiness(worker)}% happy · {town.Mood(worker)}\n"+
                    (worker.Warnings>0 ? $"Warnings {worker.Warnings}/{Town.WarningLimit}" :
                    town.Happiness(worker)<100 ? "Needs a bed and supper" :
                    town.ColdWork ? "Cold night · Work bonus paused" : $"{town.WorkSaving(worker)}% less village work time"),16,true);
                else Detail(worker.Cargo,"Carrying "+worker.Cargo.ToString().ToLowerInvariant());
                if(worker.Adventurer)
                {
                    SiteButton(MapCommand.Guide,x,y+150,316,"Guide Runa",true);
                }
                else
                {
                    // A mayor may also hold a hut appointment.
                    string trade=follow==town.Steward && town.Profession(worker) is string role ? role+" · " : "";
                    Label(x,y+147,316,24,trade+ToolName(worker),16,true,Gold);
                    Label(x,y+170,316,25,$"Build {worker.Practice[(int)Gear.Hammer]}/{Worker.Trained}  ·  Fell {worker.Practice[(int)Gear.Axe]}/{Worker.Trained}  ·  Mine {worker.Practice[(int)Gear.Pickaxe]}/{Worker.Trained}",15,true);
                }
                SiteButton(MapCommand.Atlas,x,y+200,316,"Adventure map");
                if(!worker.Adventurer && town.NeighboursOpen && Button(x,y+248,316,"Neighbour book",true,size:16))
                    OpenNeighbour(follow);
                return;
            }

            var s=town.Sites[site];
            if(builderPosition>0)
            {
                BuilderPanel(x,y);
                return;
            }
            string Household()
            {
                var people=new System.Collections.Generic.List<string>();
                foreach(var adult in town.Workers) if(town.HomeOf(adult)==s) people.Add(adult.Name);
                foreach(var child in town.Children) if(town.ChildHome(child)==s) people.Add(town.ChildName(child)+" (child)");
                if(people.Count==0) return $"{s.HomeBeds} spare beds";
                string Pair(int n) => people[n]+(people.Count>n+1 ? " and "+people[n+1] : "");
                if(people.Count>4) return Pair(0)+$"\n+ {people.Count-2} more";
                return Pair(0)+(people.Count>2 ? "\n"+Pair(2) : "");
            }

            bool illustrated=!report && ReportsWork(s) && (editingField || editingOrders || staffingWorkshop || staffingFarm);
            if(!report && !mill && !illustrated)
                Outline(new Rect(x-1,header+3,82,82),FjordInk,Brass,41,1.5f);
            if(illustrated)
            {
                Outline(new Rect(x-2,header+1,84,84),FjordInk,Brass,42,2);
                WorkplaceArt(s.Kind,x,header+3,80);
            }
            if(report) WorkplaceHeader(s,x,header);
            if(credit) Label(x,y+273,316,44,"Green shingles\n"+town.RoofCredit(s),16,true,Gold);
            if(mill)
            {
                if(!report)
                {
                    Outline(new Rect(x-3,header-12,86,86),FjordInk,Brass,43,2);
                    WorkshopPicture(s.Kind,new Rect(x+7,header-3,66,66),s);
                }
                MillFlow(s,x,y-4);
                if(!report) Rule(x+4,y+90,308);
            }
            else if(hasDoor)
            {
                if(!report && !illustrated) WorkshopPicture(s.Kind,new Rect(x+2,header+6,76,76),s);
                // Keep the native target larger than the visible brass badge.
                Outline(badge,FjordInk,Gold,17,1.5f);
                bool room=BuildingModel.HasInterior(s.Kind);
                ActionIcon(badge.x+4,badge.y+4,26,room ? MarkArt.Door : MarkArt.Tools);
                SiteButton(MapCommand.Inside,badge.center.x-22,header+44,44,room ? "Inside" : "Manage");
            }
            else if(!report && !illustrated) WorkshopPicture(s.Kind,new Rect(x+2,y+6,78,78),s);
            void WelcomeButton()
            {
                int gap=town.VisitorLoafGap;
                string title=town.VisitorWaiting ? "Meet "+town.VisitorName+" ›" :
                    town.Beds<=town.Villagers ? "Square · Add beds ›" :
                    gap>0 ? $"Dawn · {Loaves(gap)} short ›" : "Square · Ready for dawn ›";
                SiteButton(MapCommand.ReviewGuest,x,y+(Personal ? 150 : 95),316,title,true,size:16);
            }
            if(s.Kind==Kind.Sauna && s.Complete)
            {
                int seated=0;
                foreach(var guest in town.Workers)
                    if(town.SaunaSeat(guest,s)>=0) seated++;
                Heading(SiteName(s),s.Suspended ? "Closed" : $"{seated} of 2 seats in use",18);
                Label(x,y+94,316,44,town.SocialTime==0 ? "Social time is off" : "Neighbours visit during social time",16,true,Gold);
                if(town.NeighboursOpen && Button(x,y+150,316,"Free time",size:16)) { Open(Panel.FreeTime); return; }
                if(Personal)
                {
                    bool here=town.AtGate(s);
                    SiteButton(here ? MapCommand.Close : MapCommand.Walk,x,y+200,316,here ? "Close" : "Walk to deck",true);
                }
                else
                {
                    SiteButton(MapCommand.Suspend,x,y+200,155,s.Suspended ? "Resume" : "Suspend");
                    SiteButton(MapCommand.Remove,x+161,y+200,155,"Demolish");
                }
                return;
            }
            if(Personal && s.Outdoor && s.Complete && !workplacePage)
            {
                bool shed=s.Kind==Kind.Woodcutter;
                bool timber=shed || s.Kind==Kind.Sawmill;
                var pack=town.Workers[town.Controlled];
                Heading(RoomName(s),DeliveryStatus(s) ?? (shed ? $"Rack {s.Logs}/{Site.LogCapacity}" :
                    mill ? s.Status : timber ? $"Logs {s.Logs}/{town.MillCapacity}  ·  Planks ready {s.ReadyCount}" : s.Status));
                bool forge=s.Kind==Kind.Blacksmith;
                if(forge)
                {
                    Label(x,y+94,316,24,$"Input · {s.ForgeOre}/6 ore     Output · {(s.ForgeOutput?1:0)} iron",16,true,Gold);
                    Label(x,y+118,316,24,$"Pack · {pack.Ore} ore   ·   {pack.Bars} iron",15);
                }
                if(timber) Label(x,y+98,316,44,$"Pack · Logs {pack.Count(Good.Log)}  ·  Planks {pack.Count(Good.Plank)}",16);
                else if(s.Kind==Kind.Quarry) Label(x,y+98,316,44,"Pack → Pickaxe → Go to mine",16);
                if(!town.AtGate(s))
                    SiteButton(MapCommand.Walk,x,y+150,316,shed ? "Walk to rack" : timber ? "Walk to sawmill" : "Walk here",true);
                else if(forge)
                {
                    string input=s.Suspended ? "Suspended" : !town.ForgeRoom(s) ? "Input full" : pack.Ore<2 ? "Need 2 ore" : null;
                    string output=!s.ForgeOutput ? "No iron yet" : !pack.BarRoom ? "Pack full" : null;
                    SiteButton(MapCommand.LoadOre,x,y+150,155,input ?? "Add 2 ore",true,input==null,16);
                    SiteButton(MapCommand.TakeIron,x+161,y+150,155,output ?? "Take iron",true,output==null,16);
                }
                else if(timber)
                {
                    string block=shed ? town.LogPickupBlock(s) : town.PlankPickupBlock(s);
                    SiteButton(MapCommand.DeliverLog,x,y+150,155,shed ? "Stack log" : "Deliver log",true,town.CanDeliverLog(s),16);
                    SiteButton(shed ? MapCommand.TakeLog : MapCommand.TakePlank,x+161,y+150,155,
                        block ?? (shed ? "Take log" : "Take plank"),false,block==null,16);
                }
                else Label(x,y+150,316,44,"At the workplace",16,true,Gold);
                SiteButton(MapCommand.Workplace,x,y+200,155,"Workplace");
                SiteButton(MapCommand.Close,x+161,y+200,155,"Close");
                return;
            }
            if(Personal && s.Enterable && !workplacePage)
            {
                bool gate=town.AtDoor(s);
                bool timber=s.Kind==Kind.Warehouse;
                var resident=town.Workers[town.Controlled];
                string storage=$"Village logs · {town.Available(Good.Log)}";
                Heading(site==0 && town.OpeningDay>0 ? "Great Stave Hall" : RoomName(s),timber ? $"{storage} · Pack {resident.Count(Good.Log)}" : s.IsHome ? Household() : s.Kind==Kind.Hall ? "Village stores" : DeliveryStatus(s) ?? s.Status);
                SiteButton(gate ? MapCommand.Enter : MapCommand.Walk,x,y+98,316,
                    gate ? (BuildingModel.HasInterior(s.Kind) ? "Enter " : "Manage ")+RoomName(s) : "Walk to door",true);
                if(site==0 && town.VisitorWaiting) Label(x,y+150,316,44,town.VisitorName+" waits in the square",16);
                else if(s.GreenShingles) Label(x,y+150,316,44,"Green shingles\n"+town.RoofCredit(s),16,true,Gold);
                else if(gate && timber)
                    SiteButton(MapCommand.DeliverLog,x,y+150,316,"Deliver log",false,town.CanDeliverLog(s));
                else if(s.Kind==Kind.Tavern && s.Furnished && town.GuidingHero)
                    Label(x,y+150,316,44,"Hearth festival · Invite two",16,true,Gold);
                else Label(x,y+150,316,44,gate ? BuildingModel.HasInterior(s.Kind) ? "Walk inside or arrange furniture" : "Manage furniture and supplies" : "Approach from any side",16);
                bool workplace=s.Kind!=Kind.Hall && !s.IsHome;
                if(site==0 && town.OpeningDay>0 && town.BellDay==0 && town.GuidingHero)
                {
                    SiteButton(MapCommand.Bell,x,y+200,189,"Ring opening bell",true,gate,16);
                    SiteButton(MapCommand.Close,x+195,y+200,121,"Close");
                    return;
                }
                if(workplace) SiteButton(MapCommand.Workplace,x,y+200,155,"Workplace");
                SiteButton(MapCommand.Close,x+(workplace?161:0),y+200,workplace?155:316,"Close");
                return;
            }
            if(site==0)
            {
                Heading(town.OpeningDay>0 ? "Great Stave Hall" : town.HallReady ? "Village hall" : "Supply camp",
                    town.HallStage==0 ? town.Villagers+" villagers" : $"Hall project · {town.HallStage}/3 stages");
                if(!town.HallReady)
                {
                    if(s.Suspended)
                    {
                        SiteButton(MapCommand.FoundHall,x,y+95,316,"Build hall · 1 plank",true);
                    }
                    else
                    {
                        Label(x,y+95,160,44,$"{town.Crew(0)} working · {RoundToInt(100*s.Progress)}%",16);
                        CrewButton(0,x+161,y+95,155);
                        ManagementGauge(x+5,y+135,146,s.Progress);
                    }
                }
                else if(!town.SquareOpen)
                    Label(x,y+95,316,44,"Build → Village → Village square",16);
                else if(town.VisitorWaiting || town.Villagers<town.Capacity) WelcomeButton();
                else Detail(Good.None,"Village square",MarkArt.Bell);
                SiteButton(MapCommand.Goods,x,y+150,96,"Inventory",size:15);
                SiteButton(MapCommand.Bench,x+101,y+150,88,"Bench",town.Bench!=HandBatch.None,town.HallReady,size:16);
                SiteButton(MapCommand.Atlas,x+194,y+150,122,"Adventure map",true,size:14);
                SiteButton(MapCommand.Builders,x,y+200,152,"Builders",size:16);
                SiteButton(MapCommand.Daily,x+158,y+200,158,"Meals and homes",size:15);
                return;
            }

            if(editingOrders && s.HasOrders)
            {
                Heading(SiteName(s),OrderActivity(s),19);
                WorkshopOrders(s,x,y);
                return;
            }
            if(s.Complete && s.Kind is Kind.Forager or Kind.Fishery)
            {
                var assigned=town.HutWorker(s);
                Heading(SiteName(s),assigned==null ? s.Status : assigned.Name+" · "+s.Status,17);
                HutPanel(s,x,y);
                return;
            }
            string activity=s.Suspended?"Suspended":s.Status;
            if(s.Kind==Kind.Farm && s.Complete && !s.Suspended)
            {
                foreach(var worker in town.Workers)
                {
                    if(worker.SiteIndex!=site || worker.Task is not (Work.Till or Work.Sow or Work.TendField or Work.Harvest)) continue;
                    bool cutting=worker.Task==Work.Harvest;
                    var next=town.HutWorker(s,cutting);
                    if(next!=null && next!=worker) activity+="\nNext "+(cutting?"harvest":"farm trip")+" · "+next.Name;
                    break;
                }
            }
            bool woodland=s.Complete && s.Kind is Kind.Woodcutter or Kind.Forester;
            bool foodWorkshop=s.Complete && s.Kind is Kind.Windmill or Kind.Bakery;
            if(foodWorkshop && town.HutWorker(s) is Worker cook)
            {
                var current=town.Workers.Find(w=>w.SiteIndex==site && w.Task is Work.Out or Work.Processing);
                activity=current!=null && current!=cook ? current.Name+" finishing\nNext · "+cook.Name :
                    cook.Name+" · "+activity;
            }
            if((foodWorkshop || s.Kind==Kind.Farm) && !s.Suspended)
                foreach(var trip in town.Workers)
                {
                    if(trip.Task is not (Work.FetchFood or Work.DeliverFood)) continue;
                    if(trip.SiteIndex!=site && (trip.PickupX!=s.X || trip.PickupZ!=s.Z)) continue;
                    string leg=trip.Task==Work.FetchFood ? "collecting" : "carrying";
                    activity=$"{trip.Name} {leg}\n{trip.Product} to {town.Sites[trip.SiteIndex].Kind}";
                    break;
                }
            if(woodland && town.HutWorker(s) is Worker appointed && !activity.StartsWith(appointed.Name+" · "))
                activity=appointed.Name+" · "+activity;
            if(!Personal && s.Complete && s.Kind==Kind.Woodcutter)
            {
                var crew=town.Workers.FindAll(town.IsHauler);
                string names=crew.Count==0 ? "Manual hauling" : crew.Count<=2 ?
                    "Haul · "+string.Join(", ",crew.ConvertAll(w=>w.Name)) : $"Village haulers · {crew.Count}";
                activity+="\n"+names;
            }
            if(s.Kind==Kind.HaulingPost && s.Complete && !s.Suspended)
                activity=$"Logs · Hall {town.Available(Good.Log)} · In transit {town.Carried(Good.Log)}";
            if(s.HomeBeds>0)
            {
                string shelter=town.Sheltered(s.X,s.Z) ? "Sheltered" : "Exposed";
                activity=$"{s.Occupants}/{s.HomeBeds} beds · {shelter}\n";
                if(s.Furnished) activity+=town.Workers.FindAll(w=>w.Task==Work.Visit && w.SiteIndex==site &&
                    w.Timer>0 && town.HomeOf(w)==s).Count>=2 ? "Resting together · " : "Furnished · ";
                else activity+=town.HeatingTrial ? "Winter · " : "If heating · ";
                activity+=s.Occupants==0 ? "No fuel" : HeatShare(s.X,s.Z,s.Furnished);
            }
            if(s.Kind==Kind.School && s.Complete)
            {
                Heading(SiteName(s),s.Suspended?"Suspended":
                    $"Scholars {town.Scholars}/3 · {town.Attending} working",18);
                Label(x,y+94,316,44,$"{town.KnowledgePoints} Knowledge Points",17,true,Gold);
                SiteButton(MapCommand.Knowledge,x,y+150,316,"Book of Knowledge",true);
                SiteButton(MapCommand.Suspend,x,y+200,155,s.Suspended?"Resume":"Suspend");
                SiteButton(MapCommand.Remove,x+161,y+200,155,"Demolish");
                return;
            }
            if(s.Complete && (s.Kind==Kind.HaulingPost || s.Kind==Kind.Woodcutter) && crewSlot>0 && town.CrewSize>0)
            {
                crewSlot=Min(crewSlot,town.CrewSize);
                var next=town.HaulerAt(crewSlot);
                var carrier=town.TripCarrier(crewSlot);
                Heading($"Hauler {crewSlot} / {town.CrewSize}",carrier!=null && carrier!=next ?
                    carrier.Name+" finishing\nNext · "+(next?.Name ?? "Waiting") : next?.Status ?? "Waiting for crew",18);
                HaulStaffing(x,y,next);
                return;
            }
            if(editingField && s.Kind==Kind.Farm && s.Complete)
            {
                int wheat=0,barley=0,carrots=0,potatoes=0,turnips=0;
                foreach(var plot in s.Field)
                    switch(plot.Crop)
                    {
                        case Crop.Wheat: wheat++; break;
                        case Crop.Barley: barley++; break;
                        case Crop.Turnip: turnips++; break;
                        case Crop.Carrot: carrots++; break;
                        case Crop.Potato: potatoes++; break;
                    }
                Heading(s.Beds.Length==1 ? "Fields · 1 plot" : $"Fields · {s.Beds.Length} plots",$"Wheat {wheat} · Barley {barley}\n"+
                    $"Carrots {carrots} · Potatoes {potatoes}"+(town.FarmTurnips ? $" · Turnips {turnips}" : ""),town.FarmTurnips ? 15 : 19);
                FieldOrders(s,x,y);
                return;
            }
            if(s.DistrictKit && s.Kind==Kind.Sawmill && s.Suspended)
                activity=town.HydroRunning ? "Generating · +20 power" : "River generator idle";
            if(s.DistrictKit && town.DriveRunning(s)) activity="Electric drive · 2× speed";
            if(s.Kind==Kind.Blacksmith && town.FurnaceOperator(s) is Worker smith && smith.ForgeLesson)
                activity+="\n"+smith.Name+" · Sindre’s method";
            Heading(SiteName(s),
                DeliveryStatus(s) ?? (s.Phase=="" ? activity : s.Phase+"\n"+activity),s.Kind==Kind.School || s.Kind==Kind.Forester || s.Kind==Kind.HaulingPost?17:22);
            if(s.Kind==Kind.Farm && s.Complete && staffingFarm && !s.Suspended) { FieldStaffing(s,x,y); return; }
            if((woodland || foodWorkshop) && staffingWorkshop && !s.Suspended) { WorkshopStaffing(s,x,y); return; }
            if(s.Complete && s.Kind is Kind.Carpenter or Kind.HaulingPost or Kind.Tavern or Kind.Forester)
            {
                TradeControls(s,x,y);
                return;
            }

            if(s.Complete && Town.Furnace(s.Kind))
            {
                bool kiln=s.Kind==Kind.Kiln;
                string stock=kiln ? $"Logs {town.Available(Good.Log)} · Charcoal {town.Charcoal} · Resin {town.Resin}" :
                    $"Hall · Ore {town.Ore} · Charcoal {town.Charcoal} · Iron {town.Iron}";
                Label(x,y+94,316,22,stock,15,true,Gold);
                bool queued=s.ForgeQueue>0;
                string detail=kiln ? (town.Resin>0 ? "1 log + resin · 25% less burn time" : "1 log makes 2 charcoal") :
                    $"Input {s.ForgeOre}/6 · Output {(s.ForgeOutput?1:0)} · "+(queued ? $"{s.ForgeQueue} queued" : "2 ore + 1 charcoal");
                Label(x,y+117,316,26,detail,15);
                bool busy=town.Workers.Exists(w=>w.SiteIndex==site && w.Task==Work.Fire);
                bool cancel=s.BatchOrdered || queued;
                string button=cancel?(queued?"Cancel queue":"Cancel order"):busy?"Working":town.HasFuel(s)?
                    (kiln?"Fire kiln":"Smelt iron"):kiln?"Need 1 log":town.Charcoal<1?"Need charcoal":"Need 2 ore";
                int count=kiln ? 0 : town.QueueSize(s);
                bool multi=count>1 && !busy && !cancel && !s.Suspended && !s.ForgeOutput;
                SiteButton(MapCommand.Batch,x,y+150,multi?104:155,button,!cancel,!s.Suspended &&
                    (cancel || !busy && !s.ForgeOutput && town.HasFuel(s)),multi?15:16);
                if(multi) SiteButton(MapCommand.QueueIron,x+108,y+150,103,"Queue "+count,false,true,15,arg:count);
                SiteButton(MapCommand.Suspend,x+(multi?215:161),y+150,multi?101:155,s.Suspended?"Resume":"Suspend",s.Suspended,size:multi?14:16);
                if(!kiln && !Personal)
                {
                    SiteButton(MapCommand.Priority,x,y+200,107,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site,size:15);
                    SiteButton(MapCommand.Motor,x+111,y+200,108,s.Motor ? "Motor · Grid" : s.Adapter ? "Steam drive" : "Drives",s.Motor || s.Adapter,size:15);
                    SiteButton(MapCommand.Remove,x+223,y+200,93,"Demolish",size:15);
                    return;
                }
                SiteButton(MapCommand.Priority,x,y+200,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site);
                SiteButton(MapCommand.Remove,x+161,y+200,155,"Demolish");
                return;
            }
            if(s.Complete && s.Kind==Kind.Warehouse)
            {
                Label(x,y+94,316,46,$"Village · {town.PublicSlots} public slots",17,true,Gold);
                SiteButton(MapCommand.Goods,x,y+150,316,"Inventory",true);
                SiteButton(MapCommand.Remove,x,y+200,316,"Demolish");
                return;
            }
            if(s.Complete && s.IsHome)
            {
                Label(x,y+94,316,46,Household(),18,true,Gold);
                Label(x,y+150,316,44,$"{s.HomeBeds} beds · "+(s.Furnished ? "Table and seats" : "No table yet"),16);
                SiteButton(MapCommand.Daily,x,y+200,169,"Meals and homes",size:16);
                SiteButton(MapCommand.Remove,x+175,y+200,141,"Demolish");
                return;
            }
            bool forestry=s.Complete && s.Kind==Kind.Woodcutter;
            bool bakery=s.Complete && s.Kind==Kind.Bakery;
            bool farm=s.Complete && s.Kind==Kind.Farm;
            if(forestry)
            {
                Label(x,y+94,130,44,$"Logs {s.Logs}/{Site.LogCapacity}",17,true,Gold);
                HaulerControls(x+130,y+94,true);
            }
            else if(farm) FieldReport(s,x,y);
            else if(s.Complete && s.Kind==Kind.Quarry)
            {
                string detail=s.CopperOrder ? $"Copper · {town.Veins[0]} left" : QuarryYield(s.X,s.Z);
                if(town.RiverCraft==RegionalCraft.Stonecutters) detail="Half cut time\n"+detail;
                Label(x,y+94,164,46,detail,15,true,Gold);
                SiteButton(MapCommand.QuarryMode,x+168,y+95,148,s.CopperOrder ? "Cut stone" : "Mine copper",
                    false,true,16,s.CopperOrder ? 0 : 1);
            }
            else if(s.Complete && !s.Feeder && s.Kind==Kind.Sawmill && (town.MillGifts>0 || town.RiverCraft==RegionalCraft.Millwrights))
            {
                string detail=town.MillGifts>0 ? "Blessed loads left · "+town.MillGifts : "";
                if(town.RiverCraft==RegionalCraft.Millwrights)
                    detail=town.MillGifts>0 ? "Half sawing time\n"+detail : "Half sawing time";
                Detail(Good.Plank,detail);
            }
            else if(s.Complete)
            {
                if(foodWorkshop)
                {
                    Good input=bakery ? Good.Flour : Good.Grain;
                    Good output=bakery ? Good.Bread : Good.Flour;
                    var batch=ProductionCatalog.Batch(output);
                    int limit=town.FoodRackCapacity(s);
                    string bonus=bakery && s.NextBreadBonus ? "\nNext batch · +1 loaf" : "";
                    if(recipe)
                    {
                        SupplyIcon(x+29,y+45,68,input);
                        SupplyIcon(x+219,y+45,68,output);
                        Label(x+126,y+58,64,40,"→",32,true,Gold);
                        Label(x,y+105,126,32,$"{input} {s.Stores[(int)input]}/{batch.Amount}",17,true,Cream,titleFont);
                        Label(x+190,y+105,126,32,$"{output} {s.ReadyCount}/{limit}",17,true,Cream,titleFont);
                        Rule(x+3,y+141,310);
                        if(bonus!="") Label(x+103,y+97,110,40,"Next batch\n+1 loaf",14,true,Gold);
                    }
                    else Detail(output,$"{input} {s.Stores[(int)input]}/{batch.Amount}  ·  {output} {s.ReadyCount}/{limit}{bonus}");
                }
                else if(mill)
                {
                    if(report) { Rule(x+3,y+116,81); Rule(x+232,y+116,81); }
                    Label(x,y+94,316,44,s.Feeder ? "Automatic feed" : s.Motor ? "Motor drive" :
                        s.Adapter ? "Steam drive" : "Hand feed",17,true,Cream,report ? titleFont : lettering);
                }
                else Detail(s.Output,ProductionCatalog.Building(s.Kind).Job);
            }
            else if(s.Clearing)
            {
                Label(x,y+94,316,37,$"Clear the site · {s.Brush.Count} left",17,true,Gold);
                Box(new Rect(x+8,y+133,300,8),Ink,3);
                if(s.ClearingTicks>0)
                    Box(new Rect(x+9,y+134,298f*s.ClearingTicks/town.ClearingDuration(s),6),Gold,3);
            }
            else
            {
                int need=Town.StoneCost(s.Kind);
                ManagementIcon(ManagementArt.Construction,x+3,y+99,53);
                Label(x+62,y+94,246,28,$"Delivered · {RoundToInt(100*s.Progress)}% built",17,true,Gold,titleFont);
                SupplyIcon(x+70,y+122,38,Good.Plank);
                Label(x+110,y+122,67,38,$"{s.Planks} / {new BuildingCost(s.Kind).Planks}",17,true);
                if(need>0)
                {
                    SupplyIcon(x+190,y+122,38,Good.Stone);
                    Label(x+230,y+122,67,38,$"{s.Stones} / {need}",17,true);
                }
                ManagementGauge(x+6,y+165,304,s.Progress);
                int crew=town.Crew(site);
                if(crew==0) Label(x,y+183,316,32,"No builders assigned",17,true,Cream,titleFont);
                else
                {
                    Label(x,y+183,213,32,$"Builders assigned · {crew}",17,true,Cream,titleFont);
                    int slot=0;
                    for(int i=0;i<town.Workers.Count;i++)
                    {
                        var w=town.Workers[i];
                        if(w.SiteIndex==site && w.Task is Work.Out or Work.Processing)
                            Portrait(i,x+212+34*slot++,y+181,34);
                    }
                }
                y+=69;
            }
            if(!s.Complete)
            {
                SiteButton(MapCommand.BuildPriority,x,y+150,155,"Priority · "+BuildRanks[s.BuildPriority+2],s.BuildPriority>0,size:15);
            }
            else if(s.HasOrders)
                SiteButton(MapCommand.Orders,x,y+150,155,"Orders ›",report ? !s.Suspended : town.Priority==site || town.HaulPriority==site || s.StockTarget>0);
            else SiteButton(MapCommand.Priority,x,y+150,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site);
            SiteButton(MapCommand.Suspend,x+161,y+150,155,s.Suspended?"Resume":"Suspend",s.Suspended);
            if(!s.Complete)
            {
                CrewButton(site,x,y+200,96);
                SiteButton(MapCommand.Builders,x+101,y+200,97,"Builders",size:16);
                SiteButton(MapCommand.Remove,x+203,y+200,113,"Cancel build",size:15);
                return;
            }
            if(forestry) { ForestryButtons(s,x,y); return; }
            if(s.Kind==Kind.Quarry && !Personal)
            {
                SiteButton(MapCommand.Motor,x,y+200,155,"Steam adapter",s.Adapter,size:16);
                SiteButton(MapCommand.Remove,x+161,y+200,155,"Demolish");
                return;
            }
            if(s.Kind==Kind.Sawmill && !Personal)
            {
                SiteButton(MapCommand.Motor,x,y+200,122,s.Feeder ? "Feeder · Grid" : s.Motor ? "Motor · Grid" : s.Adapter ? "Steam drive" : "Drives",s.Motor || s.Adapter,size:16);
                SiteButton(MapCommand.Knowledge,x+126,y+200,98,"Knowledge",size:15);
                SiteButton(MapCommand.Remove,x+228,y+200,88,"Demolish",size:15);
                return;
            }
            if(foodWorkshop && Town.SupportsAdapter(s.Kind) && !Personal && !s.DistrictKit)
            {
                SiteButton(MapCommand.Motor,x,y+200,70,s.Adapter ? "Drive" : "Steam",s.Adapter,size:15);
                SiteButton(MapCommand.WorkshopStaff,x+74,y+200,64,"Staff",false,!s.Suspended,15);
                SiteButton(MapCommand.Knowledge,x+142,y+200,89,"Knowledge",size:14);
                SiteButton(MapCommand.Remove,x+235,y+200,81,"Demolish",size:14);
                return;
            }
            if(!foodWorkshop && !farm) SiteButton(MapCommand.Remove,x,y+200,316,"Demolish");
            if(farm)
            {
                SiteButton(MapCommand.FarmStaff,x,y+200,86,"Staff",false,!s.Suspended,16);
                SiteButton(MapCommand.Fields,x+92,y+200,108,"Fields",false,!s.Suspended,16);
            }
            if(foodWorkshop)
            {
                SiteButton(MapCommand.WorkshopStaff,x,y+200,80,"Staff",false,!s.Suspended,16);
                SiteButton(MapCommand.Knowledge,x+86,y+200,114,"Knowledge",size:15);
            }
            if(foodWorkshop || farm) SiteButton(MapCommand.Remove,x+206,y+200,110,"Demolish");
        }

        int builderPosition;
        static readonly string[] BuildRanks={"Very low","Low","Normal","High","Very high"};

        void OpenBuilders()
        {
            hutCandidate=null;
            builderPosition=1;
        }

        void BuilderPanel(float x,float y)
        {
            Label(x,y,248,32,"Village builders",21,true,Gold);
            Label(x,y+31,262,26,$"{town.ActiveBuilders} working · {town.FreeHammers} hammers free",15);
            var named=town.Builder(builderPosition);
            Label(x,y+58,316,32,named==null?"Automatic · best available":named.Name+" · "+named.Status,16,true);
            for(int i=1;i<=3;i++)
            {
                var member=town.Builder(i);
                bool enabled=i<=town.BuilderPositions;
                SiteButton(MapCommand.BuilderSlot,x+(i-1)*107,y+97,102,enabled ? member?.Name ?? $"Auto {i}" : "—",builderPosition==i,enabled,15,arg:i);
            }
            StaffPicker(x,y,"Choose builder");
            y+=RosterHeight;
            SiteButton(MapCommand.BuilderLimit,x,y+200,114,town.BuilderLimit==0?"Limit · Auto":"Limit · "+town.BuilderLimit,size:15);
            SiteButton(MapCommand.AutoBuilder,x+119,y+200,104,"Automatic",false,named!=null,15);
            SiteButton(MapCommand.DoneBuilder,x+228,y+200,88,"Done",size:16);
        }

        void CrewButton(int index,float x,float y,float width)
        {
            int count=town.Sites[index].CrewLimit;
            SiteButton(MapCommand.Crew,x,y,width,$"Crew {count}/3",size:16);
        }
    }
}
