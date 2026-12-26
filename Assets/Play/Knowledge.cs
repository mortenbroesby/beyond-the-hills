using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D meadow,studyHills;
        static readonly Color MutedText=new Color32(205,209,211,255);
        void LockedPanel(Rect r,bool focus=false)
        {
            Outline(r,new Color32(42,49,50,255),focus ? Cream : Line);
        }
        static string SiteName(Site s) => $"{BuildingName(s.Kind)} #{s.Number}";
        static string BuildingName(Kind kind) => ProductionCatalog.Building(kind).Name;
        // Build study labels once. Both studies add one unit to the base yield.
        static readonly string MillingRate = StudyRate(Good.Flour);
        static readonly string SawingRate = StudyRate(Good.Plank);

        static string StudyRate(Good product, bool announcement=false)
        {
            var batch=ProductionCatalog.Batch(product);
            string input=product==Good.Flour ? "grain" : batch.Amount==1 ? "log" : "logs";
            if(batch.Amount>1) input=batch.Amount+" "+input;
            string output=product==Good.Flour ? "flour" : "planks";
            string count=announcement && batch.Yield==1 ? "Two" : (batch.Yield+1).ToString();
            return $"{count} {output} per {input}";
        }

        Study inspected;
        RegionalCraft proposedCraft;
        static string CraftName(RegionalCraft craft) => craft==RegionalCraft.Stonecutters ? "Stonecutters" : "Millwrights";

        Panel smokingOrigin;

        void OpenSmoking()
        {
            if(!town.Learned(Study.Smoking)) return;
            smokingOrigin=panel;
            Open(Panel.Smoking);
        }

        void SmokingPanel()
        {
            const float width=324,height=298;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            Label(x+40,y,width-80,48,"Fish smoking",23,true,Gold);
            if(Button(x+width-44,y,44,"×",size:24)) { Back(); return; }
            Rule(x+6,y+48,width-12);
            Label(x,y+56,width,32,"2 fish + 1 log make 3 portions",17,true);
            int logs=town.Available(Good.Log);
            Label(x,y+92,width,30,$"Hall stock · Fish {town.Fish} · Logs {logs}",16);
            Label(x,y+122,width,32,$"{town.SmokedFish} smoked portions stored",17,true,Gold);
            string tip=town.Fish<2 ? "Bring two fresh fish to the hall." :
                logs<1 ? "Deliver a log to the hall or buy one at the trading post." :
                "Smoked portions keep until a supper needs them.";
            Label(x+14,y+157,width-28,58,tip,16);
            if(Button(x+14,y+231,width-28,"Smoke one batch",true,town.CanSmoke))
                town.SmokeFish();
        }

        string RiverTip()
        {
            if(town.Learned(Study.Rivercraft)) return "Choose a craft for trade and hall plans";
            int seconds=SimulationClock.NormalSeconds(town.RemainingStudy(Study.Rivercraft));
            string step=town.RiverSource<0 ? "Far bank notes" :
                town.NextRiverStudy==Study.Practice ? "Practice" : StudyName(town.NextRiverStudy.Value);
            return $"{step} · {seconds}s total study left at 1×";
        }

        void RiverButton(float x,float y,float width)
        {
            bool scout=town.RiverSource<0;
            string title=scout ? town.Destination>=0 ? "View journey" : "Find river notes" :
                town.NextRiverStudy.HasValue ? "View study" : "Compare crafts";
            if(!Button(x,y,width,title,true,town.HallReady,16)) return;
            if(scout) { OpenRiverMap(); return; }
            OpenKnowledge();
            inspected=town.NextRiverStudy ?? Study.Rivercraft;
            if(town.Learned(Study.Rivercraft)) page=1;
        }

        void OpenRiverMap()
        {
            OpenAtlas();
            if(town.Destination<0) journey=Max(0,town.RiverDestination);
        }

        void OpenKnowledge()
        {
            if(!meadow) meadow=Resources.Load<Texture2D>("Knowledge");
            if(!studyHills) studyHills=Resources.Load<Texture2D>("StudyHills");
            inspected=town.Topic;
            proposedCraft=town.RiverCraft==RegionalCraft.None ? RegionalCraft.Stonecutters : town.RiverCraft;
            Open(Panel.Knowledge);
        }

        static string StudyName(Study study) => study switch
        {
            Study.Practice=>"Workshop practice",
            Study.Milling=>"Improved milling",
            Study.Sawing=>"Efficient sawing",
            Study.Smoking=>"Fish smoking",
            Study.Nursery=>"Forestry",
            Study.Joinery=>"Joinery",
            Study.Hospitality=>"Hospitality",
            Study.Rivercraft=>"River crafts",
            Study.Handcarts=>"Handcarts",
            _=>"Metalworking"
        };

        void CraftComparison()
        {
            bool yesterday=page==2;
            float width=Min(W-42,510),x=(W-width)/2,y=(H-480)/2;
            PanelSurface(new Rect(x,y,width,480));
            Label(x,y+3,width,38,"River crafts",23,true,Gold);
            float half=(width-30)/2;
            if(Button(x+12,y+46,half,"Today so far",!yesterday,size:16)) page=1;
            if(Button(x+18+half,y+46,half,"Yesterday",yesterday,town.History.Count>0,16)) page=2;

            void Trade(float top,RegionalCraft craft)
            {
                bool stone=craft==RegionalCraft.Stonecutters;
                var kind=stone ? Kind.Quarry : Kind.Sawmill;
                var record=town.CraftShift(craft,yesterday);
                Inset(new Rect(x+10,top,width-20,137),Walnut);
                WorkshopPicture(kind,new Rect(x+15,top+3,68,64));
                string name=CraftName(craft);
                if(Button(x+86,top+8,width-108,name+"  ›",size:17))
                {
                    proposedCraft=craft;
                    inspected=Study.Rivercraft;
                    page=0;
                }
                if(record.Observed==0)
                {
                    Label(x+14,top+69,width-28,28,"No recorded "+BuildingName(kind).ToLowerInvariant()+" time",16,true);
                    Label(x+14,top+99,width-28,26,stone ? "Halves new quarry cuts" : "Halves new sawmill cuts",15);
                    return;
                }
                string Percent(int ticks) => ticks>0 && 100L*ticks<record.Observed ?
                    "<1%" : (100L*ticks/record.Observed)+"%";
                string output=stone ? "quarry goods" : "planks";
                string count=record.Sites==1 ? "1 site" : record.Sites+" sites";
                Label(x+12,top+60,width-24,24,$"{count} · {record.Made} {output} made · {Percent(record.Cutting)} cutting",16,true,Gold);
                float span=width-52;
                Box(new Rect(x+26,top+89,span,7),Pine,3);
                float cut=span*record.Cutting/record.Observed;
                if(cut>0) Box(new Rect(x+26,top+89,cut,7),Gold,3);
                string other=record.OtherTicks==0 ? "Only cutting recorded" :
                    $"{ActivityName(record.Other)} · {Percent(record.OtherTicks)} of site time";
                Label(x+13,top+102,width-26,28,other,15);
            }
            Trade(y+100,RegionalCraft.Stonecutters);
            Trade(y+244,RegionalCraft.Millwrights);
            Label(x+8,y+386,width-16,40,"Current sites · Output before delivery\nOnly new cuts take half the time.",14);
            if(Button(x+12,y+430,width-24,"Back to trades",size:16)) page=0;
        }

        void KnowledgeMap()
        {
            if(page!=0) { CraftComparison(); return; }
            float width=narrow ? Min(W-52,450) : Min(W-60,824);
            float height=narrow ? Min(H-72,694) : 480;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            bool trades=(int)inspected>=(int)Study.Joinery;
            if(trades)
            {
                Label(x,y,width-209,46,narrow ? "Knowledge" : "Village knowledge",narrow ? 19 : 24,true,Cream);
                if(Button(x+width-209,y+1,160,"Compare crafts",size:16)) { page=1; return; }
            }
            else Label(x+44,y,width-88,46,"Village knowledge",24,true,Cream);
            if(Button(x+width-44,y,44,"×",size:24)) { Map(); return; }
            y+=48;
            float w=narrow ? width : width-304, h=height-48-(narrow ? 196 : 0);
            bool practical=(int)inspected>=(int)Study.Smoking;
            float tab=(w-8)/3;
            if(Button(x,y,tab,"Foundations",!practical,size:15) && practical) inspected=Study.Practice;
            if(Button(x+tab+4,y,tab,"Practical skills",practical && !trades,size:14) && (!practical || trades)) inspected=Study.Smoking;
            if(Button(x+2*tab+8,y,tab,"Trades",trades,size:16) && !trades) inspected=Study.Joinery;
            float top=y+48, area=h-48;
            Picture(new Rect(x,top,w,area),meadow,ScaleMode.ScaleAndCrop);
            if(practical) PracticalStudies(x,top,w,area);
            else Foundations(x,top,w,area);
            StudyDetails(narrow?x:x+w+8,narrow?y+h+6:y,narrow?w:296,narrow?190:h);
        }

        void PracticalStudies(float x,float y,float width,float height)
        {
            float row=height/4;
            void Entry(int index,Study study,Kind building,RegionalCraft craft=RegionalCraft.None)
            {
                float top=y+index*row, size=Min(104,Min(row-10,width*.29f));
                bool locked=!town.CanStudy(study);
                WorkshopPicture(building,new Rect(x+3,top+(row-size)/2,size,size),locked:locked);
                var card=new Rect(x+size+7,top+Max(5,(row-94)/2),width-size-14,Min(row-10,94));
                bool river=craft!=RegionalCraft.None;
                Inset(card,inspected==study && (!river || craft==proposedCraft) ? Moss : Walnut);
                string status=town.Learned(study)?"Learned":town.QueuedStudy==(int)study?"Next in queue":
                    town.Scholar>=0 && town.Topic==study?(town.ScholarPresent?"Studying":"Walking to school"):locked?"Needs "+StudyName(StudyRules.Prerequisite(study).Value):
                    SimulationClock.NormalSeconds(town.StudyCost(study)-town.StudyTicks(study))+" s of study left";
                string name=StudyName(study);
                if(river)
                {
                    name=CraftName(craft);
                    if(town.RiverCraft==craft) name+=" · Active";
                    status=craft==RegionalCraft.Stonecutters ? "Half the quarry cutting time" : "Half the sawing time";
                }
                Label(card.x,card.center.y-29,card.width,30,name,18,true,Gold);
                Label(card.x,card.center.y+1,card.width,29,status,14,true);
                if(ActionAt(new Rect(x,top,width,row),name))
                {
                    inspected=study;
                    if(river) proposedCraft=craft;
                }
            }
            if((int)inspected>=(int)Study.Joinery)
            {
                Entry(0,Study.Joinery,Kind.Carpenter);
                Entry(1,Study.Hospitality,Kind.Tavern);
                Entry(2,Study.Rivercraft,Kind.Quarry,RegionalCraft.Stonecutters);
                Entry(3,Study.Rivercraft,Kind.Sawmill,RegionalCraft.Millwrights);
                return;
            }
            Entry(0,Study.Smoking,Kind.Fishery);
            Entry(1,Study.Nursery,Kind.Forester);
            Entry(2,Study.Handcarts,Kind.HaulingPost);
            Entry(3,Study.Metalworking,Kind.Blacksmith);
        }

        void Foundations(float x,float y,float w,float h)
        {
            float fork=y+h*.52f;
            void Path(Rect r)
            {
                Box(r,Ink,2);
                Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),town.Learned(Study.Practice)?Gold:Cream,2);
            }
            Path(new Rect(x+w*.5f-3,y+h*.34f,6,h*.18f+3));
            Path(new Rect(x+w*.255f-3,fork-3,w*.49f+6,6));
            Path(new Rect(x+w*.255f-3,fork-2,6,h*.20f));
            Path(new Rect(x+w*.745f-3,fork-2,6,h*.20f));

            void Node(Study study,Kind building,float center,float bottom)
            {
                bool root=study==Study.Practice, chosen=inspected==study;
                float size=Min(128,h*.36f-16), span=root?166:Min(158,w*.47f);
                var plaque=new Rect(center-span/2,bottom-32,span,32);
                bool locked=!root && !town.Learned(Study.Practice);
                WorkshopPicture(building,new Rect(center-size/2,plaque.y-size+6,size,size),locked:locked);
                if(locked) LockedPanel(plaque,chosen);
                else Inset(plaque,chosen?Pine:Cream);
                Label(plaque.x,plaque.y,span,30,StudyName(study),15,true,locked?Color.white:chosen?Cream:Ink);
                bool done=town.Learned(study);
                bool active=town.Scholar>=0 && town.Topic==study;
                bool queued=town.QueuedStudy==(int)study;
                if(done || active || locked || queued)
                {
                    float top=plaque.y-27;
                    var badge=new Rect(center+9,top,64,26);
                    if(locked && !queued) LockedPanel(badge);
                    else Inset(badge,done?Moss:Gold);
                    Label(center+9,top,64,24,queued?"Next":done?"Learned":active?(town.ScholarPresent?"Studying":"Walking"):"Locked",13,true,active || queued?Ink:Cream);
                }
                if(ActionAt(new Rect(plaque.x,plaque.y-size+6,span,size+26)))
                    inspected=study;
            }
            Node(Study.Practice,Kind.School,x+w*.5f,y+h*.46f);
            Node(Study.Milling,Kind.Windmill,x+w*.255f,y+h*.94f);
            Node(Study.Sawing,Kind.Sawmill,x+w*.745f,y+h*.94f);
        }

        void StudyDetails(float x,float y,float width,float height)
        {
            int scholar=town.Scholar;
            bool active=scholar>=0 && town.Topic==inspected;
            bool done=town.Learned(inspected);
            bool locked=!town.CanStudy(inspected);
            Study required=StudyRules.Prerequisite(inspected) ?? Study.Practice;
            int work=town.StudyTicks(inspected), cost=town.StudyCost(inspected);
            bool river=inspected==Study.Rivercraft;
            bool needNotes=river && town.RiverSource<0;
            bool selected=river && proposedCraft==town.RiverCraft;
            string benefit=inspected switch {
                Study.Rivercraft=>done ? "One craft at a time · Change after dawn" : "One study opens both · Choose one",
                Study.Practice=>"Opens fishing huts and four studies.",
                Study.Milling=>"Mill "+MillingRate+".",
                Study.Sawing=>SawingRate+" · Warehouse and Joinery",
                Study.Smoking=>"2 fish + 1 log make 3 supper portions.",
                Study.Nursery=>"Lodge groves and 6 woodcutter firs.",
                Study.Joinery=>"Furnish homes and taverns.",
                Study.Hospitality=>"Host neighbours over a spare loaf.",
                Study.Handcarts=>"Hauling post and two-log carts.",
                _=>"Unlocks charcoal kiln and blacksmith."
            };
            // The chapter illustration is independent of the action textures.
            // Leave room for two lines of explanation on wide layouts.
            Box(new Rect(x,y,width,height),new Color32(87,111,135,255),5);
            Box(new Rect(x+1,y+1,width-2,height-2),new Color32(30,44,63,255),4);
            float mid=x+width/2;
            if(!narrow)
            {
                Picture(new Rect(x+2,y+2,width-4,146),studyHills);
                if(scholar>=0) Portrait(scholar,mid-62,y+20,124);
                else WorkshopPicture(Kind.School,new Rect(mid-62,y+19,124,124));
                Rule(x+14,y+144,width-28);
            }
            Label(x+6,y+(narrow?4:154),width-12,30,StudyName(inspected),narrow?21:23,true,Gold);
            Label(x+8,y+(narrow?32:187),width-16,narrow?28:46,benefit,narrow?15:17);
            int school=town.SchoolIndex;
            Site house=school<0 ? null : town.Sites[school];
            bool ready=house!=null && house.Complete && !house.Suspended;
            string status=needNotes?(town.Learned(Study.Handcarts) ? "Bring back a find from across the river" :
                "Needs Handcarts and far bank notes"):
                river && done ? (town.RiverCraft==RegionalCraft.None ? "Choose a craft for the village" : CraftName(town.RiverCraft)+" active") :
                done?"Learned":locked?"Learn "+StudyName(required)+" first":
                !town.HallReady?"Build the hall to begin":house==null?"Needs a "+BuildingName(Kind.School):
                house.Suspended?"School suspended":!house.Complete?"School under construction":
                scholar<0?"Needs one free villager":town.Workers[scholar].Name+" · "+
                (!town.ScholarPresent?"Walking to school":active?"At school":StudyName(town.Topic));
            bool showFace=narrow && scholar>=0 && !done && !locked;
            float statusY=y+(narrow?60:244);
            if(showFace) Portrait(scholar,x+12,statusY,36);
            Label(x+(showFace?46:10),statusY,width-(showFace?56:20),36,status,16,true,Cream);
            float bar=y+(narrow?100:294),span=width-36;
            Box(new Rect(x+16,bar-2,span+4,12),new Color32(13,23,37,255),5);
            if(work>0)
            {
                float filled=Max(2,span*work/cost);
                Box(new Rect(x+18,bar,filled,8),new Color32(227,139,37,255),4);
                Box(new Rect(x+18,bar,filled,3),Gold,2);
            }
            Label(x,bar+10,width,22,done && river ? "New batches only · Walks unchanged" : done?"Study complete":
                (paused?"Time paused · ":"")+SimulationClock.NormalSeconds(cost-work)+" s of study left",15);
            y+=height-(narrow?51:65);
            bool available=scholar>=0 || town.Workers.Exists(worker=>worker.Task==Work.Idle && !worker.Adventurer);
            Kind? reward=inspected switch {
                Study.Practice=>Kind.Fishery,
                Study.Sawing=>Kind.Warehouse,
                Study.Nursery=>Kind.Forester,
                Study.Handcarts=>Kind.HaulingPost,
                Study.Joinery=>Kind.Carpenter,
                Study.Hospitality=>Kind.Tavern,
                _=>(Kind?)null
            };
            string action;
            if(needNotes) action="Open adventure map";
            else if(river && done) action=selected?"Active · Back to village":town.CraftDay==town.Day?"Change at dawn":"Choose "+CraftName(proposedCraft);
            else if(done && inspected==Study.Metalworking) action="View both workshops";
            else if(done && inspected==Study.Smoking) action="View recipe";
            else if(done && inspected==Study.Handcarts && town.PostIndex>=0) action="View hauling post";
            else if(done) action=reward.HasValue ? "Build "+BuildingName(reward.Value).ToLowerInvariant() : "Back to village";
            else if(locked) action="View "+StudyName(required);
            else if(!town.HallReady) action="Found the village";
            else if(house==null) action="Build "+BuildingName(Kind.School)+" · 1 plank";
            else if(!ready) action="View school";
            else if(active) action="Pause and release";
            else if(scholar>=0) action="Switch study";
            else if(!available) action="Waiting for a villager";
            else action=work>0?"Resume study":"Assign a villager";
            bool offer=town.CanQueue(inspected);
            if(offer)
            {
                bool queued=town.QueuedStudy==(int)inspected;
                float actionWidth=(width-30)/2;
                if(Button(x+18+actionWidth,y,actionWidth,queued?"Clear next":town.QueuedStudy<0?"Study next":"Replace next",queued,size:15))
                {
                    if(queued) town.QueuedStudy=-1;
                    else town.QueueStudy(inspected);
                    return;
                }
                if(locked) action="View prerequisite";
                if(!Button(x+12,y,actionWidth,action,true,size:15)) return;
            }
            else if(!Button(x+12,y,width-24,action,!active,river && done ? selected || town.CraftDay!=town.Day : done || locked || !ready || available,17)) return;
            if(needNotes) OpenRiverMap();
            else if(river && done)
            {
                if(selected) Map();
                else town.AdoptCraft(proposedCraft);
            }
            else if(done && inspected==Study.Metalworking)
            {
                Open(Panel.Construct);
                buildOffset=Min(BuildLimit,System.Array.IndexOf(Projects,(Kind?)Kind.Kiln)/BuildColumns*(CardHeight+CardGap));
            }
            else if(done && inspected==Study.Smoking) OpenSmoking();
            else if(done && inspected==Study.Handcarts && town.PostIndex>=0) SelectSite(town.PostIndex,true);
            else if(done && reward.HasValue) PlaceMode(reward.Value);
            else if(done) Map();
            else if(locked) inspected=required;
            else if(!town.HallReady) Open(Panel.Construct);
            else if(house==null) PlaceMode(Kind.School);
            else if(!ready) SelectSite(school,true);
            else if(active) town.PauseStudy();
            else town.StartStudy(inspected);
        }
    }
}
