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
            _=>"Log generator"
        };

        static string MachinePurpose(Machine kind) => kind switch
        {
            Machine.Workshop=>"Staffed · Faster wire and gears",
            Machine.Battery=>"Stack 3 cells · 120 power-hours each",
            _=>"Backup · Burns delivered logs only"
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
            bool returnCell=remove && planning==Machine.Battery;
            int size=Town.MachineSize(planning);
            PowerReach(x,y-124,ground ? new Pole(model.X,model.Z) : (Pole?)null,false);
            Card(x,y-124,370,180);
            Label(x+8,y-121,354,32,MachineName(planning)+$" · {size}×{size}",20,true,Gold);
            Label(x+6,y-89,358,25,MachinePurpose(planning),16);
            Label(x+6,y-63,358,26,(remove ? returnCell ? "Return 1 cell · " : "Return " : "")+town.MachineCost(planning),16,true);
            string hint=returnCell ? "Return one empty cell and keep the rest" : remove ? "Recover equipment and unburnt logs" : model==null ? "Tap clear ground within 6 tiles of a pole" :
                town.PowerGrid().Nearest(model.X,model.Z).HasValue ? "Preview connects to the highlighted pole" : "Off grid · Add a pole within 6 tiles";
            Label(x+6,y-36,358,30,issue ?? hint,15,false,Gold);
            if(Button(x+9,y+3,221,returnCell ? "Recover cell" : remove ? "Recover equipment" : "Build",true,ground && issue==null,16))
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

        void BatteryPanel(YardMachine m,float x,float y)
        {
            float top=y-283;
            HudPanel(x,top,370,339,46);
            int flow=town.BatteryFlow(m);
            var grid=town.StorageAt(m.X,m.Z);
            string state=flow>0 ? $"Charging · +{flow}" : flow<0 ? $"Supplying · {-flow}" : town.MachineStatus(m);
            Label(x+8,top+4,354,38,$"Battery bank · {m.Cells}/{Town.MaxCells} cells",20,true,Gold);
            Label(x+8,top+49,354,26,Flow(m.X,m.Z),16);
            Label(x+8,top+76,354,28,$"{state}   ·   Limit {m.Rate}",16,true);
            Inset(new Rect(x+16,top+111,338,12),Walnut);
            if(m.Charge>0) Box(new Rect(x+16,top+111,338f*m.Charge/m.Capacity,12),Gold,3);
            if(m.Protected) Box(new Rect(x+99,top+107,3,20),Cream,1);
            Label(x+6,top+126,358,26,$"{(float)m.Charge/Town.PowerHour:0.#} / {m.Capacity/Town.PowerHour} power-hours",16,true);
            string estimate=town.Blackout ? "Blackout · Battery isolated" : town.PowerGrid().GroupAt(m.X,m.Z)<0 ? "Connect to see the grid reserve" :
                grid.Hours>0 ? $"Grid reserve · {grid.Hours:0.##} h at current use" :
                grid.Spilled>0 ? $"Excess power · {grid.Spilled} unused" :
                flow>0 ? "Storing surplus power" : "Grid reserve · No sustained draw";
            Label(x+5,top+153,360,26,estimate,15);
            if(Button(x+10,top+184,350,m.Protected ? "Feeder reserve · 25% · On" : "Reserve 25% for feeders · Off",m.Protected,size:16))
                m.Protected=!m.Protected;
            string issue=town.CellIssue(m);
            if(Button(x+10,top+235,112,"Add cell",false,issue==null,16)) town.StackCell(m);
            Label(x+127,top+233,233,46,issue ?? "1 plank · 1 zinc · 1 wire",14,true,Gold);
        }

        void OperateMachine(YardMachine m,float x,float y)
        {
            if(m.Kind==Machine.Battery) BatteryPanel(m,x,y);
            else
            {
                Card(x,y-217,370,273);
                Label(x+8,y-214,354,32,MachineName(m.Kind),21,true,Gold);
                Label(x+8,y-181,354,26,Flow(m.X,m.Z),16);
                Rule(x+12,y-150,346);
                Label(x+8,y-146,354,31,town.MachineStatus(m),16,true,Gold);
                string details=m.Kind==Machine.Workshop ?
                    $"Ingots {town.CopperIngots} · Spare planks {town.SparePlanks}" :
                    $"Racked {m.Logs} · Ordered {m.Ordered} · Fuel {(float)m.Fuel/Town.PowerHour:0.##} / 20";
                Label(x+7,y-114,356,28,details,15);
                if(m.Ordered>0 || m.Batch!=HandBatch.None)
                {
                    if(Button(x+10,y-70,350,"Cancel order",false,m.Ticks==0,16))
                        if(!town.CancelMachineOrder(m)) Notice("Delivery already underway");
                }
                else if(m.Kind==Machine.Workshop)
                {
                    if(Button(x+9,y-70,173,"Draw 4 wire",true,!m.Suspended,16)) town.OrderMachine(m,HandBatch.Wire);
                    if(Button(x+188,y-70,173,"Carve 1 gear",true,!m.Suspended,16)) town.OrderMachine(m,HandBatch.Gear);
                }
                else if(Button(x+10,y-70,350,"Deliver 2 logs",true,!m.Suspended && m.Logs==0,16))
                    if(!town.OrderMachine(m)) Notice("Finish the current delivery first");
            }
            if(Button(x+9,y+3,112,m.Suspended ? "Resume" : "Suspend",size:16)) town.SuspendMachine(m);
            if(Button(x+127,y+3,116,"Recover",size:16)) reclaiming=true;
            if(Button(x+249,y+3,112,"Done",true)) Map();
        }
    }
}
