using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Kind chainKind;
        int chainSite;
        bool compareShifts;

        static string ShiftDuration(int ticks) => ticks>0 && ticks<20*SimulationClock.ClockRate ? "<1s" :
                Mathf.RoundToInt(ticks/(20*SimulationClock.ClockRate))+"s";

        void ClosedDays(Site site,string output,float x,float y,float width)
        {
            if(town.History.Count<2 || site==null)
            {
                Label(x,y+74,width,48,site==null ? "No "+chainKind+" yet" : "Compare after two days have ended.",16,true,Gold);
                return;
            }
            var left=site.EarlierShift;
            var right=site.PreviousShift;
            float cell=width*.25f;
            void Row(int line,string caption,string before,string after,bool highlight=false)
            {
                float top=y+line*28;
                if(line%2==0) Box(new Rect(x,top,width,27),Walnut,3);
                Label(x,top,width/2,27,caption,15,true);
                Label(x+width/2,top,cell,27,before,15,true,highlight ? Gold : Cream);
                Label(x+width-cell,top,cell,27,after,15,true,highlight ? Gold : Cream);
            }
            void TimeRow(int line,string caption,int a,int b) =>
                Row(line,caption,left.Observed==0 ? "—" : ShiftDuration(a),right.Observed==0 ? "—" : ShiftDuration(b));
            string Fed(EconomyDay d) => d.Diners>0 ? $"{d.Fed}/{d.Diners}" : "—";
            Row(0,"Time at 1×",$"Day {town.Day-2}",$"Day {town.Day-1}",true);
            TimeRow(1,"Recorded",left.Observed,right.Observed);
            Row(2,output+" made",left.Observed==0 ? "—" : left.Made.ToString(),right.Observed==0 ? "—" : right.Made.ToString(),true);
            TimeRow(3,"Working",left.Working,right.Working);
            TimeRow(4,"Missing inputs",left.Missing,right.Missing);
            TimeRow(5,"No worker",left.Ticks(SiteActivity.Labour),right.Ticks(SiteActivity.Labour));
            TimeRow(6,"Delivery",left.Ticks(SiteActivity.Delivery),right.Ticks(SiteActivity.Delivery));
            if(panel==Panel.Supplies)
                TimeRow(7,"Paused",left.Ticks(SiteActivity.Paused),right.Ticks(SiteActivity.Paused));
            else Row(7,"Village fed",Fed(town.History[1]),Fed(town.History[0]),true);
            Label(x,y+226,width,32,left.Observed==0 || right.Observed==0 ? "—  No record for that day" :
                panel==Panel.Supplies && !chainFromSite && projectPlan.HasValue ? "Preview only · No order placed" :
                "View site to change orders or staff.",15);
        }

        static string ActivityName(SiteActivity state) => state switch {
            SiteActivity.Flour=>"No flour", SiteActivity.Grain=>"No grain", SiteActivity.Seeds=>"No seeds",
            SiteActivity.Labour=>"No worker", SiteActivity.Delivery=>"Delivery",
            SiteActivity.Collection=>"Travel", SiteActivity.Full=>"Storage full", SiteActivity.Target=>"Target met",
            SiteActivity.Stocked=>"Auto limit", SiteActivity.Route=>"No route", SiteActivity.Pickup=>"Await pickup",
            SiteActivity.Logs=>"No logs", SiteActivity.Rack=>"Rack full", SiteActivity.Trees=>"No free tree",
            SiteActivity.Order=>"No order", SiteActivity.Charcoal=>"No charcoal", SiteActivity.Ore=>"Low ore",
            SiteActivity.Fieldwork=>"Field work", _=>state.ToString()
        };

        string Advice(SiteActivity state) => state switch {
            SiteActivity.Logs=>chainKind==Kind.Kiln ? "Send a log to the hall for the kiln." :
                !town.Sites.Exists(s=>s.Kind==Kind.Woodcutter && s.Complete) ? "Build a woodcutter for logs." :
                town.CrewSize==0 ? (!chainFromSite && projectPlan.HasValue ? "Add a hauler at the woodcutter." : "Logs → View site → Crew +") : "Check racks and timber haulers.",
            SiteActivity.Rack=>"Send logs to the mill or hall.",
            SiteActivity.Trees=>"Check for free mature trees.",
            SiteActivity.Order=>town.HasFuel(chainKind) || chainKind==Kind.Blacksmith &&
                town.Sites.Exists(s=>s.Kind==Kind.Blacksmith && s.Complete && town.HasFuel(s)) ? "Order a batch at this workshop." :
                chainKind==Kind.Kiln ? "Stock a hall log before ordering." :
                town.Charcoal<1 ? "Make charcoal before ordering." : "Mine two ore before ordering.",
            SiteActivity.Charcoal=>"Order charcoal at the kiln.",
            SiteActivity.Ore=>"Mine two ore at a quarry.",
            SiteActivity.Flour=>"Check the windmill for flour.",
            SiteActivity.Grain=>"Check the farm for grain.",
            SiteActivity.Seeds=>"Harvest grain to replenish seeds.",
            SiteActivity.Labour=>"Review staffing or free a worker.",
            SiteActivity.Delivery=>"A delivery is already assigned.",
            SiteActivity.Collection=>"A worker is on the way.",
            SiteActivity.Full=>"Make room in shared storage.",
            SiteActivity.Target=>"Raise the target to make more.",
            SiteActivity.Stocked=>"Orders can override the usual limit.",
            SiteActivity.Route=>"Check the route to the door.",
            SiteActivity.Pickup=>"Check haulers at the hauling post.",
            SiteActivity.Paused=>"Resume this site to restart work.",
            SiteActivity.Resting=>"Review the field’s planting policy.",
            SiteActivity.Growing=>"Allow time for the next field task.",
            _=>"Work is underway."
        };

        // Reuse a short list for the visible bars. Never reorder the saved counters.
        readonly int[] shiftOrder=new int[WorkplaceShift.Slots];

        int ShiftBars(WorkplaceShift shift,float x,float y,float width,float space)
        {
            if(shift==null) return 0;
            int count=0,total=0;
            var time=shift.Time;
            for(int i=0;i<time.Length;i++)
            {
                if(time[i]==0) continue;
                total+=time[i];
                int insert=count++;
                while(insert>0 && time[shiftOrder[insert-1]]<time[i])
                {
                    shiftOrder[insert]=shiftOrder[insert-1];
                    insert--;
                }
                shiftOrder[insert]=i;
            }
            if(count==0) return 0;
            int columns=count>6 ? 2 : 1;
            float span=(width+4)/columns-4;
            int rows=(count+columns-1)/columns;
            float height=Mathf.Min(42,space/rows);
            for(int i=0;i<count;i++)
            {
                int ticks=time[shiftOrder[i]];
                var activity=(SiteActivity)shiftOrder[i];
                float left=x+i%columns*(span+4), top=y+(space-height*rows)/2+i/columns*height;
                bool highlight=activity==(page==0 ? shift.Last : (SiteActivity)shiftOrder[0]);
                bool track=height>=30;
                Box(new Rect(left,top,span,height-2),highlight ? Pine : FjordInk,7);
                if(track)
                {
                    Box(new Rect(left+8,top+height-10,span-16,4),Ink,2);
                    Box(new Rect(left+8,top+height-10,Mathf.Max(2,(span-16)*ticks/total),4),highlight ? Gold : Brass,2);
                }
                else Box(new Rect(left,top,Mathf.Max(2,span*ticks/total),height-2),Moss,3);
                Label(left,top,span,height-(track ? 10 : 2),ActivityName(activity)+" · "+ShiftDuration(ticks),
                    columns==1 ? 16 : 14,true,highlight ? Gold : Cream);
            }
            return count;
        }

        void ChainReport(float x,float y,float width,float extra)
        {
            float third=(width-8)/3;
            bool supplies=panel==Panel.Supplies;
            float tab=supplies ? (width-16)/5 : third;
            float banner=Mathf.Max(0,extra-52);
            if(banner>0) Panorama(supplies ? Vista.Smith : Vista.Meadow,new Rect(x,y,width,banner));
            float top=y+banner+(banner>0 ? 6 : 0);
            y+=extra;
            void Stage(int slot,Kind kind,string name)
            {
                var rect=new Rect(x+slot*(tab+4),top,tab,y+44-top);
                bool chosen=chainKind==kind;
                Outline(rect,chosen ? Moss : FjordInk,chosen ? Gold : Brass,11,chosen ? 2 : 1);
                float size=Mathf.Min(tab-6,rect.height-27);
                WorkplaceArt(kind,rect.center.x-size/2,rect.y+3,size);
                Label(rect.x,rect.yMax-25,tab,23,name,supplies ? 14 : 16,true,chosen ? Gold : Cream);
                if(ActionAt(rect,name)) { chainKind=kind; chainSite=0; }
            }
            if(supplies)
            {
                Stage(0,Kind.Woodcutter,"Logs");
                Stage(1,Kind.Sawmill,"Planks");
                Stage(2,Kind.Quarry,"Quarry");
                Stage(3,Kind.Kiln,"Kiln");
                Stage(4,Kind.Blacksmith,"Smith");
            }
            else
            {
                Stage(0,Kind.Farm,"Farm");
                Stage(1,Kind.Windmill,"Windmill");
                Stage(2,Kind.Bakery,"Bakery");
            }
            int count=0,index=-1;
            foreach(var s in town.Sites) if(s.Kind==chainKind) count++;
            if(Button(x,y+51,46,"‹",false,chainSite>0,24)) chainSite--;
            if(Button(x+width-46,y+51,46,"›",false,chainSite+1<count,24)) chainSite++;
            int seen=0;
            for(int i=1;i<town.Sites.Count;i++)
                if(town.Sites[i].Kind==chainKind && seen++==chainSite) { index=i; break; }
            var site=index<0 ? null : town.Sites[index];
            var output=site?.Output ?? ProductionCatalog.Building(chainKind).Product;
            Label(x+46,y+48,width-92,24,site==null ? "No "+BuildingName(chainKind) :
                count==1 ? SiteName(site) : $"{SiteName(site)}   ·   {chainSite+1}/{count}",16,true,Gold);
            string stock=chainKind switch {
                Kind.Kiln=>$"Hall · {town.Available(Good.Log)} logs · {town.Charcoal} charcoal",
                Kind.Blacksmith=>$"{town.Ore} ore · {town.Charcoal} charcoal · {town.Iron} iron",
                Kind.Woodcutter=>$"Hall · {town.Available(Good.Log)} logs · {town.Carried(Good.Log)} carried",
                _=>$"{output} now · {town.Available(output)} stored · {town.Carried(output)} carried" };
            Label(x+46,y+71,width-92,24,stock,14);
            string product=chainKind==Kind.Kiln ? "Charcoal" : chainKind==Kind.Blacksmith ? "Iron" : chainKind==Kind.Quarry ? "Loads" : output.ToString();
            if(compareShifts) ClosedDays(site,product,x,y+101,width);
            else ShiftDetail(site,x,y,width);
            if(Button(x,y+371,third,page==0?"Yesterday":"Today",false,!compareShifts && town.History.Count>0,15)) page=1-page;
            if(Button(x+third+4,y+371,third,compareShifts?"Details":"Compare",compareShifts,size:15)) compareShifts=!compareShifts;
            if(supplies && !chainFromSite && projectPlan.HasValue)
            {
                if(Button(x+2*third+8,y+371,third,"Projects",true,size:15)) Back();
            }
            else if(Button(x+2*third+8,y+371,third,"View site",true,index>=0,15)) SelectSite(index,true);
        }

        // Only the latest observation can suggest a next step. Named workers get first refusal.
        (string Caption,Kind? Supplier,MapCommand Inspector) BreadAction(Site site,SiteActivity delay)
        {
            if(!overview || panel!=Panel.Chain || page!=0 || !site.Complete) return default;
            if(site.Suspended) return ("Review pause",null,MapCommand.None);
            return delay switch {
                SiteActivity.Flour => ("Check windmills",Kind.Windmill,MapCommand.None),
                SiteActivity.Grain => ("Check farms",Kind.Farm,MapCommand.None),
                SiteActivity.Labour when site.Kind==Kind.Farm => ("Review staff",null,MapCommand.FarmStaff),
                SiteActivity.Labour when town.HutWorker(site)!=null => ("Review staff",null,MapCommand.WorkshopStaff),
                SiteActivity.Labour => ("Review work priority",null,MapCommand.Orders),
                SiteActivity.Target => ("Review stock target",null,MapCommand.Orders),
                _ => default
            };
        }

        void ShiftDetail(Site site,float x,float y,float width)
        {
            var day=page==0 ? town.Today : town.Yesterday;
            string meal=day.Diners>0 ? $"{day.Fed} of {day.Diners} fed" : "Supper ahead";
            if(panel==Panel.Supplies)
            {
                int racks=0;
                foreach(var supplier in town.Sites)
                    if(supplier.Kind==Kind.Woodcutter && supplier.Complete) racks+=supplier.Logs;
                meal=chainKind switch {
                    Kind.Sawmill or Kind.Woodcutter=>page==0 ? $"Racks {racks} · Crew {town.CrewSize}" : "Timber",
                    Kind.Kiln=>"1 hall log → 2 charcoal",
                    Kind.Blacksmith=>"2 ore + 1 charcoal",
                    _=>page==0 && site?.CopperOrder==true ? "Copper to hall" : "Quarry loads" };
            }
            Label(x,y+98,width,26,$"Day {town.Day-page}  ·  {meal}  ·  Time at 1×",15,true,Gold);
            Rule(x,y+127,width);
            var shift=page==0 ? site?.Shift : site?.PreviousShift;
            var (action,upstream,inspector)=shift==null ? default : BreadAction(site,shift.Last);
            if(ShiftBars(shift,x,y+134,width,action==null ? 144 : 130)==0)
            {
                string why=site==null ? "No site yet" : !site.Complete ? "Under construction" : "No recorded work for this day";
                Label(x,y+153,width,46,why,18,true,Gold);
                if(site==null && overview && panel==Panel.Chain && page==0)
                {
                    Label(x,y+205,width,32,"Check what comes first for bread.",15);
                    if(Button(x+6,y+249,width-12,"Food options",true,size:16)) FoodHelp();
                }
                else if(site==null && page==0) Label(x,y+208,width,32,"Open Build to plan a "+chainKind+".",15);
            }
            else
            {
                string emphasis=page==0 ? "Last recorded · "+ActivityName(shift.Last) :
                    "Most time · "+ActivityName((SiteActivity)shiftOrder[0]);
                Label(x,y+(action==null ? 281 : 265),width,27,emphasis,17,true,Gold);
                if(action==null)
                {
                    string advice=site.Feeder && !site.Suspended && shift.Last==SiteActivity.Paused ?
                        "Check the feeder’s power supply." : chainKind==Kind.Quarry && shift.Last==SiteActivity.Ore ?
                        "Switch to stone or buy copper at the post." : Advice(shift.Last);
                    Label(x,y+309,width,26,page==0 ? advice : "Check today before changing orders.",15);
                }
                else if(Button(x+6,y+293,width-12,action,true,size:16))
                {
                    if(upstream.HasValue) { chainKind=upstream.Value; chainSite=0; }
                    else
                    {
                        SelectSite(town.Sites.IndexOf(site),true);
                        if(inspector!=MapCommand.None) ExecuteMap(inspector,0);
                    }
                }
            }
            if(site!=null)
            {
                string load=site.ReadyCount==0 ? "Nothing ready" : $"{site.ReadyCount} {site.Ready} ready";
                if(chainKind==Kind.Woodcutter) load=$"Rack {site.Logs}/{Site.LogCapacity}";
                if(chainKind==Kind.Sawmill) load=$"{site.Logs} logs · {site.ReadyCount} planks";
                if(Town.Furnace(chainKind)) load=$"{site.Shift.Made} made today";
                Label(x,y+338,width,26,$"Now · {load} · Gate {site.GateX}, {site.GateZ}",14);
            }
        }
    }
}
