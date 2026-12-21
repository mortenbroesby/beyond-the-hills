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

        void EnterRoom(Site house)
        {
            if(!town.AtDoor(house)) return;
            OpenRoom(new RoomVisit(house));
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

        void OpenRoom(RoomVisit room)
        {
            if(room==null) return;
            town.Hold();
            visit=room;
            CancelPlacement();
            selectedFurniture=-1;
            confirmSleep=false;
            roomHint="";
            roomGoal=-1;
            Deselect();
            Open(Panel.Room);
            world.ShowRoom(town.Workers[town.Controlled],room);
            world.RoomFrame(visit,-1,false,0,reduced);
        }

        void InputInterior()
        {
            bool cave=panel==Panel.Cave;
            if(!cave)
            {
                if(Input.GetKeyDown(KeyCode.Q)) world.TurnRoom(-1);
                if(Input.GetKeyDown(KeyCode.E)) world.TurnRoom(1);
            }
            else if(!ScreenActionFocused && Input.GetKeyDown(KeyCode.Space)) paused=!paused;
            if(Input.touchCount>1) { dragging=false; return; }
            bool touch=Input.touchCount==1;
            var finger=touch ? Input.GetTouch(0) : default;
            var point=touch ? finger.position : (Vector2)Input.mousePosition;
            if(touch && finger.phase==TouchPhase.Canceled) { dragging=false; return; }
            if(touch ? finger.phase==TouchPhase.Began : Input.GetMouseButtonDown(0))
            {
                float y=HudPoint(point).y;
                dragging=y>(cave ? 85 : 70) && y<H-(cave ? 145 : 104) && !OverInterface(point);
                press=point;
            }
            if(!dragging) return;
            if(Vector2.Distance(press,point)>12*scale) { dragging=false; return; }
            if(touch ? finger.phase==TouchPhase.Ended : Input.GetMouseButtonUp(0))
            {
                dragging=false;
                if(cave) CaveTap(point);
                else RoomTap(point);
            }
        }

        void RoomTap(Vector2 point)
        {
            if(confirmSleep) return;
            if(visit.Merchant && world.HitMerchant(point)) { MeetMerchant(); return; }
            int cell=placing==Furnishing.None ? world.FurnitureCell(visit,point) : -1;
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
            if(visit.Merchant && (cell==visit.HostCell || visit.WorkArea(cell) || visit.Anchor(cell)>=0))
            {
                MeetMerchant();
                return;
            }
            if(!visit.Open(cell))
            {
                if(visit.WorkArea(cell)) roomHint=$"Fixed work area · {visit.Width} × {visit.Rows} room";
                selectedFurniture=visit.Anchor(cell);
                roomGoal=-1;
                return;
            }
            selectedFurniture=-1;
            if(cell==visit.Door && visit.Feet==cell && world.AtRoomCell(cell)) Back();
            else roomGoal=cell;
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
            if(placing==Furnishing.Store ? town.BuildChest(visit,previewCell) : visit.Place(previewCell,placing))
                CancelPlacement();
            else roomHint="Need one spare village plank";
        }

        void UseFurniture()
        {
            visit.SelectChest(selectedFurniture);
            var item=visit.House.Floor[selectedFurniture];
            if(town.CanOpenChest(visit)) Open(Panel.Chest);
            else if(item==Furnishing.Bed) confirmSleep=true;
        }

        void WakeAtDawn()
        {
            if(!confirmSleep || !town.SleepUntilMorning(visit,selectedFurniture)) return;
            confirmSleep=false;
            selectedFurniture=-1;
            roomHint="Morning · Day "+town.Day;
            world.Refresh(0,true);
            Save();
        }

        void AdvanceRoom(float dt)
        {
            if(roomGoal>=0 && world.AtRoomCell(visit.Feet))
            {
                if(!visit.Step(visit.NextStep(roomGoal))) roomGoal=-1;
            }
            world.PreviewPiece(previewCell,placing,canPlacePiece);
            world.RoomFrame(visit,roomGoal,placing!=Furnishing.None,dt,reduced);
        }

        void RoomHud()
        {
            float x=W/2-182;
            var house=visit.House;
            Card(x,8,364,60);
            Portrait(town.Controlled,x+5,10,52);
            Label(x+57,10,191,28,visit.Merchant ? "Trading post" : visit.Ruin!=null ? "Lost cabin" : RoomName(house),19,true,Gold);
            Label(x+57,36,191,23,"Day "+town.Day+"  ·  "+town.Phase+(paused ? "  ·  Paused" : "  ·  "+speed+"×"),14);
            TurnKey(x+248,10,-1);
            TurnKey(x+304,10,1);

            bool still=roomGoal<0 && world.AtRoomCell(visit.Feet);
            bool cottage=house.Kind==Kind.Cottage;
            bool canFurnish=still && visit.Count<RoomVisit.Limit;
            bool bed=selectedFurniture>=0 && house.Floor[selectedFurniture]==Furnishing.Bed;
            bool shared=selectedFurniture>=0 && house.Floor[selectedFurniture]==Furnishing.Store;
            float y=H-72;
            if(visit.Merchant)
            {
                Card(x,y,364,60);
                if(Button(x+8,y+8,230,"Trade & contracts",true,still,16)) MeetMerchant();
                else if(Button(x+244,y+8,112,"Outside",size:17)) Back();
                return;
            }
            if(visit.Ruin!=null)
            {
                if(town.GuidingHero && town.Survey==SurveyState.Searching &&
                    TrailButton(x+30,y-86,304,"Show the surveyor the way home",true,still))
                    HelpSurveyor();
                var find=town.SecretAt(Secret.Cabin);
                var finder=town.Workers[town.Controlled];
                bool lamp=town.CabinSearched && town.LanternCount()==0;
                bool space=lamp ? finder.Packed<Town.PackSize : finder.Room(find.Loot)>=find.Amount;
                Label(x,y-34,364,29,roomHint!="" ? roomHint : lamp ? (space ? "Beneath the lining · See 3 tiles farther" : "Free a slot and return for the lantern") :
                    town.CabinSearched ? "The chest is empty" :
                    "Under the lid · "+ParcelName(find),16,true,Cream);
                Card(x,y,364,61);
                if(lamp)
                {
                    if(Button(x+8,y+8,230,space ? "Take lantern" : "Pack full",true,still && space,16)) RecoverLantern();
                }
                else if(Button(x+8,y+8,230,town.CabinSearched ? "Already searched" : !space ?
                    "Pack full" : "Search chest",true,still && space && !town.CabinSearched,16)) FinishFind(Secret.Cabin);
                if(Button(x+244,y+8,112,"Outside",size:17)) Back();
                return;
            }
            bool fixedChest=house.FixedChest(selectedFurniture);
            bool editable=visit.CanEdit(selectedFurniture);
            bool affordable=town.SparePlanks>0;
            string hint=confirmSleep ? "Sleep until dawn? Village work continues." :
                roomHint!="" ? roomHint : placing==Furnishing.Store ?
                    (!affordable ? "Need one spare village plank" : "Public chest · 1 plank · 24 slots") :
                placing!=Furnishing.None ?
                    (canPlacePiece ? "Tap again to adjust, or confirm below" : "Tap the grid to preview your "+placing.ToString().ToLowerInvariant()) :
                fixedChest ? "Public chest · 24 slots · Permanent" :
                shared ? (editable ? "Public chest · 24 slots · Shared with villagers" : "Public · Empty before changing or removing") :
                selectedFurniture>=0 && !editable ? "Private · Empty before changing or removing" :
                selectedFurniture>=0 ? (bed ? "Bed" : "Private · Villagers leave these items here") : !still ? "Walking" :
                visit.Count>=RoomVisit.Limit ? "Room full · Tap furniture to use or remove" :
                world.RoomActivity!=null ? world.RoomActivity+(world.RoomStock==null ? "" : " · "+world.RoomStock) :
                world.RoomStock!=null ? world.RoomStock :
                house.Kind==Kind.Woodcutter ? $"Rack {house.Logs}/{Site.LogCapacity} · "+
                    (house.Suspended ? "Suspended" : house.Logs==Site.LogCapacity ? "Full" : house.Status) :
                house.Kind==Kind.Sawmill ? $"Mill input {house.Logs}/{town.MillCapacity} · {house.Status}" :
                house.HasStore ? "Blue · Public     Red · Private" :
                "Tap the floor to walk or furniture to use it";
            Label(x,y-34,364,29,hint,16,true,Cream);
            Card(x,y,364,61);
            if(confirmSleep)
            {
                if(Button(x+8,y+8,213,"Sleep until morning",true)) WakeAtDawn();
                if(Button(x+227,y+8,129,"Cancel")) confirmSleep=false;
                return;
            }
            if(placing!=Furnishing.None)
            {
                if(Button(x+8,y+8,174,placing==Furnishing.Store ? "Build · 1 plank" : "Place bed",true,canPlacePiece && (placing!=Furnishing.Store || affordable),16)) ConfirmPiece();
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
                if(Button(x+136,y+8,102,"Remove",false,still,16))
                {
                    visit.Remove(selectedFurniture);
                    selectedFurniture=-1;
                }
            }
            else
            {
                if(cottage && Button(x+8,y+8,102,"Place bed",false,canFurnish && System.Array.FindAll(house.Floor,f=>f==Furnishing.Bed).Length<2,16))
                    { placing=Furnishing.Bed; roomHint=""; }
                if(Button(x+(cottage?116:8),y+8,cottage?122:230,affordable ? "Build chest" : "Need 1 plank",true,canFurnish && affordable,16))
                    { placing=Furnishing.Store; roomHint=""; }
            }
            if(Button(x+244,y+8,112,"Outside",size:17)) Back();
        }
    }
}
