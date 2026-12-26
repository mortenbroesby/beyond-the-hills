using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool motorPage;

        string WindReport => town.WindPower switch { 0=>"Calm",10=>"Breeze",_=>"Strong wind" };
        string PartsStock => $"Planks {town.SparePlanks}   ·   Gears {town.Gears}   ·   Wire {town.Wire}";

        void PowerMenu(float x,float y,float width)
        {
            Label(x,y,width,32,WindReport+" · "+town.WindPower+" power per turbine",18,true,Gold);
            Label(x,y+34,width,26,PartsStock,16);
            Rule(x+9,y+68,width-18);
            if(Button(x+6,y+82,width-12,"Power poles",true)) { PoleMode(); return; }
            Label(x,y+130,width,32,"1 plank + 1 wire · Reach 8 tiles",16);
            if(Button(x+6,y+170,width-12,"Wind turbine",true))
            {
                Map();
                Deselect();
                tool=Tool.Wind;
                toast="";
                return;
            }
            Label(x,y+217,width,32,"3 planks + 1 gear + 2 wire",16);
            Rule(x+9,y+257,width-18);
            Label(x,y+268,width,34,"Sawmill motor",20,true,Gold);
            Label(x,y+303,width,80,"Select a finished sawmill → Fit motor.\n1 gear + 1 wire · Uses 10 power\nKeep both machines within 6 tiles of a pole.",15);
            Label(x,y+390,width,29,$"Grids {town.PowerGrid().Groups}   ·   Turbines {town.Turbines.Count}",16,true,Gold);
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

        void MotorPanel(Site mill)
        {
            float x=W/2-168,y=H-289;
            HudPanel(x,y,336,266,52);
            Label(x,y+6,336,39,"Sawmill drive",23,true,Gold);
            var issue=town.MotorIssue(mill,mill.Motor);
            var grid=town.PowerGrid();
            bool linked=grid.Nearest(mill.X,mill.Z).HasValue;
            string drive=town.MillBank(mill.X,mill.Z,mill.Facing)==0 ? "Treadle" : "Waterwheel";
            string status=!mill.Motor ? "Fit a motor for twice hand speed" :
                mill.Suspended ? "Suspended" :
                town.MotorRunning(mill) ? "Motor running · 2× hand speed" :
                town.RiverCraft==RegionalCraft.Millwrights ? "Millwrights · Motor on standby" :
                !linked ? drive+" · No connection" :
                town.PowerAt(mill.X,mill.Z).Generation==0 ? drive+" · No supply" :
                mill.Logs==0 ? "Waiting for a log" : "Motor ready · Needs operator or power";
            Label(x+4,y+56,328,34,status,17,true,Gold);
            Label(x+4,y+91,328,30,Flow(mill.X,mill.Z),16);
            Label(x+4,y+121,328,26,WindReport+" · Motor needs 10 power",15);
            Label(x+4,y+150,328,26,(mill.Motor ? "Recover" : "Cost")+" · 1 gear + 1 wire",16,true);
            Label(x+4,y+177,328,27,issue ?? (mill.Motor ? "Automatic fallback · "+drive : PartsStock),15);
            if(Button(x+10,y+211,202,mill.Motor ? "Recover motor" : "Install motor",true,issue==null,16))
            {
                town.ChangeMotor(mill,mill.Motor);
                return;
            }
            if(Button(x+219,y+211,107,"Back",size:16)) motorPage=false;
        }
    }
}
