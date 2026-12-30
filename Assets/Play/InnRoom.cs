using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D innWide,innTall;

        bool InPaintedInn => town.AtInn && Personal && town.KitchenTicks==0 &&
            (innPage is InnPage.Door or InnPage.Kitchen or InnPage.Bed or InnPage.Table or InnPage.Stones
                or InnPage.Explore or InnPage.Invitation or InnPage.Song or InnPage.Chat or InnPage.Stairs or InnPage.Company or InnPage.Mittens
                or InnPage.Stories or InnPage.Edda or InnPage.Guest or InnPage.News or InnPage.Welcome ||
             innPage==InnPage.Read && readOrigin==InnPage.Door || innPage==InnPage.Beacon && town.AtTable);

        // A tablet can be too narrow for controls beside the mat but too
        // short to cover its lower edge. Reserve the strip before fitting.
        Rect InnPainting(bool tall,bool game)
        {
            if(tall) innTall??=Illustration("InnPortrait",t=>innTall=t);
            else innWide??=Illustration("InnTable",t=>innWide=t);
            var view=fullScreen;
            if(game && W<900 && !tall)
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
                float clearance=game ? 170 : 165;
                frame.y=Max(view.yMax-height,Min(frame.y,H-clearance-height*.70f));
            }
            else if(height>view.height*1.1f)
            {
                // Keep both the cap and the front edge of the mat on wide phones.
                frame.height=view.height*1.1f;
                frame.y=view.y-view.height*.055f;
            }
            if(tall && (innPage==InnPage.Table || game))
            {
                Box(fullScreen,FjordInk,0);
                frame.y=Min(frame.y,H-(game ? 170 : 316)-frame.height*.70f);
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
            if(innPage is InnPage.Read or InnPage.Guest or InnPage.News or InnPage.Beacon or InnPage.Stories or InnPage.Welcome)
                return false;
            if(Button(W-107,12,96,"Back",size:16)) { LeaveInnPage(); return true; }
            if(stones) StoneTable(frame,tall);
            else InnConversation(frame,tall);
            return true;
        }

        static Rect Mat(Rect frame,bool tall)
        {
            float cx=frame.x+frame.width*(tall ? .5f : .515f),cy=frame.y+frame.height*(tall ? .70f : .85f);
            float pitch=Min(tall ? 36 : 46,frame.width*(tall ? .084f : .043f));
            return new Rect(cx-3*pitch,cy-pitch,6*pitch,2*pitch);
        }

        int selectedStones,replyStart,lastTake;
        float replyUntil;

        static Vector2 StoneCentre(Rect mat,int i,int count)
        {
            int first=count>5 ? (count+1)/2 : count;
            int row=i<first ? 0 : 1;
            float col=row==0 ? i-(first-1)*.5f : i-first-(count-first-1)*.5f;
            return mat.center+new Vector2(col*mat.width/6,count<=5 ? 0 : (row-.5f)*mat.height/2);
        }

        void DrawStones(Rect mat,bool playing=false)
        {
            if(!riverStone) riverStone=RiverStone();
            int left=town.StonesLeft;
            float phase=playing && !reduced ? Clamp01((replyUntil-Time.unscaledTime)/.8f) : 0;
            int total=phase>0 ? replyStart : left;
            int selected=0;
            for(int i=0;i<total;i++) if((selectedStones&(1<<i))!=0) selected++;
            int remaining=0;
            for(int i=0;i<total;i++)
            {
                var point=StoneCentre(mat,i,total);
                bool chosen=playing && (selectedStones&(1<<i))!=0;
                float r=mat.width/6*.39f;
                if(phase>0)
                {
                    bool edda=!chosen && remaining>=left;
                    if(chosen || edda)
                    {
                        float t=SmoothStep(0,1,(1-phase)*2-(edda ? 1 : 0));
                        point.y+=(chosen ? 1 : -1)*t*64;
                        r*=1-t;
                    }
                    else point=Vector2.Lerp(point,StoneCentre(mat,remaining,left),SmoothStep(0,1,1-phase));
                    if(!chosen) remaining++;
                }
                else if(playing)
                {
                    float w=mat.width/6,h=mat.height/2;
                    var hit=new Rect(point.x-w/2,point.y-h/2,w,h);
                    if(chosen || hit.Contains(pointer) && selected<3)
                    {
                        Box(new Rect(point.x-r-3,point.y-r-3,2*r+6,2*r+6),chosen ? Gold : Brass,r+3);
                        Box(new Rect(point.x-r-1,point.y-r-1,2*r+2,2*r+2),FjordInk,r+1);
                    }
                    if((chosen || selected<3) && ActionAt(hit,"Stone "+(i+1))) selectedStones^=1<<i;
                }
                if(r>.1f) Picture(new Rect(point.x-r,point.y-r*.74f,2*r,1.55f*r),riverStone);
            }
        }

        void StoneTable(Rect frame,bool tall)
        {
            int left=town.StonesLeft;
            bool moving=!reduced && replyUntil>Time.unscaledTime;
            if(!moving && replyUntil>0) { selectedStones=0; replyUntil=0; }
            var mat=Mat(frame,tall);
            mat.width=264;
            mat.height=88;
            bool side=W>=900;
            float centre=frame.y+frame.height*(tall ? .70f : .85f);
            mat.center=new Vector2(frame.center.x,side ? centre : Min(centre,H-168));
            DrawStones(mat,true);
            float w=side ? Min(W*.32f,378) : Min(W-16,470),x=side ? W-w-14 : (W-w)/2,y=H-121;
            HudPanel(x,y,w,114);
            int count=0;
            for(int i=0;i<left;i++) if((selectedStones&(1<<i))!=0) count++;
            string title=moving ? (town.EddaTook==0 ? "Last Stone" : "Edda’s turn") :
                left==0 ? $"Last Stone   ·   Won {town.Wins} of {town.Games}" : $"Last Stone   ·   {left} left";
            Label(x+6,y+3,w-12,26,title,19,true,Gold);
            if(moving)
            {
                Label(x+8,y+30,w-16,66,$"You took {lastTake}.",16,true,Cream);
                return;
            }
            if(left==0)
            {
                Label(x+10,y+28,w-20,38,town.EddaTook==0 ? "You took the last stone! Well played." :
                    $"I took the last {town.EddaTook}. A rematch tomorrow?",16,true,Cream);
                if(Button(x+10,y+65,w-20,"Back to the table",size:16)) LeaveInnPage();
                return;
            }
            Label(x+4,y+29,w-8,28,count>0 ? "Tap again to put a stone back." :
                town.EddaTook==0 ? "Pick 1–3. Take the last to win." : $"Edda took {town.EddaTook}. Pick 1–3 to play.",15,true,Cream);
            if(count==0)
            {
                float step=(w-14)/3;
                for(int n=1;n<=3;n++)
                    if(Button(x+10+step*(n-1),y+61,step-6,"Pick "+n,false,left>=n,16))
                        selectedStones=(1<<n)-1;
                return;
            }
            if(Button(x+10,y+61,w*.35f,"Clear",size:16)) selectedStones=0;
            else if(Button(x+16+w*.35f,y+61,w*.65f-26,"Take "+count,true,size:16) && town.PlayStones(count))
            {
                replyStart=left;
                lastTake=count;
                replyUntil=Time.unscaledTime+.8f;
                Save();
            }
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
                float glow=.18f+.49f*z+.34f*y-.15f*x+.32f*grain;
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
