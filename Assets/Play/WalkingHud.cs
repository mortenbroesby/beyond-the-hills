using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool WalkingHud => panel==Panel.Room && WalkingInCutaway;
        bool MapControls => panel==Panel.Map || WalkingHud;

        void ReturnToWalk()
        {
            if(WalkingInCutaway) Open(Panel.Room);
            else Map();
        }

        void WalkOutside()
        {
            world.FaceRoomExit(visit.House);
            world.ShowOutside();
            visit=null;
        }

        // Walking keeps the outdoor header and stick. Only explicit interactions
        // open a drawer. On narrow displays keep it above the thumb's full travel.
        void WalkingRoomHud()
        {
            journalVisible=false;
            if(town.OpenMeadow) TrailHeader();
            if(!WalkingHud) return;
            personalTray=true;
            RoleTab();
            if(!WalkingHud) return;
            bool hall=BuildingModel.VillageHall(visit);
            bool still=roomGoal<0 && world.AtRoomCell(visit.Feet);
            bool interacting=usingRack || selectedFurniture>=0 || placing!=Furnishing.None;
            if(!interacting)
            {
                WalkingRoomDock(hall);
                if(WalkingHud) WalkControls();
                return;
            }

            if(placing==Furnishing.None) WalkControls();
            float x=W/2-182,y=H-72;
            if(placing==Furnishing.None && (Input.touchSupported || ShowProofStick) && x<136)
                y=StickCentre.y-126;
            if(usingRack)
            {
                if(hall) HallLogHud(x,y,still);
                else RackHud(x,y,still);
                return;
            }
            FurnitureActions(x,y,still,false,false,CanAddChest);
        }

        void WalkingRoomDock(bool hall)
        {
            string name=hall ? "Hall" : "Windmill";
            bool kit=MeadowControls && !WideDock;
            inlineWork=WideDock;
            fieldKit=kit;
            float x=DockLeft,y=H-75;
            float width=DockWidth;
            if(kit)
            {
                KitFrame();
                Label(x,H-142,width-80,54,hall ? "Village hall" : "Windmill",17,true,Gold,titleFont);
                if(PrimaryDockKey(KitAction,MarkArt.Door,"Outside")) { Back(); return; }
            }
            else if(inlineWork)
            {
                HudPanel(x,H-80,width,73);
                Label(x+250,y,178,58,hall ? "Village hall" : "Windmill",17,true,Gold,titleFont);
                if(NearbyAction(x+124,y,124,name,"Outside","Outside",mark:MarkArt.Door))
                { Back(); return; }
            }
            else
            {
                // In the classic layout the quick slots stay on the bottom row.
                QuickBar();
                if(!WalkingHud) return;
                x=W-244;
                y=WalkingRow;
                if(NearbyAction(x,y,168,name,"Outside","Outside",mark:MarkArt.Door))
                { Back(); return; }
            }
            if(kit || inlineWork)
            {
                if(CommandSlot(x+(kit ? 0 : 5),y,MarkArt.Pack,"Pack")) { Open(Panel.Pack); return; }
                if(CommandSlot(x+(kit ? KitPitch : 63),y,MarkArt.Hammer,"Build")) StartChestPlan();
            }
            float left=kit ? x+KitPitch*2 : inlineWork ? x+width-64 : x+178;
            string action=hall ? "Logs" : "Supplies";
            var mark=hall ? MarkArt.Logs : MarkArt.Wheat;
            bool use;
            if(kit || inlineWork) use=CommandSlot(left,y,mark,action);
            else
            {
                var hit=new Rect(left,y,54,54);
                ToolFace(hit,hit.Contains(pointer));
                ActionIcon(left+9,y,36,mark);
                Label(left,y+32,54,21,action,12,true,Cream);
                use=ActionAt(hit,action);
            }
            if(use)
            {
                if(hall) InspectHallLogs();
                else ApproachRack();
            }
        }

        bool CanAddChest => visit.House.RoomOrder==Furnishing.None && visit.Count<RoomVisit.Limit;
        void StartChestPlan()
        {
            CancelPlacement();
            placing=Furnishing.Store;
        }
    }
}
