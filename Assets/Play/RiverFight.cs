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
            Visual<RiverWater>(new Rect(riverLane.x+5,riverLane.y+6,lane-10,riverLane.height-12));
            float top=riverLane.y+16,span=riverLane.height-32;
            float At(int value) => top+span*(1-value*.001f);
            float centre=At(town.ZoneHeight),radius=town.ZoneRadius*span*.001f;
            bool caught=town.TrackingFish;
            Color mint=new Color32(127,247,193,255);
            Color edge=caught ? mint : Gold;
            var net=new Rect(riverLane.x+7,centre-radius,lane-14,radius*2);
            Outline(net,caught ? new Color32(48,193,129,130) : new Color32(218,167,73,82),edge,12,3);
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
            float portrait=Min(w-12,room*.42f);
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

        sealed class RiverWater : VisualElement
        {
            public RiverWater() => generateVisualContent+=Draw;
            void Draw(MeshGenerationContext context)
            {
                var p=context.painter2D;
                float w=contentRect.width,h=contentRect.height;
                for(int i=0;i<32;i++)
                {
                    float top=h*i/32, bottom=h*(i+1)/32;
                    float inset=i==0 || i==31 ? 7 : 0;
                    p.fillColor=Color.Lerp(new Color32(53,155,167,255),new Color32(9,43,72,255),i/31f);
                    p.BeginPath();
                    float a=i==0 ? inset : 0,b=i==31 ? inset : 0;
                    p.MoveTo(new Vector2(a,top)); p.LineTo(new Vector2(w-a,top));
                    p.LineTo(new Vector2(w,top+a)); p.LineTo(new Vector2(w,bottom-b));
                    p.LineTo(new Vector2(w-b,bottom+1)); p.LineTo(new Vector2(b,bottom+1));
                    p.LineTo(new Vector2(0,bottom-b)); p.LineTo(new Vector2(0,top+a));
                    p.ClosePath(); p.Fill();
                }
                // Sparse reeds and rising bubbles leave the centre clear for tracking.
                for(int i=0;i<14;i++)
                {
                    float x=w*(.04f+i*.071f),tip=h-10-(i*17%38);
                    p.fillColor=new Color(.18f,.56f,.48f,.5f);
                    p.BeginPath(); p.MoveTo(new Vector2(x,h-2));
                    p.BezierCurveTo(new Vector2(x-8,h-12),new Vector2(x+6,tip+6),new Vector2(x,tip));
                    p.LineTo(new Vector2(x+5,h-2)); p.ClosePath(); p.Fill();
                    p.strokeColor=new Color(.7f,.94f,1,.28f);
                    p.BeginPath();
                    p.Arc(new Vector2(w*(i%2==0 ? .14f : .86f),h*(.12f+.054f*i)),2+i%4,
                        Angle.Degrees(0),Angle.Degrees(360));
                    p.Stroke();
                }
                p.lineCap=LineCap.Round;
                for(int i=0;i<44;i++)
                {
                    float x=w*(.08f+(i*37%70)*.01f),y=h*(.02f+(i*17%95)*.01f);
                    p.strokeColor=new Color(1,1,.9f,.09f+.23f*(1-y/h));
                    p.lineWidth=i%4==0 ? 2 : 1;
                    p.BeginPath(); p.MoveTo(new Vector2(x,y));
                    p.LineTo(new Vector2(x+5+i%13,y)); p.Stroke();
                }
            }
        }

        void FishPortrait(Rect area,FishKind kind) => Visual<RiverFish>(area).SetFish(kind);

        sealed class RiverFish : VisualElement
        {
            FishKind kind;
            public RiverFish() => generateVisualContent+=Draw;
            public void SetFish(FishKind fish)
            {
                if(kind==fish) return;
                kind=fish;
                MarkDirtyRepaint();
            }

            void Draw(MeshGenerationContext context)
            {
                var p=context.painter2D;
                float u=contentRect.width/100;
                bool perch=kind==FishKind.Perch,pike=kind==FishKind.Pike;
                float deep=perch ? 1 : pike ? .58f : .83f;
                Vector2 V(float x,float y) => new Vector2(x*u,(25+(y-25)*deep)*u);
                Color back=kind switch {
                    FishKind.Perch=>new Color32(160,172,70,255), FishKind.Pike=>new Color32(82,151,108,255),
                    FishKind.Trout=>new Color32(193,124,80,255), _=>new Color32(101,179,210,255)
                };
                Color fin=perch ? new Color32(255,131,48,255) : Color.Lerp(back,Gold,.43f);
                void Shape(Color color,params Vector2[] vertices)
                {
                    p.fillColor=color;
                    p.BeginPath(); p.MoveTo(vertices[0]);
                    for(int i=1;i<vertices.Length;i++) p.LineTo(vertices[i]);
                    p.ClosePath(); p.Fill();
                }
                void Dot(float x,float y,float radius,Color color)
                {
                    p.fillColor=color;
                    var centre=V(x,y);
                    p.BeginPath();
                    p.Arc(centre,radius*u,Angle.Degrees(0),Angle.Degrees(360));
                    p.Fill();
                }
                Shape(fin,V(73,24),V(98,6),V(93,25),V(98,44),V(73,28));
                Shape(back,V(76,24),V(96,12),V(89,25),V(96,38),V(76,27));
                float dorsal=pike ? 59 : 30;
                Shape(fin,V(dorsal,13),V(dorsal+10,1),V(dorsal+14,6),V(dorsal+19,3),V(dorsal+24,14));
                Shape(fin,V(44,34),V(64,48),V(60,33));
                p.fillColor=back; p.strokeColor=Ink; p.lineWidth=1.6f*u;
                p.BeginPath(); p.MoveTo(V(2,26));
                p.BezierCurveTo(V(20,1),V(54,4),V(82,21));
                p.LineTo(V(82,30)); p.BezierCurveTo(V(55,39),V(27,52),V(2,26));
                p.ClosePath(); p.Fill(); p.Stroke();
                p.fillColor=Cream; p.BeginPath(); p.MoveTo(V(5,28));
                p.BezierCurveTo(V(30,33),V(57,24),V(80,29));
                p.BezierCurveTo(V(49,39),V(27,47),V(5,28)); p.ClosePath(); p.Fill();
                if(perch)
                {
                    for(int i=0;i<5;i++)
                    {
                        float x=26+i*10;
                        Shape(new Color32(61,88,49,255),V(x,10+i),V(x+6,10+i),V(x+5,27-i));
                    }
                }
                else for(int i=0;i<12;i++)
                    Dot(26+i*4,15+i%3*4+i/4,1.35f,pike ? Gold : Ink);
                Shape(fin,V(25,27),V(44,32),V(35,39));
                Dot(16,21,5,Gold); Dot(16,21,3.4f,Ink); Dot(15,20,1.3f,Cream);
                Shape(Ink,V(3,26),V(12,28),V(6,29));
            }
        }
    }
}
