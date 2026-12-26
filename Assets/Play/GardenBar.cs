using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly string[] GardenTools={"Walk","Plant","Harvest","Flowers","Fence","Clear","Stone","Plant fir","Fell tree","Gather","Hoe"};
        static readonly int[] GardenIcons={4,5,6,8,9,10,10,5,6,12,5};
        static readonly PlotKind[] Decorations={PlotKind.Flowers,PlotKind.Fence,PlotKind.Stone,PlotKind.Clear};
        string spotIssue;
        bool previewNext, choosingWork, choosingCrop;
        Crop seed=Crop.Wheat;
        int GrowSeconds(Crop crop,float fraction=1) => Mathf.CeilToInt(town.CropSeconds(crop.Seconds()*fraction)/SimulationClock.ClockRate);

        void ChooseCrop(Crop crop)
        {
            seed=crop;
            SeedChoice(PlotKind.Plant);
        }

        void CropChoices(float x,float y)
        {
            Card(x-10,y-111,348,195);
            Label(x,y-108,328,32,$"Grain {town.GrainSeeds}   ·   Mixed {town.MixedSeeds}   ·   Fir {town.FirSeeds}",16,true,Gold);
            for(int i=0;i<6;i++)
            {
                var crop=(Crop)(i+1);
                string name=crop+" "+GrowSeconds(crop)+"s";
                if(Button(x+i%3*110,y-74+i/3*52,107,name,crop==seed,true,14))
                {
                    ChooseCrop(crop);
                    return;
                }
            }
            if(Button(x,y+31,210,"Hoe a row",true)) SeedChoice(PlotKind.Hoe);
            if(Button(x+215,y+31,113,"Back")) choosingCrop=false;
        }

        int nearbyIndex;
        bool NearbyAction(float x,float y,float width,string targetName,string verb,string action,int emblem,int person=-1,bool enabled=true)
        {
            var hit=new Rect(x,y,width,54);
            Box(hit,enabled && hit.Contains(pointer) ? Moss : Pine,14);
            if(person>=0) Portrait(person,x+5,y+5,44);
            else Emblem(x+6,y+6,42,emblem);
            Label(x+50,y+2,width-55,23,targetName,15,true,Cream);
            Label(x+50,y+24,width-55,27,verb,17,true,enabled ? Gold : Line);
            return enabled && ActionAt(hit,action);
        }

        bool WorkKey(float x)
        {
            float y=WalkingRow;
            var hit=new Rect(x+178,y,54,54);
            ToolFace(hit,!Input.touchSupported && hit.Contains(pointer),choosingWork);
            Emblem(hit.x+6,hit.y+6,42,6);
            if(ActionAt(hit,"Choose work")) choosingWork=!choosingWork;
            if(choosingWork)
            {
                Card(x,y-112,232,107);
                void Job(int column,int row,ResidentFocus focus,string name)
                {
                    if(Button(x+7+column*111,y-105+row*49,107,name,size:16) && town.SetFocus(focus))
                        choosingWork=false;
                }
                Job(0,0,ResidentFocus.Garden,"Garden");
                Job(1,0,ResidentFocus.Harvest,"Harvest");
                Job(0,1,ResidentFocus.Gather,"Gather");
                Job(1,1,ResidentFocus.Fish,"Fish");
                return true;
            }
            var nearby=town.NearbyBuilding();
            int count=nearby==null ? 0 : 1, person=-1;
            if(town.GuidingHero && town.NeighboursOpen)
                for(int i=0;i<town.Workers.Count;i++)
                    if(town.CanGreet(town.Workers[i]))
                    {
                        if(count==nearbyIndex) person=i;
                        count++;
                    }
            if(nearbyIndex>=count) { nearbyIndex=0; return false; }
            // Settlement fixtures can put a resident without gauges beside the stick.
            float left=town.OpenMeadow && town.GuidingHero ? x-66 : x;
            float width=hit.x-left-8-(count>1 ? 51 : 0);
            if(count>1)
            {
                var next=new Rect(hit.x-54,y,46,54);
                Box(next,Pine,12);
                Label(next.x,y,46,54,$"{nearbyIndex+1}/{count} ›",15,true,Gold);
                if(ActionAt(next,"Next nearby")) { nearbyIndex=(nearbyIndex+1)%count; return true; }
            }
            if(person>=0)
            {
                string name=town.Workers[person].Name;
                if(!NearbyAction(left,y,width,name,"Meet","Meet "+name,2,person)) return false;
                OpenNeighbour(person);
            }
            else
            {
                string name=RoomName(nearby);
                if(!NearbyAction(left,y,width,name,"Enter","Enter "+name,7)) return false;
                EnterRoom(nearby);
            }
            return true;
        }

        bool SeedBar => Personal && gardenTool is PlotKind.Plant or PlotKind.Sapling or PlotKind.Harvest or PlotKind.Gather or PlotKind.Hoe;

        void SeedChoice(PlotKind kind)
        {
            if(kind==PlotKind.Gather)
            {
                var patch=town.Finds.Find(f=>town.Known(f.X,f.Z) && !town.AcrossRiver(f.X,f.Z));
                if(patch!=null) PreviewSeeds(patch);
                else { Choose(kind); Notice("Explore for wild seed patches."); }
                return;
            }
            if(kind==PlotKind.Harvest)
            {
                var w=town.Workers[town.Controlled];
                var ripe=NextCrop(Town.Fine(w.X),Town.Fine(w.Z));
                if(ripe!=null) PreviewCrop(ripe);
                else Choose(kind);
                return;
            }
            var spot=gardenCell;
            Choose(kind);
            if(spot.HasValue && (Issue(spot.Value)==null || kind==PlotKind.Plant && town.Prepared(spot.Value.x,spot.Value.y))) SelectSpot(spot.Value);
            else SuggestPlot(kind);
        }

        Plot NextCrop(int x,int z)
        {
            int range=int.MaxValue;
            Plot closest=null;
            foreach(var p in town.Plots)
            {
                if(p.Kind!=PlotKind.Plant || !p.Ripe) continue;
                int distance=Mathf.Max(Mathf.Abs(p.GX-x),Mathf.Abs(p.GZ-z));
                if(distance>range || town.SpotIssue(p.GX,p.GZ,PlotKind.Harvest)!=null) continue;
                closest=p;
                range=distance;
            }
            return closest;
        }

        void GardenChoices(float x,float y)
        {
            if(Button(x,y,82,"Crops",gardenTool is PlotKind.Plant or PlotKind.Hoe,true,15))
                choosingCrop=true;
            if(Button(x+85,y,68,$"Fir {town.FirSeeds}",gardenTool==PlotKind.Sapling,town.FirSeeds>0,15))
                SeedChoice(PlotKind.Sapling);
            if(Button(x+156,y,88,"Harvest",gardenTool==PlotKind.Harvest,true,15))
                SeedChoice(PlotKind.Harvest);
            if(Button(x+247,y,81,"Gather",gardenTool==PlotKind.Gather,true,15))
                SeedChoice(PlotKind.Gather);
        }

        void Choose(PlotKind kind)
        {
            choosingCrop=choosingWork=previewNext=false;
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
            if(gardenTool==PlotKind.Harvest) return world.GrainAt(point,spot,12*scale) ?? spot;
            if(gardenTool==PlotKind.Gather)
                foreach(var f in town.Finds) Snap(f.X,f.Z);
            if(gardenTool==PlotKind.Fell)
                foreach(var t in town.Trees) Snap(Town.Parent(t.GX),Town.Parent(t.GZ));
            return spot;
        }

        string Issue(Vector2Int cell) => Personal ? town.SpotIssue(cell.x,cell.y,gardenTool,seed) :
            town.DecorationIssue(cell.x,cell.y,gardenTool);

        void SelectSpot(Vector2Int spot)
        {
            gardenCell=spot;
            UpdateSpot(true);
        }

        Plot SelectedGrain()
        {
            if(gardenTool!=PlotKind.Harvest || !gardenCell.HasValue) return null;
            var cell=gardenCell.Value;
            foreach(var p in town.Plots)
                if(p.Kind==PlotKind.Plant && p.GX==cell.x && p.GZ==cell.y) return p;
            return null;
        }

        void UpdateSpot(bool force=false)
        {
            if(!gardenCell.HasValue) { spotIssue=null; return; }
            var cell=gardenCell.Value;
            var issue=Issue(cell);
            if(!force && issue==spotIssue) return;
            spotIssue=issue;
            world.ShowSpot(cell.x,cell.y,gardenTool,issue==null,seed);
        }

        // Inspections are previews. Only the garden buttons can order work.
        void PreviewCrop(Plot crop)
        {
            Choose(PlotKind.Harvest);
            world.Focus(Town.FineCentre(crop.GX),Town.FineCentre(crop.GZ));
            SelectSpot(new Vector2Int(crop.GX,crop.GZ));
        }

        bool SelectHarvest(Vector2Int cell,Vector2 ground,Vector2 point)
        {
            if(paused || !town.Known(cell.x,cell.y) ||
                town.Workers[town.Controlled].Task!=Work.Manual || town.HasTarget) return false;
            if(town.FindAt(cell.x,cell.y)!=null)
            {
                Choose(PlotKind.Gather);
                SelectSpot(new Vector2Int(Town.Fine(cell.x),Town.Fine(cell.y)));
                return true;
            }
            var soil=new Vector2Int(Town.Fine(ground.x),Town.Fine(ground.y));
            var hit=world.GrainAt(point,soil,12*scale);
            if(!hit.HasValue) return false;
            var crop=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.GX==hit.Value.x && p.GZ==hit.Value.y);
            if(crop==null) return false;
            PreviewCrop(crop);
            return true;
        }

        const string GrainReceipt="Hall +1 grain  ·  +1 seed";
        string fieldResult="";
        float resultUntil;

        void FieldResult(string result)
        {
            fieldResult=result;
            resultUntil=age+4;
        }

        // The simulation owns arrival and stock. Show success only when the
        // order actually added or removed a plot or consumed a wild patch.
        void FieldOutcome(PlotKind order,int before,bool packing,Worker worker)
        {
            if(order==PlotKind.Hoe)
            {
                if(town.GroundActions!=before && town.Prepared(town.RowStart,town.TargetGZ) && WalkingMode && panel==Panel.Map)
                {
                    world.CelebrateHarvest();
                    Choose(PlotKind.Plant);
                    SelectSpot(new Vector2Int(town.RowStart,town.TargetGZ));
                }
                else Notice(worker.Status);
                return;
            }
            if(order is not (PlotKind.Gather or PlotKind.Plant or PlotKind.Harvest)) return;
            bool completed=order switch {
                PlotKind.Gather=>town.Finds.Count<before,
                PlotKind.Plant=>town.GroundActions!=before,
                _=>town.Plots.Count<before
            };
            if(completed) world.CelebrateHarvest();
            if(!completed || order==PlotKind.Gather) Notice(worker.Status);
            else if(order==PlotKind.Plant) FieldResult($"{town.Sowing}  ·  {town.Seeds(town.Sowing)} seeds left");
            else if(packing) FieldResult($"Packed grain  ·  {worker.Packed}/{Town.PackSize}");
            else if(worker.Produce==Crop.None && !worker.PersonalGrain) FieldResult(GrainReceipt);
            if(!previewNext) return;
            previewNext=false;
            if(!completed || !WalkingMode || panel!=Panel.Map || site>=0 || follow>=0) return;
            if(order==PlotKind.Plant && town.Seeds(seed)>0)
            {
                var last=new Vector2Int(town.TargetGX,town.TargetGZ);
                foreach(var offset in Neighbours)
                {
                    var next=last+offset;
                    if(town.SpotIssue(next.x,next.y,PlotKind.Plant,seed)!=null) continue;
                    Choose(PlotKind.Plant);
                    world.Focus(Town.FineCentre(next.x),Town.FineCentre(next.y));
                    SelectSpot(next);
                    return;
                }
            }
        }

        void BringGrainHome()
        {
            if(!Personal || town.Workers[town.Controlled].FreshGrain==0 || town.AtHall) return;
            Notice(town.MoveTo(town.HomeX,town.HomeZ));
        }

        void GiveGrain()
        {
            if(Personal && town.Workers[town.Controlled].FreshGrain>0 && town.Transfer(Good.Grain,false))
                FieldResult(GrainReceipt);
        }

        void HarvestShortcuts()
        {
            if(paused) return;
            var worker=town.Workers[town.Controlled];
            float x=W-244,y=WalkingRow-102;
            bool available=!town.HeadingUnderground && !town.Independent && worker.Task==Work.Manual && !town.HasTarget;
            // The post replaces the work controls. In the field, reserve the
            // extra row above a contextual action for Enter or Hold.
            float trailY=y-(town.AtPost || worker.Task!=Work.Manual || town.HasTarget ? 52 : 111);
            if(town.GuidingHero && town.Contract==ContractState.Carrying)
            {
                if(town.AtHall)
                {
                    Card(x,y,232,96);
                    Label(x+5,y+5,222,31,"Sealed parcel  ·  "+UntilDawn,17,true,Gold);
                    if(Button(x+9,y+42,214,"Deliver parcel",true)) HandInParcel();
                    return;
                }
                if(!choosingWork && TrailButton(x,trailY,232,"Hall delivery  ·  "+UntilDawn)) ReadBoard();
            }
            if(town.GuidingHero && town.Survey==SurveyState.Searching)
            {
                if(town.AtSecret(Secret.Cabin))
                {
                    Card(x,y,232,96);
                    Label(x+5,y+5,222,31,"The missing surveyor",17,true,Gold);
                    if(Button(x+9,y+42,214,"Enter cabin",true)) OpenRoom(town.EnterRuin());
                    return;
                }
                if(!choosingWork && town.Contract!=ContractState.Carrying && TrailButton(x,trailY,232,"Surveyor trail")) ReadTrail();
            }
            if(town.AtPost)
            {
                Card(x,y,232,96);
                Label(x+5,y+5,222,31,"Trading post · "+Purse,17,true,Gold);
                if(Button(x+9,y+42,214,"Trade & contracts",true)) ShowPost();
                return;
            }
            if(!town.HeadingUnderground && town.Independent)
            {
                bool busy=town.HasTarget || worker.Task!=Work.Manual;
                float top=busy ? y+34 : y-59;
                Card(x,top,232,54);
                string job=worker.Catch ? "Bringing fish home" : worker.PersonalGrain ? "Bringing grain home" :
                    worker.Task==Work.Fishing ? worker.Status : town.GardenIntent;
                Label(x+5,top+3,148,48,job,15,true,Gold);
                if(Button(x+158,top+5,68,"Hold",size:15)) town.Hold();
                if(busy) return;
            }
            if(worker.Task!=Work.Manual || town.HasTarget)
            {
                if(town.Tool==PlotKind.Walk && worker.Task==Work.Manual) return;
                Card(x,y+34,232,58);
                string task=worker.PersonalGrain ? "Taking grain to the hall" :
                    town.HasTarget ? town.Tool switch {
                        PlotKind.Plant=>"Walking to the soil", PlotKind.Gather=>"Walking to the seeds",
                        PlotKind.Harvest=>town.PackHarvest ? "Picking for the pack" : "Picking for the hall",
                        _=>worker.Status
                    } : worker.Status;
                Label(x+6,y+39,220,48,task,16,true,Cream);
                return;
            }
            for(int i=0;i<Town.LeadCount;i++)
            {
                var place=town.Lead(i);
                if(!town.AtSecret(place.Kind) || (place.Kind!=Secret.Ruins && town.ClaimedSecret(place.Kind))) continue;
                if(available && WorkKey(x)) return;
                Card(x,y,232,96);
                Label(x+5,y+5,222,31,Mystery(place.Kind),17,true,Gold);
                if(Button(x+9,y+42,214,place.Kind==Secret.Cabin ? "Inspect door" :
                    place.Kind==Secret.Ruins ? "Inspect ruins" : place.Kind==Secret.Chest ? "Inspect treasure" : "Read carving",true)) ReadRumour(i);
                return;
            }
            Plot crop=null;
            foreach(var bed in town.Plots)
                if(bed.Kind==PlotKind.Plant && (crop==null || bed.Growth>crop.Growth)) crop=bed;
            bool packed=worker.FreshGrain>0;
            bool report=age<resultUntil && fieldResult.Length>0;
            if(crop==null && !packed)
            {
                if(available && WorkKey(x)) return;
                if(report)
                {
                    Card(x,y,232,40);
                    Label(x+5,y+4,222,32,fieldResult,15,true,Gold);
                }
                return;
            }
            if(available && WorkKey(x)) return;
            bool ripe=crop!=null && crop.Ripe;
            string title=report ? fieldResult : packed ? $"In pack  ·  {worker.FreshGrain} grain" :
                ripe ? "Ready to harvest" : $"Growing  ·  {GrowSeconds(crop.Crop,1-crop.Growth)}s";
            string action=packed ? town.AtHall ? "Give 1 grain" : "Go home" :
                ripe ? "Harvest" : "View crop";
            Card(x,y,232,96);
            if(packed || ripe) Icon(x+10,y+6,32,3);
            else Emblem(x+10,y+6,32,5);
            Label(x+40,y+5,184,32,title,15,true,report || ripe ? Gold : Cream);
            if(!packed)
            {
                Box(new Rect(x+12,y+36,208,4),Ink,2);
                Box(new Rect(x+12,y+36,208*crop.Growth,4),ripe ? Gold : new Color32(167,201,97,255),2);
            }
            if(!Button(x+7,y+43,218,action,true,true,16,45)) return;
            if(packed) { if(town.AtHall) GiveGrain(); else BringGrainHome(); }
            else PreviewCrop(crop);
        }

        void PreviewSeeds(WildFind patch)
        {
            ShowPatch();
            SelectSpot(new Vector2Int(Town.Fine(patch.X),Town.Fine(patch.Z)));
        }

        void ConfirmSpot(bool pack=false,bool next=false,bool row=false)
        {
            if(!gardenCell.HasValue || spotIssue!=null) return;
            var cell=gardenCell.Value;
            if(Personal)
            {
                string result=town.Tend(cell.x,cell.y,gardenTool,pack,seed,row);
                if(result=="" && SeedBar)
                {
                    Choose(PlotKind.Walk);
                    previewNext=next;
                }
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
            if(SeedBar)
            {
                if(choosingCrop) { CropChoices(x,y); return; }
                Card(x-10,y-58,348,142);
                GardenChoices(x,y-50);
            }
            else Card(x-10,y-6,348,direct?146:90);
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
                    if(ActionAt(r)) Choose(kind);
                }
                y+=56;
            }
            if(Personal) ResourceMarkers();
            UpdateSpot();
            bool ready=gardenCell.HasValue && spotIssue==null;
            string action=gardenTool==PlotKind.Clear?"Clear":direct?"Place":GardenTools[(int)gardenTool];
            string detail=spotIssue ?? (ready?"Tap another spot to move": "Tap the ground to choose a spot");
            var grain=SelectedGrain();
            if(grain!=null && !grain.Ripe)
                detail=$"{grain.Crop}  ·  {GrowSeconds(grain.Crop,1-grain.Growth)}s until harvest";
            if(Personal && ready)
            {
                if(gardenTool==PlotKind.Plant)
                {
                    action="Plant  ·  1 seed";
                    detail=$"{seed} · {town.Seeds(seed)} {(seed.Grain()?"grain":"mixed")} · {GrowSeconds(seed)}s · {seed.Use()}";
                }
                if(gardenTool==PlotKind.Hoe)
                {
                    var cell=gardenCell.Value;
                    int count=town.RowLength(cell.x,cell.y,gardenTool,seed);
                    action=count==1 ? "Hoe 1 square" : $"Hoe {count} squares";
                    detail="Prepare soil first · No seeds spent";
                }
                if(gardenTool==PlotKind.Gather)
                {
                    var c=gardenCell.Value;
                    var patch=town.FindAt(Town.Parent(c.x),Town.Parent(c.y));
                    detail=$"Seeds · {patch.GrainSeeds} grain, 2 mixed, {patch.FirSeeds} fir";
                }
                if(gardenTool==PlotKind.Harvest)
                    detail=$"{grain.Crop} · Hall +{grain.Crop.Use()} and 1 seed";
                if(gardenTool==PlotKind.Sapling)
                    detail="Choose a clear patch · 1 fir seed";
            }
            if(Personal && !gardenCell.HasValue)
            {
                var worker=town.Workers[town.Controlled];
                if(town.HasTarget || worker.Cargo!=Good.None) detail=worker.Status;
                else if(gardenTool==PlotKind.Gather) detail=town.Finds.Count==0 ? "Look for a new patch at dawn" :
                    town.FindAt(-3,-3)!=null ? "Look near the hall for Seeds" : "Explore for patches marked Seeds";
                else if(gardenTool==PlotKind.Fell) detail=town.Trees.Count==0 ? "Plant a fir to start a new grove" : "Tap Fell at the base of a mature tree";
                else if(gardenTool==PlotKind.Plant || gardenTool==PlotKind.Sapling)
                    detail=$"Seeds left   ·   Grain {town.GrainSeeds}    Fir {town.FirSeeds}";
            }
            Label(x,y,328,30,detail,14,true,spotIssue==null ? Cream : Gold);
            if(Personal && gardenTool==PlotKind.Fell)
            {
                if(Button(x+3,y+31,95,"To hall",true,ready)) ConfirmSpot();
                bool room=town.Workers[town.Controlled].Room(Good.Log)>0;
                if(Button(x+102,y+31,97,room?"Pack":"Pack full",false,ready && room)) ConfirmSpot(true);
            }
            else if(Personal && gardenTool==PlotKind.Plant)
            {
                if(Button(x,y+31,63,"Plant",true,ready,15)) { ConfirmSpot(); return; }
                int row=ready ? town.RowLength(gardenCell.Value.x,gardenCell.Value.y,gardenTool,seed) : 0;
                if(row>1)
                {
                    if(Button(x+66,y+31,103,"Sow "+row,true,true,15)) ConfirmSpot(row:true);
                }
                else if(Button(x+66,y+31,103,"Plant + next",false,ready && town.Seeds(seed)>1,15)) ConfirmSpot(next:true);
                if(seed!=Crop.Wheat)
                {
                    if(Button(x+172,y+31,83,"Hoe row",size:15)) SeedChoice(PlotKind.Hoe);
                }
                else if(Button(x+172,y+31,83,"Tend here",false,ready,15))
                {
                    var c=gardenCell.Value;
                    string result=town.GuidePlant(c.x,c.y);
                    if(result=="") Choose(PlotKind.Walk);
                    else Notice(result);
                }
                if(Button(x+258,y+31,70,"Cancel",size:15)) Choose(PlotKind.Walk);
                return;
            }
            else if(Button(x+3,y+31,196,action,true,ready)) ConfirmSpot(row:gardenTool==PlotKind.Hoe);
            if(Button(x+205,y+31,120,ready && Personal ? "Cancel" : "Done"))
            {
                Choose(PlotKind.Walk);
                if(direct) Map();
            }
        }
    }
}
