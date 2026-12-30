using UnityEngine;
using static UnityEngine.Mathf;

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
            if(placing==Furnishing.None) WalkControls();
            if(!interacting)
            {
                WalkingRoomDock(hall);
                return;
            }

            float x=W/2-182,y=H-72;
            if(placing==Furnishing.None && (Input.touchSupported || ShowProofStick) && x<136)
                y=StickCentre.y-126;
            if(usingRack)
            {
                if(hall) HallLogHud(x,y,still);
                else RackHud(x,y,still);
                return;
            }
            FurnitureActions(x,y,still,false,false,true);
        }

        void WalkingRoomDock(bool hall)
        {
            bool kit=MeadowControls && !WideDock;
            inlineWork=WideDock;
            fieldKit=kit;
            float x=DockLeft,y=H-75;
            float width=DockWidth;
            if(kit)
            {
                KitFrame();
                Label(x,H-142,width-80,54,hall ? "Village hall" : "Windmill",17,true,Gold,titleFont);
                if(GatherKey(KitAction,MarkArt.Door,"Outside")) { Back(); return; }
            }
            else if(inlineWork)
            {
                HudPanel(x,H-80,width,73);
                if(NearbyAction(x+124,y,124,RoomName(visit.House),"Outside","Outside",mark:MarkArt.Door))
                { Back(); return; }
            }
            else
            {
                // In the classic layout the quick slots stay on the bottom row.
                QuickBar();
                if(!WalkingHud) return;
                x=W-244;
                y=WalkingRow;
                if(NearbyAction(x,y,110,RoomName(visit.House),"Outside","Outside",mark:MarkArt.Door))
                { Back(); return; }
            }
            if(kit || inlineWork)
            {
                if(CommandSlot(x+(kit ? 0 : 5),y,MarkArt.Pack,"Pack")) { Open(Panel.Pack); return; }
                if(CommandSlot(x+(kit ? KitPitch : 63),y,MarkArt.Hammer,"Build")) StartChestPlan();
            }
            float left=kit ? x+KitPitch*2 : inlineWork ? x+260 : x+116;
            string action=hall ? "Logs" : "Supplies";
            var mark=hall ? MarkArt.Logs : MarkArt.Wheat;
            if(kit ? CommandSlot(left,y,mark,action) :
                NearbyAction(left,y,inlineWork ? 226 : 116,RoomName(visit.House),action,action,mark:mark))
            {
                if(hall) InspectHallLogs();
                else ApproachRack();
            }
        }

        void StartChestPlan()
        {
            roomHint=visit.House.RoomOrder!=Furnishing.None ? "Furniture order in progress" :
                visit.Count>=RoomVisit.Limit ? "Room full" : "";
            placing=Furnishing.Store;
        }
    }
}
