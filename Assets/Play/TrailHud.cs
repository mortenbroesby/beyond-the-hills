using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum TrailPage { Walk, Actions, Build, Contacts, Camp, Cabin, Gather, Cook, Neighbour, Sleep, Found, Table, Mill, Harbour }
        TrailPage trailPage;
        bool placingHall,previewHome,skyMenu,showTrailTime;
        string siteNotes;

        void CloseTrail()
        {
            trailPage=TrailPage.Walk;
            Map();
        }



        static Rect ClockBounds => new Rect(10,6,156,60);

        static readonly Color FjordInk=new Color32(9,30,48,255);

        void TrailClock(float end=0)
        {
            zones.Add(ClockBounds);
            var frame=ClockBounds;
            if(end>0)
            {
                frame.xMax=end;
                zones.Add(new Rect(144,frame.y,end-144,frame.height));
            }
            var rim=Outline(frame,FjordInk,Brass,12);
            var sky=ClockBounds;
            Picture(new Rect(sky.x+1,sky.y+1,sky.width-2,sky.height-2),world.FieldClock());
            if(end>0 && !SplitHeader) navigationRim=rim;
            float x=end>0 ? (WideControls ? 92 : 108) : 76;
            bool triple=end>0 && WideControls && !paused;
            string phase=town.MoonUp ? "Night" : town.Phase;
            string time=$"{town.Hour:00}:{town.Minute:00}";
            Label(x,triple ? 7 : 12,86,triple ? 17 : 22,$"{town.CurrentSeason} {town.SeasonDay}",triple ? 13 : 15,true,Cream);
            if(triple) Label(x,44,86,19,phase,13,true,Cream);
            Label(x,triple ? 21 : 32,86,26,paused || panel==Panel.Planner ? "Paused" : showTrailTime || triple ? time : phase,17,true,Gold);
        }

        void TrailHeader()
        {
            bool cave=panel==Panel.Cave;
            bool navigation=cave || !town.SettlersComing && !town.BuildingStop && !target.HasValue &&
                (trailPage==TrailPage.Walk || (town.FoundedVillage && trailPage==TrailPage.Actions)) &&
                (town.SoloJourney || (!orders && site<0 && follow<0 && tool==Tool.Inspect && gardenTool==PlotKind.Walk));
            bool playback=!cave && navigation && WideControls && !town.SoloJourney;
            TrailClock(playback ? 294 : navigation && !SplitHeader ? W-8 : 0);
            bool clockAvailable=cave || trailPage==TrailPage.Walk && (town.SoloJourney ||
                (!orders && site<0 && follow<0 && tool==Tool.Inspect && gardenTool==PlotKind.Walk));
            if(!clockAvailable) skyMenu=false;
            else if(ActionAt(ClockBounds,"Sky clock"))
            {
                if(cave) { InspectMine(MinePage.Clock); return; }
                skyMenu=!skyMenu;
            }
            if(skyMenu)
            {
                HudPanel(10,71,162,town.SoloJourney ? 110 : town.NeighboursOpen ? 260 : 210);
                if(town.NeighboursOpen && Button(18,279,146,"Free time",size:16)) { Open(Panel.FreeTime); return; }
                if(!town.SoloJourney && Button(18,229,146,"Daily report",size:16)) { Open(Panel.Daily); return; }
                if(!town.SoloJourney && Button(18,179,146,$"Speed · {speed}×",size:16)) ExecuteMap(MapCommand.Speed,0);
                if(Button(18,79,146,paused ? "Play" : "Pause",true)) paused=!paused;
                if(!playback && Button(18,129,146,showTrailTime ? "Hide time" : "Show time",size:16))
                    TogglePreference(TrailTimeKey,ref showTrailTime);
            }
            if(town.SettlersComing && !cave) return;
            if(navigation)
            {
                if(SplitHeader)
                    navigationRim=Outline(new Rect(W-174,6,168,60),FjordInk,Brass,15);
                if(playback)
                {
                    Box(new Rect(190,18,1,36),Brass,0);
                    var pause=new Rect(194,12,44,48);
                    if(pause.Contains(pointer)) Box(pause,Pine);
                    if(paused) Label(194,12,44,48,"Play",15,true,Gold);
                    else for(int i=0;i<2;i++) Box(new Rect(208+10*i,26,6,20),Cream,1);
                    if(ActionAt(pause,paused ? "Play" : "Pause")) paused=!paused;
                    var rate=new Rect(240,14,46,44);
                    Outline(new Rect(240,20,46,32),rate.Contains(pointer) ? Pine : Ink,Brass,9);
                    Label(240,14,46,44,speed+"×",16,true,Gold);
                    if(ActionAt(rate,"Speed")) ExecuteMap(MapCommand.Speed,0);
                }
            }
            if(SettingsCog(W-58,12,navigation) || !navigation) return;
            if(clockAvailable)
            {
                var bounds=new Rect(W-166,14,44,44);
                bool hot=bounds.Contains(pointer);
                if(hot) Box(bounds,Moss,18);
                float inset=hot && Input.GetMouseButton(0) ? 5 : 3;
                Picture(new Rect(bounds.x+inset,bounds.y+inset,44-2*inset,44-2*inset),mapIcon);
                if(ActionAt(bounds,"Map"))
                {
                    if(cave) InspectMine(MinePage.Chart);
                    else Open(Panel.MeadowMap);
                    return;
                }
            }
            JournalKey(W-114,12);
        }

        bool ActionMenu => trailPage is TrailPage.Harbour or TrailPage.Actions or TrailPage.Build or TrailPage.Contacts or TrailPage.Camp or TrailPage.Cabin or TrailPage.Gather;

        void DismissActions()
        {
            if(WalkingHud) trailPage=TrailPage.Walk;
            else CloseTrail();
        }

        void BackFromActions()
        {
            if(trailPage is TrailPage.Actions or TrailPage.Build) DismissActions();
            else trailPage=TrailPage.Actions;
        }

        void TrailActions()
        {
            float x=W-380;
            if(trailPage==TrailPage.Harbour) { HarbourCard(x); return; }
            bool root=trailPage==TrailPage.Actions;
            bool locate=root && !WalkingHud && !new Rect(0,0,W,H).Contains(HudPoint(world.WorkerPoint(town.Controlled)));
            bool build=trailPage==TrailPage.Build;
            bool atStop=(build || trailPage==TrailPage.Camp) && town.AtFire && !town.InvitationSent;
            float height=root ? (town.SoloJourney || PhoneField ? 376 : 310) : trailPage==TrailPage.Gather || atStop ? 332 : 266;
            bool harbour=root && !WalkingHud && MeadowControls;
            if(harbour) height+=58;
            if(build) height+=56;
            float y=H-height-8;
            bool camp=build || trailPage is TrailPage.Camp or TrailPage.Cabin;
            if(camp) TrailPanel(x,y,height,town.AtFire ? JourneyScene.Fire : JourneyScene.Tent);
            else HudPanel(x,y,370,height);
            bool ready=town.CanArrangePack;
            string heading=trailPage switch {
                TrailPage.Actions=>FieldBook, TrailPage.Build=>"Build", TrailPage.Contacts=>"People",
                TrailPage.Cabin=>"Permanent cabin", TrailPage.Camp=>"Camp", _=>"Gather"
            };
            bool illustrated=root && PhoneField;
            if(illustrated)
            {
                BookHeading(new Rect(x+10,y+6,350,34),town.SoloJourney ? BookScene.People : BookScene.Village,heading);
                Rule(x+28,y+294,314);
            }
            else Label(x,y+5,370,31,heading,22,true,Gold);
            Label(x+4,y+(illustrated ? 40 : 36),362,26,!town.SoloJourney ? (hints && !town.WelcomedNeighbour ? "Village view · Village hints" : "Return to the map for Village view") : ready
                ? $"Logs {town.Timber}    Fish {town.PersonalFish}    Grain {town.CarriedGrain+town.CampGrain}    Meals {town.GrilledFish+town.Porridge}"
                : "Wait for Runa to finish moving",16,true,Cream);
            bool Row(int row,string verb,string detail,MarkArt? emblem,bool enabled=true)
            {
                float top=y+(root ? 153 : build ? 123 : 67)+row*66;
                var hit=new Rect(x+10,top,350,60);
                bool hot=enabled && hit.Contains(pointer);
                if((camp || illustrated) && enabled) ActionPlate(hit,hot,quiet:illustrated);
                else Box(hit,enabled ? hot ? Moss : Pine : Ink,13);
                if(illustrated && emblem.HasValue) FieldIcon(x+41,top+30,48,emblem.Value);
                else if(emblem.HasValue) ActionIcon(x+20,top+9,42,emblem.Value);
                else StoryFace(x+20,top+9,42,verb);
                var prior=alignment;
                alignment=TextAnchor.MiddleLeft;
                Label(x+72,top+4,274,26,verb,19,true,enabled ? Gold : Line,illustrated ? titleFont : null);
                Label(x+72,top+29,279,26,detail,16,false,Cream);
                alignment=prior;
                return enabled && ActionAt(hit,verb);
            }
            if(build && Button(x+10,y+69,350,"Found village",false,ready,16,48))
            {
                ChooseHall();
                return;
            }
            if(harbour && Button(x+10,H-128,350,"Harbour",size:17,h:49))
            {
                OpenHarbour();
                return;
            }
            bool stories=root && town.SoloJourney;
            if(stories && Button(x+130,H-71,locate ? 112 : 230,"Missions",true,size:16,h:50))
            {
                CloseTrail();
                Open(Panel.Missions);
                return;
            }
            if(Button(x+10,H-71,root && !locate && !stories ? 350 : 114,"Back",size:16,h:50)) { BackFromActions(); return; }
            if(root)
            {
                bool Tile(int index,MapCommand command,string name)
                {
                    var r=new Rect(x+10+index*118,y+67,114,78);
                    if(illustrated)
                    {
                        ActionPlate(r,r.Contains(pointer));
                        Outline(new Rect(r.center.x-22,r.y+4,44,44),Enamel,SeaGlass,22);
                    }
                    else Box(r,r.Contains(pointer) ? Moss : Pine,13);
                    float iconY=r.y+(illustrated ? 7 : 5);
                    if(command==MapCommand.Knowledge) ActionIcon(r.center.x-19,iconY,38,MarkArt.Mastery);
                    else Emblem(r.center.x-19,iconY,38,VillageTile(command));
                    Label(r.x,r.y+44,114,29,name,17,true,Gold);
                    return ActionAt(r,name);
                }
                bool study=PhoneField && town.FoundedVillage;
                string first=study ? "Research" : WalkingHud && visit.House.PersonalHome ? "Cabin" : "Build";
                if(Tile(0,study ? MapCommand.Knowledge : MapCommand.Build,first))
                {
                    if(study) { DismissActions(); OpenKnowledge(); return; }
                    if(WalkingHud) { trailPage=TrailPage.Walk; StartChestPlan(); }
                    else if(town.SoloJourney) trailPage=TrailPage.Camp;
                    else { CloseTrail(); ExecuteMap(MapCommand.Build,0); }
                    return;
                }
                if(Tile(1,MapCommand.People,"People"))
                {
                    if(town.SoloJourney) trailPage=TrailPage.Contacts;
                    else { DismissActions(); Open(Panel.People); }
                    return;
                }
                if(Tile(2,MapCommand.Overview,PhoneField ? (town.SoloJourney ? "My day" : "Reports") : "Overview"))
                {
                    DismissActions();
                    if(town.SoloJourney) ShowInnPage(InnPage.Care);
                    else Open(Panel.Ledger);
                    return;
                }
                if(town.SoloJourney)
                {
                    if(Row(0,"Gather","Fish, timber and stone",MarkArt.Gather)) trailPage=TrailPage.Gather;
                    if(Row(1,"Found village","Preview a site for the hall",MarkArt.Bell,ready)) { ChooseHall(); return; }
                }
                else
                {
                    if(PhoneField && Row(1,"Supplies","Goods and production",MarkArt.Logs))
                    {
                        DismissActions();
                        Open(Panel.Goods);
                        return;
                    }
                    if(Row(0,"Tools",WalkingHud ? visit.House.PersonalHome ? "Cabin and exit" : "Chest building and exit" : "Land, fishing and village life",MarkArt.Tools)) { DismissActions(); orders=true; return; }
                }
                if(locate && Button(x+(stories ? 248 : 130),H-71,stories ? 112 : 230,"Find Runa",size:16,h:50))
                {
                    CloseTrail();
                    FocusResident();
                }
            }
            else if(trailPage==TrailPage.Contacts)
            {
                if(Row(0,"Signe","Trading post · Read her letter",null)) { CloseTrail(); Open(Panel.Lantern); ReadFrom(Letter.Signe,InnPage.Journal); }
                if(Row(1,"Edda","Lantern Inn · Read her letter",null)) { CloseTrail(); Open(Panel.Lantern); ReadFrom(Letter.Edda,InnPage.Journal); }
            }
            else if(trailPage==TrailPage.Gather)
            {
                if(Row(0,"Fish","Walk to a bank and fish",MarkArt.Fish,ready))
                {
                    CloseTrail();
                    if(!town.FishFromShore()) Notice("Walk closer to a riverbank");
                }
                if(Row(1,"Cut fir","Walk to a fir and cut it",MarkArt.Axe,ready))
                {
                    CloseTrail();
                    Notice(town.ChopNearestFir());
                }
                var runa=town.Workers[town.Player];
                if(Row(2,"Break boulder",$"Flint pick · +{Town.BoulderYield} stone · Carrying {runa.Count(Good.Stone)}",MarkArt.Boulder,ready))
                {
                    CloseTrail();
                    Notice(town.BreakNearbyBoulder());
                }
            }
            else if(trailPage==TrailPage.Cabin)
            {
                if(Row(0,$"Build cabin · {Town.CabinLogs} logs","Replaces tent · Cannot be moved",MarkArt.Home,town.AtTent && town.Timber>=Town.CabinLogs) && town.BuildCabin())
                {
                    CloseTrail();
                    world.Refresh(0,true);
                    if(!Save()) Notice("Could not save your cabin");
                    return;
                }
                if(Row(1,"Keep tent","Stay free to move camp",MarkArt.Tent)) trailPage=TrailPage.Camp;
            }
            else if(!town.HasStop)
            {
                if(Row(0,"Campfire","1 log · Temporary cooking fire",MarkArt.Fire,ready)) ChooseStop(false);
                if(Row(1,"Shelter","1 log · A portable home",MarkArt.Tent,ready)) ChooseStop(true);
                Label(x+128,y+(build ? 260 : 204),232,46,town.Timber==0 ? "Gather a log first" : "Preview before building",15,true,Gold);
            }
            else if(!town.AtFire)
            {
                if(Row(0,"Walk to camp","Return to cook or sleep",CampMark,ready)) WalkFromLetter(town.StopX,town.StopZ+1);
            }
            else
            {
                if(Row(0,"Cook","Prepare or eat a meal",MarkArt.Cook)) trailPage=TrailPage.Cook;
                if(Row(1,"Sleep","Rest until morning",MarkArt.Bed)) trailPage=TrailPage.Sleep;
                if(atStop && town.TemporaryFire && Row(2,"Pitch a tent","1 log · Keep the fire and food",MarkArt.Tent,town.Timber>0) && town.AddTent())
                {
                    CloseTrail();
                    return;
                }
                if(atStop && town.AtTent && Row(2,"My chest","Store gear for the next stop",MarkArt.Chest))
                {
                    CloseTrail();
                    Open(Panel.Chest);
                    return;
                }
                if(atStop && town.SoloCabin)
                {
                    if(Row(2,"Visit cabin","Hearth, bed and private chest",MarkArt.Door,town.AtDoor(town.Sites[0])))
                    {
                        CloseTrail();
                        EnterRoom(town.Sites[0]);
                    }
                    return;
                }
                if(atStop && town.AtTent && Button(x+130,H-71,112,"Cabin",false,true,16,50)) trailPage=TrailPage.Cabin;
                if(atStop && Button(x+(town.AtTent ? 248 : 130),H-71,town.AtTent ? 112 : 230,"Pack up",false,town.CanPackCamp,16,50) && town.PackCamp())
                {
                    CloseTrail();
                    Notice("Packed for the road");
                }
            }
        }

        // A map selection is only a question. Never turn a walk into a work order.
        Vector2Int? resourceCell;
        Plot selectedTree;

        void ClearWorldChoice()
        {
            ClearSuggestion();
            if(resourceCell.HasValue && world) world.HideGarden();
            pickedNeighbour=null;
            selectedTree=null;
            chosenWork=null;
            resourceCell=null;
        }

        bool OfferResource(Vector2Int cell)
        {
            bool rock=town.BoulderAt(cell.x,cell.y);
            if((!town.OpenMeadow && !rock) || !town.GuidingHero || !WalkingMode || paused ||
                !town.CanArrangePack || !town.Known(cell.x,cell.y)) return false;
            if(town.HasStop && cell.x==town.StopX && cell.y==town.StopZ)
            {
                trailPage=TrailPage.Camp;
                return true;
            }
            selectedTree=null;
            foreach(var tree in town.Trees)
                if(Town.Parent(tree.GX)==cell.x && Town.Parent(tree.GZ)==cell.y)
                { selectedTree=tree; break; }
            if(!rock && selectedTree==null && !town.FishingSpot(cell.x,cell.y))
            {
                if(!town.Water(cell.x,cell.y) || town.BankByWater(cell.x,cell.y,InWorkView) is not NearbyActionTarget bank)
                    return false;
                cell=new Vector2Int(bank.X,bank.Z);
            }
            choosingWork=false;
            neighbourPage=-1;
            resourceCell=cell;
            if(rock || selectedTree!=null)
                world.ShowSpot(Town.Fine(cell.x),Town.Fine(cell.y),
                    rock ? PlotKind.Break : PlotKind.Fell,selectedTree==null || selectedTree.Ripe);
            else world.HideGarden();
            return true;
        }

        bool ResourceActions()
        {
            if(resourceCell is not Vector2Int cell) return false;
            var tree=selectedTree;
            bool rock=town.BoulderAt(cell.x,cell.y);
            if(!town.CanArrangePack || !town.GuidingHero || !WalkingMode || paused ||
                (chosenWork?.CropPlot!=null ? !town.Plots.Contains(chosenWork.Value.CropPlot) :
                 chosenWork?.Patch!=null ? !town.Finds.Contains(chosenWork.Value.Patch) :
                 tree!=null ? !town.Trees.Contains(tree) : !rock && !town.FishingSpot(cell.x,cell.y)))
            { ClearWorldChoice(); return false; }
            if(!rock)
            {
                PersonalDock(null,true);
                return true;
            }
            if(PhoneField)
            {
                personalTray=true;
                if(FieldShortcuts()) return true;
                string problem=town.SpotIssue(Town.Fine(cell.x),Town.Fine(cell.y),PlotKind.Break);
                var hit=FieldSelection(MarkArt.Boulder,"Boulder",problem ?? $"Flint pick · +{Town.BoulderYield} stone");
                if(resourceCell.HasValue && Button(hit.x,hit.y,hit.width,"Break boulder",true,problem==null,16,hit.height))
                {
                    ClearWorldChoice();
                    Notice(town.Tend(Town.Fine(cell.x),Town.Fine(cell.y),PlotKind.Break));
                }
                return true;
            }
            bool kit=MeadowControls && town.SoloJourney;
            float x=kit ? DockLeft : W-248,width=kit ? DockWidth : 238;
            float y=H-(kit ? 201 : town.SoloJourney ? 172 : 250);
            if(kit) KitFrame(58);
            else HudPanel(x,y,width,162);
            string issue=town.SpotIssue(Town.Fine(cell.x),Town.Fine(cell.y),PlotKind.Break);
            SelectionHeading(x,y,width,MarkArt.Boulder,"Boulder",issue ?? $"Flint pick · +{Town.BoulderYield} stone");
            if(Button(x+6,y+(kit ? 62 : 55),width-12,"Break boulder",true,issue==null,16,48))
            {
                ClearWorldChoice();
                Notice(town.Tend(Town.Fine(cell.x),Town.Fine(cell.y),PlotKind.Break));
            }
            float row=kit ? H-75 : y+108;
            if(Button(x+6,row,122,"Walk here",size:16,h:48))
            {
                ClearWorldChoice();
                Notice(town.MoveTo(cell.x,cell.y));
            }
            if(Button(x+133,row,width-139,"Cancel",size:16,h:48)) ClearWorldChoice();
            return true;
        }

        bool JourneyDockVisible => WalkingMode && !resourceCell.HasValue && town.Workers[town.Controlled].Task!=Work.Fishing;

        // A single, stable thumb target. The cast runs normally without input.
        void FishingCard()
        {
            var fisher=town.Workers[town.Controlled];
            float x=WideDock ? DockLeft : Max(140,W-310),width=WideDock ? DockWidth : W-x-10;
            bool casting=town.OpenMeadow && town.PersonalCast && !town.VillageJob && !town.Independent;
            float button=Max(52,46/scale),height=button+110+(casting ? button+5 : 0);
            float y=H-(town.SoloJourney ? 8 : 86)-height;
            if(!town.SoloJourney) personalTray=true;
            HudPanel(x,y,width,height);
            bool playing=town.Reeling;
            bool ready=town.ReelReady && !paused;
            bool preview=casting && town.CanLongCast;
            if(preview) FishPortrait(new Rect(x+8,y+7,53,28),town.CastPreview);
            else ActionIcon(x+10,y+6,32,MarkArt.Fish);
            string heading=preview ? "Cast · "+Town.FishName(town.CastPreview) :
                playing ? $"Fishing · {SimulationClock.NormalSeconds(fisher.Timer)}s" : "Walking to the bank";
            float indent=preview ? 60 : 40;
            Label(x+indent,y+5,width-indent-6,32,heading,17,true,Gold);
            if(playing)
            {
                var mint=new Color32(116,219,168,255);
                float unit=(width-44)/Town.ReelPass;
                float marker=x+22+unit*town.FloatPosition;
                float centre=x+22+unit*town.ReelTarget;
                float half=unit*town.CatchMargin;
                Box(new Rect(x+12,y+42,width-24,24),Moss,12);
                Box(new Rect(centre-half,y+42,2*half,24),mint,6);
                // Gold caps distinguish the catch band even without colour.
                for(int side=-1;side<=1;side+=2)
                    Box(new Rect(centre+side*half-1.5f,y+39,3,30),Gold,1);
                Box(new Rect(marker-7,y+37,14,34),Ink,7);
                Box(new Rect(marker-5,y+39,10,30),Cream,5);
                Box(new Rect(marker-5,y+39,10,14),new Color32(222,86,57,255),5);
                string cue=paused ? "Paused" : town.ReelAttempt>0 ? "Good pull! Faster catch" :
                    town.ReelAttempt<0 ? "Missed · Keep fishing" : ready ? preview ? "Long cast now!" : "Reel now!" :
                    preview ? "Cast in the band" : "Wait or reel in the band";
                Label(x+4,y+72,width-8,26,cue,15,true,ready || town.ReelAttempt>0 ? mint : Cream);
            }
            else Label(x+8,y+40,width-16,52,town.SoloJourney ? "The catch stays in your pack." : "Runa brings the fish home.",15);
            if(casting && Button(x+10,y+105+button,width-20,"Long cast",preview && !paused,town.CanLongCast && !paused,17,button))
            {
                if(town.LongCast()) { liftPointer=null; steering=dragging=false; stickInput=Vector2.zero; }
                return;
            }
            float stop=Max(84,(width-26)*.37f);
            if(Button(x+10,y+100,stop,"Stop",size:16,h:button)) town.StopFishing();
            else if(Button(x+16+stop,y+100,width-stop-26,"Reel",ready && !preview,
                playing && !paused && town.ReelAttempt==0,19,button)) town.Reel();
        }

        void JourneyHud()
        {
            float left=(W-370)/2;
            TrailHeader();
            if(town.SettlersComing)
            {
                HudPanel(left,H-104,370,96);
                Label(left,H-99,370,38,paused ? "Paused · Tap the clock to resume" :
                    town.UnloadingCart ? "Unloading the cart" : "Marta and Erik are on their way",18,true,Gold);
                Label(left,H-62,370,28,"Hall construction starts automatically",16);
                Inset(new Rect(left+16,H-27,338,9),Walnut);
                Box(new Rect(left+16,H-27,338*town.ArrivalProgress,9),Gold,3);
                return;
            }
            if(ActionMenu) { TrailActions(); return; }
            if(trailPage!=TrailPage.Walk) { TrailCard(left); return; }
            bool inspecting=ResourceActions();
            if(inspecting) return;
            if(town.PersonalCast) { FishingCard(); return; }
            bool busy=!JourneyDockVisible;
            float y=H-(busy ? 152 : 78);
            if(busy && target.HasValue && !placingHall && !town.BuildingStop)
                TrailPanel(left,y,H-y-8,previewHome ? JourneyScene.Tent : JourneyScene.Fire);
            else if(busy) HudPanel(left,y,370,H-y-8);
            if(town.BuildingStop)
            {
                Label(left,y+4,370,40,town.BuildingHome ? "Raising the shelter" : "Laying the fire",20,true,Gold);
                Inset(new Rect(left+19,y+53,332,12),Walnut);
                Box(new Rect(left+19,y+53,332*town.StopProgress,12),Gold,3);
                if(Button(left+10,y+88,350,"Cancel work")) town.CancelBuilding();
                return;
            }
            if(target is Vector2Int spot)
            {
                if(placingHall) HallPlacement(left,y,spot);
                else ConfirmStop(left,y,spot);
                return;
            }
            y-=76;
            float dock=Max(140,W-310),span=W-10-dock;
            string status=town.HasTarget ? town.Workers[town.Controlled].Status :
                town.AtInn ? (town.InnEvening ? "Lantern Inn · The table is open" : "Lantern Inn · A bed for the night") :
                town.AtPost ? "Signe · The trading post" : town.AtFire ?
                (town.TemporaryFire ? "Campfire · No land claimed" : town.SoloCabin ? "Runa’s cabin" : "Shelter") :
                town.HasStop ? "Your fire is waiting" : "";
            string primary=
                town.SoloCabin && town.AtCabin(town.Sites[0]) ? "Visit cabin" :
                town.AtFire ? "Cook" : town.AtInn ? "Lantern Inn" : town.AtPost ? "Talk to Signe" :
                town.OpenMeadow && town.AtSecret(Secret.Snowstead) && !paused ? "Meet the growers" :
                town.OpenMeadow && town.AtSecret(Secret.Abbey) && !paused ? "Meet the scribe" :
                town.OpenMeadow && town.AtSecret(Secret.Ford) && !paused ? "Inspect span" :
                town.OpenMeadow && town.AtSecret(Secret.Netters) && !paused ? "Meet the Netters" :
                town.OpenMeadow && town.AtSecret(Secret.HerbWood) && !paused ? "Inspect herbs" :
                town.AtPass && !paused ? "Inspect pass" : town.OpenMeadow && town.AtRune && !paused ? "Read carving" :
                town.HasStop ? "Walk to camp" : null;
            string hint=CareHint;
            if(!string.IsNullOrEmpty(hint)) status=hint;
            bool travelling=town.HasTarget && string.IsNullOrEmpty(hint);
            QuickBar(travelling ? status : null);
            if(choosingTarget || ActionMenu || panel!=Panel.Map) return;
            y-=activityHeight;
            if(PhoneField)
            {
                dock=DockLeft;
                span=DockWidth;
                y=H-150-activityHeight;
                if(primary!=null) HudPanel(dock,y,span,70);
            }
            if(fieldKit)
            {
                dock=DockLeft;
                span=DockWidth-84;
                y=WalkingRow-8;
                if(primary==null)
                {
                    bool showStatus=!travelling && status!="";
                    Label(dock,WalkingRow,span,54,showStatus ? status : "Field kit",showStatus ? 15 : 18,true,Gold,titleFont);
                    return;
                }
            }
            if(primary==null)
            {
                if(!travelling && status!="")
                {
                    HudPanel(dock,y+8,span,54);
                    Label(dock+1,y+8,span-2,54,status,15,true,Gold);
                }
                return;
            }
            string place=town.AtFire ? town.TemporaryFire ? "Campfire" : town.SoloCabin ? "Runa’s cabin" : "Shelter" :
                town.AtInn ? "Inn" : town.AtPost ? "Trading post" : primary=="Inspect pass" ? "Rowan Pass" :
                primary=="Meet the growers" ? "Snowstead" :
                primary=="Meet the scribe" ? "Birch Abbey" :
                primary=="Inspect span" ? "Alder Ford" :
                primary=="Meet the Netters" ? "Reedbank" :
                primary=="Inspect herbs" ? "Violet Wood" : primary=="Read carving" ? "Pine stone" : town.HasStop ? "Camp" : "Timber";
            if(!string.IsNullOrEmpty(hint))
            {
                float hintY=fieldKit ? H-204-activityHeight : y-48;
                float hintWidth=fieldKit ? DockWidth : span;
                HudPanel(dock,hintY,hintWidth,48);
                Label(dock+4,hintY,hintWidth-8,48,status,15,true,Gold);
            }
            // The panel still shields its full width. Inset the row, including its press rim.
            if(PhoneField)
            {
                dock+=FieldGutter;
                span-=2*FieldGutter;
            }
            if(primary=="Cook")
            {
                bool framed=fieldKit || PhoneField;
                var hit=new Rect(framed ? dock : DockLeft,y+8,framed ? span : DockWidth,54);
                bool ready=town.CanArrangePack;
                ActionPlate(hit,ready && hit.Contains(pointer),quiet:true);
                string caption=hit.width<220 ? primary : place+"  ·  "+primary;
                float label=Measure(caption,17,hit.width).x+6;
                float iconLeft=hit.center.x-(label+43)/2;
                ActionIcon(iconLeft,hit.center.y-21,38,MarkArt.Cook);
                Label(iconLeft+43,hit.y,label,hit.height-3,caption,17,true,ready ? Cream : Line);
                if(ready && ActionAt(hit,primary))
                {
                    skyMenu=false;
                    trailPage=TrailPage.Cook;
                }
                return;
            }
            MarkArt? symbol=primary switch {
                "Meet the growers" or "Meet the scribe" or "Visit cabin" or "Lantern Inn"=>MarkArt.Door, "Walk to camp"=>CampMark,
                "Meet the Netters"=>MarkArt.Fish,
                "Inspect span" or "Inspect pass" or "Read carving" or "Inspect herbs"=>MarkArt.Compass, _=>null };
            if(!NearbyAction(dock,y+8,span,place,primary,primary,enabled:town.CanArrangePack,
                mark:symbol,speaker:primary=="Talk to Signe" ? "Signe" : null)) return;
            skyMenu=false;
            switch(primary)
            {
                case "Visit cabin": EnterRoom(town.Sites[0]); break;
                case "Lantern Inn": ShowInnPage(InnPage.Door); break;
                case "Talk to Signe": trailPage=TrailPage.Neighbour; break;
                case "Inspect pass": ReadRumour(Secret.Lookout); break;
                case "Meet the growers": ReadRumour(Secret.Snowstead); break;
                case "Meet the scribe": ReadRumour(Secret.Abbey); break;
                case "Inspect span": ReadRumour(Secret.Ford); break;
                case "Meet the Netters": ReadRumour(Secret.Netters); break;
                case "Inspect herbs": ReadRumour(Secret.HerbWood); break;
                case "Read carving": ReadRumour(Secret.Rune); break;
                case "Walk to camp": WalkFromLetter(town.StopX,town.StopZ+1); break;
            }
        }

        MarkArt CampMark => town.TemporaryFire ? MarkArt.Fire : town.SoloCabin ? MarkArt.Home : MarkArt.Tent;

        void ChooseStop(bool home)
        {
            trailPage=TrailPage.Walk;
            previewHome=home;
            var w=town.Workers[town.Controlled];
            var feet=new Vector2Int(RoundToInt(w.X),RoundToInt(w.Z));
            var cell=feet+Vector2Int.down;
            if(town.CampIssue(cell.x,cell.y)!="")
            {
                // Keep the intended entrance close to Runa when the bank blocks the default yard.
                int best=int.MaxValue;
                for(int dz=-2;dz<=2;dz++)
                for(int dx=-2;dx<=2;dx++)
                {
                    var candidate=feet+new Vector2Int(dx,dz);
                    int distance=dx*dx+(dz+1)*(dz+1);
                    if(distance>=best || town.CampIssue(candidate.x,candidate.y)!="") continue;
                    cell=candidate;
                    best=distance;
                }
            }
            framingResident=false;
            world.Focus(cell.x,cell.y);
            PreviewCamp(cell);
        }

        void PreviewCamp(Vector2Int spot)
        {
            steering=false;
            stickInput=Vector2.zero;
            target=spot;
            bool valid=town.CampIssue(spot.x,spot.y)=="";
            siteNotes=valid ? town.SiteNotes(spot.x,spot.y) : "";
            world.GroveGuide(spot.x,spot.y,valid);
        }

        void ConfirmStop(float x,float y,Vector2Int spot)
        {
            string issue=town.CampIssue(spot.x,spot.y);
            if(town.Timber==0) issue="Cut a fir first. You need one log.";
            Label(x,y+3,370,28,previewHome ? "Build a home · 1 log" : "Light a temporary fire · 1 log",19,true,Gold);
            Label(x,y+31,370,24,previewHome ? "Pack up to take your shelter with you." : "Cook or sleep here. Packing leaves no claim.",15);
            Label(x+4,y+56,362,31,issue=="" ? siteNotes : issue,15,true,Cream);
            if(Button(x+9,y+89,138,"Cancel")) CloseTrail();
            if(Button(x+153,y+89,208,previewHome ? "Build shelter" : "Light fire",true,issue=="") &&
                (previewHome ? town.PitchCamp(spot.x,spot.y) : town.LightFire(spot.x,spot.y)))
            {
                CloseTrail();
                world.Focus(spot.x,spot.y);
                zoom=Max(3.2f,2.1f/Aspect);
            }
        }

        void ChooseHall()
        {
            CloseTrail();
            placingHall=true;
            steering=framingResident=false;
            stickInput=Vector2.zero;
            var w=town.Workers[town.Player];
            planFacing=0;
            var cell=new Vector2Int(RoundToInt(w.X),RoundToInt(w.Z)-1);
            world.Size=zoom=narrow ? 9 : 6;
            world.Focus(cell.x,cell.y);
            PreviewHall(cell);
        }

        void PreviewHall(Vector2Int cell)
        {
            target=cell;
            siteNotes=town.HallIssue(cell.x,cell.y,planFacing);
            if(siteNotes=="")
            {
                world.Focus(cell.x,cell.y);
                world.Pan(Vector2.up*(Screen.height*.08f));
            }
            world.Preview(cell.x,cell.y,Kind.Hall,siteNotes=="",planFacing);
        }

        void HallPlacement(float x,float y,Vector2Int spot)
        {
            bool valid=siteNotes=="";
            Label(x,y+4,370,30,"Village hall · 1 plank from the cart",18,true,Gold);
            Label(x,y+34,370,43,valid ? "Tap land to move the hall.\nThe arrow marks the entrance." : siteNotes,16);
            if(Button(x+9,y+89,92,"Cancel",size:16)) { CloseTrail(); return; }
            if(Button(x+107,y+89,97,"Rotate",size:16))
            {
                planFacing=(planFacing+1)%4;
                PreviewHall(spot);
                return;
            }
            if(Button(x+210,y+89,151,"Confirm site",true,valid,16))
            {
                world.Focus(spot.x,spot.y);
                world.Pan(Vector2.up*(Screen.height*.12f));
                trailPage=TrailPage.Found;
            }
        }

        void CommitHall()
        {
            if(target is not Vector2Int cell) { CloseTrail(); return; }
            if(!town.OrderVillage(cell.x,cell.y,planFacing))
            {
                trailPage=TrailPage.Walk;
                PreviewHall(cell);
                return;
            }
            CloseTrail();
            paused=false;
            world.Focus(cell.x,cell.y);
            zoom=Max(4,2.4f/Aspect);
            Save();
        }

        void EnterFoundedVillage()
        {
            float elapsed=age, previousZoom=zoom;
            float yaw=world.Yaw;
            StartValley(null,town);
            age=elapsed;
            world.RotateMap(yaw);
            if(Personal) zoom=previousZoom;
            else Centre();
            world.Size=zoom;
            Open(Panel.Planner);
            Save();
        }

        void CampRecipes(float x)
        {
            float height=Min(H-96,602),y=H-height-8;
            HudPanel(x,y,370,height);
            Label(x,y+3,370,42,"Campfire",25,true);
            float banner=Min(150,height-394);
            Panorama(Vista.Fire,new Rect(x+12,y+46,346,banner));
            float stride=(height-118-banner)/2;
            void Recipe(float top,bool fish)
            {
                string dish=fish ? "Grilled fish" : "Porridge";
                int stock=fish ? town.PersonalFish : town.CampGrain;
                int ready=fish ? town.GrilledFish : town.Porridge;
                bool cook=town.AtFire && stock>0;
                bool eat=ready>0 && town.AtFire && town.KitchenTicks==0;
                Outline(new Rect(x+10,top,350,stride-8),Ink,cook || eat ? Brass : Binding,13);
                float size=stride-66;
                ValleyItem(fish ? 0 : 1,3,x+18,top+2,size);
                float left=x+24+size;
                Label(left,top+4,352-size-24,size*.55f,dish+" · "+ready+" ready",18,true,Cream,titleFont);
                Label(left,top+size*.55f,328-size,size*.45f,fish ? $"1 fish needed · {stock} in pack" :
                    $"1 grain needed · {stock} in camp",15,true,Gold);
                if(Button(x+17,top+size+7,166,fish ? "Grill fish" : "Make porridge",!eat,cook,16))
                {
                    if(fish) town.CookFish(); else town.CookPorridge();
                }
                if(Button(x+187,top+size+7,166,fish ? "Eat fish" : "Eat porridge",eat,eat,16))
                {
                    if(fish) town.EatFish(); else town.EatPorridge();
                }
            }
            Recipe(y+54+banner,true);
            Recipe(y+54+banner+stride,false);
            if(Button(x+13,y+height-56,132,"Back",size:16)) { Back(); return; }
            Label(x+150,y+height-56,207,44,"Meals eaten · "+town.MealsEaten,16,true,Gold);
        }

        // Keep the action row on its existing baseline and grow upward into the scene.
        void TrailPanel(float x,float y,float height,JourneyScene scene)
        {
            float art=H<640 ? 64 : 108;
            HudPanel(x,y-art,370,height+art);
            JourneyArt(new Rect(x+12,y-art+10,346,art-5),scene);
        }

        void TrailCard(float x)
        {
            if(trailPage==TrailPage.Mill) { MillCard(x); return; }
            if(trailPage==TrailPage.Cook) { CampRecipes(x); return; }
            if(trailPage is TrailPage.Found or TrailPage.Sleep)
            {
                bool found=trailPage==TrailPage.Found;
                float top=H-167;
                TrailPanel(x,top,159,found ? JourneyScene.Cart : JourneyScene.Night);
                Label(x,top+6,370,33,found ? "Found the village here?" : "A night by the fire",21,true,Gold,titleFont);
                string body=found ? town.HasStop
                    ? "Pack up camp and call the cart.\nMarta and Erik will build the hall here."
                    : "Marta and Erik will bring supplies and build the hall here. You’ll keep playing as Runa."
                    : $"Rest until {town.WakeHour:00}:00.\nYour supplies will be here when you wake.";
                Label(x+14,top+39,342,58,body,16,true,Cream);
                if(Button(x+10,top+100,135,"Back",size:16,h:49)) { Back(); return; }
                if(Button(x+151,top+100,209,found ? "Call the cart" : "Sleep until morning",true,size:16,h:49))
                {
                    if(found) CommitHall();
                    else if(town.SleepByFire())
                    {
                        CloseTrail();
                        Notice("Morning in "+LandscapeName);
                    }
                }
                return;
            }
            float y=H-244;
            HudPanel(x,y,370,236);
            void Title(string text) => Label(x,y+7,370,30,text,20,true,Gold);
            bool Act(string text,bool enabled=true) => Button(x+151,y+180,209,text,true,enabled,16);
            if(Button(x+10,y+180,135,"Back",size:16)) { Back(); return; }
            switch(trailPage)
            {
                case TrailPage.Table:
                    Title("Runa’s supper");
                    Label(x,y+40,370,28,$"Fresh fish in village stores · {town.Fish}",16);
                    if(Button(x+10,y+72,172,"Eat fish · "+town.GrilledFish,false,town.GrilledFish>0,16)) town.EatFish();
                    if(Button(x+188,y+72,172,"Eat porridge · "+town.Porridge,false,town.Porridge>0,16)) town.EatPorridge();
                    if(!town.AtHall)
                    {
                        if(Act("Walk to hall")) { CloseTrail(); Notice(town.MoveTo(town.HomeX,town.HomeZ)); }
                    }
                    else if(Act("Grill 1 shared fish",town.HallReady && town.Fish>0)) town.GrillHallFish();
                    Label(x,y+124,370,34,town.HallReady ? "Grill at the hall gate for yourself or Signe." : "Finish the hall to use its hearth.",15);
                    break;
                case TrailPage.Neighbour:
                    void Signe(string line) => Speech(x,y+10,"Signe",line,height:151);
                    if(town.SupperShared)
                    {
                        Signe("He ate every bite, Runa. Even the tail! Will you take a letter to Father? His mill’s been quiet since the flood.");
                        if(Act("Read the letter")) trailPage=TrailPage.Mill;
                    }
                    else if(!town.SupperPromised)
                    {
                        Signe("He says he’s eaten. His stomach says otherwise. Could you grill him a fish? Try the river east of here.");
                        if(Act("I’ll help") && town.AcceptFavour()) CloseTrail();
                    }
                    else
                    {
                        Signe("One grilled fish will do. I’ll keep him talking while you get the fire going.");
                        if(Act("Share grilled fish",town.GrilledFish>0) && town.ShareSupper()) Notice("Supper shared with Signe");
                    }
                    break;
            }
        }
    }
}
