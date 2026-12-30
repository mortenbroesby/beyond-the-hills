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
            y+=RosterHeight;
            SiteButton(MapCommand.AutoFarm,x,y+200,98,"Automatic",town.HutWorker(farm,staffHarvest)==null,size:15);
            SiteButton(MapCommand.FarmCrew,x+103,y+200,104,$"Crew · {farm.FieldCrew}",size:16);
            SiteButton(MapCommand.DoneFarm,x+212,y+200,104,"Done");
        }

        bool editingField;
        readonly System.Collections.Generic.List<(int X,int Z)> painted=new();
        Crop paintCrop;
        bool paintStroke,panField;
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
            SiteButton(MapCommand.Wheat,x,y+94,155,"Paint wheat",size:16);
            SiteButton(MapCommand.Barley,x+161,y+94,155,"Paint barley",size:16);
            bool taught=town.FarmTurnips;
            float width=taught ? 102 : 155;
            SiteButton(MapCommand.Carrot,x,y+169,width,taught ? "Carrots" : "Paint carrots",size:16);
            SiteButton(MapCommand.Potato,x+width+(taught ? 5 : 6),y+169,width,taught ? "Potatoes" : "Paint potatoes",size:16);
            if(taught) SiteButton(MapCommand.Turnip,x+214,y+169,width,"Turnips",size:16);
            Label(x,y+240,155,25,"Work order",15,true,Gold,titleFont);
            Label(x+161,y+240,155,25,"Planting",15,true,Gold,titleFont);
            y+=66;
            SiteButton(MapCommand.Sow,x,y+200,155,farm.SowFirst?"Sow first":"Harvest first",farm.SowFirst,size:16);
            SiteButton(MapCommand.Planting,x+161,y+200,155,PolicyName(farm.Policy),size:16);
            SiteButton(MapCommand.Land,x,y+253,155,"Release land",false,farm.Extended,16);
            SiteButton(MapCommand.DoneFields,x+161,y+253,155,"Done",true);
        }

        WoodOrder woodBrush;
        bool allCuts;
        bool PaintingWood => town.Sites[site].Kind is Kind.Woodcutter or Kind.Forester;

        void BeginWood(WoodOrder order,bool unrestricted=false)
        {
            woodBrush=order;
            allCuts=unrestricted;
            if(tool!=Tool.Field) BeginPaint(town.Sites[site],Crop.Wheat);
            else { painted.Clear(); fieldIssue=null; }
            DrawWoodPlan();
        }

        void DrawWoodPlan()
        {
            var workplace=town.Sites[site];
            bool lodge=workplace.Kind==Kind.Forester;
            var cells=new System.Collections.Generic.List<(int X,int Z)>(painted);
            foreach(var p in lodge ? workplace.Grove : town.TimberMarks)
                if(woodBrush==WoodOrder.Release || p.Order==woodBrush ||
                    (woodBrush==WoodOrder.Unprotect && p.Order==WoodOrder.Protect))
                    cells.Add((p.X,p.Z));
            world.ShowSquares(cells,true,false,painted.Count);
            if(lodge)
            {
                world.FarmRange(workplace);
                world.PreviewTrees(cells,woodBrush);
            }
        }

        void WoodlandControls(float x,float y)
        {
            bool lodge=town.Sites[site].Kind==Kind.Forester;
            bool ready=painted.Count>0 || allCuts;
            PanelSurface(new Rect(x,y-158,370,214));
            if(!lodge)
            {
                var wood=town.TimberOutlook();
                Label(x,y-157,370,22,$"Logs · {wood.Hall} stored · {wood.Rack} on racks · {wood.Used} used today",15,true,Gold);
                string next=wood.Next>0 ? $" · Next in {wood.Next}s" : "";
                Label(x,y-135,370,22,$"{wood.Ready} ready to cut · {wood.Growing} growing"+next,15);
            }
            void Choice(int i,int n,WoodOrder order,string title,bool all=false)
            {
                float width=360f/n;
                bool selected=woodBrush==order && allCuts==all;
                bool enabled=selected || (painted.Count==0 && (!all || town.LimitCutting));
                float left=x+7+i*width;
                if(!lodge)
                {
                    if(Button(left,y-109,width-4,title,selected,enabled,15) && !selected) BeginWood(order,all);
                    return;
                }
                var card=new Rect(left,y-150,width-4,83);
                bool clicked=enabled && ActionAt(card,title);
                bool hot=enabled && card.Contains(pointer);
                Color tint=selected ? Ink : !enabled ? new Color32(149,161,171,255) : hot ? Gold : Cream;
                Outline(card,selected ? Gold : Ink,selected || hot ? Gold : Line,12);
                if(order==WoodOrder.Release)
                    Label(left,y-146,width-4,47,"−",34,true,tint);
                else
                {
                    var icon=world.TreeProfile(order);
                    Sprite(new Rect(card.center.x-25,y-147,50,50),icon,new Rect(0,0,icon.width,icon.height),tint);
                }
                Label(left,y-96,width-4,26,title,order==WoodOrder.Release ? 13 : 15,true,tint);
                if(clicked && !selected) BeginWood(order);
            }
            if(lodge)
            {
                Choice(0,6,WoodOrder.Birch,"Birch");
                Choice(1,6,WoodOrder.Fir,"Fir");
                Choice(2,6,WoodOrder.Pine,"Pine");
                Choice(3,6,WoodOrder.Oak,"Oak");
                Choice(4,6,WoodOrder.Apple,"Apple");
                Choice(5,6,WoodOrder.Release,"Release");
            }
            else
            {
                Choice(0,4,WoodOrder.Cut,"Cut");
                Choice(1,4,WoodOrder.Protect,"Protect");
                Choice(2,4,WoodOrder.Unprotect,"Unprotect");
                Choice(3,4,WoodOrder.Cut,"All areas",true);
            }
            string text=allCuts ? "Allow cutting outside marked areas" : woodBrush switch
            {
                WoodOrder.Cut=>"All cutters use marked areas only",
                WoodOrder.Protect=>"Keep these trees standing",
                WoodOrder.Unprotect=>"Remove protection here",
                WoodOrder.Release=>"Stop planting · Keep existing trees",
                WoodOrder.Apple=>$"Apple · {SimulationClock.NormalSeconds(woodBrush.GrowthTicks())}s at 1× · Food for supper",
                _=>$"{woodBrush} · {SimulationClock.NormalSeconds(woodBrush.GrowthTicks())}s at 1× · {woodBrush.Yield()} "+(woodBrush.Yield()==1 ? "log" : "logs")
            };
            Label(x,y-62,370,28,text,16,true,Gold);
            string hint=allCuts ? "Protected trees stay safe" : panField ? "Drag to move · Pinch to zoom" :
                fieldIssue ?? (ready ? $"{painted.Count} selected"+(lodge && woodBrush!=WoodOrder.Release ? " · 1 seed per planting" : "") :
                woodBrush==WoodOrder.Oak ? "Protect for acorns · Food for supper" :
                woodBrush==WoodOrder.Pine ? "Protect for resin · Faster charcoal" :
                woodBrush==WoodOrder.Apple ? "Pick daily outside winter · Mark Cut to fell" :
                lodge ? "Tap or drag inside the range" : "Tap or drag across woodland");
            Label(x,y-34,370,31,hint,15);
            PaintButtons(x,y,ready);
        }

        void BeginPaint(Site farm,Crop crop)
        {
            panField=false;
            tool=Tool.Field;
            paintCrop=crop;
            target=null;
            painted.Clear();
            fieldIssue=null;
            world.Focus(farm.GateX,farm.GateZ);
            world.Size=zoom=narrow ? 12 : 9;
            world.FarmRange(farm);
        }

        bool PaintingBushes => town.Sites[site].Kind==Kind.Forager;

        CropSquare[] PaintPlan() => painted.ConvertAll(p=>new CropSquare(p.X,p.Z,paintCrop)).ToArray();

        void PaintLine(Vector2Int from,Vector2Int to)
        {
            int steps=Mathf.Max(1,Mathf.Max(Mathf.Abs(to.x-from.x),Mathf.Abs(to.y-from.y)));
            for(int i=0;i<=steps;i++)
                Paint(Vector2Int.RoundToInt(Vector2.Lerp(from,to,(float)i/steps)),false);
        }

        void Paint(Vector2Int cell,bool toggle)
        {
            if(PaintingWood && allCuts) return;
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
                var cellPlan=new[]{new CropSquare(cell.x,cell.y,paintCrop)};
                fieldIssue=PaintingWood ? town.WoodIssue(site,woodBrush,cell.x,cell.y) : PaintingBushes ? town.BushIssue(site,cellPlan) : town.FieldIssue(site,cellPlan);
                if(fieldIssue!=null) { painted.RemoveAt(painted.Count-1); return; }
            }
            fieldIssue=null;
            if(PaintingWood) { DrawWoodPlan(); return; }
            world.ShowSquares(painted,true,false);
            world.FarmRange(town.Sites[site]);
        }

        void FieldControls(float x,float y)
        {
            if(PaintingWood) { WoodlandControls(x,y); return; }
            bool ready=painted.Count>0;
            float top=y-(PaintingBushes ? 66 : 114);
            PanelSurface(new Rect(x,top,370,y+56-top));
            string title=$"Berry bushes · {painted.Count} planned · Range {Town.FieldRange}";
            string hint="Your forager will plant each bush";
            if(!PaintingBushes)
            {
                int fertile=0;
                foreach(var p in painted) if(town.RiverSoil(p)) fertile++;
                string plots=painted.Count==1 ? "1 plot" : $"{painted.Count} plots";
                title=$"{paintCrop} · {plots} · {fertile} fertile";
                int stock=town.Seeds(paintCrop);
                string type=paintCrop.Grain() ? "grain" : "mixed";
                Label(x,top+30,370,24,$"1 {type} seed per plot at sowing · {stock} in stock",15,true,
                    stock<painted.Count ? Gold : Cream);
                float growth=paintCrop.Grain() ? Site.Ripe*(paintCrop==Crop.Barley ? 2 : 1)/20f : paintCrop.Seconds();
                int seconds=Mathf.CeilToInt(town.CropSeconds(growth)/SimulationClock.ClockRate);
                string care=paintCrop==Crop.Wheat ? " · Needs tending" : "";
                Label(x,top+54,370,24,$"Base growth {seconds}s · {paintCrop.Use()} per plot{care}",15);
                hint=town.Sites[site].Policy==Planting.Finish ? "Finish crops is on · No new sowing" :
                    stock==0 ? "Gather wild seeds before sowing" :
                    paintCrop.Grain() ? "Till first · Deliver grain for milling" : "Gate delivery returns 1 seed per plot";
            }
            Label(x,top+3,370,27,title,18,true,Gold);
            Label(x,y-34,370,31,panField ? "Drag to move · Pinch to zoom" : fieldIssue ?? (ready ? hint :
                $"Tap or drag within {Town.FieldRange} tiles of the door"),16);
            PaintButtons(x,y,ready);
        }

        void PaintButtons(float x,float y,bool ready)
        {
            if(Button(x+6,y+4,98,"Confirm",true,ready)) ConfirmTool();
            if(Button(x+110,y+4,80,panField ? "Paint" : "Pan",panField,true,16)) panField=!panField;
            if(Button(x+196,y+4,74,"Reset",false,ready,16))
            {
                painted.Clear();
                fieldIssue=null;
                world.HidePreview();
                if(PaintingWood) BeginWood(woodBrush);
                else world.FarmRange(town.Sites[site]);
            }
            if(Button(x+276,y+4,88,"Cancel",size:16)) Map();
        }

        void FieldReport(Site farm,float x,float y)
        {
            if(!farm.Extended)
            {
                Label(x,y+91,316,24,"Fields → Choose a crop and paint",16,true,Gold);
                Label(x,y+115,316,27,"Farmers till before planting",15);
                return;
            }
            int ripe=0,grass=0,growing=0,nextRoot=-1;
            bool roots=false;
            float progress=0;
            for(int i=0;i<farm.Beds.Length;i++)
            {
                if(!farm.Field[i].Tilled) grass++;
                bool root=farm.Field[i].Crop.FieldRoot();
                roots|=root;
                int bed=farm.Beds[i],limit=farm.RipeAt(i);
                if(bed==limit) ripe++;
                else if(bed>0)
                {
                    growing++;
                    if(!root) continue;
                    float grown=(bed-1)/(float)(limit-1);
                    if(nextRoot<0 || grown>progress)
                    {
                        nextRoot=i;
                        progress=grown;
                    }
                }
            }
            string stage=nextRoot>=0 ? $"{farm.Field[nextRoot].Crop} {Mathf.FloorToInt(progress*100)}%" : $"{grass} to till";
            Label(x,y+91,316,24,$"{stage} · {growing} growing · {ripe} ripe",15,true,Gold);
            string stock=roots ? $"{town.MixedSeeds} mixed seeds" : $"{town.GrainSeeds} grain seeds";
            Label(x,y+115,316,27,$"Crew {town.WorkingField(site)}/{farm.FieldCrew} · {stock} · {PolicyName(farm.Policy)}",15);
        }
    }
}
