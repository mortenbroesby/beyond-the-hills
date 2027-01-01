using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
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
            if(Dismiss(new Rect(x+width-44,y,44,44),"×")) { Back(); return; }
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
            return town.RiverSource<0 ? "Needs far bank notes" :
                $"River crafts · {town.StudyCost(Study.Rivercraft)} points · {town.KnowledgePoints} saved";
        }

        void RiverButton(float x,float y,float width)
        {
            bool scout=town.RiverSource<0;
            string title=scout ? town.Destination>=0 ? "View journey" : "Find river notes" :
                !town.Learned(Study.Rivercraft) ? "View study" : "Compare crafts";
            if(!Button(x,y,width,title,true,town.HallReady,16)) return;
            if(scout) { OpenRiverMap(); return; }
            OpenKnowledge();
            inspected=Study.Rivercraft;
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
            inspected=Study.Practice;
            studyOffset=0;
            shownStudy=null;
            proposedCraft=town.RiverCraft==RegionalCraft.None ? RegionalCraft.Stonecutters : town.RiverCraft;
            Open(Panel.Knowledge);
        }

        static string StudyName(Study study) => ResearchCatalog.Name(study);

        string Benefit(Study topic) => topic switch {
            Study.Milling=>"Mill "+MillingRate+".",
            Study.Sawing=>SawingRate+" · Unlocks the warehouse",
            Study.Rivercraft when town.Learned(topic)=> proposedCraft==RegionalCraft.Stonecutters ?
                "Stonecutters halve new quarry cutting time." : "Millwrights halve new sawmill cutting time.",
            _=>ResearchCatalog.Benefit(topic)
        };

        void CraftComparison()
        {
            bool yesterday=page==2;
            float width=Min(W-42,510),x=(W-width)/2,y=(H-480)/2;
            PanelSurface(new Rect(x,y,width,480));
            BookHeading(new Rect(x+8,y+4,width-16,38),BookScene.Study,"River crafts");
            float half=(width-30)/2;
            if(Button(x+12,y+46,half,"Today so far",!yesterday,size:16)) page=1;
            if(Button(x+18+half,y+46,half,"Yesterday",yesterday,town.History.Count>0,16)) page=2;

            void Trade(float top,RegionalCraft craft)
            {
                bool stone=craft==RegionalCraft.Stonecutters;
                var kind=stone ? Kind.Quarry : Kind.Sawmill;
                var record=town.CraftShift(craft,yesterday);
                Inset(new Rect(x+10,top,width-20,137),Walnut);
                ActionIcon(x+17,top+3,64,stone ? MarkArt.Boulder : MarkArt.Logs);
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

        static readonly Study[] Topics=(Study[])System.Enum.GetValues(typeof(Study));

        static MarkArt StudyIcon(Study topic) => topic switch {
            Study.Sawing=>MarkArt.Logs, Study.Nursery=>MarkArt.Sapling,
            Study.Joinery=>MarkArt.Tools, Study.Hospitality or Study.Sauna=>MarkArt.Bell,
            Study.Milling=>MarkArt.Wheat, Study.Smoking=>MarkArt.Fish,
            Study.Rivercraft=>MarkArt.Bridge, Study.Handcarts=>MarkArt.Handcart,
            Study.BatchBaking=>MarkArt.Bread, Study.TimberFraming=>MarkArt.Axe,
            Study.Metalworking=>MarkArt.Anvil, _=>MarkArt.Hammer
        };

        void KnowledgeMap()
        {
            if(page!=0) { CraftComparison(); return; }
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            float width=Min(W-16,narrow?470:838),height=Min(H-16,narrow?622:475);
            float x=(W-width)/2,y=(H-height)/2;
            Outline(new Rect(x,y,width,height),Binding,JournalBrass,20,2);
            BookHeading(new Rect(x+8,y+7,width-16,56),BookScene.Study,"Book of Knowledge",
                $"{town.KnowledgePoints} Knowledge Points");
            if(Dismiss(new Rect(x+width-52,y+11,44,44),"×")) { Back(); return; }

            float left=x+11,top=y+67,span=width-22;
            int school=town.SchoolIndex;
            bool ready=school>=0 && town.Sites[school].Complete && !town.Sites[school].Suspended;
            int staff=town.Scholars;
            if(ready)
            {
                bool free=town.AvailableScholar>=0;
                string info=$"Scholars {staff}/3 · {town.Attending} working";
                if(town.Planning) info+=town.ManualLearning?" · Manual":" · Mayor";
                Label(left,top,span,24,info,15,true,Cream);
                float unit=(span-8)/(town.Planning?3:2);
                if(MailButton(left,top+26,unit,"− Release",enabled:staff>0,size:15))
                { town.PauseStudy(); Save(); return; }
                if(MailButton(left+unit+4,top+26,unit,staff<3 && !free?"No one free":"+ Scholar",true,staff<3 && free,15))
                { if(town.AssignScholar()) Save(); return; }
                if(town.Planning && MailButton(left+2*unit+8,top+26,unit,town.ManualLearning?"Let mayor":"Take over",size:15))
                { town.ManualLearning=!town.ManualLearning; Save(); return; }
            }
            else
            {
                string task=!town.HallReady?"Found the village":school<0?"Build House of Learning · 1 plank":
                    town.Sites[school].Suspended?"View suspended school":"View school under construction";
                Label(left,top,span,24,"Staff the school to earn Knowledge Points",15);
                if(MailButton(left,top+26,span,task,size:16))
                {
                    if(!town.HallReady) Open(Panel.Construct);
                    else if(school<0) PlaceMode(Kind.School);
                    else SelectSite(school,true);
                    return;
                }
            }
            top+=78;
            float body=y+height-top-10;
            float listWidth=narrow ? span : span*.55f;
            float listHeight=narrow ? body-147 : body;
            StudyList(new Rect(left,top,listWidth,listHeight));
            var detail=narrow ? new Rect(left,top+listHeight+4,span,143) :
                new Rect(left+listWidth+9,top,span-listWidth-9,body-3);
            KnowledgeEntry(detail);
        }

        const float StudyRow=64;
        float studyOffset;
        Study? shownStudy;

        Rect StudyCard(int index,float width)
        {
            float cell=(width-18)/2;
            return new Rect(index%2*cell,index/2*StudyRow-Round(studyOffset),cell-5,StudyRow-4);
        }

        void RevealStudy(int index)
        {
            float top=index/2*StudyRow;
            studyOffset=Clamp(studyOffset,top+StudyRow-listArea.height,top);
            studyOffset=Clamp(studyOffset,0,listLimit);
        }

        void StudyList(Rect area)
        {
            float limit=Max(0,(Topics.Length+1)/2*StudyRow-area.height);
            BeginList(area,limit);
            if(shownStudy!=inspected)
            {
                RevealStudy(System.Array.IndexOf(Topics,inspected));
                shownStudy=inspected;
            }
            studyOffset=Clamp(studyOffset,0,limit);
            for(int i=0;i<Topics.Length;i++)
            {
                var r=StudyCard(i,area.width);
                var item=Topics[i];
                // A fixed key keeps focus when the card scrolls. Only its focus ring moves.
                if(ActionAt(area,StudyName(item))) inspected=item;
                var button=hitLayer[actionIndex-1];
                if(button.userData==null)
                {
                    button.userData=i;
                    button.pickingMode=PickingMode.Ignore;
                    button.RegisterCallback<FocusEvent>(e=>RevealStudy((int)((VisualElement)e.currentTarget).userData));
                }
                float top=Clamp(r.y,0,area.height);
                float height=Min(area.height,r.yMax)-top;
                PositionAt(button,new Rect(area.x+r.x,area.y+top,r.width,Max(1,height)));
                button.style.opacity=height>0 ? 1 : 0;
                if(height<=0) continue;
                bool selected=inspected==item,known=town.Learned(item);
                Outline(r,selected?Vellum:Ink,selected?JournalBrass:Line,9,selected?2:1);
                ActionIcon(r.x+4,r.center.y-19,38,StudyIcon(item));
                float a=r.x+43,w=r.width-46;
                Label(a,r.center.y-20,w,21,ResearchCatalog.Caption(item),16,true,selected?Pen:Cream);
                Label(a,r.center.y,w,19,known?"Learned":town.StudyCost(item)+" points",14,false,selected?Sepia:known?Gold:MutedText);
            }
            EndList();
            ScrollBar(area,limit,studyOffset);
        }

        void StudyInput(ListGesture gesture)
        {
            if(!ScrollInput(listArea,listLimit,ref studyOffset,gesture)) return;
            for(int i=0;i<Topics.Length;i++)
            {
                var r=StudyCard(i,listArea.width);
                if(!r.Contains(gesture.mousePosition-listArea.position) || !r.Contains(scrollStart-listArea.position)) continue;
                inspected=Topics[i];
                return;
            }
        }

        void KnowledgeEntry(Rect r)
        {
            JournalPaper(r);
            bool done=town.Learned(inspected),river=inspected==Study.Rivercraft;
            bool notes=river && town.RiverSource<0;
            Kind? reward=ResearchCatalog.Reward(inspected);
            Kind? missing=town.MissingWorkshop(inspected);
            float x=r.x+12,w=r.width-24,y=r.yMax-56;
            int cost=town.StudyCost(inspected),gap=cost-town.KnowledgePoints;
            float side=narrow ? 56 : 110;
            var preview=narrow ? new Rect(x,r.y+8,side,side) : new Rect(r.center.x-side/2,r.y+10,side,side);
            if(reward is Kind building) WorkshopPicture(building,preview);
            else ActionIcon(preview.x,preview.y,side,StudyIcon(inspected));
            float heading=narrow?r.y+6:r.y+126, inset=narrow ? side+4 : 0;
            Label(x+inset,heading,w-inset,26,StudyName(inspected),20,true,Pen);
            Label(x+inset,heading+26,w-inset,narrow?34:49,Benefit(inspected),15,false,Pen);
            string status=done ? !river ? "Learned" : town.RiverCraft==RegionalCraft.None ?
                "Choose a craft for the village" : "Active · "+CraftName(town.RiverCraft) :
                notes ? "Bring back far bank notes" : missing.HasValue ? "Requires a completed "+BuildingName(missing.Value).ToLowerInvariant() :
                gap>0 ? $"Need {gap} more points" : $"After unlock · {town.KnowledgePoints-cost} points";
            Label(x,y-26,w,24,status,15,true,Sepia);
            if(river)
            {
                float half=(w-6)/2;
                if(MailButton(x,y,half,"Compare crafts",size:15)) { page=1; return; }
                x+=half+6;
                w=half;
            }
            bool selected=river && proposedCraft==town.RiverCraft;
            string action=notes ? "Open adventure map" :
                done ? inspected switch {
                    Study.Rivercraft=>selected?"Active · Back to village":town.CraftDay==town.Day?"Change at dawn":"Choose "+CraftName(proposedCraft),
                    Study.Metalworking=>"View both workshops",
                    Study.Smoking=>"View recipe",
                    Study.Handcarts when town.PostIndex>=0=>"View hauling post",
                    _=>reward.HasValue ? "Build "+BuildingName(reward.Value).ToLowerInvariant() : "Back to village"
                } : missing is Kind shop ? !town.Unlocked(shop) ? "View "+StudyName(Town.RequiredStudy(shop).Value) :
                    town.Sites.Exists(s=>s.Kind==shop)?"View construction":"Build "+BuildingName(shop).ToLowerInvariant() :
                "Unlock · "+cost+" points";
            bool enabled=done ? !river || selected || town.CraftDay!=town.Day :
                town.HallReady && (notes || missing.HasValue || gap<=0);
            if(!MailButton(x,y,w,action,enabled,enabled,river?14:16)) return;
            if(notes) OpenRiverMap();
            else if(done && river)
            {
                if(selected) Map();
                else if(town.AdoptCraft(proposedCraft)) Save();
            }
            else if(done && inspected==Study.Metalworking)
            {
                Open(Panel.Construct);
                BrowsePlans(AllProjects);
                buildOffset=PlanOffset(System.Array.IndexOf(Projects,(Kind?)Kind.Kiln));
            }
            else if(done && inspected==Study.Smoking) OpenSmoking();
            else if(done && inspected==Study.Handcarts && town.PostIndex>=0) SelectSite(town.PostIndex,true);
            else if(done && reward.HasValue) PlaceMode(reward.Value);
            else if(done) Map();
            else if(missing is Kind required)
            {
                int siteIndex=town.Sites.FindIndex(s=>s.Kind==required);
                if(!town.Unlocked(required)) inspected=Town.RequiredStudy(required).Value;
                else if(siteIndex>=0) SelectSite(siteIndex,true);
                else PlaceMode(required);
            }
            else if(town.BuyKnowledge(inspected)) Save();
        }
    }
}
