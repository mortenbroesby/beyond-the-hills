using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        RoomVisit visit;
        Furnishing placing;
        int selectedFurniture, previewCell;
        bool canPlacePiece;
        bool confirmSleep;
        string roomHint;

        static string RoomName(Site s) => s.Kind==Kind.Hall ? "Village hall" : BuildingName(s.Kind);
        int roomGoal;
        bool usingRack,roomServices;
        float rackFeedbackUntil;

        void EnterRoom(Site house)
        {
            if(!town.AtDoor(house)) return;
            OpenRoom(new RoomVisit(house,town.EntranceIndex(house)));
        }

        void SwitchRoomLevel(int level)
        {
            if(!visit.ChangeLevel(level)) return;
            CancelPlacement();
            selectedFurniture=roomGoal=-1;
            confirmSleep=false;
            furniturePage=0;
            if(!ManagingBuilding) world.ArriveOnLevel();
            AdvanceRoom(0);
        }

        void HelpSurveyor()
        {
            if(!town.HelpSurveyor(visit)) return;
            roomHint=Save() ? "Surveyor safe · Chart added to map" : "Chart received · Could not save";
        }

        void RecoverLantern()
        {
            if(!town.TakeLantern(visit)) return;
            roomHint="Lantern packed · Tap it in Pack to equip";
            if(!Save()) Notice("Could not save this discovery");
        }

        bool villageRoom;
        int seenRoomRevision;

        void OpenRoom(RoomVisit room,bool village=false)
        {
            if(room==null || !room.House.Enterable) return;
            roomServices=false;
            villageRoom=village;
            seenRoomRevision=room.House.RoomRevision;
            if(!village) town.Hold();
            visit=room;
            usingRack=false;
            gardenPage=false;
            CancelPlacement();
            selectedFurniture=-1;
            confirmSleep=false;
            roomHint="";
            roomGoal=-1;
            Deselect();
            Open(Panel.Room);
            furniturePage=0;
            if(ManagingBuilding)
            {
                steering=dragging=false;
                stickInput=Vector2.zero;
                return;
            }
            world.ShowRoom(village ? null : town.Workers[town.Controlled],room,reduced);
            world.RoomFrame(visit,-1,false,0,reduced);
        }

        // Keep the held gesture tied to the original touch until release.
        Vector2 stickOrigin;
        int stickFinger=-1;

        void WalkIntoCutaway(Vector2 drive)
        {
            if(!Personal) return;
            var worker=town.Workers[town.Controlled];
            foreach(var site in town.Sites)
            {
                if(!BuildingModel.HasInterior(site.Kind) || !site.Complete) continue;
                var gate=town.VisitorGate(site);
                var offset=new Vector2(worker.FootX-gate.X,worker.FootZ-gate.Z);
                if(offset.sqrMagnitude>1) continue;
                var inward=new Vector2(site.X-site.GateX,site.Z-site.GateZ).normalized;
                if(Vector2.Dot(drive,inward)<.7f*drive.magnitude ||
                   Mathf.Abs(offset.x*inward.y-offset.y*inward.x)>.46f ||
                   Vector2.Dot(offset,inward)<-.28f || !town.AtDoor(site)) continue;
                bool held=steering;
                EnterRoom(site);
                steering=held;
                return;
            }
        }
        bool WalkingInCutaway => !villageRoom && visit!=null && BuildingModel.Cutaway(visit);

        void InputInterior(bool interact,Vector2 direction)
        {
            bool cave=panel==Panel.Cave;
            if(!cave && ManagingBuilding) return;
            if(!cave)
            {
                if(CameraInput(true)) return;
                if(WalkingInCutaway && !OverInterface(Input.mousePosition)) WheelZoom();
            }
            else if(!ScreenActionFocused && Input.GetKeyDown(KeyCode.Space)) paused=!paused;
            if(cave && interact)
            {
                MineAction();
                if(redDoor!=null) return;
            }
            if(cave || (!roomServices && !villageRoom && !confirmSleep && placing==Furnishing.None))
            {
                KeyboardWalk(direction);
                // Keep steering independent of the action button.
                for(int i=0;TouchControls && i<Input.touchCount;i++)
                {
                    var t=Input.GetTouch(i);
                    var delta=HudPoint(t.position)-(steering ? stickOrigin : StickCentre);
                    if(!steering && t.phase==TouchPhase.Began && delta.magnitude<61)
                    {
                        stickOrigin=StickCentre;
                        stickFinger=t.fingerId;
                        steering=true;
                    }
                    if(!steering || t.fingerId!=stickFinger) continue;
                    dragging=false;
                    if(t.phase==TouchPhase.Ended || t.phase==TouchPhase.Canceled) steering=false;
                    else Steer(delta);
                    return;
                }
            }
            steering=false;
            if(cave || Input.touchCount>1) { dragging=false; return; }
            bool touch=Input.touchCount==1;
            var finger=touch ? Input.GetTouch(0) : default;
            var point=touch ? finger.position : (Vector2)Input.mousePosition;
            if(touch && finger.phase==TouchPhase.Canceled) { dragging=false; return; }
            if(touch ? finger.phase==TouchPhase.Began : Input.GetMouseButtonDown(0))
            {
                float y=HudPoint(point).y;
                dragging=y>70 && y<H-104 && !OverInterface(point);
                press=point;
            }
            if(!dragging) return;
            if(Vector2.Distance(press,point)>12*scale) { dragging=false; return; }
            if(touch ? finger.phase==TouchPhase.Ended : Input.GetMouseButtonUp(0))
            {
                dragging=false;
                RoomTap(point);
            }
        }

        void RoomTap(Vector2 point)
        {
            if(confirmSleep || ManagingBuilding) return;
            int cell=placing==Furnishing.None ? world.FurnitureCell(visit,point) : -1;
            if(!villageRoom && cell<0 && placing==Furnishing.None && BuildingModel.VillageHall(visit) && world.HitHallRack(point))
            {
                InspectHallLogs();
                return;
            }
            if(!villageRoom && cell<0 && placing==Furnishing.None && visit.HasRack && world.HitRoomStock(point))
            {
                ApproachRack();
                return;
            }
            if(cell<0) cell=world.FloorCell(point);
            if(cell<0) return;
            roomHint="";
            if(placing!=Furnishing.None)
            {
                int side=visit.Width;
                previewCell=Mathf.Min(cell/side,visit.Rows-RoomVisit.Height(placing))*side+Mathf.Min(cell%side,side-2);
                canPlacePiece=visit.Place(previewCell,placing,preview:true);
                if(!canPlacePiece) roomHint=visit.WorkArea(previewCell) || visit.WorkArea(previewCell+1)
                    ? "Keep the work area clear" : "Keep the door, paths and furniture clear";
                return;
            }
            if(villageRoom)
            {
                selectedFurniture=visit.Anchor(cell);
                if(visit.IsDoor(cell)) Back();
                return;
            }
            usingRack=false;
            if(visit.HallRack(cell)) { InspectHallLogs(); return; }
            if(visit.HasRack && visit.WorkArea(cell)) { ApproachRack(); return; }
            if(!visit.Open(cell))
            {
                if(visit.House.PersonalHome && visit.Anchor(cell)>=0) roomServices=true;
                if(visit.WorkArea(cell)) roomHint=$"Fixed work area · {visit.Width} × {visit.Rows} room";
                selectedFurniture=visit.Anchor(cell);
                roomGoal=-1;
                return;
            }
            selectedFurniture=-1;
            if(visit.IsDoor(cell) && visit.Feet==cell && world.AtRoomCell(cell)) Back();
            else if(!town.GuidingHero || visit.IsDoor(cell)) roomGoal=cell;
        }

        void ApproachRack()
        {
            selectedFurniture=-1;
            roomGoal=visit.RackApproach();
            usingRack=roomGoal>=0;
            if(usingRack && ManagingBuilding)
            {
                // Reachability still matters when accessing a rack from the gate.
                while(visit.Feet!=roomGoal && visit.Step(visit.NextStep(roomGoal))) {}
                usingRack=visit.AtRack;
                roomGoal=-1;
            }
            roomHint=usingRack ? "" : "Clear a floor tile beside the rack";
        }

        void LeaveRack()
        {
            usingRack=false;
            roomGoal=-1;
            roomHint="";
        }

        void InspectHallLogs()
        {
            roomGoal=selectedFurniture=-1;
            roomHint="";
            usingRack=true;
        }

        void HallLogHud(float x,float y,bool still)
        {
            int stock=town.Available(Good.Log),held=town.Workers[town.Controlled].Count(Good.Log);
            HudPanel(x,y-48,364,109,47);
            Label(x,y-39,364,30,$"Shared logs · {stock}     Pack · {held}",16,true,Cream);
            if(Button(x+8,y+8,112,"Store log",false,still && town.CanTransfer(Good.Log,false,visit),16))
                town.Transfer(Good.Log,false,hall:visit);
            if(Button(x+126,y+8,112,"Take log",false,still && town.CanTransfer(Good.Log,true,visit),16))
                town.Transfer(Good.Log,true,hall:visit);
            if(Button(x+244,y+8,112,"Done",size:16)) LeaveRack();
        }

        void RackHud(float x,float y,bool still)
        {
            var s=visit.House;
            var input=town.RackInput(s);
            var output=town.RackOutput(s);
            if(output!=Good.None) input=Good.None;
            var hero=town.Workers[town.Controlled];
            bool walking=!still || !visit.AtRack;
            string give=input==Good.None ? null : town.RackBlock(visit,input,true);
            string take=output==Good.None ? null : town.RackBlock(visit,output,false);
            string stock=SupplyStatus() ?? "Empty";
            Good item=output!=Good.None ? output : input;
            string hint=walking ? "Walking to supplies" : s.Suspended ? "Workplace suspended" :
                item==Good.None ? "Waiting for harvest" :
                stock+"  ·  Pack · "+item+" ×"+hero.Count(item);
            if(!walking && roomHint!="" && Time.unscaledTime<rackFeedbackUntil) hint=roomHint+"  ·  "+stock;
            HudPanel(x,y-48,364,109,47);
            Label(x,y-39,364,30,hint,15,true,Cream);
            if(walking || s.Suspended || item==Good.None)
            {
                if(Button(x+8,y+8,348,walking ? "Cancel" : "Done")) LeaveRack();
                return;
            }
            bool both=input!=Good.None && output!=Good.None;
            void Transfer(Good good,bool giving,string block,float left)
            {
                string label=(giving ? "Give " : "Take ")+good.ToString().ToLowerInvariant();
                if(!Button(left,y+8,both ? 128 : 262,block ?? label,true,block==null,both ? 14 : 16) ||
                    !town.UseRack(visit,good,giving)) return;
                if(!ManagingBuilding) world.RoomFrame(visit,-1,false,0,reduced);
                roomHint=(giving ? "Gave 1 " : "Took 1 ")+good.ToString().ToLowerInvariant();
                rackFeedbackUntil=Time.unscaledTime+1.4f;
            }
            if(input!=Good.None) Transfer(input,true,give,x+8);
            if(output!=Good.None) Transfer(output,false,take,x+(both ? 142 : 8));
            if(Button(x+276,y+8,80,"Done",size:16)) LeaveRack();
        }

        void CancelPlacement()
        {
            placing=Furnishing.None;
            previewCell=-1;
            canPlacePiece=false;
            roomHint="";
        }

        void ConfirmPiece()
        {
            if(!canPlacePiece) return;
            if(villageRoom)
            {
                if(town.OrderPiece(visit,previewCell,placing)) CancelPlacement();
                else roomHint="Cannot place here now";
                return;
            }
            if(placing==Furnishing.Store ? town.BuildChest(visit,previewCell) : visit.Place(previewCell,placing))
                CancelPlacement();
            else roomHint="Need one spare village plank";
        }

        void UseFurniture()
        {
            visit.SelectChest(selectedFurniture);
            var item=visit.ItemAt(selectedFurniture);
            if(town.CanOpenChest(visit)) Open(Panel.Chest);
            else if(item==Furnishing.Bed) confirmSleep=true;
        }

        void ConfirmSleep()
        {
            if(!confirmSleep || !town.SleepUntilMorning(visit,selectedFurniture)) return;
            confirmSleep=false;
            selectedFurniture=-1;
            roomHint="Morning · Day "+town.Day;
            world.Refresh(0,true);
            Save();
        }

        void DriveRoom(Vector2 direction)
        {
            roomGoal=-1;
            selectedFurniture=-1;
            usingRack=false;
            if(!world.AtRoomCell(visit.Feet)) return;
            if(visit.IsDoor(visit.Feet) && BuildingModel.Cutaway(visit) &&
               -direction.y>=.7f*direction.magnitude)
            {
                bool held=steering;
                Back();
                steering=held;
                return;
            }
            int x=Mathf.Abs(direction.x)>.38f*direction.magnitude ? System.Math.Sign(direction.x) : 0;
            int y=Mathf.Abs(direction.y)>.38f*direction.magnitude ? -System.Math.Sign(direction.y)*visit.Width : 0;
            int start=visit.Feet;
            bool across=x!=0 && visit.CanStep(start+x), along=y!=0 && visit.CanStep(start+y);
            // Diagonals need both clear sides. Never cut the corner of a bed.
            if(across && along && visit.Open(start+x+y))
            {
                visit.Step(start+x);
                visit.Step(start+x+y);
            }
            else if(across && (!along || Mathf.Abs(direction.x)>Mathf.Abs(direction.y))) visit.Step(start+x);
            else if(along) visit.Step(start+y);
        }

        void AdvanceRoom(float dt)
        {
            if(seenRoomRevision!=visit.House.RoomRevision)
            {
                seenRoomRevision=visit.House.RoomRevision;
                visit.RefreshFurniture();
                selectedFurniture=roomGoal=-1;
                roomHint="";
            }
            if(ManagingBuilding) return;
            if(roomGoal>=0 && world.AtRoomCell(visit.Feet))
            {
                if(!visit.Step(visit.NextStep(roomGoal))) roomGoal=-1;
            }
            var s=visit.House;
            bool plan=s.RoomOrder!=Furnishing.None && s.RoomCell/visit.Cells==visit.Level;
            if(plan) world.PreviewPiece(s.RoomCell%visit.Cells,s.RoomOrder,true);
            else world.PreviewPiece(previewCell,placing,canPlacePiece);
            world.RoomFrame(visit,roomGoal,plan || placing!=Furnishing.None,dt,reduced);
        }

        void FestivalHud(float x,Site inn)
        {
            int index=town.Sites.IndexOf(inn);
            if(index<0) return;
            var first=town.InsideAtWork(inn);
            var second=first==null ? null : town.InsideAtWork(inn,first);
            bool together=second!=null;
            bool held=town.FestivalDay==town.Day;
            string issue=town.GatheringIssue(index);
            Card(x,74,364,67);
            string title=together ? first.Name+" & "+second.Name : "Hearth festival";
            Label(x+4,79,177,25,title,16,true,Gold);
            Label(x+4,104,177,28,held ? "Toast led today" : together ? "One dawn of help" :
                issue=="Guests invited" ? "Guests on the way" : "Two neighbours",14);
            if(held)
                Label(x+182,80,174,54,"See Suppers → Comfort",15,true,Cream);
            else if(together)
            {
                if(Button(x+181,85,175,"Lead a toast",true,size:16) && town.LeadToast(visit))
                    roomHint="You raised a cup with "+first.Name+" and "+second.Name;
            }
            else if(Button(x+181,85,175,issue=="" ? "Invite two · 1 loaf" : issue,true,issue=="",15))
                town.Invite(index);
        }

        void FurnishingBar(float x,float y,string hint,bool bed)
        {
            var piece=placing!=Furnishing.None ? placing : selectedFurniture>=0 ?
                (bed ? Furnishing.Bed : Furnishing.Store) : visit.House.RoomOrder;
            var mark=piece==Furnishing.Bed ? ManagementArt.Bed : piece==Furnishing.Store ?
                ManagementArt.Chest : ManagementArt.Construction;
            ManagementIcon(mark,x+9,y-45,40);
            Label(x+52,y-47,302,46,hint,Measure(hint,16,302).y>44 ? 14 : 16,true,Cream,titleFont);
        }

        void VillageRoomHud(float x,float y,bool space,bool bed)
        {
            var s=visit.House;
            bool plank=town.SparePlanks>0;
            string hint;
            HudPanel(x,y-48,364,109,47);
            if(s.RoomOrder!=Furnishing.None)
            {
                var worker=town.RoomBuilder(s);
                string floor=s.Levels>1 ? $"Floor {s.RoomCell/visit.Cells+1} · " : "";
                hint=floor+(paused ? "Paused" : s.Suspended ? "Work suspended" :
                    worker!=null ? worker.Status : !plank && s.RoomOrder==Furnishing.Store ?
                    "Waiting for a plank" : "Waiting for a free villager");
                if(Button(x+8,y+8,230,"Cancel order",false,true,16)) town.CancelPiece(s);
            }
            else if(placing!=Furnishing.None)
            {
                bool chest=placing==Furnishing.Store;
                hint=roomHint!="" ? roomHint : canPlacePiece ? "A free villager will build this" :
                    chest ? "Tap the floor · Public chest · 24 slots" : "Tap the floor · Bed · No materials";
                if(Button(x+8,y+8,174,chest ? "Order · 1 plank" : "Order bed",true,
                    canPlacePiece && (!chest || plank),16)) ConfirmPiece();
                if(Button(x+188,y+8,168,"Cancel")) CancelPlacement();
                FurnishingBar(x,y,hint,bed);
                return;
            }
            else if(selectedFurniture>=0)
            {
                hint=bed ? "Bed · Removing keeps housing capacity" :
                    visit.ItemAt(selectedFurniture)==Furnishing.Store ? "Public chest · 24 slots" : "Private chest";
                if(bed && Button(x+8,y+8,128,"Remove bed",false,visit.CanEdit(selectedFurniture),16))
                {
                    visit.Remove(selectedFurniture);
                    selectedFurniture=-1;
                }
                if(Button(x+(bed?142:8),y+8,bed?96:230,"Done",true)) selectedFurniture=-1;
            }
            else
            {
                bool home=s.IsHome;
                bool full=home && visit.Beds>=visit.BedLimit;
                hint=s.Suspended ? "Resume work outside to order furniture" :
                    full ? "Select a bed to free space" :
                    !space ? "Room full" : ManagingBuilding ? BuildingActivity() ?? "Choose furniture to order" : "Choose furniture, then tap the floor";
                if(home && Button(x+8,y+8,102,"Plan bed",false,space && !full && !s.Suspended,16))
                    BeginFurnishing(Furnishing.Bed);
                if(Button(x+(home?116:8),y+8,home?122:230,plank ? "Plan chest" : "Need 1 plank",true,
                    space && plank && !s.Suspended,16)) BeginFurnishing(Furnishing.Store);
            }
            FurnishingBar(x,y,hint,bed);
            if(Button(x+244,y+8,112,LeaveBuilding,size:17)) Back();
        }

        bool gardenPage;

        void HomesteadHud(float x,float y,Site house,bool still)
        {
            int boards=town.Workers[town.Player].Count(Good.Plank);
            bool ready=house.GardenReady(town.Day);
            Card(x,y-54,364,55);
            string info=!house.Homestead ? town.HenKit ? "Garden & two hens · Kit ready" : $"Garden & two hens · {boards}/{Town.GardenBoards} boards" :
                !ready ? "Gather vegetables and eggs tomorrow" :
                town.Snacks>=town.SnackLimit ? "Oatcake pouch full · Your harvest can wait" :
                $"Eggs and vegetables · {town.Snacks}/{town.SnackLimit} oatcakes";
            Label(x+5,y-50,354,44,info,16,true,Gold);
            if(Button(x+244,y+8,112,"Back",size:16)) gardenPage=false;
            else if(Button(x+8,y+8,230,house.Homestead ? town.AppleSeedling ? "Bake apple oatcakes" : "Bake oatcake" : town.HenKit ? "Use hen kit" : "Build · 2 boards",true,
                still && (house.Homestead ? ready && town.Snacks<town.SnackLimit : town.HenKit || boards>=Town.GardenBoards),16) &&
                (house.Homestead ? town.BakeFromGarden(house) : town.StartHomestead(house)))
            {
                if(!Save()) Notice("Could not save your garden");
            }
        }

        void CabinHud(float x,float y,Site house,bool still,bool bed)
        {
            Card(x,y,364,61);
            if(selectedFurniture>=0)
            {
                if(Button(x+8,y+8,218,bed ? "Sleep" : "Open chest",true,still && town.GuidingHero,16)) UseFurniture();
                if(Button(x+232,y+8,124,"Done")) selectedFurniture=-1;
                return;
            }
            if(gardenPage && town.AtCabin(house) && house.CabinFurnished)
            {
                HomesteadHud(x,y,house,still);
                return;
            }
            if(Button(x+244,y+8,112,LeaveBuilding,size:17)) { Back(); return; }
            if(!town.AtCabin(house)) return;
            if(house.CabinFurnished && Button(x+127,y+8,111,"Garden",house.GardenReady(town.Day),still,16))
            {
                gardenPage=true;
                return;
            }
            int logs=town.Workers[town.Player].Count(Good.Log);
            if(Button(x+8,y+8,house.CabinFurnished ? 113 : 230,house.CabinFurnished ? "Board · 1 log" : town.FurnitureKit ? "Use furniture kit" : "Furnish · 2 logs",true,
                still && (town.FurnitureKit || logs>=(house.CabinFurnished ? 1 : Town.FurnishLogs)),16))
            {
                if(house.CabinFurnished) roomHint=town.PlaneBoard(house) ? "Board packed" : "Make space in your pack";
                else if(town.DressCabin(house,CabinStyle.Pine))
                {
                    world.Refresh(0,true);
                    world.FitRoom();
                    roomHint="Pine weave · Rack and workbench";
                }
                Save();
                return;
            }
            if(!town.SoloJourney && !house.CabinFurnished) return;
            Card(x,y-54,364,55);
            if(town.SoloJourney)
            {
                if(Button(x+8,y-48,108,"Porridge",false,still && town.CampGrain>0,15) && town.CookPorridge())
                { roomHint="Porridge ready"; Save(); }
                if(Button(x+122,y-48,108,"Grill fish",false,still && town.PersonalFish>0,15) && town.CookFish())
                { roomHint="Fish grilled"; Save(); }
            }
            bool pine=house.Cabin==CabinStyle.Pine;
            if(house.CabinFurnished && Button(x+236,y-48,120,pine ? "Fjord weave" : "Pine weave",false,still,15) &&
                town.DressCabin(house,pine ? CabinStyle.Fjord : CabinStyle.Pine))
            {
                world.Refresh(0,true);
                world.FitRoom();
                roomHint=pine ? "Fjord weave" : "Pine weave";
                Save();
            }
        }

        void RoomHud()
        {
            if(WalkingHud) { WalkingRoomHud(); return; }
            float x=W/2-182;
            var house=visit.House;
            Card(x,8,364,60);
            if(villageRoom) ActionIcon(x+8,15,42,MarkArt.Home);
            else Portrait(town.Controlled,x+5,10,52);
            Picture(new Rect(x+199,14,46,46),world.SkyClock());
            string title=house.PersonalHome ? "Runa’s cabin" : visit.HunterPresent ? "Hunter’s cabin" : visit.Ruin!=null ? "Lost cabin" : RoomName(house);
            if(house.Levels>1) title+=$" · {visit.Level+1}/{house.Levels}";
            Label(x+57,10,141,28,title,house.Kind is Kind.School or Kind.Longhouse or Kind.LoftHouse ? 16 : 18,true,Gold);
            Label(x+57,36,141,23,$"{town.Hour:00}:{town.Minute:00} · "+(paused ? "Paused" : $"Day {town.Day} · {speed}×"),14);
            if(SettingsCog(x+306,14)) return;

            bool still=ManagingBuilding || roomGoal<0 && world.AtRoomCell(visit.Feet);
            if(visit.SurveyorPresent) Face(x+253,15,46,"Surveyor");
            if(house.Levels>1 && Button(x+248,16,55,"Floor",true,
                still && placing==Furnishing.None && !confirmSleep,14))
                SwitchRoomLevel((visit.Level+1)%house.Levels);
            if((ManagingBuilding || roomServices || villageRoom && house.IsHome) && visit.Count>0 &&
                selectedFurniture<0 && placing==Furnishing.None && !usingRack && !gardenPage && !confirmSleep &&
                visit.Ruin==null && !visit.Merchant && (!villageRoom || house.RoomOrder==Furnishing.None))
            {
                bool beside=W>=760;
                if(beside) x+=186;
                FurnitureChoices(beside ? x-372 : x,beside ? H-72 :
                    H-(house.PersonalHome && !town.SoloJourney && !house.CabinFurnished ? 136 : 190));
            }
            bool cottage=house.IsHome;
            bool canFurnish=house.RoomOrder==Furnishing.None && still && visit.Count<RoomVisit.Limit;
            bool bed=selectedFurniture>=0 && visit.ItemAt(selectedFurniture)==Furnishing.Bed;
            float y=H-72;
            if(house.PersonalHome && !confirmSleep)
            {
                CabinHud(x,y,house,still,bed);
                return;
            }
            if(villageRoom) { VillageRoomHud(x,y,canFurnish,bed); return; }
            if(visit.Ruin!=null)
            {
                bool survey=town.GuidingHero && town.Survey==SurveyState.Searching;
                bool talk=survey || visit.HunterPresent;
                HudPanel(x,talk ? y-98 : y-48,364,talk ? 159 : 109,talk ? 97 : 47);
                if(survey && TrailButton(x+8,y-91,348,"Show the surveyor the way home",true,still))
                    HelpSurveyor();
                if(!survey && visit.HunterPresent && TrailButton(x+8,y-91,348,"Talk to Liv",true,still))
                    roomHint=town.LanternCount()==0 ? "Liv · Check under the chest lining." : "Liv · A lantern lifts the mist.";
                var find=town.SecretAt(Secret.Cabin);
                var finder=town.Workers[town.Controlled];
                bool lamp=town.CabinSearched && town.LanternCount()==0;
                bool space=lamp ? finder.Packed<Town.PackSize : finder.Room(find.Loot)>=find.Amount;
                Label(x,y-34,364,29,roomHint!="" ? roomHint : lamp ? (space ? "Beneath the lining · See 3 tiles farther" : "Free a slot and return for the lantern") :
                    town.CabinSearched ? "The chest is empty" :
                    "Under the lid · "+ParcelName(find),16,true,Cream);
                if(lamp)
                {
                    if(Button(x+8,y+8,230,space ? "Take lantern" : "Pack full",true,still && space,16)) RecoverLantern();
                }
                else if(Button(x+8,y+8,230,town.CabinSearched ? "Already searched" : !space ?
                    "Pack full" : "Search chest",true,still && space && !town.CabinSearched,16)) FinishFind(Secret.Cabin);
                if(Button(x+244,y+8,112,LeaveBuilding,size:17)) Back();
                return;
            }
            if(usingRack && BuildingModel.VillageHall(visit)) { HallLogHud(x,y,still); return; }
            if(usingRack) { RackHud(x,y,still); return; }
            if(town.GuidingHero && house.Kind==Kind.Tavern && house.Furnished && !house.Suspended &&
                placing==Furnishing.None && selectedFurniture<0) FestivalHud(x,house);
            FurnitureActions(x,y,still,cottage,bed,canFurnish);
        }

        void FurnitureActions(float x,float y,bool still,bool cottage,bool bed,bool canFurnish)
        {
            var house=visit.House;
            bool shared=selectedFurniture>=0 && visit.ItemAt(selectedFurniture)==Furnishing.Store;
            string activity=BuildingActivity(),stock=SupplyStatus();
            bool fixedChest=house.FixedChest(selectedFurniture);
            bool editable=visit.CanEdit(selectedFurniture);
            bool affordable=town.SparePlanks>0;
            string hint=confirmSleep ? "Village work continues while you sleep." :
                WalkingHud && placing==Furnishing.Store && !canFurnish ?
                    (house.RoomOrder!=Furnishing.None ? "Furniture order in progress" : "Room full") :
                roomHint!="" ? roomHint : placing==Furnishing.Store ?
                    (!affordable ? "Need one spare village plank" : "Public chest · 1 plank · 24 slots") :
                placing!=Furnishing.None ?
                    (canPlacePiece ? ManagingBuilding ? "Place bed on this floor" : "Tap again to adjust, or confirm below" : "Tap the grid to preview your "+placing.ToString().ToLowerInvariant()) :
                house.RoomOrder!=Furnishing.None ? "Furniture order in progress" :
                fixedChest ? "Public chest · 24 slots · Permanent" :
                shared ? (editable ? "Public chest · 24 slots · Shared with villagers" : "Public · Empty before changing or removing") :
                selectedFurniture>=0 && !editable ? "Private · Empty before changing or removing" :
                selectedFurniture>=0 ? (bed ? "Bed" : "Private · Villagers leave these items here") : !still ? "Walking" :
                visit.Count>=RoomVisit.Limit ? "No space for more furniture" :
                activity!=null ? activity+(stock==null ? "" : " · "+stock) :
                stock!=null ? stock :
                ManagingBuilding ? (visit.Count>0 ? "Choose furniture or add a chest" : "Add a public chest · 24 slots") :
                house.HasStore ? "Blue · Public     Red · Private" :
                town.GuidingHero ? "Steer to walk · Tap furniture to use it" : "Tap the floor to walk or furniture to use it";
            HudPanel(x,y-48,364,109,47);
            FurnishingBar(x,y,hint,bed);
            if(confirmSleep)
            {
                if(Button(x+8,y+8,213,$"Sleep until {town.WakeHour:00}:00",true)) ConfirmSleep();
                if(Button(x+227,y+8,129,"Cancel")) confirmSleep=false;
                return;
            }
            if(placing!=Furnishing.None)
            {
                if(Button(x+8,y+8,174,placing==Furnishing.Store ? "Build · 1 plank" : "Place bed",true,canFurnish && canPlacePiece && (placing!=Furnishing.Store || affordable),16)) ConfirmPiece();
                if(Button(x+188,y+8,168,"Cancel")) CancelPlacement();
                return;
            }
            else if(selectedFurniture>=0 && !bed && !fixedChest)
            {
                if(Button(x+8,y+8,68,"Open",true,still,16)) UseFurniture();
                if(Button(x+81,y+8,111,shared ? "Make private" : "Make public",false,still && editable,15))
                    visit.Toggle(selectedFurniture);
                if(Button(x+197,y+8,81,"Remove",false,still && editable,15))
                {
                    visit.Remove(selectedFurniture);
                    selectedFurniture=-1;
                }
                if(Button(x+283,y+8,73,"Done",size:15)) selectedFurniture=-1;
                return;
            }
            else if(shared)
            {
                if(Button(x+8,y+8,230,"Open public chest",true,still,16)) UseFurniture();
            }
            else if(selectedFurniture>=0)
            {
                if(Button(x+8,y+8,122,"Sleep",true,still,16)) UseFurniture();
                if(Button(x+136,y+8,102,"Remove",false,still && editable,16))
                {
                    visit.Remove(selectedFurniture);
                    selectedFurniture=-1;
                }
            }
            else
            {
                if(cottage && Button(x+8,y+8,102,"Place bed",false,canFurnish && visit.Beds<visit.BedLimit,16))
                    BeginFurnishing(Furnishing.Bed);
                bool hall=BuildingModel.VillageHall(visit);
                if(hall && Button(x+8,y+8,112,"Logs",true,size:16)) InspectHallLogs();
                if(visit.HasRack && Button(x+8,y+8,112,"Supplies",true,size:16)) ApproachRack();
                bool split=visit.HasRack || hall;
                if(Button(x+(cottage?116:split?126:8),y+8,cottage?122:split?112:230,affordable ? "Build chest" : "Need 1 plank",true,canFurnish && affordable,16))
                    BeginFurnishing(Furnishing.Store);
            }
            if(WalkingHud)
            {
                if(Button(x+244,y+8,112,"Done",size:17)) selectedFurniture=-1;
            }
            else if(Button(x+244,y+8,112,LeaveBuilding,size:17)) Back();
        }
    }
}
