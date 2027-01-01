using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly string[] GardenTools={"Walk","Plant","Harvest","Flowers","Fence","Clear","Stone","Plant fir","Fell tree","Gather","Hoe","Break boulder"};
        static readonly string[] DecorationGroups={"Garden","Farm","Borders"};
        static readonly (PlotKind kind,string name)[] Decorations={
            (PlotKind.Flowers,"Flowers"),(PlotKind.FlowerTub,"Flower tub"),(PlotKind.Stone,"Stone"),
            (PlotKind.Scarecrow,"Scarecrow"),(PlotKind.Haystack,"Haystack"),(PlotKind.Lantern,"Lantern"),
            (PlotKind.Fence,"Fence"),(PlotKind.Hedge,"Hedge"),(PlotKind.StoneWall,"Stone wall")
        };
        int decorationGroup;
        string spotIssue;
        bool previewNext, choosingWork, choosingCrop;
        Crop seed=Crop.Wheat;
        int GrowSeconds(Crop crop) => GrowSeconds(crop,town.RootStart(crop) ? .75f : 1);
        int GrowSeconds(Crop crop,float fraction) => Mathf.CeilToInt(town.CropSeconds(crop.Seconds()*fraction)/SimulationClock.ClockRate);

        void ChooseCrop(Crop crop)
        {
            seed=crop;
            SeedChoice(PlotKind.Plant);
        }

        void CropChoices(float x,float y)
        {
            Card(x-10,y-111,348,195);
            Label(x,y-108,328,32,$"Grain {town.GrainSeeds}   ·   Mixed {town.MixedSeeds}   ·   Fir {town.FirSeeds}",16,true,Gold);
            for(int i=0;i<(int)Crop.Carrot;i++)
            {
                var crop=(Crop)(i+1);
                string name=(town.RootStart(crop) ? "★ " : "")+crop+" "+GrowSeconds(crop)+"s";
                if(Button(x+i%3*110,y-74+i/3*52,107,name,crop==seed,true,14))
                {
                    ChooseCrop(crop);
                    return;
                }
            }
            if(Button(x+110,y+30,107,"Hoe a row",true,size:15)) SeedChoice(PlotKind.Hoe);
            if(Button(x+220,y+30,107,"Back",size:15)) choosingCrop=false;
        }

        readonly System.Collections.Generic.List<int> neighboursHere=new();
        int neighbourPage=-1;
        bool NearbyAction(float x,float y,float width,string targetName,string verb,string action,
            int person=-1,bool enabled=true,MarkArt? mark=null,string speaker=null,float rowHeight=0)
        {
            void Symbol(float left,float top,float size)
            {
                if(person>=0) Portrait(person,left,top,size);
                else if(speaker!=null) StoryFace(left,top,size,speaker);
                else if(mark.HasValue) ActionIcon(left,top,size,mark.Value);
                else Emblem(left,top,size,2);
            }
            var hit=new Rect(x,y,width,rowHeight>0 ? rowHeight : inlineWork && width<220 ? 60 : 54);
            if(MeadowControls && width<220)
            {
                if(!fieldKit || hit.Contains(pointer)) ToolFace(hit,hit.Contains(pointer));
                Symbol(x+width/2-17,y+(PhoneField ? 2 : 0),34);
                string caption=person>=0 || verb=="Enter" || verb=="Manage" ? verb+" "+targetName : verb;
                if(Measure(caption,13,400).x>width-4) caption=verb;
                Label(x,y+(PhoneField ? 32 : inlineWork ? 34 : 31),width,21,caption,13,true,Cream);
                return enabled && ActionAt(hit,action);
            }
            if(PhoneField && rowHeight>0) ToolFace(hit,enabled && hit.Contains(pointer));
            else Box(hit,enabled && hit.Contains(pointer) ? Moss : Pine,14);
            bool small=width<115;
            float icon=small ? 32 : 44;
            float textWidth=width-icon-6;
            int titleSize=small ? 13 : 15, verbSize=small ? 14 : 17;
            if(Measure(verb,verbSize,400).x>textWidth) verbSize=14;
            if(Measure(targetName,titleSize,400).x>textWidth || Measure(verb,verbSize,400).x>textWidth)
                textWidth=width-4;
            else
            {
                float ix=x+(small ? 2 : 5),iy=y+(54-icon)/2;
                Symbol(ix,iy,icon);
            }
            float tx=hit.xMax-textWidth-2;
            Label(tx,y+2,textWidth,23,targetName,titleSize,true,Cream);
            Label(tx,y+24,textWidth,27,verb,verbSize,true,enabled ? Gold : Line);
            return enabled && ActionAt(hit,action);
        }

        // The finger-sized Work key shares the second row with a nearby task.
        const float WorkTabWidth=72;
        bool workTab;
        bool WorkKey(float x)
        {
            var nearby=WalkingHud ? null : town.NearbyBuilding();
            neighboursHere.Clear();
            if(!WalkingHud && town.GuidingHero && town.NeighboursOpen)
                for(int i=0;i<town.Workers.Count;i++)
                    if(town.CanGreet(town.Workers[i])) neighboursHere.Add(i);
            int count=neighboursHere.Count;
            inlineWork=WideDock;
            bool alone=!WalkingHud && nearby==null && count==0;
            float y=inlineWork ? H-75 : WalkingRow;
            if(inlineWork)
            {
                x=DockLeft+145;
                HudPanel(DockLeft,H-80,DockWidth,73);
                if(alone) Label(DockLeft+122,y,192,54,"Playing as Runa",15,true,Gold);
            }
            fieldKit=MeadowControls && !inlineWork && !PhoneField;
            var hit=new Rect(x+178,y,54,inlineWork ? 60 : 54);
            if(PhoneField)
            {
                stackedWork=true;
                workTab=alone;
                HudPanel(DockLeft,H-150,alone ? WorkTabWidth : DockWidth,70);
                hit=FieldRow(DockLeft,H-150,WorkTabWidth);
                y=hit.y;
            }
            else if(fieldKit)
            {
                stackedWork=true;
                KitFrame();
                hit=new Rect(DockLeft+2*KitPitch,H-75,KitPitch-6,60);
                if(alone) Label(DockLeft,y, DockWidth-84,54,"Field kit",18,true,Gold,titleFont);
            }
            ToolFace(hit,!Input.touchSupported && hit.Contains(pointer),choosingWork);
            if(MeadowControls)
            {
                ActionIcon(hit.center.x-17,hit.y+(PhoneField ? 2 : 0),34,MarkArt.Work);
                Label(hit.x,hit.y+(PhoneField ? 32 : inlineWork || fieldKit ? 34 : 31),hit.width,21,"Work",13,true,Cream);
            }
            else ActionIcon(hit.x+3,hit.y+3,48,MarkArt.Work);
            if(ActionAt(hit,"Choose work")) { neighbourPage=-1; choosingWork=!choosingWork; }
            if(choosingWork)
            {
                Card(x,y-112,232,107);
                void Job(int column,int row,ResidentFocus focus,string name)
                {
                    if(Button(x+7+column*111,y-105+row*49,107,name,size:focus==ResidentFocus.Harvest ? 14 : 16) && town.SetFocus(focus))
                    {
                        choosingWork=false;
                        if(WalkingHud) Map();
                    }
                }
                Job(0,0,ResidentFocus.Garden,"Garden");
                Job(1,0,ResidentFocus.Harvest,"Auto harvest");
                Job(0,1,ResidentFocus.Gather,"Gather");
                Job(1,1,ResidentFocus.Fish,"Fish");
                return true;
            }
            if(count<2) neighbourPage=-1;
            if(neighbourPage>=0)
            {
                const int perPage=4;
                int pages=(count+perPage-1)/perPage;
                neighbourPage%=pages;
                float top=y-283;
                HudPanel(x-4,top,244,280);
                for(int i=0;i<perPage && neighbourPage*perPage+i<count;i++)
                {
                    int person=neighboursHere[neighbourPage*perPage+i];
                    string name=town.Workers[person].Name;
                    if(NearbyAction(x+2,top+5+i*56,232,name,"Meet","Meet "+name,person))
                    { OpenNeighbour(person); return true; }
                }
                if(Button(x+2,top+230,110,"Back",size:16)) neighbourPage=-1;
                if(pages>1 && Button(x+116,top+230,116,"Next",size:16)) neighbourPage=(neighbourPage+1)%pages;
                return true;
            }
            float left=inlineWork ? DockLeft+124 : MeadowControls ? DockLeft+5 : x;
            float width=fieldKit ? DockWidth-91 : hit.x-left-8;
            if(PhoneField)
            {
                left=hit.xMax+4;
                width=FieldRow(DockLeft,H-150,DockWidth).xMax-left;
            }
            float rowHeight=PhoneField ? hit.height : 0;
            if(WalkingHud)
            {
                bool hall=BuildingModel.VillageHall(visit);
                float slot=(width-5)/2;
                if(NearbyAction(left,y,slot,hall ? "Hall" : visit.House.IsHome ? "Home" : RoomName(visit.House),"Exit","Exit",mark:MarkArt.Door,rowHeight:rowHeight))
                { Back(); return true; }
                if(!hall && !visit.HasRack)
                {
                    if(NearbyAction(left+slot+5,y,slot,"Furniture","Room","Room",mark:MarkArt.Home,rowHeight:rowHeight))
                    {
                        roomServices=true;
                        steering=false;
                        stickInput=Vector2.zero;
                    }
                    return true;
                }
                string title=hall ? "Logs" : "Supplies";
                if(NearbyAction(left+slot+5,y,slot,"Rack",hall ? $"Logs {town.Available(Good.Log)}" : title,title,mark:hall ? MarkArt.Logs : visit.House.Kind==Kind.Bakery ? MarkArt.Bread : MarkArt.Wheat,rowHeight:rowHeight))
                {
                    if(hall) InspectHallLogs();
                    else ApproachRack();
                }
                return true;
            }
            if(nearby!=null)
            {
                string name=RoomName(nearby);
                bool room=BuildingModel.HasInterior(nearby.Kind);
                float span=count>0 || room ? (width-5)/2 : width;
                string verb=room ? "Enter" : "Manage";
                if(NearbyAction(left,y,span,name=="Village hall" ? "Hall" : name,verb,verb+" "+name,mark:room ? MarkArt.Door : MarkArt.Tools,rowHeight:rowHeight))
                { EnterRoom(nearby); return true; }
                left+=span+5;
                width=span;
            }
            if(count==0) return false;
            int who=neighboursHere[0];
            string label=town.Workers[who].Name;
            if(count==1)
            {
                if(!NearbyAction(left,y,width,label,"Meet","Meet "+label,who,rowHeight:rowHeight)) return false;
                OpenNeighbour(who);
            }
            else
            {
                if(!NearbyAction(left,y,width,"Nearby","Meet "+count,"Neighbours",rowHeight:rowHeight)) return false;
                neighbourPage=0;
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
            if(tool==Tool.Decorate)
                for(int i=0;i<Decorations.Length;i++)
                    if(Decorations[i].kind==kind) decorationGroup=i/3;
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
            if(order==PlotKind.Fell && packing)
            {
                int logs=worker.Count(Good.Log);
                Notice(logs>before ? $"+1 log · {logs} in pack" : worker.Status);
                return;
            }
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

        void HarvestShortcuts(out string activity)
        {
            activity=null;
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
                if(!choosingWork && neighbourPage<0 && TrailButton(x,trailY,232,"Hall delivery  ·  "+UntilDawn)) ReadBoard();
            }
            if(town.GuidingHero && town.Survey==SurveyState.Searching)
            {
                if(town.AtSecret(Secret.Cabin))
                {
                    Card(x,y,232,96);
                    Label(x+5,y+5,222,31,"The missing surveyor",17,true,Gold);
                    if(Button(x+9,y+42,214,"Visit cabin",true)) OpenRoom(town.EnterRuin());
                    return;
                }
                if(!choosingWork && neighbourPage<0 && town.Contract!=ContractState.Carrying && TrailButton(x,trailY,232,"Surveyor trail")) ReadTrail();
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
                activity=worker.PersonalGrain ? "Taking grain to the hall" :
                    town.HasTarget ? town.Tool switch {
                        PlotKind.Plant=>"Walking to the soil", PlotKind.Gather=>"Walking to the seeds",
                        PlotKind.Harvest=>town.PackHarvest ? "Picking for the pack" : "Picking for the hall",
                        _=>worker.Status
                    } : worker.Status;
                return;
            }
            for(int i=0;i<town.LeadCount;i++)
            {
                var place=town.Lead(i);
                bool pass=place.Kind==Secret.Lookout && town.AtPass;
                if(!pass && !town.AtSecret(place.Kind)) continue;
                bool salvage=place.Kind==Secret.Chest && town.OpenMeadow && !town.ToolSalvaged;
                bool revisit=town.OpenMeadow && (place.Kind is Secret.Rune or Secret.HerbWood or Secret.Netters or Secret.Ford or Secret.Abbey or Secret.Snowstead);
                if(!pass && !salvage && !revisit && place.Kind!=Secret.Ruins && town.ClaimedSecret(place.Kind)) continue;
                if(available && WorkKey(x)) return;
                if((place.Kind==Secret.Lookout || revisit) && available)
                {
                    x=DockLeft+DockWidth-232;
                    y=(WideDock ? H-80 : Mathf.Min(H-150,KitAction.y))-102;
                }
                Card(x,y,232,96);
                Label(x+5,y+5,222,31,pass ? "Rowan Pass" : Mystery(place.Kind),17,true,Gold);
                if(Button(x+9,y+42,214,pass ? "Inspect pass" : place.Kind==Secret.Cabin ? "Inspect door" :
                    place.Kind==Secret.Ruins ? "Inspect ruins" : place.Kind==Secret.Chest ? "Inspect treasure" : place.Kind==Secret.Rune ? "Read carving" : place.Kind==Secret.HerbWood ? "Inspect herbs" :
                    place.Kind==Secret.Snowstead ? "Meet the growers" :
                    place.Kind==Secret.Abbey ? "Meet the scribe" : place.Kind==Secret.Netters ? "Meet the Netters" : place.Kind==Secret.Ford ? "Inspect span" : "Explore",true)) ReadRumour(i);
                return;
            }
            if(available && WorkKey(x)) return;
            bool report=age<resultUntil && fieldResult.Length>0;
            if(worker.FreshGrain==0)
            {
                if(report)
                {
                    Card(x,y,232,40);
                    Label(x+5,y+4,222,32,fieldResult,15,true,Gold);
                }
                return;
            }
            Card(x,y,232,96);
            SupplyIcon(x+10,y+6,32,Good.Grain);
            Label(x+40,y+5,184,32,report ? fieldResult : $"In pack  ·  {worker.FreshGrain} grain",15,true,report ? Gold : Cream);
            if(!Button(x+7,y+43,218,town.AtHall ? "Give 1 grain" : "Go home",true,true,16,45)) return;
            if(town.AtHall) GiveGrain(); else BringGrainHome();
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
            float x=W/2-164,y=H-(direct?194:98);
            if(SeedBar)
            {
                if(choosingCrop) { CropChoices(x,y); return; }
                Card(x-10,y-58,348,142);
                GardenChoices(x,y-50);
            }
            else Card(x-10,y-6,348,direct?186:90);
            if(direct)
            {
                for(int i=0;i<3;i++)
                    if(Button(x+82*i,y,79,DecorationGroups[i],i==decorationGroup,true,15,h:45))
                        Choose(Decorations[i*3].kind);
                if(Button(x+246,y,82,"Clear",gardenTool==PlotKind.Clear,true,15,h:45))
                    Choose(PlotKind.Clear);
                for(int i=0;i<3;i++)
                {
                    var item=Decorations[decorationGroup*3+i];
                    if(Button(x+i*110,y+48,108,item.name,item.kind==gardenTool,true,15,h:46))
                        Choose(item.kind);
                }
                y+=96;
            }
            if(Personal) ResourceMarkers();
            UpdateSpot();
            bool ready=gardenCell.HasValue && spotIssue==null;
            string action=gardenTool==PlotKind.Clear ? "Clear" : direct ? "Place" :
                gardenTool==PlotKind.Harvest ? "Pick for hall" : gardenTool==PlotKind.Gather ? "Pick seeds" : GardenTools[(int)gardenTool];
            string detail=spotIssue ?? (ready?"Tap another spot to move": "Tap the ground to choose a spot");
            var grain=SelectedGrain();
            if(grain!=null && !grain.Ripe)
                detail=$"{grain.Crop}  ·  {GrowSeconds(grain.Crop,1-grain.Growth)}s until harvest";
            if(Personal && ready)
            {
                if(gardenTool==PlotKind.Plant)
                {
                    action="Plant  ·  1 seed";
                    detail=$"{seed} · {town.Seeds(seed)} {(seed.Grain()?"grain":"mixed")} · {GrowSeconds(seed)}s · {town.CropUse(seed)}";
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
                    detail=$"{grain.Crop} · Hall +{town.CropUse(grain.Crop)} and 1 seed";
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
                    detail=$"Seeds · {town.GrainSeeds} grain · {town.MixedSeeds} mixed · {town.FirSeeds} fir";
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
