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

        bool researchFromBuild;
        void OpenKnowledge()
        {
            researchFromBuild=panel==Panel.Construct;
            if(!meadow) meadow=Resources.Load<Texture2D>("Knowledge");
            if(!studyHills) studyHills=Resources.Load<Texture2D>("StudyHills");
            inspected=town.Topic;
            proposedCraft=town.RiverCraft==RegionalCraft.None ? RegionalCraft.Stonecutters : town.RiverCraft;
            Open(Panel.Knowledge);
        }

        static string StudyName(Study study) => ResearchCatalog.Name(study);

        string Benefit(Study topic) => topic switch {
            Study.Milling=>"Mill "+MillingRate+".",
            Study.Sawing=>SawingRate+" · Warehouse and Joinery",
            Study.Rivercraft when town.Learned(topic)=> "One craft at a time · Change after dawn",
            _=>ResearchCatalog.Benefit(topic)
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
            if(Button(x+12,y+430,width-24,"Back to research",size:16)) page=0;
        }

        void KnowledgeMap()
        {
            if(page==3) { CompareGoals(); return; }
            if(page!=0) { CraftComparison(); return; }
            float width=narrow ? Min(W-24,475) : Min(W-40,860);
            float height=narrow ? Min(H-24,738) : 500;
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            Emblem(x+6,y+3,40,11);
            Label(x+48,y,width-230,46,narrow ? "Research" : "Village research",22,true,Gold);
            if(Button(x+width-180,y+3,126,"Compare goals",size:15,h:40)) { page=3; return; }
            if(Button(x+width-48,y,46,"×",size:24)) { Back(); return; }
            y+=48;
            float w=narrow ? width : width-304, h=height-48-(narrow ? 196 : 0);
            ResearchTree(x,y,w,h);
            StudyDetails(narrow?x:x+w+8,narrow?y+h+6:y,narrow?w:296,narrow?190:h);
        }

        static readonly Study[] Topics=(Study[])System.Enum.GetValues(typeof(Study));

        static MarkArt StudyIcon(Study topic) => topic switch {
            Study.Sawing=>MarkArt.Logs, Study.Nursery=>MarkArt.Seed,
            Study.Joinery=>MarkArt.Home, Study.Hospitality=>MarkArt.Bell,
            Study.Milling=>MarkArt.Wheat, Study.Smoking=>MarkArt.Fish,
            Study.Rivercraft=>MarkArt.Bridge, Study.Handcarts=>MarkArt.Road,
            Study.BatchBaking=>MarkArt.Cook, Study.TimberFraming=>MarkArt.Axe,
            Study.Metalworking=>MarkArt.Anvil, _=>MarkArt.Work
        };

        void CompareGoals()
        {
            float width=Min(W-24,858),height=Min(H-24,narrow ? 732 : 620);
            float x=(W-width)/2,y=(H-height)/2;
            PanelSurface(new Rect(x,y,width,height));
            Label(x+10,y,width-62,46,"Compare goals",22,true,Gold);
            if(Button(x+width-48,y,46,"×",size:24)) { Back(); return; }
            Label(x+6,y+44,width-12,26,"Staffed time at 1× · Select a goal to view its path",15);
            int columns=narrow ? 2 : 3;
            float w=(width-8*(columns+1))/columns,h=(height-82)/Mathf.CeilToInt((float)Topics.Length/columns);
            for(int i=0;i<Topics.Length;i++)
            {
                var goal=Topics[i];
                var plan=town.PlanStudy(goal);
                var r=new Rect(x+8+i%columns*(w+8),y+72+i/columns*h,w,h-5);
                bool selected=goal==inspected;
                Outline(r,selected ? Moss : Pine,selected ? Gold : Line,10);
                string time=plan.Next==null ? "Learned" : plan.Seconds+"s";
                bool compact=r.height<82;
                float titleTop=compact ? 17 : 23;
                float benefitTop=compact ? 36 : 46;
                if(!narrow) ActionIcon(r.x+7,r.y+8,32,StudyIcon(goal));
                float pad=narrow ? 0 : 32;
                Label(r.x+pad,r.y+1,w-pad,titleTop,ResearchCatalog.Discipline(goal)+" · "+time,narrow?13:15,false,Gold);
                Label(r.x+pad,r.y+titleTop,w-pad,benefitTop-titleTop,StudyName(goal),narrow?16:18,true);
                Label(r.x+5,r.y+benefitTop,w-10,r.height-benefitTop-1,
                    plan.NeedsDiscovery ? "Needs a far bank find" : Benefit(goal),compact?13:narrow?14:16,false,Cream);
                if(ActionAt(r,StudyName(goal)))
                {
                    inspected=goal;
                    page=0;
                    return;
                }
            }
        }

        void ResearchTree(float x,float y,float width,float height)
        {
            Picture(new Rect(x,y,width,height),meadow,ScaleMode.ScaleAndCrop);
            Box(new Rect(x,y,width,height),new Color(.035f,.09f,.14f,.68f),8);
            float step=height/ResearchCatalog.Rows, half=width/2;
            Rect Node(Study study)
            {
                int column=ResearchCatalog.Column(study),row=ResearchCatalog.Row(study);
                float inset=0;
                for(Study? p=StudyRules.Prerequisite(study);p.HasValue;p=StudyRules.Prerequisite(p.Value)) inset+=10;
                return new Rect(x+column*half+inset+5,y+row*step+2,row==0 ? width-10 : half-inset-8,step-4);
            }
            bool OnPath(Study topic) => StudyRules.OnPath(inspected,topic);
            for(int pass=0;pass<2;pass++)
            foreach(var topic in Topics)
            {
                if(OnPath(topic)!=(pass==1) || StudyRules.Prerequisite(topic) is not Study parent) continue;
                var child=Node(topic);
                var from=Node(parent);
                var colour=OnPath(topic) ? Gold : Line;
                Box(new Rect(child.x-8,from.center.y,3,child.center.y-from.center.y+1),colour,1);
                Box(new Rect(child.x-8,child.center.y-1,9,3),colour,1);
            }
            foreach(var topic in Topics)
            {
                var r=Node(topic);
                bool selected=topic==inspected;
                bool learned=town.Learned(topic);
                string state=learned ? "Learned" : town.Scholar>=0 && topic==town.Topic ? town.ScholarPresent ? "Studying" : "On the way" :
                    town.QueuedStudy==(int)topic ? "Queued" : !town.CanStudy(topic) ? "Locked" :
                    town.StudyTicks(topic)>0 ? "Paused" : town.SchoolIndex<0 ? "Needs school" : "Unlocked";
                if(selected) Box(new Rect(r.x-2,r.y-2,r.width+4,r.height+4),Gold,10);
                Box(r,selected ? Moss : OnPath(topic) ? Pine : Ink,9);
                string name=StudyName(topic);
                var mark=StudyIcon(topic);
                float side=Min(46,Min(r.height-4,r.width*.26f));
                ActionIcon(r.x+3,r.center.y-side/2,side,mark);
                float left=r.x+side+5,span=r.width-side-8;
                string caption=ResearchCatalog.Caption(topic);
                float line=Min(22,r.height/2);
                Label(left,r.center.y-line,span,line,caption,narrow ? 14 : 17,true,selected || learned ? Gold : Cream);
                Label(left,r.center.y,span,line,state,narrow ? 13 : 14,false,learned ? Gold : Cream);
                if(ActionAt(r,name)) inspected=topic;
            }
            if(Button(x+half+6,y+height-step+2,half-10,"Compare crafts",size:15,h:step-4)) page=1;
        }

        void StudyDetails(float x,float y,float width,float height)
        {
            int scholar=town.Scholar;
            bool active=scholar>=0 && town.Topic==inspected;
            bool done=town.Learned(inspected);
            var plan=town.PlanStudy(inspected);
            var access=town.AccessToStudy(inspected);
            bool locked=access==Town.StudyAccess.Prerequisite || plan.NeedsDiscovery;
            Study required=plan.Next ?? inspected;
            int work=town.StudyTicks(inspected), cost=town.StudyCost(inspected);
            bool river=inspected==Study.Rivercraft;
            bool needNotes=plan.NeedsDiscovery;
            bool selected=river && proposedCraft==town.RiverCraft;
            string benefit=Benefit(inspected);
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
            bool ready=access==Town.StudyAccess.Ready || access==Town.StudyAccess.Worker;
            string status=access switch {
                Town.StudyAccess.Discovery=>town.Learned(Study.Handcarts) ? "Bring back a find from across the river" : "Needs Handcarts and far bank notes",
                Town.StudyAccess.Learned when river=>town.RiverCraft==RegionalCraft.None ? "Choose a craft for the village" : CraftName(town.RiverCraft)+" active",
                Town.StudyAccess.Learned=>"Learned",
                Town.StudyAccess.Prerequisite=>"Next · "+StudyName(required),
                Town.StudyAccess.Hall=>"Build the hall to begin",
                Town.StudyAccess.School=>"Needs a "+BuildingName(Kind.School),
                Town.StudyAccess.Suspended=>"School suspended",
                Town.StudyAccess.Construction=>"School under construction",
                Town.StudyAccess.Worker=>"No free villager",
                _=>scholar<0 ? "Needs one free villager" : town.Workers[scholar].Name+" · "+
                    (!town.ScholarPresent?"Walking to school":active?"At school":StudyName(town.Topic))
            };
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
                (paused?"Paused · ":"")+plan.Seconds+(locked?"s total study at 1×":"s of study left"),15);
            y+=height-(narrow?51:65);
            bool available=access!=Town.StudyAccess.Worker;
            Kind? reward=ResearchCatalog.Reward(inspected);
            string action;
            if(needNotes) action="Open adventure map";
            else if(river && done) action=selected?"Active · Back to village":town.CraftDay==town.Day?"Change at dawn":"Choose "+CraftName(proposedCraft);
            else if(done && inspected==Study.Metalworking) action="View both workshops";
            else if(done && inspected==Study.Smoking) action="View recipe";
            else if(done && inspected==Study.Handcarts && town.PostIndex>=0) action="View hauling post";
            else if(done) action=reward.HasValue ? "Build "+BuildingName(reward.Value).ToLowerInvariant() : "Back to village";
            else if(locked) action="View "+StudyName(required);
            else if(!town.HallReady) action="Found the village";
            else if(school<0) action="Build "+BuildingName(Kind.School)+" · 1 plank";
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
                buildGroup=AllProjects;
                buildOffset=Min(BuildLimit,System.Array.IndexOf(Projects,(Kind?)Kind.Kiln)/BuildColumns*(CardHeight+CardGap));
            }
            else if(done && inspected==Study.Smoking) OpenSmoking();
            else if(done && inspected==Study.Handcarts && town.PostIndex>=0) SelectSite(town.PostIndex,true);
            else if(done && reward.HasValue) PlaceMode(reward.Value);
            else if(done) Map();
            else if(locked) inspected=required;
            else if(!town.HallReady) Open(Panel.Construct);
            else if(school<0) PlaceMode(Kind.School);
            else if(!ready) SelectSite(school,true);
            else if(active) town.PauseStudy();
            else town.StartStudy(inspected);
        }
    }
}
