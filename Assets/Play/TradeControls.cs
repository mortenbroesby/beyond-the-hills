using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Worker hutCandidate;

        bool staffingWorkshop;
        int crewSlot;

        void HaulerControls(float x,float y,bool compact)
        {
            int side=compact ? 44 : 48;
            int width=compact ? 98 : 220;
            int count=town.CrewSize;
            if(Button(x,y,side,"−",false,count>0)) town.SetHaulers(count-1);
            if(Button(x+side,y,width,(compact ? "Crew " : "Haulers · ")+count+" ›",false,count>0,16))
            {
                crewSlot=1;
                hutCandidate=null;
            }
            if(Button(x+side+width,y,side,"+",false,count<town.HaulerLimit)) town.SetHaulers(count+1);
        }

        void HaulStaffing(float x,float y,Worker next)
        {
            if(Button(x,y+94,48,"‹",false,crewSlot>1)) { crewSlot--; hutCandidate=null; }
            if(Button(x+268,y+94,48,"›",false,crewSlot<town.CrewSize)) { crewSlot++; hutCandidate=null; }
            bool named=next!=null && next.HaulSlot>0;
            Label(x+54,y+94,208,44,(named ? "Named" : "Auto")+" · "+(next?.Name ?? "Waiting"),17,true,Gold);
            StaffPicker(x,y,"Choose hauler",haulSlot:crewSlot);
            if(Button(x,y+200,155,"Automatic",false,named))
            {
                town.AutomaticHauler(crewSlot);
                hutCandidate=null;
            }
            if(Button(x+161,y+200,155,"Done")) { crewSlot=0; hutCandidate=null; }
        }

        void StaffPicker(float x,float y,string prompt,bool harvest=false,int haulSlot=0,int builderSlot=0)
        {
            // A dawn departure can shift roster indices while the picker is open.
            int candidate=hutCandidate==null ? -1 : town.Workers.IndexOf(hutCandidate);
            if(!town.CanStaffHut(candidate)) { candidate=-1; hutCandidate=null; }
            void Cycle(int direction)
            {
                int count=town.Workers.Count;
                int start=candidate<0 ? (direction>0?-1:0) : candidate;
                for(int i=1;i<=count;i++)
                {
                    int next=(start+i*direction+count)%count;
                    if(town.CanStaffHut(next)) { hutCandidate=town.Workers[next]; return; }
                }
                Notice("No other villager available");
            }
            if(Button(x,y+150,48,"‹")) Cycle(-1);
            if(Button(x+268,y+150,48,"›")) Cycle(1);
            if(Button(x+54,y+150,208,candidate<0?prompt:"Assign "+hutCandidate.Name,true))
            {
                if(candidate<0) Cycle(1);
                else if(builderSlot>0 ? town.AssignBuilder(builderSlot,candidate) :
                    haulSlot>0 ? town.AssignHauler(haulSlot,candidate) : town.AssignHut(site,candidate,harvest)) hutCandidate=null;
            }
        }

        void WorkshopStaffing(Site s,float x,float y)
        {
            var assigned=town.HutWorker(s);
            string trade=s.Kind switch {
                Kind.Forester=>"Forester", Kind.Windmill=>"Miller", Kind.Bakery=>"Baker", _=>"Woodcutter"
            };
            Label(x,y+94,316,46,trade+" · "+(assigned?.Name ?? "Automatic"),17,true,Gold);
            StaffPicker(x,y,"Choose worker");
            if(Button(x,y+200,155,"Automatic",assigned==null))
            {
                town.AutomaticWorkshop(site);
                hutCandidate=null;
            }
            if(Button(x+161,y+200,155,"Done")) { staffingWorkshop=false; hutCandidate=null; }
        }

        void ForestryButtons(Site s,float x,float y)
        {
            bool lodge=s.Kind==Kind.Forester;
            if(Button(x,y+200,100,"Demolish",size:16,destructive:true)) Open(Panel.Remove);
            if(Button(x+106,y+200,100,"Staff",false,!s.Suspended,size:16)) staffingWorkshop=true;
            if(lodge)
            {
                if(Button(x+212,y+200,104,s.Suspended?"Resume":"Suspend",size:16)) town.Suspend(site);
            }
            else if(town.ManagedWoodland)
                Label(x+212,y+200,104,44,"Lodge plants",14,true,Gold);
            else if(Button(x+212,y+200,104,s.Forester?"Replant on":"Replant off",s.Forester,size:14))
                s.Forester=!s.Forester;
        }

        void HutPanel(Site hut,float x,float y)
        {
            bool fishing=hut.Kind==Kind.Fishery;
            if(fishing)
            {
                if(town.Learned(Study.Smoking))
                {
                    if(Button(x,y+94,316,$"Fish smoking · {town.SmokedFish} portions",size:16)) OpenSmoking();
                }
                else Label(x,y+94,316,46,$"Hall · {town.Fish} fish · One meal each",17,true,Gold);
            }
            else
            {
                int ripe=hut.Patches.FindAll(p=>p.Ripe).Count;
                Label(x,y+94,316,46,$"{hut.Patches.Count}/{Town.PatchLimit} bushes · {ripe} ripe · Range 4\n{town.WaitingBaskets(hut)} waiting · {town.Berries} at hall",15,true,Gold);
            }
            if(!hut.Suspended) StaffPicker(x,y,fishing?"Change fisherman":"Change forager");
            if(fishing && Button(x,y+200,110,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site,size:15))
                town.Prioritize(site);
            if(Button(x+(fishing?114:0),y+200,fishing?98:155,hut.Suspended?"Resume":"Suspend",size:16)) town.Suspend(site);
            if(Button(x+(fishing?216:161),y+200,fishing?100:155,"Demolish",size:16,destructive:true)) Open(Panel.Remove);
        }

        int furnitureTarget;
        bool plantBirch;

        bool GroveAllowed() => target.HasValue && town.CanSetGrove(site,target.Value.x,target.Value.y);

        void GroveControls(float x,float y)
        {
            bool valid=GroveAllowed();
            PanelSurface(new Rect(x,y-66,370,122));
            Label(x,y-62,370,28,plantBirch?"Birch · Fast growth · 1 log":"Fir · Slower growth · 2 logs",18,true,Gold);
            Label(x,y-34,370,31,valid?"3 × 3 grove · One seed per tree":"Tap dry ground 3–7 tiles from the lodge",16);
            if(Button(x+6,y+4,209,"Plant here",true,valid)) ConfirmTool();
            if(Button(x+221,y+4,143,"Cancel")) Map();
        }

        void TradeControls(Site s,float x,float y)
        {
            if(s.Kind==Kind.Carpenter)
            {
                var options=town.Sites.FindAll(town.NeedsFurniture);
                int n=options.Count;
                if(n>0)
                {
                    if(Button(x,y+94,44,"‹",false,n>1)) furnitureTarget=(furnitureTarget+n-1)%n;
                    if(Button(x+272,y+94,44,"›",false,n>1)) furnitureTarget=(furnitureTarget+1)%n;
                    var dest=options[furnitureTarget%n];
                    int index=town.Sites.IndexOf(dest);
                    Label(x+46,y+94,224,44,BuildingName(dest.Kind)+" "+(index+1),18,true,Gold);
                    string issue=town.FurnitureIssue(site);
                    if(Button(x,y+150,316,issue==""?(town.SpareFurniture>0?"Reuse a recovered set":"Table and seats · 1 plank"):issue,true,issue==""))
                        town.OrderFurniture(site,index);
                }
                else
                {
                    Label(x,y+94,316,46,"Furnished cottages · "+town.FurnishedHomes,17,true,Gold);
                    Label(x,y+148,316,44,"Needs an unfurnished cottage or tavern",15);
                }
            }
            if(s.Kind==Kind.HaulingPost)
            {
                HaulerControls(x,y+94,false);
                if(Button(x,y+150,155,"Mill runs",!s.SupplyHall,!s.Suspended)) s.SupplyHall=false;
                if(Button(x+161,y+150,155,"Hall first",s.SupplyHall,!s.Suspended)) s.SupplyHall=true;
            }
            if(s.Kind==Kind.Tavern)
            {
                Label(x,y+94,316,46,$"Gatherings {s.Gatherings} · Spare loaves {Max(0,town.Available(Good.Bread)-town.SupperCost)}",17,true,Gold);
                string issue=town.GatheringIssue(site);
                int shop=town.Sites.FindIndex(b=>b.Kind==Kind.Carpenter && b.Complete && !b.Suspended);
                if(!s.Furnished && shop>0)
                {
                    if(Button(x,y+150,316,"Visit carpenter",true)) SelectSite(shop,true);
                }
                else if(Button(x,y+150,316,issue==""?"Invite two · 1 loaf":issue,true,issue=="")) town.Invite(site);
            }
            if(s.Kind==Kind.Forester)
            {
                Label(x,y+94,316,46,s.GroveSet ? (s.Birch?"Birch":"Fir")+$" · {town.GroveCount(s)} trees · {town.FirSeeds} seeds" :
                    "Choose a tree, then mark a grove",16,true,Gold);
                bool birch=Button(x+161,y+150,155,"Birch grove",s.GroveSet && s.Birch,!s.Suspended);
                if(Button(x,y+150,155,"Fir grove",s.GroveSet && !s.Birch,!s.Suspended) || birch)
                {
                    plantBirch=birch;
                    tool=Tool.Grove;
                    target=null;
                    world.Focus(s.X,s.Z);
                    zoom=Max(zoom,narrow?13:8);
                }
            }
            if(s.Kind==Kind.Forester) { ForestryButtons(s,x,y); return; }
            if(Button(x,y+200,155,s.Suspended?"Resume":"Suspend")) town.Suspend(site);
            if(Button(x+161,y+200,155,"Demolish",destructive:true)) Open(Panel.Remove);
        }
    }
}
