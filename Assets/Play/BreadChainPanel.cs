using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Kind chainKind;
        int chainSite;

        static string ActivityName(BreadWork state) => state switch {
            BreadWork.Flour=>"No flour", BreadWork.Grain=>"No grain", BreadWork.Seeds=>"No seeds",
            BreadWork.Bread=>"No bread", BreadWork.Labour=>"No worker", BreadWork.Delivery=>"Delivery",
            BreadWork.Collection=>"Travel", BreadWork.Full=>"Storage full", BreadWork.Target=>"Target met",
            BreadWork.Stocked=>"Well stocked", BreadWork.Route=>"No route", BreadWork.Pickup=>"Await pickup",
            BreadWork.Fieldwork=>"Field work", _=>state.ToString()
        };

        static string Advice(BreadWork state) => state switch {
            BreadWork.Flour=>"Check the windmill for flour.",
            BreadWork.Grain=>"Check the farm for grain.",
            BreadWork.Seeds=>"Harvest grain to replenish seeds.",
            BreadWork.Bread=>"Check bread for the biscuit recipe.",
            BreadWork.Labour=>"Review staffing or free a worker.",
            BreadWork.Delivery=>"A delivery is already assigned.",
            BreadWork.Collection=>"A worker is on the way.",
            BreadWork.Full=>"Make room in shared storage.",
            BreadWork.Target=>"Raise the target to make more.",
            BreadWork.Stocked=>"Orders can override the usual limit.",
            BreadWork.Route=>"Check the route to the door.",
            BreadWork.Pickup=>"Check haulers at the hauling post.",
            BreadWork.Paused=>"Resume this site to restart work.",
            BreadWork.Resting=>"Review the field’s planting policy.",
            BreadWork.Growing=>"Allow time for the next field task.",
            _=>"Work is underway."
        };

        // Reuse a short list for the visible bars. Never reorder the saved counters.
        readonly int[] shiftOrder=new int[BreadShift.Slots];

        int ShiftBars(BreadShift shift,float x,float y,float width)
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
            float height=Mathf.Min(42,144f/rows);
            for(int i=0;i<count;i++)
            {
                int ticks=time[shiftOrder[i]];
                var activity=(BreadWork)shiftOrder[i];
                float left=x+i%columns*(span+4), top=y+(144-height*rows)/2+i/columns*height;
                Box(new Rect(left,top,span,height-2),Walnut,3);
                Box(new Rect(left,top,Mathf.Max(2,span*ticks/total),height-2),Moss,2);
                float seconds=ticks/(20*SimulationClock.ClockRate);
                string duration=seconds<1 ? "<1s" : Mathf.RoundToInt(seconds)+"s";
                Label(left,top,span,height-2,ActivityName(activity)+" · "+duration,columns==1 ? 16 : 14,true,
                    activity==(page==0 ? shift.Last : (BreadWork)shiftOrder[0]) ? Gold : Cream);
            }
            return count;
        }

        void ChainReport(float x,float y,float width)
        {
            float third=(width-8)/3;
            void Stage(int slot,Kind kind,string name)
            {
                if(Button(x+slot*(third+4),y,third,name,chainKind==kind,size:16))
                { chainKind=kind; chainSite=0; }
            }
            Stage(0,Kind.Farm,"Farm");
            Stage(1,Kind.Windmill,"Windmill");
            Stage(2,Kind.Bakery,"Bakery");
            int count=0,index=-1;
            foreach(var s in town.Sites) if(s.Kind==chainKind) count++;
            if(Button(x,y+51,46,"‹",false,chainSite>0,24)) chainSite--;
            if(Button(x+width-46,y+51,46,"›",false,chainSite+1<count,24)) chainSite++;
            int seen=0;
            for(int i=1;i<town.Sites.Count;i++)
                if(town.Sites[i].Kind==chainKind && seen++==chainSite) { index=i; break; }
            var site=index<0 ? null : town.Sites[index];
            var output=ProductionCatalog.Building(chainKind).Product;
            Label(x+46,y+48,width-92,24,site==null ? "No "+chainKind : $"{chainKind} {chainSite+1} of {count}",16,true,Gold);
            Label(x+46,y+71,width-92,24,$"{output} now · {town.Available(output)} stored · {town.Carried(output)} carried",14);
            var day=page==0 ? town.Today : town.Yesterday;
            string meal=day.Diners>0 ? $"{day.Fed} of {day.Diners} fed" : "Supper ahead";
            Label(x,y+98,width,26,$"Day {town.Day-page}  ·  {meal}  ·  Site time at 1×",15,true,Gold);
            Rule(x,y+127,width);
            var shift=page==0 ? site?.Shift : site?.PreviousShift;
            if(ShiftBars(shift,x,y+134,width)==0)
            {
                string why=site==null ? "No site yet" : !site.Complete ? "Under construction" : "No recorded work for this day";
                Label(x,y+153,width,46,why,18,true,Gold);
                if(site==null) Label(x,y+208,width,32,"Open Build to plan a "+chainKind+".",15);
            }
            else
            {
                string emphasis=page==0 ? "Last recorded · "+ActivityName(shift.Last) :
                    "Most time · "+ActivityName((BreadWork)shiftOrder[0]);
                Label(x,y+281,width,27,emphasis,17,true,Gold);
                Label(x,y+309,width,26,page==0 ? Advice(shift.Last) : "Check today before changing orders.",15);
            }
            if(site!=null)
            {
                string load=site.ReadyCount==0 ? "Nothing ready" : $"{site.ReadyCount} {site.Ready} ready";
                Label(x,y+338,width,26,$"Now · {load} · Gate {site.GateX}, {site.GateZ}",14);
            }
            float half=(width-6)/2;
            if(Button(x,y+371,half,page==0?"Yesterday":"Today",false,town.History.Count>0,16)) page=1-page;
            if(Button(x+half+6,y+371,half,"View site",true,index>=0,16)) SelectSite(index,true);
        }
    }
}
