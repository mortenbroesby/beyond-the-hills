using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Machine planning;
        bool reclaiming;
        YardMachine plannedPad;

        static string MachineName(Machine kind) => kind switch
        {
            Machine.Workshop=>"Engineering workshop", Machine.Battery=>"Battery bank",
            Machine.Generator=>"Log generator", _=>"Plank factory"
        };

        static string MachinePurpose(Machine kind) => kind switch
        {
            Machine.Workshop=>"Staffed · Faster wire and gears",
            Machine.Battery=>"Stores surplus · 120 power-hours",
            Machine.Generator=>"Backup · Burns delivered logs only",
            _=>"Automated saw · Requires haulers"
        };

        void StartMachine(Machine kind)
        {
            Map();
            Deselect();
            tool=Tool.Machinery;
            planning=kind;
            reclaiming=false;
            plannedPad=null;
            toast="";
        }

        void PickMachine(Vector2Int cell)
        {
            var pad=town.MachineAt(cell.x,cell.y);
            if(pad!=null)
            {
                StartMachine(pad.Kind);
                target=new Vector2Int(pad.X,pad.Z);
                return;
            }
            if(target is Vector2Int prior && town.MachineAt(prior.x,prior.y)!=null)
            {
                Map();
                return;
            }
            target=cell;
            plannedPad=new YardMachine{Kind=planning,X=cell.x,Z=cell.y};
            toast="";
        }

        void MachinePanel(float x,float y)
        {
            var pad=target is Vector2Int cell ? town.MachineAt(cell.x,cell.y) : null;
            if(pad!=null && !reclaiming)
            {
                world.ShowMachine(null,true,false);
                OperateMachine(pad,x,y);
                return;
            }
            bool remove=pad!=null;
            var model=remove ? pad : plannedPad;
            string issue=model==null ? null : town.MachineIssue(planning,model.X,model.Z,remove);
            bool ground=remove || model!=null && town.MachineGround(planning,model.X,model.Z);
            world.ShowMachine(ground ? model : null,issue==null,remove);
            if(!ground && model!=null && town.Known(model.X,model.Z))
                world.ShowMachineBounds(planning,model.X,model.Z);
            int size=Town.MachineSize(planning);
            PowerReach(x,y-124,ground ? new Pole(model.X,model.Z) : (Pole?)null,false);
            Card(x,y-124,370,180);
            Label(x+8,y-121,354,32,MachineName(planning)+$" · {size}×{size}",20,true,Gold);
            Label(x+6,y-89,358,25,MachinePurpose(planning),16);
            Label(x+6,y-63,358,26,(remove ? "Return " : "")+town.MachineCost(planning),16,true);
            string hint=remove ? "Recover equipment and unburnt logs" : model==null ? "Tap clear ground within 6 tiles of a pole" :
                town.PowerGrid().Nearest(model.X,model.Z).HasValue ? "Preview connects to the highlighted pole" : "Off grid · Add a pole within 6 tiles";
            Label(x+6,y-36,358,30,issue ?? hint,15,false,Gold);
            if(Button(x+9,y+3,221,remove ? "Recover equipment" : "Build",true,ground && issue==null,16))
            {
                if(town.ChangeMachine(planning,model.X,model.Z,remove))
                {
                    if(remove) Map();
                    else plannedPad=null;
                }
                return;
            }
            if(Button(x+237,y+3,124,"Cancel"))
            {
                if(remove) reclaiming=false;
                else Map();
            }
        }

        void OperateMachine(YardMachine m,float x,float y)
        {
            Card(x,y-217,370,273);
            Label(x+8,y-214,354,32,MachineName(m.Kind),21,true,Gold);
            Label(x+8,y-181,354,26,Flow(m.X,m.Z),16);
            Rule(x+12,y-150,346);
            Label(x+8,y-146,354,31,town.MachineStatus(m),16,true,Gold);
            string details=m.Kind switch {
                Machine.Workshop=>$"Ingots {town.CopperIngots} · Spare planks {town.SparePlanks}",
                Machine.Factory=>$"Logs {m.Logs} · Boards waiting {m.Boards} · Haulers {town.Haulers}",
                Machine.Generator=>$"Racked {m.Logs} · Ordered {m.Ordered} · Fuel {(float)m.Fuel/Town.PowerHour:0.##} / 20",
                _=>$"Stored {(float)m.Charge/Town.PowerHour:0.##} / 120 · Rate limit 20"
            };
            Label(x+7,y-114,356,28,details,15);
            if(m.Kind==Machine.Battery)
            {
                var store=town.StorageAt(m.X,m.Z);
                string report=store.Hours>0 ? $"Grid reserve · {store.Hours:0.##} h at current deficit" :
                    store.Spilled>0 ? $"Excess wind · {store.Spilled} unused" : "Discharges before logs burn";
                Label(x+6,y-79,358,35,report,16,true);
                Box(new Rect(x+16,y-34,338,6),Moss,0);
                if(m.Charge>0) Box(new Rect(x+16,y-34,338f*m.Charge/Town.BankCapacity,6),Gold,0);
            }
            else if(m.Ordered>0 || m.Batch!=HandBatch.None)
            {
                if(Button(x+10,y-70,350,"Cancel order",false,m.Ticks==0,16))
                    if(!town.CancelMachineOrder(m)) Notice("Delivery already underway");
            }
            else if(m.Kind==Machine.Workshop)
            {
                if(Button(x+9,y-70,173,"Draw 4 wire",true,!m.Suspended,16)) town.OrderMachine(m,HandBatch.Wire);
                if(Button(x+188,y-70,173,"Carve 1 gear",true,!m.Suspended,16)) town.OrderMachine(m,HandBatch.Gear);
            }
            else
            {
                bool fuel=m.Kind==Machine.Generator;
                if(Button(x+10,y-70,350,fuel ? "Deliver 2 logs" : "Cut 1 log",true,!m.Suspended && m.Logs==0 && m.Ticks==0 && m.Boards==0,16))
                    if(!town.OrderMachine(m)) Notice("Finish the current delivery first");
            }
            if(Button(x+9,y+3,112,m.Suspended ? "Resume" : "Suspend",size:16)) town.SuspendMachine(m);
            if(Button(x+127,y+3,116,"Recover",size:16)) reclaiming=true;
            if(Button(x+249,y+3,112,"Done",true)) Map();
        }
    }
}
