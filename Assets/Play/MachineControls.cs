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
            Machine.Boiler=>"Steam boiler", Machine.Dynamo=>"Steam generator",
            Machine.Engine=>"Mechanical converter",
            _=>"Log generator"
        };

        static string MachinePurpose(Machine kind) => kind switch
        {
            Machine.Workshop=>"Staffed · Faster wire and gears",
            Machine.Battery=>"Stack 3 cells · 120 power-hours each",
            Machine.Boiler=>"Deliver logs to supply nearby converters",
            Machine.Dynamo=>"Needs a boiler and a pole within 6 tiles",
            Machine.Engine=>"Drives five workshop types via adapters",
            _=>"Backup · Burns delivered logs only"
        };

        string MachineHint(YardMachine m)
        {
            if(planning==Machine.Boiler) return "Place within 6 tiles of a steam converter";
            if(planning is Machine.Engine or Machine.Dynamo)
            {
                if(m==null) return "Tap clear ground within 6 tiles of a boiler";
                var boiler=town.BoilerFor(m);
                if(boiler==null) return "No steam · Add a boiler within 6 tiles";
                if(boiler.Suspended) return "Linked boiler is suspended";
                if(planning==Machine.Engine) return "Linked · Fit adapters within 6 tiles";
                return town.PowerGrid().Nearest(m.X,m.Z).HasValue ? "Boiler and pole in reach" : "Boiler linked · Add a pole within 6 tiles";
            }
            if(m==null) return "Tap clear ground within 6 tiles of a pole";
            return town.PowerGrid().Nearest(m.X,m.Z).HasValue ? "Preview connects to the highlighted pole" : "Off grid · Add a pole within 6 tiles";
        }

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

        void InspectMachine(YardMachine pad)
        {
            StartMachine(pad.Kind);
            target=new Vector2Int(pad.X,pad.Z);
            if(pad.Kind is Machine.Engine or Machine.Boiler or Machine.Dynamo)
            {
                world.Focus(pad.X+.5f,pad.Z+.5f);
                world.Pan(narrow ? Vector2.up*(Screen.height*.105f) : Vector2.right*(Screen.width*.16f));
            }
        }

        void PickMachine(Vector2Int cell)
        {
            var pad=town.MachineAt(cell.x,cell.y);
            if(pad!=null)
            {
                InspectMachine(pad);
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
            if(!narrow && planning is Machine.Boiler or Machine.Dynamo or Machine.Engine) x=14;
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
            if(planning is not (Machine.Boiler or Machine.Engine))
                PowerReach(x,y-124,ground ? new Pole(model.X,model.Z) : (Pole?)null,false);
            Card(x,y-124,370,180);
            Label(x+8,y-121,354,32,(remove && model.Twin ? "Twin boiler" : MachineName(planning))+$" · {size}×{size}",20,true,Gold);
            Label(x+6,y-89,358,25,MachinePurpose(planning),16);
            Label(x+6,y-63,358,26,(remove ? returnCell ? "Return 1 cell · " : "Return " : "")+(remove && model.Twin ? "4 planks · 2 gears" : town.MachineCost(planning)),16,true);
            string hint=returnCell ? "Return one empty cell and keep the rest" : remove ? planning==Machine.Boiler && model.Fuel>0 ? "Return whole logs · Remaining heat lost" :
                "Recover equipment and unburnt logs" : MachineHint(model);
            Label(x+6,y-36,358,30,issue ?? hint,15,false,Gold);
            if(Button(x+9,y+3,221,returnCell ? "Recover cell" : remove ? "Recover equipment" : "Build",true,ground && issue==null,16))
            {
                if(town.ChangeMachine(planning,model.X,model.Z,remove))
                {
                    if(remove) Map();
                    else
                    {
                        plannedPad=null;
                        if(planning is Machine.Boiler or Machine.Engine or Machine.Dynamo)
                            InspectMachine(town.MachineAt(model.X,model.Z));
                    }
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
            ManagementIcon(ManagementArt.Battery,x+16,top+2,42);
            Label(x+58,top+4,302,38,$"Battery bank · {m.Cells}/{Town.MaxCells} cells",21,true,Cream,titleFont);
            Label(x+8,top+49,354,26,Flow(m.X,m.Z),16,true,Gold,titleFont);
            Label(x+8,top+76,354,28,$"{state}   ·   Limit {m.Rate}",16,true);
            ManagementGauge(x+16,top+110,338,(float)m.Charge/m.Capacity);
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
                ActionIcon(x+12,y-215,34,MarkArt.Power);
                Label(x+45,y-214,312,32,m.Twin ? "Twin boiler" : MachineName(m.Kind),21,true,Cream,titleFont);
                bool converter=m.Kind is Machine.Engine or Machine.Dynamo;
                var boiler=converter ? town.BoilerFor(m) : null;
                string supply=m.Kind==Machine.Boiler ? $"Up to {(m.Twin ? 40 : 20)} power · 6 tile reach" :
                    m.Kind==Machine.Engine ? "Mechanical drive · 6 tile reach" : Flow(m.X,m.Z);
                Label(x+8,y-181,354,26,supply,16);
                Rule(x+12,y-150,346);
                Label(x+8,y-146,354,31,town.MachineStatus(m),16,true,Gold);
                string details=converter ? boiler==null ? "Add a steam boiler within 6 tiles" :
                    $"Boiler · {boiler.Logs} logs · {boiler.Ordered} ordered" :
                    m.Kind==Machine.Boiler ? $"Logs {m.Logs}/{m.LogLimit} · Ordered {m.Ordered} · Fuel {(float)m.Fuel/Town.PowerHour:0.##} / 20" :
                    m.Kind==Machine.Workshop ?
                    $"Ingots {town.CopperIngots} · Spare planks {town.SparePlanks}" :
                    $"Racked {m.Logs} · Ordered {m.Ordered} · Fuel {(float)m.Fuel/Town.PowerHour:0.##} / 20";
                Label(x+7,y-114,356,28,details,15);
                if(converter)
                {
                    if(boiler==null)
                    {
                        if(Button(x+10,y-70,350,"Place steam boiler",true, size:16)) StartMachine(Machine.Boiler);
                    }
                    else if(Button(x+10,y-70,350,"View linked boiler",size:16))
                    {
                        InspectMachine(boiler);
                    }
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
                    bool expand=m.Kind==Machine.Boiler && !m.Twin;
                    string order=m.OrderSize==1 ? "Deliver 1 log" : m.Logs==m.LogLimit ? "Rack full" : "Deliver 2 logs";
                    if(Button(x+10,y-70,expand ? 141 : 350,order,true,!m.Suspended && m.OrderSize>0,16))
                        if(!town.OrderMachine(m)) Notice("Finish the current delivery first");
                    if(expand && Button(x+157,y-70,203,"Twin · 2 planks + 1 gear",size:15))
                    {
                        string issue=town.TwinIssue(m);
                        if(issue!=null) Notice(issue);
                        else town.AddTwin(m);
                    }
                }
            }
            if(Button(x+9,y+3,112,m.Suspended ? "Resume" : "Suspend",size:16)) town.SuspendMachine(m);
            if(Button(x+127,y+3,116,"Recover",size:16)) reclaiming=true;
            if(Button(x+249,y+3,112,"Done",true)) Map();
        }
    }
}
