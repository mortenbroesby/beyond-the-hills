using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void FrameWork(int x,int z)
        {
            world.Focus(x,z);
            world.Size=zoom=narrow ? 5 : 4;
            world.Pan(narrow ? Vector2.up*(Screen.height*.15f) : Vector2.right*(Screen.width*.12f));
        }

        bool staffingFarm,staffHarvest;

        void FieldStaffing(Site farm,float x,float y)
        {
            void Role(float left,bool harvest)
            {
                string name=town.HutWorker(farm,harvest)?.Name ?? "Automatic";
                SiteButton(harvest ? MapCommand.Harvester : MapCommand.Farmer,left,y+94,155,(harvest?"Harvest":"Sow & tend")+"\n"+name,staffHarvest==harvest,size:15);
            }
            Role(x,false);
            Role(x+161,true);
            StaffPicker(x,y,staffHarvest ? "Choose harvester" : "Choose farmer");
            SiteButton(MapCommand.AutoFarm,x,y+200,155,"Automatic",town.HutWorker(farm,staffHarvest)==null);
            SiteButton(MapCommand.DoneFarm,x+161,y+200,155,"Done");
        }

        bool editingField;
        readonly System.Collections.Generic.List<(int X,int Z)> painted=new();
        bool paintBarley,paintStroke;
        string fieldIssue;

        void FrameField(Site farm)
        {
            float cx=0,cz=0;
            foreach(var p in farm.Field) { cx+=p.X; cz+=p.Z; }
            world.Focus(cx/farm.Field.Length,cz/farm.Field.Length);
            world.Size=zoom=narrow ? 8 : 5;
            world.Pan(narrow ? Vector2.up*(Screen.height*.16f) : Vector2.right*(Screen.width*.22f));
        }

        static string PolicyName(Planting policy) => policy switch
        {
            Planting.Once=>"One round", Planting.Finish=>"Finish crops", _=>"Repeat"
        };

        void FieldOrders(Site farm,float x,float y)
        {
            SiteButton(MapCommand.Wheat,x,y+94,155,"Paint wheat",!farm.SowBarley,farm.Field.Length<Town.FieldLimit,16);
            SiteButton(MapCommand.Barley,x+161,y+94,155,"Paint barley",farm.SowBarley,farm.Field.Length<Town.FieldLimit,16);
            SiteButton(MapCommand.Sow,x,y+147,155,farm.SowFirst?"Sow first":"Harvest first",farm.SowFirst,size:16);
            SiteButton(MapCommand.Planting,x+161,y+147,155,PolicyName(farm.Policy),size:16);
            SiteButton(MapCommand.Land,x,y+200,155,"Release land",false,farm.Extended,16);
            SiteButton(MapCommand.DoneFields,x+161,y+200,155,"Done");
        }

        void BeginPaint(Site farm,bool barley)
        {
            if(farm.Field.Length>=Town.FieldLimit) { Notice("Finish crops and release land first"); return; }
            tool=Tool.Field;
            paintBarley=barley;
            target=null;
            painted.Clear();
            fieldIssue=null;
            world.Focus(farm.GateX,farm.GateZ);
            world.Size=zoom=narrow ? 11 : 8;
        }

        CropSquare[] PaintPlan() => painted.ConvertAll(p=>new CropSquare(p.X,p.Z,paintBarley)).ToArray();

        void PaintLine(Vector2Int from,Vector2Int to)
        {
            int steps=Mathf.Max(1,Mathf.Max(Mathf.Abs(to.x-from.x),Mathf.Abs(to.y-from.y)));
            for(int i=0;i<=steps;i++)
                Paint(Vector2Int.RoundToInt(Vector2.Lerp(from,to,(float)i/steps)),false);
        }

        void Paint(Vector2Int cell,bool toggle)
        {
            var square=(cell.x,cell.y);
            int i=painted.IndexOf(square);
            if(i>=0)
            {
                if(!toggle) return;
                painted.RemoveAt(i);
            }
            else
            {
                painted.Add(square);
                fieldIssue=town.FieldIssue(site,PaintPlan());
                if(fieldIssue!=null) { painted.RemoveAt(painted.Count-1); return; }
            }
            fieldIssue=null;
            world.ShowSquares(painted,true,false);
        }

        void FieldControls(float x,float y)
        {
            int remaining=Town.FieldLimit-town.Sites[site].Field.Length;
            bool ready=painted.Count>0;
            PanelSurface(new Rect(x,y-66,370,122));
            int fertile=0;
            foreach(var p in painted) if(town.RiverSoil(p)) fertile++;
            Label(x,y-62,370,28,(paintBarley?"Barley":"Wheat")+$" · {painted.Count}/{remaining} squares · {fertile} fertile",18,true,Gold);
            Label(x,y-34,370,31,fieldIssue ?? (ready ? "Tap again to undo · 1 seed per square" :
                "Tap or drag within 6 tiles of the door"),16);
            if(Button(x+6,y+4,148,"Confirm",true,ready)) ConfirmTool();
            if(Button(x+160,y+4,98,"Reset",false,ready,16)) { painted.Clear(); fieldIssue=null; world.HidePreview(); }
            if(Button(x+264,y+4,100,"Cancel",size:16)) Map();
        }

        void FieldReport(Site farm,float x,float y)
        {
            string Crop(int index)
            {
                int n=farm.Beds[index];
                if(n==0) return "Empty";
                if(n==Site.Ripe) return "Ripe";
                if(n==Site.NeedsCare) return "Needs care";
                string stage=n<Site.NeedsCare ? "Shoots" : "Tended";
                return $"{stage} · {SimulationClock.NormalSeconds(town.FieldTicks(farm,index))}s";
            }
            int river=0;
            for(int i=0;i<farm.Beds.Length;i++)
                if(town.RiverSoil(farm.BedAt(i))) river++;
            if(farm.Extended || farm.SowBarley || farm.BarleyBeds!=0 || farm.Policy!=Planting.Repeat)
            {
                int ripe=0,care=0,planted=0;
                for(int i=0;i<farm.Beds.Length;i++)
                {
                    if(farm.Beds[i]>0) planted++;
                    if(farm.Beds[i]==Site.Ripe) ripe++;
                    if(farm.Beds[i]==Site.NeedsCare && !farm.IsBarley(i)) care++;
                }
                Label(x,y+91,316,24,$"{planted}/{farm.Beds.Length} sown  ·  {care} need care  ·  {ripe} ripe",16,true,Gold);
                Label(x,y+115,316,27,$"{PolicyName(farm.Policy)}  ·  Gate {farm.ReadyCount}/1  ·  {town.GrainSeeds} seeds · {river} fertile",14);
                return;
            }
            Label(x,y+91,316,24,$"1  {Crop(0)}     2  {Crop(1)}",16,true,Gold);
            Label(x,y+115,316,27,$"Gate {farm.ReadyCount}/1  ·  Hall {town.Available(Good.Grain)} grain  ·  {town.GrainSeeds} seeds · {river} fertile",14);
        }
    }
}
