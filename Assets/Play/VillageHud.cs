using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void VillageHud()
        {
            showVillage=true;
            if(skyMenu) return;
            float afterNotice=0;
            if(town.FoundedVillage && (town.CareTicks>0 || town.Care==CareAction.Home))
            {
                float y=BelowRole(318);
                afterNotice=y+39+6;
                HudPanel(8,y,310,39);
                Label(12,y,302,39,"Runa · "+town.CareNotice,15,true,Gold);
            }
            if(!ShowingNotice && town.Tutorial==Lesson.Village) RoleLesson(afterNotice);
            else if(town.OldWorks!=Restoration.None && town.Day<=5 && !ShowingNotice &&
                !(hints && town.FoundedVillage && !town.WelcomedNeighbour)) OpeningProjects();
            if(hints && town.FoundedVillage && !town.WelcomedNeighbour && town.Tutorial==Lesson.Off && !ShowingNotice)
            {
                float width=Min(500,W-16);
                if(Button((W-width)/2,VillageBarTop-48,width,HintCaption,size:16,h:46)) Open(Panel.Hints);
            }
        }

        void OpeningProjects()
        {
            var budget=town.Projects(Kind.Woodcutter);
            bool suggest=!town.Planning && town.HallReady && town.Unlocked(Kind.Woodcutter) &&
                budget.Left.Planks>=0 && budget.Left.Stone>=0 &&
                !town.Sites.Exists(s=>s.Kind==Kind.Woodcutter) &&
                town.Trees.Exists(t=>t.Ripe && town.Known(Town.Parent(t.GX),Town.Parent(t.GZ)));
            if(!suggest && budget.Index<0) return;
            float width=Min(500,W-16),x=(W-width)/2,y=VillageBarTop-(budget.Index>=0 ? 66 : 0)-(suggest ? 58 : 0);
            HudPanel(x,y,width,VillageBarTop-y);
            if(budget.Index>=0)
            {
                var s=town.Sites[budget.Index];
                string state=s.Suspended ? "Paused" : s.Clearing ? "Clearing" : RoundToInt(s.Progress*100)+"%";
                int beds=Site.CapacityOf(s.Kind);
                var carrier=town.Workers.Find(w=>w.SiteIndex==budget.Index && w.Task==Work.Out &&
                    (w.Cargo==Good.Plank || w.Cargo==Good.Stone));
                string detail=carrier!=null ? carrier.Name+" bringing "+carrier.Cargo.ToString().ToLowerInvariant() :
                    budget.SiteToSend.Planks>0 ? $"Needs {budget.SiteToSend.Planks} more planks" :
                    budget.SiteToSend.Stone>0 ? $"Needs {budget.SiteToSend.Stone} more stone" :
                    beds>0 ? $"+{beds} beds when complete" : "Materials delivered";
                Label(x+5,y+4,width-126,28,BuildingName(s.Kind)+" · "+state,16,true,Gold);
                Label(x+5,y+31,width-126,26,detail,14);
                if(Button(x+width-117,y+8,110,"See site",size:15,h:50)) { SelectSite(budget.Index,true); return; }
                y+=66;
            }
            if(!suggest) return;
            Label(x+5,y+4,width-190,25,"Logs for the sawmill",15,true,Gold);
            Label(x+5,y+27,width-190,25,budget.Proposal.ToString(),14);
            if(Button(x+width-180,y+4,173,"Plan woodcutter",true,size:16,h:48)) PlaceMode(Kind.Woodcutter);
        }

        string QuarryYield(int x,int z)
        {
            var seam=town.SeamAt(x,z);
            if(seam==StoneSeam.Plain) return "1 stone per cut";
            int left=town.CutsLeft(seam);
            return left==0 ? "Seam spent · 1 stone per cut" : $"+1 stone · {left} shared cuts left";
        }

        string HeatShare(int x,int z,bool furnished) => $"1/{8/town.HeatEighths(x,z,furnished)} log";

        (Vector2Int cell,int facing)? pinnedBank;

        // The two path searches include future walls. Reuse them while the plan
        // and discovered routes stay unchanged, even as the camera moves.
        struct BankWalk
        {
            (Vector2Int cell,int facing,int map,int discovery,int? bridge) key;
            public string Bank,Time;
            public void Update(Town town,Vector2Int cell,int facing)
            {
                var next=(cell,facing,town.MapRevision,town.DiscoveryRevision,town.BridgeBuilder?.PickupZ);
                if(Bank!=null && key==next) return;
                key=next;
                var trip=town.FishingTrip(cell.x,cell.y,facing);
                Bank=trip.Sea ? "Sea" : "River";
                Time=trip.WalkTicks<0 ? null : $"~{trip.WalkTicks/(20f*SimulationClock.ClockRate):0.#}s";
            }
        }
        BankWalk currentWalk,otherWalk;

        void ShowBank(Vector2Int cell,int facing)
        {
            target=cell;
            planFacing=facing;
            PreviewPlan(cell);
            var axis=world.View.transform.forward;
            float offset=Min(2f,zoom*(narrow ? .32f : .39f));
            world.Focus(cell.x-axis.x*offset,cell.y+axis.z*offset);
        }

        bool CompareBanks(float x,float y,bool ok)
        {
            if(pinnedBank is { } pin)
            {
                bool valid=town.CanPlace(Kind.Fishery,pin.cell.x,pin.cell.y,pin.facing);
                if(valid) otherWalk.Update(town,pin.cell,pin.facing);
                string name=valid && otherWalk.Time!=null ? $"View {otherWalk.Bank.ToLowerInvariant()} · {otherWalk.Time}" : "Check pinned site";
                bool same=target==pin.cell && planFacing==pin.facing;
                if(Button(x+6,y,224,same ? "Site pinned" : name+"  ›",true,!same,16))
                {
                    if(ok) pinnedBank=(target.Value,planFacing);
                    ShowBank(pin.cell,pin.facing);
                    return true;
                }
                if(Button(x+236,y,128,"Unpin",size:16)) pinnedBank=null;
            }
            else if(Button(x+6,y,358,"Pin site to compare",true,ok,16)) pinnedBank=(target.Value,planFacing);
            return false;
        }

        void BuildingPreview(float x,float y,bool ok,bool blockedAccess)
        {
            var cell=ok ? target.Value : Vector2Int.zero;
            bool advice=ok && blueprint is Kind.Sawmill or Kind.Woodcutter or Kind.Farm or Kind.Windmill or Kind.Bakery or Kind.Quarry or Kind.Cottage or Kind.FamilyCottage or Kind.Longhouse or Kind.LoftHouse or Kind.Fishery;
            bool beside=x>=280;
            int extra=(advice ? 29 : 0)+(Site.CapacityOf(blueprint)>0 && !beside ? 52 : 0);
            bool compare=blueprint==Kind.Fishery && (ok || pinnedBank.HasValue);
            if(compare) extra+=50;
            Card(x,y-86-extra,370,142+extra);
            if(compare && CompareBanks(x,y-82-extra,ok)) return;
            if(Site.CapacityOf(blueprint)>0)
            {
                var plan=town.CottagePlan(blueprint);
                string balance=plan.Margin switch {
                    <0=>$"{-plan.Margin} short", 0=>"No spare places", _=>$"Room for {plan.Margin}" };
                string queue=plan.Queued>0 ? $" + {plan.Queued} planned" : "";
                string gap=plan.Missing switch {
                    0=>"Covered", 1=>"1 loaf short", _=>$"{plan.Missing} loaves short" };
                string beds=$"Beds {plan.Ready}{queue} + {Site.CapacityOf(blueprint)} = {plan.Total}";
                string meals=$"2 suppers for {plan.Diners}";
                if(beside)
                {
                    float panelX=x-272;
                    Card(panelX,y-86,264,142);
                    Label(panelX+4,y-81,256,26,beds,16,true,Gold);
                    Label(panelX+4,y-55,256,23,plan.Margin<0 ? "Beds · "+balance : balance,16,true);
                    Rule(panelX+12,y-27,240);
                    Label(panelX+4,y-22,256,30,"After tonight · "+meals,15);
                    Label(panelX+4,y+9,256,33,gap,18,true,Gold);
                }
                else
                {
                    float top=y-82-extra;
                    Label(x+5,top,360,24,$"{beds}   ·   {balance}",16,true,Gold);
                    Label(x+5,top+24,360,24,$"After tonight · {meals} · {gap}",15,true);
                }
            }
            if(advice)
            {
                string detail;
                if(blueprint==Kind.Fishery)
                {
                    currentWalk.Update(town,cell,planFacing);
                    detail=currentWalk.Time==null ? "No walk to the bank" :
                        $"Hall round trip {currentWalk.Time} at 1× · Cast extra";
                }
                else if(blueprint==Kind.Sawmill)
                {
                    var (source,distance)=town.LogDistance(cell.x,cell.y,planFacing);
                    string logs=distance<0 ? "No logs ready" :
                        (source==Kind.Hall ? "Hall" : "Log rack")+$" · {distance} grid steps";
                    float seconds=town.SawTicks(cell.x,cell.y,planFacing)/(20f*SimulationClock.ClockRate);
                    string tool=town.RiverCraft==RegionalCraft.Millwrights ? "Millwrights" : "Base cut";
                    detail=$"{tool} {seconds:0.0}s   ·   {logs}";
                }
                else if(blueprint==Kind.Woodcutter)
                {
                    int distance=town.TreeDistance(cell.x,cell.y,planFacing);
                    detail=distance<0 ? "No known mature tree free" :
                        $"Mature tree · {distance} grid steps from door";
                }
                else
                {
                    string Near(Kind kind,string name)
                    {
                        int d=town.FoodDistance(cell.x,cell.y,planFacing,kind);
                        return d<0 ? "No open "+name.ToLowerInvariant() : $"{name} {d}";
                    }
                    if(blueprint==Kind.Quarry)
                    {
                        float walk=town.QuarryWalk(cell.x,cell.y,planFacing)/SimulationClock.ClockRate;
                        int cuts=town.CutsLeft(town.SeamAt(cell.x,cell.y));
                        string cut=cuts>0 ? $"2 stone · {cuts} cuts left" : "1 stone per cut";
                        detail=$"{cut}   ·   Round trip ~{walk:0.#}s";
                    }
                    else if(Site.CapacityOf(blueprint)>0)
                        detail=(town.HeatingTrial ? "Winter" : "If heating") + " · "+HeatShare(cell.x,cell.y,false)+" per occupied night";
                    else if(blueprint==Kind.Windmill)
                        detail="Grid steps  ·  "+Near(Kind.Farm,"Farm")+"  ·  "+Near(Kind.Bakery,"Bakery");
                    else if(blueprint==Kind.Bakery)
                        detail="Grid steps  ·  "+Near(Kind.Windmill,"Windmill");
                    else
                        detail="Grid steps  ·  "+Near(Kind.Hall,"Hall")+"  ·  "+Near(Kind.Windmill,"Mill");
                }
                Label(x+5,y-111,360,29,detail,16,true,Cream);
            }
            Picture(new Rect(x+10,y-78,55,55),world.BuildPortrait(blueprint,cell.x,cell.y,planFacing));
            string hint=ok ? "Arrow marks door" : "Choose open land";
            if(blueprint==Kind.Farm && ok) hint="Paint within 12 tiles";
            if(blueprint==Kind.Quarry && ok)
                hint=town.SeamAt(cell.x,cell.y) switch {
                    var seam when seam!=StoneSeam.Plain && town.CutsLeft(seam)==0=>"Seam spent",
                    StoneSeam.FarBank=>"Far bank seam", StoneSeam.Highland=>"Highland seam", _=>"Ordinary rock" };
            if(Site.CapacityOf(blueprint)>0 && ok)
                hint=town.Sheltered(cell.x,cell.y) ? "Sheltered" : "Exposed";
            if(ok && town.Hillside && blueprint is Kind.Cottage or Kind.FamilyCottage)
                hint=town.InsetHome(cell.x,cell.y,blueprint,planFacing) ? "Hillside inset" : "Stone base";
            if(blueprint==Kind.Warehouse && ok) hint="+144 public slots";
            if(blueprint==Kind.Fishery) hint=ok ? currentWalk.Bank+" · 1 fish per trip" : "Near an explored bank";
            if(blueprint==Kind.Sauna)
                hint=ok ? "Deck faces water" : target.HasValue && town.Known(target.Value.x,target.Value.y) && town.SaunaShore(target.Value.x,target.Value.y,planFacing) ?
                    "Clear the bank" : "Face a riverbank";
            if(blueprint==Kind.Blacksmith && ok)
                hint=town.ForgeWheel(cell.x,cell.y,planFacing) ? "Waterwheel" : "Foot treadle";
            if(blueprint==Kind.Sawmill && ok)
                hint=town.MillBank(target.Value.x,target.Value.y,planFacing)==0 ? "Foot treadle" : "Waterwheel";
            bool slope=target.HasValue && town.Known(target.Value.x,target.Value.y) &&
                !town.LevelYard(target.Value.x,target.Value.y,blueprint,planFacing);
            bool bridge=target.HasValue && town.NearBridge(target.Value.x,target.Value.y,blueprint,planFacing);
            bool closeMill=blueprint==Kind.Sawmill && target.HasValue && town.TooCloseToHall(target.Value.x,target.Value.y,planFacing);
            Label(x+66,y-80,294,29,closeMill ? "Leave 3 tiles from the hall" : blockedAccess ? "Keep a path to the hall" : bridge ? Town.BridgeWarning : slope ? "Slope · Choose level ground" :
                BuildingName(blueprint)+"  ·  "+hint,blueprint is Kind.School or Kind.Farm or Kind.Sauna ? 15 : 17,true,Gold);
            var budget=town.Projects(blueprint);
            string cost=budget.Proposal.ToString();
            Label(x+64,y-51,196,25,"Cost · "+cost,15,true);
            string Balance(int value) => value<0 ? $"{-value} short" : $"{value} left";
            var left=budget.Left;
            string result=budget.Proposal.Stone>0 || left.Planks<0 ? "Planks "+Balance(left.Planks) :
                $"Planks {left.Planks+budget.Proposal.Planks} → {left.Planks} after build";
            if(budget.Proposal.Stone>0) result+=" · Stone "+Balance(left.Stone);
            Label(x+6,y-26,260,26,result,15,true,left.Planks<0 || (budget.Proposal.Stone>0 && left.Stone<0) ? Gold : Cream);
            if(Button(x+269,y-47,94,"Projects",size:15)) ShowProjects(blueprint);
        }

        Kind? projectPlan;
        int projectPage;
        void ShowProjects(Kind? plan)
        {
            projectPlan=plan;
            Open(Panel.Projects);
        }

        void ProjectReport(float x,float y,float width)
        {
            var report=town.Projects(projectPlan,page);
            float col=width*.235f, first=width-2*col;
            void Row(int row,string label,string planks,string stone,Color ink)
            {
                float top=y+row*25;
                if(row==7) Outline(new Rect(x,top,width,27),Pine,Brass,10,1);
                else if(row%2==1) Box(new Rect(x,top,width,26),FjordInk,6);
                Label(x,top,first,26,label,15,true,ink);
                Label(x+first,top,col,26,planks,16,true,row==7 && report.Left.Planks<0 ? new Color32(255,168,135,255) : ink);
                Label(x+first+col,top,col,26,stone,16,true,row==7 && report.Left.Stone<0 ? new Color32(255,168,135,255) : ink);
            }
            void Amount(int row,string label,BuildingCost cost) =>
                Row(row,label,cost.Planks.ToString(),cost.Stone.ToString(),Cream);
            ManagementIcon(ManagementArt.Construction,x,y,28);
            Label(x+29,y,first-30,26,$"{report.Active} active",16,true,Gold,titleFont);
            SupplyIcon(x+first,y,24,Good.Plank);
            SupplyIcon(x+first+col,y,24,Good.Stone);
            Label(x+first+24,y,col-24,26,"Planks",14,true,Gold);
            Label(x+first+col+24,y,col-24,26,"Stone",14,true,Gold);
            Amount(1,"Delivered",report.Delivered);
            Amount(2,"On the way",report.Travelling);
            Rule(x,y+75,width);
            Amount(3,town.HallReady ? "In stores" : "In camp",report.Stock);
            Amount(4,"Still to send",report.ToSend);
            Amount(5,"Timber reserve",report.Timber);
            if(projectPlan.HasValue) Amount(6,BuildingName(projectPlan.Value),report.Proposal);
            else Label(x,y+150,width,25,"Paused sites excluded",14);
            string Remaining(int n) => n<0 ? $"{-n} short" : n.ToString();
            Row(7,"Left after orders",Remaining(report.Left.Planks),Remaining(report.Left.Stone),Gold);
            if(!projectPlan.HasValue && overview)
            {
                if(Button(x+2,y+205,width-4,"Great Stave Hall",true,size:16))
                { projectPage=page; Open(Panel.StaveHall); return; }
            }
            else Label(x,y+210,width,35,report.Timber.Planks+report.Timber.Stone>0 ? "Reserve protects the woodcutter and sawmill." :
                "Delivered and travelling loads already paid for.",14);
            Outline(new Rect(x,y+251,width,116),FjordInk,Line,13,1);
            float action=width*.56f;
            if(Button(x+action+6,y+370,width-action-6,"Supplies",size:16))
            {
                projectPage=page;
                chainKind=report.Left.Stone<0 && report.Left.Planks>=0 ? Kind.Quarry : Kind.Sawmill;
                chainSite=0;
                compareShifts=false;
                Open(Panel.Supplies);
                return;
            }
            if(report.Index<0)
            {
                Label(x,y+263,width,52,"No buildings under construction",18,true,Gold);
                Label(x,y+313,width,34,projectPlan.HasValue ? "Preview only · No order placed" : "Check costs before you build.",15);
                if(Button(x,y+369,action,projectPlan.HasValue ? "Back to plan" : "Back to overview",true,size:16)) Back();
                return;
            }
            var s=town.Sites[report.Index];
            if(Button(x,y+258,48,"‹",false,page>0,24)) page--;
            if(Button(x+width-48,y+258,48,"›",false,page+1<report.Count,24)) page++;
            Label(x+48,y+253,width-96,30,SiteName(s),17,true,Gold);
            string state=s.Suspended ? "Paused" : "Active";
            Label(x+48,y+280,width-96,24,$"{page+1} of {report.Count} · {state}",14);
            void SiteRow(float top,string material,string here,string moving,string need,Color ink)
            {
                float cell=width/4;
                Label(x,top,cell,21,material,14,true,ink);
                Label(x+cell,top,cell,21,here,14,true,ink);
                Label(x+2*cell,top,cell,21,moving,14,true,ink);
                Label(x+3*cell,top,cell,21,need,14,true,ink);
            }
            var paid=report.SiteDelivered;
            var moving=report.SiteTravelling;
            var need=report.SiteToSend;
            SiteRow(y+303,"","Here","Moving","Needed",Gold);
            SiteRow(y+324,"Planks",paid.Planks.ToString(),moving.Planks.ToString(),need.Planks.ToString(),Cream);
            SiteRow(y+345,"Stone",paid.Stone.ToString(),moving.Stone.ToString(),need.Stone.ToString(),Cream);
            if(Button(x,y+370,action,"View site",true,size:16)) SelectSite(report.Index,true);
        }
    }
}
