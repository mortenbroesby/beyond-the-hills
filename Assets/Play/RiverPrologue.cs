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
        Vector2 landing;
        BezierCurve glide;
        float filmTime;
        // Each chapter has three columns on phones, three rows in landscape.
        // Keep the mill path in memory before cutting to the real journey.
        static readonly (int panel,string line)[] RiverBeats={
            (0,"Our red ribbon meant one thing.\n“Meet me by the river.”"),
            (1,"I promised Signe I’d be back\nbefore the first snow."),
            (2,"Eleven winters later,\nshe sent me our ribbon."),
            (3,"I tied it to my boat."),
            (5,"I still knew every turn\non the path to the mill."),
            (4,"So I came home.")
        };
        const float BeatTime=4.65f;
        static readonly float InkTime=BeatTime*RiverBeats.Length;
        static readonly float LiveOffset=InkTime-5.15f, RunningTime=LiveOffset+11.7f;
        bool InFilm=>riverFilm.IsValid();

        void PrepareSkiff()
        {
            if(!town.SoloJourney || !town.OpenMeadow) return;
            Vector3 Stream(int z)=>new Vector3(town.RiverX(z),0,z);
            // Fit the final tangent to the bank across the length of the hull.
            float West(int z)
            {
                float x=town.RiverX(z);
                for(int i=0;i<120 && town.Rivers.At(x,z,true).Bank<0;i++) x-=.05f;
                return x;
            }
            var bankEdge=new Vector2(West(1),1);
            var along=new Vector3(West(2)-West(0),0,2).normalized;
            var berth=new Vector3(bankEdge.x+.54f,0,bankEdge.y);
            glide=new BezierCurve(Stream(-6),Stream(-3),berth-along*2,berth);
            world.MoorSkiff(new Vector2(berth.x,berth.z),new Vector2(along.x,along.z));
        }

        void BeginRiver()
        {
            if(reduced) return;
            skipUntil=0;
            filmPointer=Input.mousePosition;
            filmStartFrame=Time.frameCount;
            landing=world.Centre;
            riverFilm=PlayableGraph.Create("Home by river");
            riverFilm.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            shot=ScriptPlayable<RiverShot>.Create(riverFilm);
            shot.GetBehaviour().Owner=this;
            var output=ScriptPlayableOutput.Create(riverFilm,"Runa at the bend");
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

        void EndFilm()
        {
            if(!InFilm) return;
            world.StopRiverContact();
            ReleaseSkiff();
            ReleaseMemories();
            riverFilm.Destroy();
            world.Focus(landing.x,landing.y);
            world.Size=zoom;
            world.EndRiver();
        }

        void RunFilm(float dt)
        {
            if(filmTime+dt>=RunningTime) EndFilm();
            else riverFilm.Evaluate(dt);
        }

        void SampleRiver(float t,float dt)
        {
            bool arriving=filmTime-LiveOffset<Docked;
            // Wheel paddles fall silent at the ruined mill. The two taps on
            // the dock return on the bow, followed by slow oar strokes.
            if(nature && t>filmTime && t-filmTime<.25f)
            {
                bool Crossed(float cue)=>filmTime<cue && t>=cue;
                if(Crossed(2.2f) || Crossed(2.45f) || Crossed(BeatTime*3+1.6f) || Crossed(BeatTime*3+1.85f))
                    world.RiverContact(true);
                if(Crossed(.55f) || Crossed(1.45f) || Crossed(2.35f) || Crossed(3.25f) || Crossed(4.15f) ||
                    Crossed(BeatTime*5+1) || Crossed(BeatTime*5+3) || Crossed(InkTime+1.5f))
                    world.RiverContact(false);
            }
            filmTime=t;
            if(t<InkTime-.75f) return;
            if(t>=InkTime+.75f) ReleaseMemories();
            t-=LiveOffset;
            float drift=SmoothStep(0,1,InverseLerp(0,8,t));
            Vector3 hull=CurveUtility.EvaluatePosition(glide,drift);
            Vector3 tangent=CurveUtility.EvaluateTangent(glide,drift);
            Vector2 point=new Vector2(hull.x,hull.z);
            // Lock the framing for the dissolve. Pull back to the exact gameplay view.
            float settle=SmoothStep(0,1,InverseLerp(6.6f,Docked,t));
            float release=SmoothStep(0,1,InverseLerp(OnShore,RunningTime-LiveOffset,t));
            var feet=world.Feet(town.Workers[town.Player]);
            var centre=Vector2.Lerp(point+new Vector2(1,-2)*(1-drift),(feet+point)*.5f,settle);
            var focus=Vector2.Lerp(centre,landing,release);
            world.Focus(focus.x,focus.y);
            float width=Max(.25f,world.View.aspect);
            world.Size=Lerp(Lerp(8,Max(1.95f,1.58f/width),drift),zoom,release);
            world.Refresh(dt,false,0);
            if(t<Docked || arriving && t<OnShore)
            {
                world.StageRiver(t,point,new Vector2(tangent.x,tangent.z));
                if(t>=Docked) HoldSkiff();
            }
            // A jump over the entire dissolve must also settle the boat.
            if(arriving && t>=Docked) world.EndRiver();
            if(t>=OnShore) ReleaseSkiff();
        }

        readonly Texture2D[] memories=new Texture2D[2];
        bool upright;

        Texture2D RiverSheet(int chapter,bool tall)
        {
            if(upright!=tall) ReleaseMemories();
            upright=tall;
            if(memories[chapter]) return memories[chapter];
            string key=chapter==0 ? "RibbonMill" : "RibbonHome";
            var source=Resources.Load<TextAsset>(tall ? key : key+"Wide");
            var sheet=new Texture2D(2,2,TextureFormat.RGB24,false);
            sheet.LoadImage(source.bytes,true);
            Resources.UnloadAsset(source);
            return memories[chapter]=sheet;
        }

        void ReleaseMemories()
        {
            for(int i=0;i<memories.Length;i++)
            {
                if(memories[i]) Destroy(memories[i]);
                memories[i]=null;
            }
        }

        void MemoryPanel(float time)
        {
            Rect frame=fullScreen;
            float aspect=frame.width/frame.height;
            bool tall=aspect<1;
            Box(frame,Ink,0);
            void Painting(int beat,float phase,float alpha)
            {
                int panel=RiverBeats[beat].panel;
                var sheet=RiverSheet(panel/3,tall);
                float cellW=tall ? sheet.width/3f : sheet.width;
                float cellH=tall ? sheet.height : sheet.height/3f;
                const float pad=9;
                float w=Min(cellW-2*pad,(cellH-2*pad)*aspect)*Lerp(.975f,1,phase);
                float h=w/aspect;
                // Keep the letter, ribbon and skiff above the captions on short screens.
                float focus=panel==4 ? .74f : panel==2 ? .37f : .52f;
                float x=(tall ? panel%3*cellW : 0)+(cellW-w)*.5f;
                float y=(tall ? 0 : panel%3*cellH)+pad+(cellH-2*pad-h)*focus;
                Sprite(frame,sheet,new Rect(x,y,w,h),new Color(1,1,1,alpha));
            }
            int beat=Min(RiverBeats.Length-1,FloorToInt(time/BeatTime));
            float local=time-BeatTime*beat;
            const float blend=.75f;
            if(beat>0 && local<blend) Painting(beat-1,(local+BeatTime)/(BeatTime+blend),1);
            Painting(beat,local/(BeatTime+blend),beat==0 ? 1 :
                Min(Clamp01(local/blend),Clamp01((InkTime-time)/blend)));
            float opacity=Clamp01(Min((local-.35f)*2,(BeatTime-local)*2.5f));
            if(opacity<=0) return;
            string line=RiverBeats[beat].line;
            int size=Clamp(FloorToInt(Min(W/17,H/18)),17,32);
            float baseline=Clamp(H*.095f,42,82);
            float shade=baseline+size*2.7f;
            for(int i=0;i<16;i++)
            {
                float y=H-shade+i*shade/18;
                Box(Rect.MinMaxRect(frame.x,y,frame.xMax,frame.yMax),new Color(.02f,.06f,.1f,.075f*opacity),0);
            }
            Label(13,H-baseline-2*size+2,W-24,4*size,line,size,true,new Color(0,0,0,opacity),titleFont);
            Label(12,H-baseline-2*size,W-24,4*size,line,size,true,new Color(1,.96f,.86f,opacity),titleFont);
        }

        float skipUntil;
        Vector2 filmPointer;
        int filmStartFrame;

        void FilmInput()
        {
            if(Input.GetKeyDown(KeyCode.Escape)) { EndFilm(); return; }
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
            if(ActionAt(hit,"Skip")) EndFilm();
        }

        void FilmHud()
        {
            float t=filmTime-LiveOffset;
            float fade=1-Clamp01(t/1.35f);
            Box(fullScreen,new Color(.024f,.062f,.092f,fade),0);
            if(t>1.3f && t<8)
            {
                float a=Min(Clamp01(t-1.3f),Clamp01(8-t));
                Label(1,H-121,W,49,"Beyond the bend",30,true,new Color(0,0,0,a),titleFont);
                Label(0,H-123,W,49,"Beyond the bend",30,true,new Color(1,.95f,.8f,a),titleFont);
            }
            if(seatedFrame)
                Sprite(fullScreen,seatedFrame,new Rect(0,0,seatedFrame.width,seatedFrame.height),
                    new Color(1,1,1,SmoothStep(1,0,InverseLerp(Docked,OnShore,t))));
            // Fade through ink so the full-size painted skiff never overlaps the live one.
            if(filmTime<InkTime) MemoryPanel(filmTime);
            else if(filmTime<InkTime+.75f) Box(fullScreen,new Color(Ink.r,Ink.g,Ink.b,(InkTime+.75f-filmTime)/.75f),0);
            FilmSkip();
        }
    }
}
