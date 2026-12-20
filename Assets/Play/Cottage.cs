using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        CottageVisit visit;
        bool placingStool;
        int roomGoal;

        void EnterCottage(Site house)
        {
            if(!town.AtDoor(house)) return;
            visit=new CottageVisit(house);
            placingStool=false;
            roomGoal=-1;
            Deselect();
            Open(Panel.Cottage);
            world.ShowRoom(town.Workers[town.Controlled]);
            world.RoomFrame(visit,-1,false,0,reduced);
        }

        void InputRoom()
        {
            if(Input.GetKeyDown(KeyCode.Q)) world.TurnRoom(-1);
            if(Input.GetKeyDown(KeyCode.E)) world.TurnRoom(1);
            if(Input.touchCount>1) { dragging=false; return; }
            bool touch=Input.touchCount==1;
            var finger=touch ? Input.GetTouch(0) : default;
            var point=touch ? finger.position : (Vector2)Input.mousePosition;
            if(touch && finger.phase==TouchPhase.Canceled) { dragging=false; return; }
            if(touch ? finger.phase==TouchPhase.Began : Input.GetMouseButtonDown(0))
            {
                float y=HudPoint(point).y;
                dragging=y>70 && y<H-104;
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
            int cell=world.FloorCell(point);
            if(cell<0) return;
            if(placingStool)
            {
                if(visit.Place(cell)) placingStool=false;
            }
            else if(cell!=visit.House.Stool)
            {
                if(cell==CottageVisit.Door && visit.Feet==cell && world.AtRoomCell(cell)) Back();
                else roomGoal=cell;
            }
        }

        void AdvanceRoom(float dt)
        {
            if(roomGoal>=0 && world.AtRoomCell(visit.Feet))
            {
                if(!visit.Step(visit.NextStep(roomGoal))) roomGoal=-1;
            }
            world.RoomFrame(visit,roomGoal,placingStool,dt,reduced);
        }

        void RoomHud()
        {
            float x=W/2-182;
            Card(x,8,364,60);
            Portrait(town.Controlled,x+5,10,52);
            Label(x+57,10,191,28,town.Workers[town.Controlled].Name+"  ·  Cottage",19,true,Gold);
            Label(x+57,36,191,23,"Day "+town.Day+"  ·  "+town.Phase+(paused ? "  ·  Paused" : "  ·  "+speed+"×"),14);
            TurnKey(x+248,10,-1);
            TurnKey(x+304,10,1);

            bool furnished=visit.House.Stool>=0;
            bool walking=roomGoal>=0;
            float y=H-72;
            Label(x,y-34,364,29,placingStool ? "Tap a marked space to place the stool" :
                walking ? "Walking" : "Tap the floor to walk",16,true,Cream);
            Card(x,y,364,61);
            if(Button(x+9,y+8,185,furnished ? "Remove stool" : placingStool ? "Cancel" : "Place stool",!placingStool,!walking,17))
            {
                if(furnished) visit.Remove();
                else placingStool=!placingStool;
            }
            if(Button(x+202,y+8,153,"Outside",size:17)) { Back(); return; }
        }
    }
}
