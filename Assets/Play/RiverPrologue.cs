using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Splines;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Evaluate from the same clock in the packaged proof and in live play.
        sealed class RiverShot : PlayableBehaviour
        {
            public ValleyGame Owner;
            public override void PrepareFrame(Playable playable,FrameData info) =>
                Owner.SampleRiver((float)playable.GetTime(),info.deltaTime);
        }

        PlayableGraph riverFilm;
        ScriptPlayable<RiverShot> shot;
        Vector2 landing,bankEdge;
        BezierCurve glide;
        float filmTime;
        const float LiveOffset=16.1f, RunningTime=LiveOffset+21;
        bool InFilm=>riverFilm.IsValid();

        void BeginRiver()
        {
            if(reduced) return;
            skipUntil=0;
            filmPointer=Input.mousePosition;
            filmStartFrame=Time.frameCount;
            landing=world.Centre;
            Vector3 Stream(int z)=>new Vector3(town.RiverX(z),0,z);
            // Fit the final tangent to the bank across the length of the hull.
            float West(int z)
            {
                float x=town.RiverX(z);
                for(int i=0;i<120 && town.Rivers.At(x,z,true).Bank<0;i++) x-=.05f;
                return x;
            }
            bankEdge=new Vector2(West(1),1);
            var along=new Vector3(West(2)-West(0),0,2).normalized;
            var berth=new Vector3(bankEdge.x+.54f,0,bankEdge.y);
            glide=new BezierCurve(Stream(-6),Stream(-3),berth-along*2,berth);
            riverFilm=PlayableGraph.Create("A letter at the bend");
            riverFilm.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            shot=ScriptPlayable<RiverShot>.Create(riverFilm);
            shot.GetBehaviour().Owner=this;
            var output=ScriptPlayableOutput.Create(riverFilm,"Skiff and Signe");
            output.SetSourcePlayable(shot);
            riverFilm.Play();
            riverFilm.Evaluate(0);
        }

        const float Docked=8.1f, OnShore=9.1f;
        RenderTexture seatedFrame;

        // Capture the world once, without the HUD. Skip stays live above both shots.
        void HoldSkiff()
        {
            var camera=world.View;
            var previous=camera.targetTexture;
            var active=RenderTexture.active;
            float scale=Min(1,1920f/Max(camera.pixelWidth,camera.pixelHeight));
            seatedFrame=RenderTexture.GetTemporary(Max(1,RoundToInt(camera.pixelWidth*scale)),
                Max(1,RoundToInt(camera.pixelHeight*scale)),24);
            try
            {
                camera.targetTexture=seatedFrame;
                camera.Render();
            }
            finally
            {
                camera.targetTexture=previous;
                RenderTexture.active=active;
            }
        }

        void ReleaseSkiff()
        {
            if(!seatedFrame) return;
            RenderTexture.ReleaseTemporary(seatedFrame);
            seatedFrame=null;
        }

        void EndFilm(bool deliver)
        {
            if(!InFilm) return;
            ReleaseSkiff();
            ReleasePortraits();
            riverFilm.Destroy();
            world.Focus(landing.x,landing.y);
            world.Size=zoom;
            world.EndRiver();
            if(deliver) { PlayOpeningBell(); Open(Panel.Envelope); }
        }

        void RunFilm(float dt)
        {
            if(filmTime+dt>=RunningTime) EndFilm(true);
            else riverFilm.Evaluate(dt);
        }

        void SampleRiver(float t,float dt)
        {
            filmTime=t;
            if(t<20.5f) return;
            if(t>=22) ReleasePortraits();
            t-=LiveOffset;
            float drift=SmoothStep(0,1,InverseLerp(0,8,t));
            Vector3 hull=CurveUtility.EvaluatePosition(glide,drift);
            Vector3 tangent=CurveUtility.EvaluateTangent(glide,drift);
            Vector2 point=new Vector2(hull.x,hull.z);
            // Hold the framing through the dissolve, then close in on the letter.
            float meet=.32f*SmoothStep(0,1,InverseLerp(7,Docked,t))+
                .68f*SmoothStep(0,1,InverseLerp(OnShore,11,t));
            float release=SmoothStep(0,1,InverseLerp(17.9f,21,t));
            Vector2 focus=t<17.9f ? Vector2.Lerp(point+new Vector2(1,-2)*(1-drift),
                bankEdge-Vector2.right*1.29f,meet) : landing;
            world.Focus(focus.x,focus.y);
            float width=Max(.25f,world.View.aspect);
            world.Size=t<17.9f ? Lerp(Lerp(8,Max(1.7f,1.52f/width),drift),Max(1.27f,.88f/width),meet) :
                Lerp(3.2f,zoom,release);
            world.Refresh(dt,false,0);
            var facing=new Vector2(tangent.x,tangent.z);
            if(t>=Docked && t<OnShore && !seatedFrame)
            {
                world.StageRiver(t,point,bankEdge,facing,false);
                HoldSkiff();
            }
            if(t>=OnShore) ReleaseSkiff();
            world.StageRiver(t,point,bankEdge,facing,t>=Docked);
        }

        Texture2D memories;

        // Original PNG pairs are packed as bytes to keep the Web download small.
        // Decode only the pairs needed for this orientation and dissolve.
        readonly Texture2D[] portraits=new Texture2D[2];

        Texture2D PortraitPair(int pair)
        {
            if(portraits[pair]) return portraits[pair];
            var source=Resources.Load<TextAsset>(pair==0 ? "RibbonMill" : "RibbonHome");
            var sheet=new Texture2D(2,2,TextureFormat.RGBA32,false);
            sheet.LoadImage(source.bytes,true);
            Resources.UnloadAsset(source);
            portraits[pair]=sheet;
            return sheet;
        }

        void ReleasePortraits()
        {
            for(int i=0;i<portraits.Length;i++)
            {
                if(portraits[i]) Destroy(portraits[i]);
                portraits[i]=null;
            }
        }

        void MemoryPanel(float time)
        {
            // Frame against the glass. Only buttons and captions use safe insets.
            Rect frame=fullScreen;
            float aspect=frame.width/frame.height;
            bool tall=aspect<.8f;
            Box(fullScreen,Ink,0);
            void Painting(int index,float phase,float alpha)
            {
                if(tall)
                {
                    var sheet=PortraitPair(index/2);
                    float half=sheet.width*.5f;
                    float crop=Min(half-8,(sheet.height-8)*aspect)*Lerp(.965f,1,phase);
                    float height=crop/aspect;
                    float centre=index==3 ? .46f : .5f;
                    float x=Clamp(half*centre-crop*.5f,4,half-crop-4);
                    float y=Clamp(sheet.height*.46f-height*.5f,4,sheet.height-height-4);
                    Sprite(frame,sheet,new Rect((index%2)*half+x,y,crop,height),new Color(1,1,1,alpha));
                    return;
                }
                memories??=Illustration("RedRibbon",t=>memories=t);
                float anchor=index switch { 0=>.85f, 1=>.43f, 2=>.37f, _=>.5f };
                const float pad=4;
                float frameW=memories.width*.5f-2*pad,frameH=memories.height*.5f-2*pad;
                float zoomIn=index==1 ? .99f-.04f*phase : .95f+.04f*phase;
                float w=Min(frameW,frameH*aspect)*zoomIn,h=w/aspect;
                float pan=index==2 ? 1-phase : phase;
                float u=Clamp((frameW-w)*anchor+Min(w*.06f,frameW*.04f)*(pan-.5f),0,frameW-w);
                float v=(frameH-h)*(index==2 ? .36f : .44f+.13f*phase);
                Sprite(frame,memories,new Rect((index%2)*memories.width*.5f+pad+u,
                    (index/2)*memories.height*.5f+pad+v,w,h),new Color(1,1,1,alpha));
            }
            int shotIndex=Min(3,FloorToInt(time/5.5f));
            float local=time-5.5f*shotIndex;
            if(shotIndex>0 && local<1) Painting(shotIndex-1,(local+5.5f)/6.5f,1);
            Painting(shotIndex,Clamp01(local/6.5f),shotIndex==0 ? 1 : shotIndex==3 ?
                Min(Clamp01(local),Clamp01((21.25f-time)/.75f)) : Clamp01(local));
            float opacity=Clamp01(Min((local-(shotIndex==0 ? 0 : .45f))*2,
                ((shotIndex==3 ? 4.1f : 5.5f)-local)*2.5f));
            if(opacity<=0) return;
            string line=shotIndex switch {
                0=>"As children, Signe and I had a secret.",
                1=>"A red ribbon on the mill wheel\nmeant “Meet me by the river.”",
                2=>"After all these years, Signe sent me\na scrap of that same ribbon.",
                _=>"So I came home."
            };
            // In wide shots leave the seal and ribbon unobstructed.
            bool beside=aspect>=1.65f && shotIndex is 1 or 2;
            float left=beside ? W*.57f : 14;
            float width=W-left-14;
            int size=beside ? FloorToInt(width/16) : FloorToInt(W/18);
            size=Clamp(size,18,32);
            for(int i=0;i<16;i++)
                Box(new Rect(fullScreen.x,H-168+i*8,fullScreen.width,fullScreen.yMax-H+168-i*8),
                        new Color(.02f,.06f,.1f,.063f*opacity),0);
            Label(left+1,H-134,width,119,line,size,true,new Color(0,0,0,opacity),titleFont);
            Label(left,H-136,width,119,line,size,true,new Color(1,.96f,.86f,opacity),titleFont);
        }

        float skipUntil;
        Vector2 filmPointer;
        int filmStartFrame;

        void FilmInput()
        {
            if(Input.GetKeyDown(KeyCode.Escape)) { EndFilm(false); return; }
            if(Time.frameCount==filmStartFrame) return;

            // Publish the action on release so the revealing press can't also skip.
            Vector2 point=Input.mousePosition;
            bool touch=Input.touchCount>0;
            bool held=touch || Input.GetMouseButton(0);
            bool tapped=touch ? Input.GetTouch(0).phase==TouchPhase.Ended : Input.GetMouseButtonUp(0);
            TrackFilmInput(point,held,tapped,Input.anyKeyDown);
        }

        void TrackFilmInput(Vector2 point,bool held,bool tapped,bool key)
        {
            bool moved=!held && (point-filmPointer).sqrMagnitude>=36;
            if(tapped || moved || (!held && key) || (held && filmTime<skipUntil))
                skipUntil=filmTime+4;
            if(held || moved || tapped) filmPointer=point;
        }

        Texture2D skipShade;

        static Texture2D SkipShade()
        {
            const int size=64;
            var shade=new Texture2D(size,size,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp };
            var pixels=new Color32[size*size];
            for(int i=0;i<pixels.Length;i++)
            {
                float x=1-(i%size)/(size-1f), y=1-(i/size)/(size-1f);
                pixels[i]=new Color(.02f,.06f,.1f,SmoothStep(.68f,0,x*x+y*y));
            }
            shade.SetPixels32(pixels);
            shade.Apply(false,true);
            return shade;
        }

        void FilmSkip()
        {
            if(filmTime>=skipUntil) return;
            float alpha=SmoothStep(0,1,(skipUntil-filmTime)/.4f);
            float height=Max(52,44/scale);
            var hit=new Rect(W-96,0,96,height);
            if(!skipShade) skipShade=SkipShade();
            Sprite(Rect.MinMaxRect(W-170,fullScreen.y,fullScreen.xMax,height+54),
                skipShade,new Rect(0,0,skipShade.width,skipShade.height),new Color(1,1,1,alpha));
            bool held=hit.Contains(pointer) && Input.GetMouseButton(0);
            Label(hit.x+1,1,hit.width,height,"Skip",18,true,new Color(0,0,0,.8f*alpha),titleFont);
            Label(hit.x,0,hit.width,height,"Skip",18,true,new Color(1,.96f,.86f,alpha*(held ? .65f : 1)),titleFont);
            if(ActionAt(hit,"Skip")) EndFilm(false);
        }

        void FilmHud()
        {
            float t=filmTime-LiveOffset;
            float fade=Max(1-Clamp01(t/1.35f),1-Clamp01(Abs(t-17.9f)/.52f));
            Box(fullScreen,new Color(.024f,.062f,.092f,fade),0);
            if(t>1.3f && t<8)
            {
                float a=Min(Clamp01(t-1.3f),Clamp01(8-t));
                Label(1,H-121,W,49,"Beyond the bend",30,true,new Color(0,0,0,a),titleFont);
                Label(0,H-123,W,49,"Beyond the bend",30,true,new Color(1,.95f,.8f,a),titleFont);
            }
            if(t>9.9f && t<17.35f)
            {
                Outline(new Rect((W-342)/2,H-103,342,74),Ink,Brass,16);
                Label(0,H-99,W,64,t<13.45f ? "Signe   ·   Runa! You made it.\nDo you hear that?" :
                    "Runa   ·   Just the river.\nWhat happened to the mill?",17,true,Cream);
            }
            if(seatedFrame)
                Sprite(fullScreen,seatedFrame,new Rect(0,0,seatedFrame.width,seatedFrame.height),
                    new Color(1,1,1,SmoothStep(1,0,InverseLerp(Docked,OnShore,t))));
            // Fade through ink so the full-size painted skiff never overlaps the live one.
            if(filmTime<21.25f) MemoryPanel(filmTime);
            else if(filmTime<22) Box(fullScreen,new Color(Ink.r,Ink.g,Ink.b,(22-filmTime)/.75f),0);
            FilmSkip();
        }

        void Envelope()
        {
            float x=(W-356)/2,y=(H-272)/2;
            HudPanel(x,y,356,272);
            Panorama(Vista.Meadow,new Rect(x+12,y+12,332,76));
            StoryFace(x+137,y+16,82,"Signe");
            Label(x,y+99,356,32,"A letter for Runa",24,true,Gold,titleFont);
            Label(x,y+131,356,26,"From Signe at the trading post",16,true,Cream);
            Rule(x+22,y+182,312);
            Outline(new Rect(x+155,y+159,46,46),new Color32(148,39,26,255),JournalBrass,23,2);
            Outline(new Rect(x+160,y+164,36,36),Color.clear,JournalBrass,18);
            Label(x+155,y+158,46,46,"S",23,true,Gold,titleFont);
            if(MailButton(x+16,y+212,200,"Break the seal",true))
            {
                OpenToday();
                ReadFrom(Letter.Signe,InnPage.Journal);
            }
            else if(MailButton(x+224,y+212,116,"Later")) { town.AcknowledgeMail(); Map(); }
        }
    }
}
