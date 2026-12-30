using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D innWide,innTall;

        bool InPaintedInn => town.AtInn && Personal && town.KitchenTicks==0 &&
            (innPage is InnPage.Door or InnPage.Kitchen or InnPage.Bed or InnPage.Table or InnPage.Stones
                or InnPage.Stories or InnPage.Edda or InnPage.Guest or InnPage.News or InnPage.Welcome ||
             innPage==InnPage.Read && readOrigin==InnPage.Door || innPage==InnPage.Beacon && town.AtTable);

        // A tablet can be too narrow for controls beside the mat but too
        // short to cover its lower edge. Reserve the strip before fitting.
        Rect InnPainting(bool tall,bool game)
        {
            if(tall) innTall??=Illustration("InnPortrait",t=>innTall=t);
            else innWide??=Illustration("InnTable",t=>innWide=t);
            var view=fullScreen;
            if(game && W<860 && !tall)
            {
                Box(fullScreen,FjordInk,0);
                view.yMax=H-122;
            }
            float ratio=tall ? .527f : 1.7778f;
            float height=Max(view.height,view.width/ratio);
            // Push in slightly when seated so the mat clears the portrait tray.
            if(tall && innPage==InnPage.Table) height=Max(height,view.height*1.10f);
            float width=height*ratio;
            var frame=new Rect(view.center.x-width/2,view.center.y-height/2,width,height);
            if(tall)
            {
                float clearance=innPage==InnPage.Table ? 260 : 165;
                frame.y=Max(view.yMax-height,Min(frame.y,H-clearance-height*.70f));
            }
            else if(height>view.height*1.1f)
            {
                // Keep both the cap and the front edge of the mat on wide phones.
                frame.height=view.height*1.1f;
                frame.y=view.y-view.height*.055f;
            }
            Picture(frame,tall ? innTall : innWide);
            if(!lanternGlass) lanternGlass=LanternGlass();
            float flame=LanternLight(Time.unscaledTime,reduced);
            float size=frame.width*(tall ? .14f : .068f);
            float cx=frame.x+frame.width*(tall ? .207f : .275f);
            float cy=frame.y+frame.height*(tall ? .534f : .579f);
            Sprite(new Rect(cx-size/2,cy-size/2,size,size),lanternGlass,new Rect(0,0,128,128),
                new Color(1,flame,.6f,.26f*flame));
            return frame;
        }

        bool InnRoom()
        {
            bool tall=W<H*.84f;
            bool stones=innPage==InnPage.Stones;
            var frame=InnPainting(tall,stones);
            TrailClock();
            if(innPage is not (InnPage.Door or InnPage.Table or InnPage.Stones)) return false;
            if(Button(W-107,12,96,"Back",size:16)) { LeaveInnPage(); return true; }
            if(stones) StoneTable(frame,tall);
            else if(innPage==InnPage.Table) TableChoices(frame,tall);
            else DoorChoices(frame,tall);
            return true;
        }

        void DoorChoices(Rect frame,bool tall)
        {
            bool closed=town.DayTick>=Town.NightTick;
            bool invited=town.InvitedDay==town.Day;
            bool festival=town.SoloJourney && town.InnEvening && invited && !town.CourtyardLit;
            string hello=closed ? "The table is quiet until tomorrow." :
                town.Visits==0 ? "Cold hands? Come in, traveller." :
                town.Wins>0 ? "Our Last Stone champion! I’ve been practising." :
                town.LastTale==Tale.Mill ? "I can hear that wheel from here, Runa." :
                "Welcome back, Runa. The usual seat?";
            bool wide=W>=860;
            float width=wide ? (festival ? 744 : 608) : Min(W-20,470),x=(W-width)/2;
            float y=H-(wide || closed ? 118 : festival ? 218 : 168);
            HudPanel(x,y,width,H-y-8);
            Label(x+8,y+3,width-16,28,hello,16,true,Gold);
            Label(x+8,y+30,width-16,21,"Free beds   ·   Evening table 18:00–22:00",14,true,Cream);
            float half=wide && !closed ? 144 : (width-26)/2;
            if(Button(x+10,y+56,half,"Ask for a bed",size:16)) { innPage=InnPage.Bed; return; }
            if(Button(x+16+half,y+56,half,"Food & work",size:16)) { innPage=InnPage.Kitchen; return; }
            if(festival && Button(wide ? x+width-175 : x+10,wide ? y+56 : y+156,wide ? 165 : width-20,"Lantern Night",true,size:16))
            { BeginLanternNight(); return; }

            bool Target(float u,float v,float w,float h,string name)
            {
                float left=Max(0,frame.x+frame.width*u),top=Max(70,frame.y+frame.height*v);
                float right=Min(W,frame.x+frame.width*(u+w)),bottom=Min(y,frame.y+frame.height*(v+h));
                return right>left && bottom>top && ActionAt(Rect.MinMaxRect(left,top,right,bottom),name);
            }
            if(Target(0,.15f,.16f,.54f,"Leave inn")) { CloseJournal(); return; }
            if(Target(.68f,.18f,.17f,tall ? .18f : .45f,"Stairs")) { innPage=InnPage.Bed; return; }
            if(Target(.85f,.28f,.15f,.36f,"Hearth")) { innPage=InnPage.Kitchen; return; }
            if(closed) return;
            string next=!invited ? "Read tonight’s invitation" : !town.InnEvening ? "Wait until 18:00 · Time passes" :
                town.AtTable ? "Return to table" : "Join the table";
            bool select=Button(wide ? x+310 : x+10,wide ? y+56 : y+106,
                wide ? width-320-(festival ? 171 : 0) : width-20,next,!festival,size:16);
            // The painting can open a conversation, but only the explicit
            // wait button may advance the shared valley clock.
            if(!invited || town.InnEvening) select|=Target(.28f,.16f,.4f,.76f,"Meet Edda");
            if(!select) return;
            if(!invited) ReadFrom(Letter.Edda,InnPage.Door);
            else if(!town.InnEvening)
            {
                if(town.WaitForInn()) { world.Refresh(0,true); Save(); }
            }
            else if(town.AtTable || town.JoinEvening()) innPage=InnPage.Table;
        }

        void TableChoices(Rect frame,bool tall)
        {
            bool side=W>=940;
            float width=side ? Min(W*.318f,322) : Min(W-20,460),x=side ? W-width-10 : (W-width)/2,y=H-220;
            float hostBottom=y;
            if(town.StonesLeft>0)
            {
                var mat=Mat(frame,tall);
                if(mat.yMax<=y || mat.xMax<=x)
                {
                    DrawStones(mat);
                    if(ActionAt(mat,"Stones on the mat")) { innPage=InnPage.Stones; return; }
                    hostBottom=Min(hostBottom,mat.y);
                }
            }
            HudPanel(x,y,width,212);
            Label(x+10,y+2,width-20,38,town.TaleDay==0 ? "What have you seen on the road, Runa?" :
                TaleReply(town.LastTale),15,true,Gold);
            Label(x+10,y+40,width-20,20,$"Evenings here · {town.Visits}    Games won · {town.Wins}/{town.Games}",14,true,Cream);
            float half=(width-26)/2,third=(width-32)/3;
            if(Button(x+10,y+62,half,town.StonesLeft==0 ? "Last Stone · Result" : "Play Last Stone",true,size:15))
                innPage=InnPage.Stones;
            if(Button(x+16+half,y+62,half,town.TaleDay==town.Day ? "Tonight’s story" : "Tell a story",size:15))
                innPage=InnPage.Stories;
            if(Button(x+10,y+112,third,"Company",town.InnGuest!=null,size:15)) { inviteIndex=0; innPage=InnPage.Guest; }
            if(Button(x+16+third,y+112,third,"Edda",size:15)) innPage=InnPage.Edda;
            if(Button(x+22+2*third,y+112,third,"Rumours",size:15)) innPage=InnPage.Beacon;
            if(Button(x+10,y+162,width-20,"Tonight’s news & supper",size:16)) innPage=InnPage.News;
            if(ActionAt(new Rect(W*.35f,80,W*.3f,hostBottom-80),"Talk to Edda")) innPage=InnPage.Edda;
        }

        static Rect Mat(Rect frame,bool tall)
        {
            float cx=frame.x+frame.width*(tall ? .5f : .515f),cy=frame.y+frame.height*(tall ? .70f : .85f);
            float pitch=Min(tall ? 36 : 46,frame.width*(tall ? .084f : .043f));
            return new Rect(cx-3*pitch,cy-pitch,6*pitch,2*pitch);
        }

        void DrawStones(Rect mat)
        {
            int left=town.StonesLeft;
            float pitch=mat.height/2;
            if(!riverStone) riverStone=RiverStone();
            int rows=left>5 ? 2 : 1;
            for(int i=0;i<left;i++)
            {
                int first=(left+rows-1)/rows,row=i<first ? 0 : 1;
                float col=row==0 ? i-(first-1)*.5f : i-first-(left-first-1)*.5f;
                float px=mat.center.x+pitch*col,py=mat.center.y+pitch*(row-(rows-1)*.5f)*.67f;
                float r=pitch*.39f;
                Picture(new Rect(px-r,py-r*.74f,2*r,1.55f*r),riverStone);
            }
        }

        void StoneTable(Rect frame,bool tall)
        {
            int left=town.StonesLeft;
            DrawStones(Mat(frame,tall));
            bool side=W>=860;
            float w=side ? Min(W*.286f,350) : Min(W-20,450),x=side ? W-w-10 : (W-w)/2;
            float y=H-(side ? 154 : 121);
            HudPanel(x,y,w,H-y-8);
            Label(x+6,y+4,w-12,26,left==0 ? "Last Stone" : $"Last Stone   ·   {left} left",19,true,Gold);
            if(left==0)
            {
                Label(x+18,y+28,w-36,76,town.EddaTook==0 ? "You took the last stone! Remind me never to play you for money." :
                    $"I took the last {town.EddaTook}. Close! Come back tomorrow, Runa.",17,true,Cream);
                return;
            }
            Label(x+6,y+29,w-12,side ? 56 : 28,(town.EddaTook==0 ? "You go first." : $"Edda took {town.EddaTook}.")+
                (side ? "\n" : " ")+"Take the last stone to win.",15,true,Cream);
            float step=(w-14)/3;
            for(int n=1;n<=3;n++)
                if(Button(x+10+(n-1)*step,H-61,step-6,"Take "+n,false,left>=n,16))
                    town.PlayStones(n);
        }

        Texture2D riverStone;
        static Texture2D RiverStone()
        {
            // A rounded granite counter with a warm rim and a contact shadow.
            const int size=96;
            var stone=new Texture2D(size,size,TextureFormat.RGBA32,true) { wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[size*size];
            for(int i=0;i<pixels.Length;i++)
            {
                float x=(i%size-47.5f)/46,y=(i/size-51f)/39;
                float grain=PerlinNoise(x*17+23,y*19+34)-.5f;
                float d=x*x+y*y+.045f*grain+.05f*x*y;
                float z=Sqrt(Max(0,1-d));
                float glow=.34f+.48f*z+.3f*y-.09f*x+.22f*grain;
                float shadow=Clamp01((1-x*x-(y+.18f)*(y+.18f))*3)*.65f;
                pixels[i]=Color.Lerp(new Color(0,0,0,shadow),
                    Color.Lerp(new Color32(68,42,38,255),new Color32(255,230,193,255),glow),Clamp01((1-d)*18));
            }
            stone.SetPixels32(pixels);
            stone.Apply(true,true);
            return stone;
        }
    }
}
