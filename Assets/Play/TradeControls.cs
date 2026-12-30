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
            y+=RosterHeight;
            SiteButton(MapCommand.AutoCarrier,x,y+200,155,"Automatic",false,named);
            SiteButton(MapCommand.DoneCarrier,x+161,y+200,155,"Done");
        }

        int CandidateIndex()
        {
            int i=hutCandidate==null ? -1 : town.Workers.IndexOf(hutCandidate);
            return town.CanStaffHut(i) ? i : -1;
        }

        const int RosterHeight=150, StaffStride=48;
        readonly System.Collections.Generic.List<int> candidates=new();
        float staffOffset;
        Worker shownCandidate;

        void StaffInput(ListGesture gesture)
        {
            if(!ScrollInput(listArea,listLimit,ref staffOffset,gesture)) return;
            int row=FloorToInt((gesture.mousePosition.y-listArea.y+staffOffset)/StaffStride);
            if(row>=0 && row<candidates.Count && town.CanStaffHut(candidates[row]))
                hutCandidate=town.Workers[candidates[row]];
        }

        void StaffPicker(float x,float y,string prompt)
        {
            candidates.Clear();
            for(int i=0;i<town.Workers.Count;i++) if(town.CanStaffHut(i)) candidates.Add(i);
            var area=new Rect(x,y+147,316,RosterHeight-6);
            float limit=Max(0,candidates.Count*StaffStride-area.height);
            int selected=CandidateIndex();
            if(shownCandidate!=hutCandidate)
            {
                shownCandidate=hutCandidate;
                float top=candidates.IndexOf(selected)*StaffStride;
                staffOffset=Clamp(staffOffset,top+StaffStride-area.height,top);
            }
            staffOffset=Clamp(staffOffset,0,limit);
            ScrollBar(area,limit,staffOffset);
            BeginList(area,limit);
            if(candidates.Count==0) Label(0,0,316,area.height,"No available villagers",17,true,Gold);
            int first=FloorToInt(staffOffset/StaffStride);
            for(int row=first;row<Min(first+4,candidates.Count);row++)
            {
                float top=row*StaffStride-staffOffset;
                int index=candidates[row];
                Worker worker=town.Workers[index];
                bool chosen=index==selected;
                Outline(new Rect(0,top,300,46),chosen ? Moss : FjordInk,chosen ? Gold : Line,12,1);
                Portrait(index,4,top+2,42);
                var old=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(53,top,101,46,worker.Name,17,true,Cream,titleFont);
                string job=town.IsHauler(worker) ? "Hauler" : Activity(worker);
                Label(155,top,141,46,job,Measure(job,15,141).y>44 ? 13 : 15,true,Gold);
                alignment=old;
            }
            EndList();
            y+=RosterHeight;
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
            y+=RosterHeight;
            SiteButton(MapCommand.AutoWorkshop,x,y+200,155,"Automatic",assigned==null);
            SiteButton(MapCommand.DoneWorkshop,x+161,y+200,155,"Done");
        }

        void ForestryButtons(Site s,float x,float y)
        {
            SiteButton(MapCommand.WorkshopStaff,x,y+200,100,"Staff",false,!s.Suspended,size:16);
            if(s.Kind==Kind.Forester)
                SiteButton(MapCommand.Suspend,x+106,y+200,100,s.Suspended?"Resume":"Suspend",size:16);
            else SiteButton(MapCommand.Cutting,x+106,y+200,100,"Cut areas",town.LimitCutting,!s.Suspended,15);
            SiteButton(MapCommand.Remove,x+212,y+200,104,"Demolish",size:16);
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
                else SiteButton(MapCommand.Knowledge,x,y+94,316,$"Hall · {town.Fish} fish · Learn smoking",size:16);
            }
            else
            {
                int ripe=hut.Patches.FindAll(p=>p.Ripe).Count;
                int pending=hut.Patches.FindAll(p=>p.Pending).Count;
                Label(x,y+94,316,46,$"{hut.Patches.Count-pending} bushes · {pending} planned · {ripe} ripe\n{town.WaitingBaskets(hut)} waiting · {town.Berries} at hall",15,true,Gold);
                SiteButton(MapCommand.Bushes,x,y+200+(hut.Suspended ? 0 : RosterHeight),110,"Paint bushes",false,!hut.Suspended,15);
            }
            if(!hut.Suspended) StaffPicker(x,y,fishing?"Change fisherman":"Change forager");
            if(!hut.Suspended) y+=RosterHeight;
            if(fishing) SiteButton(MapCommand.Priority,x,y+200,110,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site,size:15);
            SiteButton(MapCommand.Suspend,x+114,y+200,98,hut.Suspended?"Resume":"Suspend",size:16);
            SiteButton(MapCommand.Remove,x+216,y+200,100,"Demolish",size:16);
        }

        int furnitureTarget;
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
                    bool cottage=dest.IsHome;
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
                    SiteButton(reuse?MapCommand.ReuseSet:MapCommand.Furnish,x,y+150,316,issue==""?price:issue,true,issue=="",15,index);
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
                Label(x,y+94,316,46,s.GroveSet ? $"{town.GroveCount(s)}/{s.Grove.Count} trees · {town.FirSeeds} seeds · {town.Resin} resin" :
                    $"Choose a species · {town.FirSeeds} seeds",16,true,Gold);
                SiteButton(MapCommand.PlantTrees,x,y+150,316,"Plant trees",true,!s.Suspended);
            }
            if(s.Kind==Kind.Forester) { ForestryButtons(s,x,y); return; }
            if(s.Kind==Kind.Carpenter && !Personal)
            {
                SiteButton(MapCommand.Motor,x,y+200,110,s.Adapter ? "Steam drive" : "Steam",s.Adapter,size:15);
                SiteButton(MapCommand.Suspend,x+114,y+200,98,s.Suspended?"Resume":"Suspend",size:16);
                SiteButton(MapCommand.Remove,x+216,y+200,100,"Demolish",size:16);
                return;
            }
            SiteButton(MapCommand.Suspend,x,y+200,155,s.Suspended?"Resume":"Suspend");
            SiteButton(MapCommand.Remove,x+161,y+200,155,"Demolish");
        }
    }
}
