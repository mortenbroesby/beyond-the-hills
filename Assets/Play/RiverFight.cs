using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        int? liftPointer;
        Rect riverLane,liftButton;

        void LiftInput(int pointerId,Vector2 point,bool down,bool ended)
        {
            if(ended && liftPointer==pointerId) liftPointer=null;
            else if(down && !paused && liftPointer==null && (riverLane.Contains(point) || liftButton.Contains(point)))
                liftPointer=pointerId;
            town.Pulling=!paused && liftPointer.HasValue;
        }

        void ReadFishingInput()
        {
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                LeaveRiver();
                return;
            }
            if(Input.GetKeyDown(KeyCode.Space)) ToggleRiverPause();
            if(Input.GetKeyDown(KeyCode.F5)) Save();
            bool present=false;
            for(int i=0;i<Input.touchCount;i++)
            {
                var touch=Input.GetTouch(i);
                LiftInput(touch.fingerId,HudPoint(touch.position),touch.phase==TouchPhase.Began,
                    touch.phase is TouchPhase.Ended or TouchPhase.Canceled);
                present|=liftPointer==touch.fingerId;
            }
            if(Input.touchCount==0)
            {
                LiftInput(-1,HudPoint(Input.mousePosition),Input.GetMouseButtonDown(0),!Input.GetMouseButton(0));
                present=liftPointer==-1;
            }
            if(!present) liftPointer=null;
            town.Pulling=!paused && (present || Input.GetKey(KeyCode.F));
        }

        void OnApplicationFocus(bool focus)
        {
            if(!focus) { pressGeneration++; pending=null; }
            if(focus || !playing || !town.FightingFish) return;
            liftPointer=null;
            town.Pulling=false;
            paused=true;
        }

        void ToggleRiverPause()
        {
            paused=!paused;
            liftPointer=null;
            town.Pulling=false;
        }

        void LeaveRiver()
        {
            paused=false;
            liftPointer=null;
            town.StopFishing();
        }

        void RiverFight()
        {
            float width=Min(W-28,532),height=Min(H-32,680);
            float x=(W-width)/2,y=(H-height)/2;
            Box(fullScreen,new Color32(4,17,28,125),0);
            HudPanel(x,y,width,height);
            float lane=width*.36f;
            riverLane=new Rect(x+14,y+16,lane,height-32);
            Outline(riverLane,Ink,Brass,18,2);
            riverWater??=Illustration("RiverWater",image=>riverWater=image);
            Visual<RiverWindow>(new Rect(riverLane.x+4,riverLane.y+4,lane-8,riverLane.height-8)).Water.image=riverWater;
            float top=riverLane.y+16,span=riverLane.height-32;
            float At(int value) => top+span*(1-value*.001f);
            float centre=At(town.ZoneHeight),radius=town.ZoneRadius*span*.001f;
            bool caught=town.TrackingFish;
            Color mint=new Color32(144,226,194,255);
            Color edge=caught ? mint : Gold;
            var net=new Rect(riverLane.x+7,centre-radius,lane-14,radius*2);
            Outline(net,caught ? new Color32(55,174,128,86) : new Color32(201,161,92,55),edge,12,2);
            for(int side=-1;side<=1;side+=2)
                Box(new Rect(net.center.x-19,centre+side*radius-3,38,6),edge,3);
            float size=Min(87,lane*.62f);
            FishPortrait(new Rect(net.center.x-size/2,At(town.FishHeight)-size*.25f,size,size*.5f),town.Hook);

            float meter=riverLane.xMax+8;
            Outline(new Rect(meter,top-5,16,span+10),Ink,Line,8);
            float fill=span*town.CatchProgress/1000f;
            Box(new Rect(meter+4,top+span-fill,8,fill),town.CatchProgress<180 ? Gold : mint,4);
            float left=meter+24,right=x+width-14,w=right-left;
            float button=Max(58,46/scale);
            float bottom=y+height-16;
            float controls=bottom-button*2-10;
            float room=controls-y;
            Label(left,y+12,w,36,Town.FishName(town.Hook),w<205 ? 24 : 30,true,Gold);
            float portrait=Min(w-8,room*.49f);
            FishPortrait(new Rect(left+(w-portrait)/2,y+room*.27f-portrait*.25f,portrait,portrait*.5f),town.Hook);
            string trait=town.Hook switch {
                FishKind.Pike=>"Waits, then darts", FishKind.Trout=>"Quick turns",
                FishKind.SilverTrout=>"Feints and dives", _=>"Gentle glides"
            };
            Label(left,y+room*.39f,w,28,trait,16,true,Cream);
            Rule(left+6,y+room*.51f,w-12);
            Label(left,y+room*.52f,w,38,$"Catch · {town.CatchProgress/10}%",23,true,mint);
            int seconds=SimulationClock.NormalSeconds(Town.FightLimit-town.LineTicks);
            Label(left,y+room*.52f+37,w,24,$"{seconds}s left",15,true,seconds<=6 ? Gold : Cream);
            string cue=paused ? "Paused" : caught ? "In the net" : town.FishHeight>town.ZoneHeight ? "Lift higher" : "Let it sink";
            Label(left,y+room*.70f,w,30,cue,20,true,edge);
            Label(left,y+room*.80f,w,room*.19f,"Keep the fish in the net\nRelease to sink",16);
            liftButton=new Rect(left,controls,w,button);
            ActionPlate(liftButton,town.Pulling,true);
            Label(left,controls,w,button,town.Pulling ? "Lifting" : Input.touchSupported ? "Hold to lift" : "Hold to lift · F",18,true,Ink);
            float half=(w-6)/2;
            if(Button(left,bottom-button,half,paused ? "Resume" : "Pause",size:16,h:button)) ToggleRiverPause();
            if(Button(left+half+6,bottom-button,half,"Stop",size:16,h:button)) LeaveRiver();
        }

        Texture2D riverWater,riverFish;

        sealed class RiverWindow : VisualElement
        {
            public readonly Image Water=new Image { scaleMode=ScaleMode.ScaleAndCrop, pickingMode=PickingMode.Ignore };

            public RiverWindow()
            {
                style.overflow=Overflow.Hidden;
                style.borderTopLeftRadius=style.borderTopRightRadius=14;
                style.borderBottomLeftRadius=style.borderBottomRightRadius=14;
                Water.StretchToParentSize();
                Add(Water);
            }
        }

        // Source bounds in the 1024 × 1536 original. Each species keeps its own proportions
        // in the WebGL preview, full sheet, moving target and casting thumbnail.
        void FishPortrait(Rect area,FishKind kind)
        {
            riverFish??=Illustration("RiverFish",image=>riverFish=image);
            Rect crop=kind switch {
                FishKind.Perch=>new Rect(40,0,952,448),
                FishKind.Pike=>new Rect(4,454,1016,306),
                FishKind.Trout=>new Rect(14,765,1002,380),
                FishKind.SilverTrout=>new Rect(6,1147,1014,374),
                _=>default
            };
            if(crop.width==0) return;
            Vector2 size=crop.size*Min(area.width/crop.width,area.height/crop.height);
            var scale=new Vector2(riverFish.width/1024f,riverFish.height/1536f);
            Sprite(new Rect(area.center-size*.5f,size),riverFish,
                new Rect(Vector2.Scale(crop.position,scale),Vector2.Scale(crop.size,scale)));
        }
    }
}
