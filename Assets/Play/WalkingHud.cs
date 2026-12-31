using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool WalkingHud => panel==Panel.Room && WalkingInCutaway && !roomServices;
        bool MapControls => panel==Panel.Map || WalkingHud;

        void ReturnToWalk()
        {
            if(WalkingInCutaway) Open(Panel.Room);
            else Map();
        }

        void ResetDoorInput()
        {
            steering=dragging=false;
            stickInput=thumb=Vector2.zero;
            stickFinger=-1;
            ResetPace();
        }

        void WalkOutside()
        {
            ResetDoorInput();
            world.LeaveSill(!reduced && Personal && WalkingHud);
            visit=null;
        }

        // Walking keeps the outdoor header and stick. Only explicit interactions
        // open a drawer. On narrow displays keep it above the thumb's full travel.
        void WalkingRoomHud()
        {
            journalVisible=false;
            if(town.OpenMeadow) TrailHeader();
            if(!WalkingHud) return;
            if(MeadowControls && ActionMenu) { TrailActions(); return; }
            if(orders) { Orders(); return; }
            personalTray=true;
            RoleTab();
            if(!WalkingHud) return;
            bool hall=BuildingModel.VillageHall(visit);
            bool still=roomGoal<0 && world.AtRoomCell(visit.Feet);
            bool interacting=usingRack || selectedFurniture>=0 || placing!=Furnishing.None;
            if(!interacting)
            {
                WorkKey(W-244);
                if(!WalkingHud || usingRack) return;
                QuickBar();
                if(WalkingHud) WalkControls();
                return;
            }

            if(placing==Furnishing.None) WalkControls();
            float x=W/2-182,y=H-72;
            if(placing==Furnishing.None && TouchControls && x<136)
                y=StickCentre.y-126;
            if(usingRack)
            {
                if(hall) HallLogHud(x,y,still);
                else RackHud(x,y,still);
                return;
            }
            FurnitureActions(x,y,still,visit.House.IsHome,selectedFurniture>=0 && visit.ItemAt(selectedFurniture)==Furnishing.Bed,still && CanAddChest);
        }

        bool CanAddChest => visit.House.RoomOrder==Furnishing.None && visit.Count<RoomVisit.Limit;
        void StartChestPlan()
        {
            if(visit.House.PersonalHome) { roomServices=true; return; }
            CancelPlacement();
            placing=Furnishing.Store;
        }
    }
}
