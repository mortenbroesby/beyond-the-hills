using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly string[] GardenTools={"Walk","Plant","Harvest","Flowers","Fence","Clear","Stone","Plant fir","Fell fir","Gather"};
        static readonly int[] GardenIcons={4,5,6,8,9,10,10,5,6,12};
        static readonly PlotKind[] Decorations={PlotKind.Flowers,PlotKind.Fence,PlotKind.Stone,PlotKind.Clear};
        string spotIssue;

        void Choose(PlotKind kind)
        {
            orders=false;
            gardenTool=kind;
            spotIssue=null;
            gardenCell=null;
            world.HideGarden();
            toast="";
        }

        void DecorateMode()
        {
            Map();
            Deselect();
            tool=Tool.Decorate;
            Choose(PlotKind.Flowers);
            zoom=Mathf.Min(zoom,PersonalZoom);
        }

        // Mark harvestable trunks and seed heads only while looking for them.
        void ResourceMarkers()
        {
            void Mark(int x,int z,string text)
            {
                if(!town.Known(x,z)) return;
                var p=world.View.WorldToScreenPoint(world.Ground(x,z));
                float left=p.x/scale-29, top=H-p.y/scale-24;
                if(left<0 || left+58>W || top<0 || top+24>H-98) return;
                Box(new Rect(left,top,58,24),Pine,8);
                Label(left,top,58,24,text,14,true,Gold);
            }
            if(gardenTool==PlotKind.Gather)
                foreach(var f in town.Finds) Mark(f.X,f.Z,"Seeds");
            if(gardenTool==PlotKind.Fell)
                foreach(var t in town.Trees) Mark(Town.Parent(t.GX),Town.Parent(t.GZ),t.Ripe?"Fell":"Young");
        }

        Vector2Int SpotAt(Vector2 point,Vector2 ground)
        {
            var spot=new Vector2Int(Town.Fine(ground.x),Town.Fine(ground.y));
            float best=32*scale;
            void Snap(int x,int z)
            {
                if(!town.Known(x,z)) return;
                Vector2 pixel=world.View.WorldToScreenPoint(world.Ground(x,z));
                float distance=Vector2.Distance(pixel+Vector2.up*12*scale,point);
                if(distance>=best) return;
                best=distance;
                spot=new Vector2Int(Town.Fine(x),Town.Fine(z));
            }
            if(gardenTool==PlotKind.Gather)
                foreach(var f in town.Finds) Snap(f.X,f.Z);
            if(gardenTool==PlotKind.Fell)
                foreach(var t in town.Trees) Snap(Town.Parent(t.GX),Town.Parent(t.GZ));
            return spot;
        }

        string Issue(Vector2Int cell) => Personal ? town.SpotIssue(cell.x,cell.y,gardenTool) :
            town.DecorationIssue(cell.x,cell.y,gardenTool);

        void SelectSpot(Vector2Int spot)
        {
            gardenCell=spot;
            spotIssue=Issue(spot);
            world.ShowSpot(spot.x,spot.y,gardenTool,spotIssue==null);
        }

        // The two shortcuts only locate work. A separate garden button issues it.
        void PreviewCrop(Plot crop)
        {
            Choose(PlotKind.Harvest);
            world.Focus(Town.FineCentre(crop.GX),Town.FineCentre(crop.GZ));
            SelectSpot(new Vector2Int(crop.GX,crop.GZ));
        }

        bool SelectHarvest(Vector2Int cell,Vector2 ground)
        {
            if(town.Guidance || paused || !town.Known(cell.x,cell.y) ||
                town.Workers[town.Controlled].Task!=Work.Manual || town.HasTarget) return false;
            if(town.FindAt(cell.x,cell.y)!=null)
            {
                Choose(PlotKind.Gather);
                SelectSpot(new Vector2Int(Town.Fine(cell.x),Town.Fine(cell.y)));
                return true;
            }
            int gx=Town.Fine(ground.x), gz=Town.Fine(ground.y);
            var crop=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.GX==gx && p.GZ==gz);
            if(crop==null) return false;
            PreviewCrop(crop);
            return true;
        }

        void HarvestShortcuts()
        {
            if(town.Guidance || paused) return;
            var worker=town.Workers[town.Controlled];
            float x=W-240,y=H-150;
            if(worker.Task!=Work.Manual || town.HasTarget)
            {
                if(town.Tool==PlotKind.Walk && worker.Task==Work.Manual) return;
                Card(x,y,228,58);
                string task=worker.Cargo==Good.Grain ? "Taking grain to the hall" :
                    town.HasTarget ? town.Tool switch {
                        PlotKind.Plant=>"Walking to the soil", PlotKind.Gather=>"Walking to the seeds",
                        PlotKind.Harvest=>town.PackHarvest ? "Picking for the pack" : "Picking for the hall",
                        _=>worker.Status
                    } : worker.Status;
                Label(x+6,y+5,216,48,task,16,true,Cream);
                return;
            }
            var crop=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.Ripe) ??
                town.Plots.Find(p=>p.Kind==PlotKind.Plant);
            var patch=town.Finds.Find(f=>town.Known(f.X,f.Z));
            bool seeds=town.GrainSeeds>0;
            if(crop==null && patch==null && !seeds) return;
            if(crop==null && patch==null)
            {
                Card(x+110,y,118,58);
                if(Button(x+116,y+6,106,$"Sow  ·  {town.GrainSeeds}",false,true,16,46)) SuggestPlot();
                return;
            }
            Card(x,y,228,58);
            bool showPatch=patch!=null && (crop==null || !crop.Ripe && !seeds);
            string find=showPatch ? "Find seeds" :
                crop.Ripe ? "Harvest" : $"Grain {Mathf.FloorToInt(crop.Growth*100)}%";
            if(Button(x+6,y+6,106,find,crop!=null && crop.Ripe,showPatch || crop!=null,16,46))
            {
                if(showPatch)
                {
                    ShowPatch();
                    SelectSpot(new Vector2Int(Town.Fine(patch.X),Town.Fine(patch.Z)));
                }
                else PreviewCrop(crop);
            }
            if(Button(x+116,y+6,106,$"Sow  ·  {town.GrainSeeds}",false,seeds,16,46)) SuggestPlot();
        }

        void ConfirmSpot(bool pack=false)
        {
            if(!gardenCell.HasValue || spotIssue!=null) return;
            var cell=gardenCell.Value;
            if(Personal)
            {
                string result=town.Tend(cell.x,cell.y,gardenTool,pack);
                if(!town.Guidance && result=="" &&
                   (gardenTool==PlotKind.Gather || gardenTool==PlotKind.Plant || gardenTool==PlotKind.Harvest))
                    Choose(PlotKind.Walk);
                Notice(result);
            }
            else if(!town.Decorate(cell.x,cell.y,gardenTool)) return;
            gardenCell=null;
            world.HideGarden();
        }

        void GardenBar()
        {
            bool direct=!Personal;
            float x=W/2-164,y=H-(direct?154:98);
            Card(x-10,y-6,348,direct?146:90);
            if(direct)
            {
                for(int i=0;i<Decorations.Length;i++)
                {
                    var kind=Decorations[i];
                    float left=x+i*82;
                    var r=new Rect(left,y+1,80,54);
                    if(kind==gardenTool) Inset(r,Moss);
                    if(kind==PlotKind.Stone) Icon(left+24,y+1,32,10);
                    else Emblem(left+25,y+1,30,GardenIcons[(int)kind]);
                    Label(left,y+29,80,25,GardenTools[(int)kind],14,true);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none)) Choose(kind);
                }
                y+=56;
            }
            if(Personal) ResourceMarkers();
            spotIssue=gardenCell.HasValue ? Issue(gardenCell.Value) : null;
            bool ready=gardenCell.HasValue && spotIssue==null;
            string action=gardenTool==PlotKind.Clear?"Clear":direct?"Place":GardenTools[(int)gardenTool];
            string detail=spotIssue ?? (ready?"Tap another spot to move": "Tap the ground to choose a spot");
            if(Personal && !town.Guidance && ready && gardenTool==PlotKind.Plant)
                action="Plant  ·  1 seed";
            if(Personal && !town.Guidance && ready && gardenTool==PlotKind.Harvest)
                detail="Harvest grain for the hall or your pack";
            if(FirstHarvest && ready)
            {
                if(gardenTool==PlotKind.Gather) detail="Gather wild grain and fir seeds here.";
                if(gardenTool==PlotKind.Plant) detail="Plant 1 seed here or tap another spot.";
                if(gardenTool==PlotKind.Harvest) detail="To hall delivers the grain and returns its seed.";
            }
            if(Personal && !gardenCell.HasValue)
            {
                var worker=town.Workers[town.Controlled];
                if(town.HasTarget || worker.Cargo!=Good.None) detail=worker.Status;
                else if(gardenTool==PlotKind.Gather) detail=town.Finds.Count==0 ? "Look for a new patch at dawn" :
                    town.FindAt(-3,-3)!=null ? "Look near the hall for Seeds" : "Explore for patches marked Seeds";
                else if(gardenTool==PlotKind.Fell) detail=town.Trees.Count==0 ? "Plant a fir to start a new grove" : "Tap Fell at the base of a mature fir";
                else if(gardenTool==PlotKind.Plant || gardenTool==PlotKind.Sapling)
                    detail=$"Seeds left   ·   Grain {town.GrainSeeds}    Fir {town.FirSeeds}";
            }
            Label(x,y,328,30,detail,14,true,spotIssue==null ? Cream : Gold);
            if(Personal && (gardenTool==PlotKind.Harvest || gardenTool==PlotKind.Fell))
            {
                if(Button(x+3,y+31,95,"To hall",true,ready)) ConfirmSpot();
                bool room=town.Workers[town.Controlled].Packed<Town.PackSize;
                if(Button(x+102,y+31,97,room?"Pack":"Pack full",false,ready && room)) ConfirmSpot(true);
            }
            else if(Button(x+3,y+31,196,action,true,ready)) ConfirmSpot();
            if(Button(x+205,y+31,120,"Done"))
            {
                Choose(PlotKind.Walk);
                if(direct) Map();
            }
        }
    }
}
