using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool motorPage,steamPage;

        string WindReport => town.WindPower switch { 0=>"Calm",10=>"Breeze",_=>"Strong wind" };
        string PartsStock => $"Planks {town.SparePlanks}   ·   Gears {town.Gears}   ·   Wire {town.Wire}";

        void DistrictMenu(float x,float y,float width)
        {
            town.ReadPowerState();
            float half=(width-8)/2;
            string lights=town.MoonUp ? $"{town.LightsOn} lights on" : "Lights at dusk";
            Label(x,y,width,34,town.Blackout ? "Blackout · Supply disconnected" :
                $"River +{(town.HydroRunning ? Town.RiverOutput : 0)}  ·  {lights}",18,true,Gold);
            if(Button(x,y+36,half,town.RiverOff ? "Start wheel" : "Stop wheel",false,
                town.HydroSite?.Suspended==true && !town.Blackout,16)) town.SetRiver(town.RiverOff);
            if(Button(x+half+8,y+36,half,town.Blackout ? "Restore power" : "Test blackout",town.Blackout,true,16))
                town.SetBlackout(!town.Blackout);
            string reserve=town.CatchServed ? "4 fish sent to village" : town.ChillTicks==0 ? "Catch spoiled" :
                $"4 fish · {(town.ColdRunning ? "Cooling" : "Warming")} · {(float)town.ChillTicks/Town.PowerHour:0.0} h left";
            HouseholdIcon(HouseholdMark.Fish,x+4,y+82,36);
            Label(x+41,y+86,width-43,30,reserve,16,true,Gold);
            if(Button(x,y+119,width,"Send fish to village",false,town.ChillTicks>0 && town.ColdStore!=null,16))
                town.ReleaseCatch();
            Rule(x+12,y+176,width-24);
            Label(x,y+179,width,30,"Find equipment",17,true);
            void Locate(float left,float top,Site s,string name)
            {
                if(!Button(left,top,half,name,false,s!=null,16)) return;
                Map();
                Deselect();
                world.Focus(s.X,s.Z);
                zoom=world.Size=narrow ? 7 : 5;
            }
            Locate(x,y+212,town.HydroSite,"Waterwheel");
            Locate(x+half+8,y+212,town.ColdStore,"Cold store");
            Locate(x,y+262,town.GrainDrive,town.DriveRunning(town.GrainDrive) ? "Grain mill · 2×" : "Grain mill");
            Locate(x+half+8,y+262,town.OvenDrive,town.DriveRunning(town.OvenDrive) ? "Bakery · 2×" : "Bakery");
            Label(x,y+309,width,48,town.HydroSite?.Suspended==false ? "Suspend sawing at the river\nto engage the generator." :
                "Drives double processing speed\nwhile a villager works.",15);
        }

        int gridIndex;
        void PowerMenu(float x,float y,float width)
        {
            int tabs=town.District ? 4 : 3;
            float tab=(width+6)/tabs-6;
            int font=town.District ? 14 : 16;
            if(Button(x,y,tab,ledgerReport==Panel.Power ? "Ledger" : "Build",size:font)) { Back(); return; }
            if(Button(x+tab+6,y,tab,"Machines",page==1,size:font)) page=1;
            if(Button(x+tab*2+12,y,tab,"Networks",page==2,size:font)) page=2;
            if(town.District && Button(x+tab*3+18,y,tab,"District",page==3,size:font)) page=3;
            if(town.District && page==3) { DistrictMenu(x,y+52,width); return; }
            if(page==2) { NetworkReport(x,y+52,width); return; }
            Label(x,y+48,width,28,PartsStock,16,true,Gold);
            bool Option(int row,string name,string purpose,string cost,MarkArt icon)
            {
                var hit=new Rect(x,y+80+row*86,width,81);
                Outline(hit,hit.Contains(pointer) ? Moss : Pine,Line,11,1);
                ActionIcon(x+9,hit.y+18,44,icon);
                var old=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(x+65,hit.y+3,width-69,26,name,18,true,Gold);
                Label(x+65,hit.y+28,width-69,24,purpose,14);
                Label(x+65,hit.y+51,width-69,25,cost,14,true);
                alignment=old;
                return ActionAt(hit,name);
            }
            if(Option(0,"Hall workbench","Make wire and gears by hand","No electricity required",MarkArt.Anvil))
            {
                SelectSite(0,true);
                ExecuteMap(MapCommand.Bench,0);
                return;
            }
            if(Option(1,"Engineering workshop","View building plan",town.MachineCost(Machine.Workshop),MarkArt.Tools))
            {
                Open(Panel.Construct);
                BrowsePlans(PowerGroup);
                ExpandPlan(BuildCount-1);
                return;
            }
            Label(x,y+342,width,62,"Automatic feed · 10 power\nHaulers bring logs and collect planks",16,true,Gold);
            int mill=town.Sites.FindIndex(s=>s.Kind==Kind.Sawmill && s.Complete);
            if(Option(2,mill<0 ? "Find sawmill plans" : "Inspect sawmill","Motor first, then automatic feed","Motor · 1 gear + 1 wire",MarkArt.Logs))
            {
                if(mill>=0) SelectSite(mill,true);
                else { Open(Panel.Construct); BrowsePlans(System.Array.FindIndex(BuildFamilies,f=>System.Array.IndexOf(f.items,(Kind?)Kind.Sawmill)>=0)); }
            }
        }

        void NetworkReport(float x,float y,float width)
        {
            var grid=town.PowerGrid();
            if(grid.Groups==0)
            {
                ActionIcon(x+width/2-26,y+4,52,MarkArt.Power);
                Label(x,y+53,width,40,"No network yet",23,true,Gold);
                Label(x,y+94,width,98,"Make wire and gears at the hall.\nPlace a turbine and a power pole\nwithin "+Town.LeadRange+" tiles of one another.",17);
                if(Button(x+8,y+200,width-16,"See machines")) page=1;
                if(Button(x+8,y+255,width-16,"Connect power")) page=0;
                return;
            }
            gridIndex%=grid.Groups;
            int group=0;
            for(int i=0;i<grid.Poles.Count;i++)
            {
                var post=grid.Poles[i];
                if(grid.GroupAt(post.X,post.Z)!=i || group++!=gridIndex) continue;
                var power=town.PowerAt(post.X,post.Z);
                var store=town.StorageAt(post.X,post.Z);
                Outline(new Rect(x,y+3,width,65),FjordInk,Line,14,1);
                Label(x,y+4,width,36,$"Network {gridIndex+1} of {grid.Groups}",21,true,Gold,titleFont);
                Label(x,y+36,width,28,$"Pole at {post.X}, {post.Z} · {WindReport}",16);
                void LineItem(int row,string name,string amount)
                {
                    float top=y+74+row*45;
                    Box(new Rect(x,top,width,42),row%2==0 ? Pine : FjordInk,9);
                    if(row==3) ManagementIcon(ManagementArt.Battery,x+9,top+3,36);
                    else ActionIcon(x+9,top+3,36,row==0 ? MarkArt.Power : row==1 ? MarkArt.Tools : MarkArt.Work);
                    Label(x+47,top,width*.52f-38,43,name,16);
                    Label(x+width*.53f,top,width*.44f,43,amount,row==3 ? 15 : 18,true,Gold);
                }
                LineItem(0,"Supply",power.Generation.ToString());
                LineItem(1,"Demand",power.Demand.ToString());
                LineItem(2,"In use",power.Used.ToString());
                LineItem(3,"Stored",$"{(float)store.Stored/Town.PowerHour:0.#} power-hours");
                if(power.Demand>0)
                {
                    Box(new Rect(x+5,y+258,width-10,7),Moss,3);
                    if(power.Used>0) Box(new Rect(x+5,y+258,(width-10)*power.Used/power.Demand,7),Gold,3);
                }
                Label(x,y+268,width,39,power.Used<power.Demand ? $"Unmet demand · {power.Demand-power.Used}" :
                    power.Demand==0 ? "No active demand" : "Demand met",16,true);
                if(grid.Groups>1 && Button(x+6,y+315,width-12,"Next network")) gridIndex=(gridIndex+1)%grid.Groups;
                return;
            }
        }

        string Flow(int x,int z)
        {
            if(town.PowerGrid().GroupAt(x,z)<0) return "Off grid · Place a pole within 6 tiles";
            var p=town.PowerAt(x,z);
            return $"Supply {p.Generation}   ·   Demand {p.Demand}   ·   Used {p.Used}";
        }

        void TurbinePanel(float x,float y)
        {
            bool remove=false;
            string issue=null;
            string hint="Tap land or a tower · Pole within 6 tiles";
            Pole? change=null;
            if(target is Vector2Int cell)
            {
                remove=town.HasTurbine(cell.x,cell.y);
                issue=town.TurbineIssue(cell.x,cell.y,remove);
                if(town.Known(cell.x,cell.y)) world.Preview(cell.x,cell.y,Kind.Hall,issue==null);
                else world.HideGarden();
                if(remove || town.TurbineGround(cell.x,cell.y))
                {
                    change=new Pole(cell.x,cell.y);
                    hint=remove ? Flow(cell.x,cell.y) : town.PowerGrid().Nearest(cell.x,cell.y).HasValue ?
                        $"Connects to grid · {WindReport} · +{town.WindPower}" : "Off grid · Add a pole within 6 tiles";
                }
            }
            else world.HideGarden();
            world.ShowTurbine(change,issue==null);
            PowerReach(x,y-101,change,false);
            Card(x,y-101,370,158);
            Label(x+6,y-97,358,30,(remove ? "Recover" : "Wind")+" · 3 planks + 1 gear + 2 wire",18,true,Gold);
            Label(x+6,y-68,358,28,issue ?? hint,16,true);
            Label(x+6,y-40,358,31,remove ? WindReport+" · "+town.WindPower+" power" : PartsStock,15);
            if(Button(x+9,y+3,221,remove ? "Remove turbine" : "Build turbine",true,change.HasValue && issue==null))
            {
                var p=change.Value;
                if(town.ChangeTurbine(p.X,p.Z,remove)) target=null;
                return;
            }
            if(Button(x+237,y+3,124,target.HasValue ? "Cancel" : "Done"))
            {
                if(target.HasValue) target=null;
                else Map();
            }
        }

        void AdapterPanel(Site s,float x,float y)
        {
            var engine=town.EngineFor(s);
            var boiler=engine==null ? null : town.BoilerFor(engine);
            string issue=town.AdapterIssue(s,s.Adapter);
            string source=engine==null ? "Add a mechanical converter within 6 tiles" :
                engine.Suspended ? "Resume the mechanical converter" :
                boiler==null ? "Converter needs a boiler within 6 tiles" :
                boiler.Suspended ? "Resume the steam boiler" :
                boiler.Fuel==0 && boiler.Logs==0 ? "Supply logs at the linked boiler" :
                town.AdapterRunning(s) ? "Running on steam" : "Linked to a supplied converter";
            Label(x,y+5,336,39,BuildingName(s.Kind)+" drive",23,true,Gold);
            Label(x+4,y+55,328,30,s.Adapter ? "Steam adapter fitted" : "Steam adapter",18,true);
            Label(x+4,y+86,328,36,source,15,true,Gold);
            Label(x+4,y+124,328,38,"Workers can continue without steam",15);
            Rule(x+12,y+168,312);
            Label(x+4,y+172,328,26,s.Adapter ? "Returns 1 gear" : "Costs 1 gear",16,true);
            Label(x+4,y+199,328,28,issue ?? $"Village · {town.Gears} gears",15);
            if(Button(x+10,y+232,316,s.Adapter ? "Recover adapter" : "Fit adapter",true,issue==null,16))
            {
                town.ChangeAdapter(s,s.Adapter);
                return;
            }
            if(engine!=null && Button(x+10,y+284,190,"View converter",size:16))
            {
                InspectMachine(engine);
                return;
            }
            if(Button(x+207,y+284,119,"Back",size:16))
            {
                if((s.Kind is Kind.Sawmill or Kind.Blacksmith) && !s.Adapter) steamPage=false;
                else motorPage=false;
            }
        }

        void MotorPanel(Site mill)
        {
            float x=steamPage && !narrow ? 14 : W/2-168,y=H-363;
            HudPanel(x,y,336,340,50);
            if(steamPage) { AdapterPanel(mill,x,y); return; }
            ManagementIcon(ManagementArt.Motor,x+14,y+3,44);
            if(mill.Kind==Kind.Blacksmith)
            {
                bool remove=mill.Motor;
                string problem=town.MotorIssue(mill,remove);
                string fallback=town.ForgeWheel(mill) ? "Waterwheel" : "Treadle";
                Label(x+55,y+5,270,39,"Forge drive",23,true,Cream,titleFont);
                Label(x+4,y+52,328,32,town.MotorRunning(mill) ? "Electric hammer running" :
                    fallback+(remove ? " · Motor on standby" : " drive"),17,true,Gold);
                Label(x+4,y+84,328,26,Flow(mill.X,mill.Z),15,true,Gold,titleFont);
                Label(x+4,y+110,328,26,"10 power doubles the smith’s pace",16);
                Label(x+4,y+136,328,26,"The smith keeps working without power",15);
                Rule(x+12,y+168,312);
                Label(x+4,y+172,328,26,"Motor · 1 gear + 1 wire",16,true);
                Label(x+4,y+199,328,28,problem ?? $"Gears {town.Gears}   ·   Wire {town.Wire}",15);
                if(Button(x+10,y+232,316,remove ? "Recover motor" : "Install motor",true,problem==null,16))
                    town.ChangeMotor(mill,remove);
                if(!remove && Button(x+10,y+284,190,"Steam adapter",size:16))
                {
                    steamPage=true;
                    FrameWork(mill.X,mill.Z);
                }
                if(Button(x+207,y+284,119,"Back",size:16)) motorPage=false;
                return;
            }
            Label(x+55,y+5,270,39,mill.Feeder ? "Automatic sawmill" : "Sawmill drive",23,true,Cream,titleFont);
            bool linked=town.PowerGrid().Nearest(mill.X,mill.Z).HasValue;
            string drive=town.MillBank(mill.X,mill.Z,mill.Facing)==0 ? "Treadle" : "Waterwheel";
            var sawyer=mill.Feeder ? null : town.SawOperator(mill);
            float ratio=town.MotorSpeed(mill);
            bool powered=ratio>1;
            bool held=mill.Feeder && !mill.Suspended && mill.FeedTicks>0 && !powered;
            int progress=100*mill.FeedTicks/Town.FeedDuration;
            string status=mill.Suspended ? "Suspended" :
                mill.Feeder ? mill.ReadyCount>0 ? "Waiting for plank collection" :
                    mill.Logs==0 ? "Waiting for logs" : powered ?
                    $"Feeding saw · {progress}%" :
                    held ? $"No power · Cut held at {progress}%" :
                    town.NeedsFeederPower(mill) ? "Waiting for power" : "Check target and storage" :
                powered ? $"{sawyer.Name} · Motor {ratio:0.#}×" :
                sawyer!=null ? $"{sawyer.Name} · "+(sawyer.SawBoost==0 ? "Millwrights" : drive+" only") :
                !mill.Motor ? "Fit a motor for powered cutting" :
                town.RiverCraft==RegionalCraft.Millwrights ? "Millwrights · Motor on standby" :
                !linked ? drive+" · No connection" :
                town.PowerAt(mill.X,mill.Z).Generation==0 ? drive+" · No supply" :
                mill.Logs==0 ? "Waiting for a log" : "Motor ready · Needs operator or power";
            Label(x+4,y+52,328,32,status,17,true,Gold);
            Label(x+4,y+84,328,26,$"Logs {mill.Logs}/{town.MillCapacity}   ·   Planks ready {mill.ReadyCount}",16);
            Label(x+4,y+110,328,26,Flow(mill.X,mill.Z),15,true,Gold,titleFont);
            Label(x+4,y+136,328,26,WindReport+" · Drive needs 10 power",15);
            Rule(x+12,y+168,312);
            string issue=mill.Motor ? town.FeederIssue(mill,mill.Feeder) : town.MotorIssue(mill,false);
            Label(x+4,y+172,328,26,mill.Motor ? "Feeder · 2 gears + 1 brass + 1 wire" : "Motor · 1 gear + 1 wire",16,true);
            Label(x+4,y+199,328,28,held ? "Restore power to finish this log" : issue ?? (mill.Motor ? "No operator · Haulers still required" : "An operator can work without power"),15);
            if(Button(x+10,y+232,316,mill.Feeder ? "Recover feeder" : mill.Motor ? "Install feeder" : "Install motor",true,issue==null,16))
            {
                if(mill.Motor) town.ChangeFeeder(mill,mill.Feeder);
                else town.ChangeMotor(mill,false);
                return;
            }
            if(!mill.Motor && Button(x+10,y+284,190,"Steam adapter",size:16))
            {
                steamPage=true;
                FrameWork(mill.X,mill.Z);
            }
            if(mill.Motor && !mill.Feeder && Button(x+10,y+284,190,"Recover motor",false,town.MotorIssue(mill,true)==null,16))
                town.ChangeMotor(mill,true);
            if(Button(x+207,y+284,119,"Back",size:16)) motorPage=false;
        }
    }
}
