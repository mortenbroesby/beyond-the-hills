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
            SiteButton(MapCommand.LessHauling,x,y,side,"−",false,count>0);
            SiteButton(MapCommand.HaulStaff,x+side,y,width,(compact ? "Crew " : "Haulers · ")+count+" ›",false,count>0,16);
            SiteButton(MapCommand.MoreHauling,x+side+width,y,side,"+",false,count<town.HaulerLimit);
        }

        void HaulStaffing(float x,float y,Worker next)
        {
            SiteButton(MapCommand.PrevCarrier,x,y+94,48,"‹",false,crewSlot>1);
            SiteButton(MapCommand.NextCarrier,x+268,y+94,48,"›",false,crewSlot<town.CrewSize);
            bool named=next!=null && next.HaulSlot>0;
            Label(x+54,y+94,208,44,(named ? "Named" : "Auto")+" · "+(next?.Name ?? "Waiting"),17,true,Gold);
            StaffPicker(x,y,"Choose hauler");
            SiteButton(MapCommand.AutoCarrier,x,y+200,155,"Automatic",false,named);
            SiteButton(MapCommand.DoneCarrier,x+161,y+200,155,"Done");
        }

        int CandidateIndex()
        {
            int i=hutCandidate==null ? -1 : town.Workers.IndexOf(hutCandidate);
            return town.CanStaffHut(i) ? i : -1;
        }

        void StaffPicker(float x,float y,string prompt)
        {
            SiteButton(MapCommand.PrevWorker,x,y+150,48,"‹");
            SiteButton(MapCommand.NextWorker,x+268,y+150,48,"›");
            SiteButton(MapCommand.Assign,x+54,y+150,208,CandidateIndex()<0?prompt:"Assign "+hutCandidate.Name,true);
        }

        void CycleWorker(int direction)
        {
            int count=town.Workers.Count;
            int candidate=CandidateIndex();
            int start=candidate<0 ? (direction>0?-1:0) : candidate;
            for(int i=1;i<=count;i++)
            {
                int next=(start+i*direction+count)%count;
                if(town.CanStaffHut(next)) { hutCandidate=town.Workers[next]; return; }
            }
            Notice("No other villager available");
        }

        void ExecuteStaffing(MapCommand action,int arg)
        {
            switch(action)
            {
                case MapCommand.LessHauling: town.SetHaulers(town.CrewSize-1); return;
                case MapCommand.MoreHauling: town.SetHaulers(town.CrewSize+1); return;
                case MapCommand.HaulStaff: crewSlot=1; break;
                case MapCommand.PrevCarrier: crewSlot--; break;
                case MapCommand.NextCarrier: crewSlot++; break;
                case MapCommand.AutoCarrier: town.AutomaticHauler(crewSlot); break;
                case MapCommand.DoneCarrier: crewSlot=0; break;
                case MapCommand.PrevWorker: CycleWorker(-1); return;
                case MapCommand.NextWorker: CycleWorker(1); return;
                case MapCommand.Assign:
                    int i=CandidateIndex();
                    if(i<0) { CycleWorker(1); return; }
                    bool assigned=builderPosition>0 ? town.AssignBuilder(builderPosition,i) :
                        crewSlot>0 ? town.AssignHauler(crewSlot,i) : town.AssignHut(site,i,staffingFarm && staffHarvest);
                    if(!assigned) return;
                    break;
                case MapCommand.AutoWorkshop: town.AutomaticWorkshop(site); break;
                case MapCommand.DoneWorkshop: staffingWorkshop=false; break;
                case MapCommand.Farmer: staffHarvest=false; break;
                case MapCommand.Harvester: staffHarvest=true; break;
                case MapCommand.AutoFarm: town.AutomaticField(site,staffHarvest); break;
                case MapCommand.DoneFarm: staffingFarm=false; break;
                case MapCommand.BuilderSlot: builderPosition=arg; break;
                case MapCommand.BuilderLimit:
                    town.SetBuilderLimit((town.BuilderLimit+1)%4);
                    builderPosition=Min(builderPosition,town.BuilderPositions);
                    break;
                case MapCommand.AutoBuilder: town.AssignBuilder(builderPosition,-1); break;
                case MapCommand.DoneBuilder: builderPosition=0; break;
                default: throw new System.ArgumentOutOfRangeException(nameof(action));
            }
            hutCandidate=null;
        }

        void WorkshopStaffing(Site s,float x,float y)
        {
            var assigned=town.HutWorker(s);
            string trade=s.Kind switch {
                Kind.Forester=>"Forester", Kind.Windmill=>"Miller", Kind.Bakery=>"Baker", _=>"Woodcutter"
            };
            Label(x,y+94,316,46,trade+" · "+(assigned?.Name ?? "Automatic"),17,true,Gold);
            StaffPicker(x,y,"Choose worker");
            SiteButton(MapCommand.AutoWorkshop,x,y+200,155,"Automatic",assigned==null);
            SiteButton(MapCommand.DoneWorkshop,x+161,y+200,155,"Done");
        }

        void ForestryButtons(Site s,float x,float y)
        {
            bool lodge=s.Kind==Kind.Forester;
            SiteButton(MapCommand.Remove,x,y+200,100,"Demolish",size:16);
            SiteButton(MapCommand.WorkshopStaff,x+106,y+200,100,"Staff",false,!s.Suspended,size:16);
            if(lodge)
            {
                SiteButton(MapCommand.Suspend,x+212,y+200,104,s.Suspended?"Resume":"Suspend",size:16);
            }
            else if(town.ManagedWoodland)
                Label(x+212,y+200,104,44,"Lodge plants",14,true,Gold);
            else SiteButton(MapCommand.Replant,x+212,y+200,104,s.Forester?"Replant on":"Replant off",s.Forester,size:14);
        }

        void HutPanel(Site hut,float x,float y)
        {
            bool fishing=hut.Kind==Kind.Fishery;
            if(fishing)
            {
                if(town.Learned(Study.Smoking))
                {
                    SiteButton(MapCommand.Smoking,x,y+94,316,$"Fish smoking · {town.SmokedFish} portions",size:16);
                }
                else Label(x,y+94,316,46,$"Hall · {town.Fish} fish · One meal each",17,true,Gold);
            }
            else
            {
                int ripe=hut.Patches.FindAll(p=>p.Ripe).Count;
                Label(x,y+94,316,46,$"{hut.Patches.Count}/{Town.PatchLimit} bushes · {ripe} ripe · Range 4\n{town.WaitingBaskets(hut)} waiting · {town.Berries} at hall",15,true,Gold);
            }
            if(!hut.Suspended) StaffPicker(x,y,fishing?"Change fisherman":"Change forager");
            if(fishing) SiteButton(MapCommand.Priority,x,y+200,110,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site,size:15);
            SiteButton(MapCommand.Suspend,x+(fishing?114:0),y+200,fishing?98:155,hut.Suspended?"Resume":"Suspend",size:16);
            SiteButton(MapCommand.Remove,x+(fishing?216:161),y+200,fishing?100:155,"Demolish",size:16);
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
                    SiteButton(MapCommand.PrevFurniture,x,y+94,44,"‹",false,n>1,arg:n);
                    SiteButton(MapCommand.NextFurniture,x+272,y+94,44,"›",false,n>1,arg:n);
                    var dest=options[furnitureTarget%n];
                    int index=town.Sites.IndexOf(dest);
                    bool cottage=dest.Kind==Kind.Cottage;
                    bool beds=!Personal && cottage && !dest.Bunks;
                    string benefit="Enables shared meals";
                    if(cottage)
                    {
                        var (ready,adults)=town.TableBenefit(dest);
                        benefit=adults==0 ? "No adults here yet" :
                            ready==0 ? $"0/{adults} adults · Bonus paused" :
                            $"{ready}/{adults} adults · {Town.FurniturePoints}% less work time";
                    }
                    Label(x+46,y+91,224,25,SiteName(dest),17,true,Gold);
                    Label(x+46,y+116,224,26,benefit,14);
                    string issue=town.FurnitureIssue(site);
                    bool reuse=town.SpareFurniture>0;
                    string price=reuse ? "Reuse a recovered set" : "Table · 1 plank";
                    SiteButton(reuse?MapCommand.ReuseSet:MapCommand.Furnish,x,y+150,beds?188:316,issue==""?price:issue,true,issue=="",15,index);
                    if(beds) SiteButton(MapCommand.ViewBunks,x+194,y+150,122,"+2 beds ›",size:16,arg:index);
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
                SiteButton(MapCommand.MillRuns,x,y+150,155,"Mill runs",!s.SupplyHall,!s.Suspended);
                SiteButton(MapCommand.HallFirst,x+161,y+150,155,"Hall first",s.SupplyHall,!s.Suspended);
            }
            if(s.Kind==Kind.Tavern)
            {
                Label(x,y+94,316,46,$"Gatherings {s.Gatherings} · Spare loaves {Max(0,town.Available(Good.Bread)-town.SupperCost)}\n"+
                    (s.Furnished ? "Runa can lead a toast inside." : "Order a table and seats."),16,true,Gold);
                string issue=town.GatheringIssue(site);
                int shop=town.Sites.FindIndex(b=>b.Kind==Kind.Carpenter && b.Complete && !b.Suspended);
                if(!s.Furnished && shop>0)
                {
                    SiteButton(MapCommand.VisitShop,x,y+150,316,"Visit carpenter",true,arg:shop);
                }
                else SiteButton(MapCommand.Invite,x,y+150,316,issue==""?"Invite two · 1 loaf":issue,true,issue=="");
            }
            if(s.Kind==Kind.Forester)
            {
                Label(x,y+94,316,46,s.GroveSet ? (s.Birch?"Birch":"Fir")+$" · {town.GroveCount(s)} trees · {town.FirSeeds} seeds" :
                    "Choose a tree, then mark a grove",16,true,Gold);
                SiteButton(MapCommand.Birch,x+161,y+150,155,"Birch grove",s.GroveSet && s.Birch,!s.Suspended);
                SiteButton(MapCommand.Fir,x,y+150,155,"Fir grove",s.GroveSet && !s.Birch,!s.Suspended);
            }
            if(s.Kind==Kind.Forester) { ForestryButtons(s,x,y); return; }
            SiteButton(MapCommand.Suspend,x,y+200,155,s.Suspended?"Resume":"Suspend");
            SiteButton(MapCommand.Remove,x+161,y+200,155,"Demolish");
        }
    }
}
