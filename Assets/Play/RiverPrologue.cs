using UnityEngine;
using UnityEngine.Playables;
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
                Owner.SampleRiver((float)playable.GetTime());
        }

        PlayableGraph riverFilm;
        ScriptPlayable<RiverShot> shot;
        Vector2 landing;
        float filmTime;
        // Each chapter has three columns on phones, three rows in landscape.
        // Frame positions are fractions of the spare picture outside the crop.
        static readonly (float at,string line,float from,float to,Vector2 start,Vector2 end)[] RiverBeats={
            (0,"Signe and I would spend entire\nsummers drawing the village\nwe’d build one day.",.88f,1,new(.5f,.94f),new(.5f,1)),
            (6.25f,"But I wanted to see what lay\nbeyond the hills. “Back by the\nfirst snow,” I promised.",1,.66f,new(.5f,.52f),new(.48f,.12f)),
            (13,"Eleven winters passed. A flood\ntook the mill wheel. One by one,\nthe families left.",.86f,.99f,new(.31f,.29f),new(.65f,.48f)),
            (19.75f,"“Runa, I think it’s time I left too.\nDo you remember the village\nwe drew?”",.99f,.89f,new(.47f,.18f),new(.5f,.26f)),
            (26,"I’d forgotten all about it.\nShe hadn’t.",1,.92f,new(.5f,.54f),new(.45f,.68f)),
            (32.75f,"So I came home.",.83f,1,new(.32f,.89f),new(.44f,.98f))
        };

        static int RiverBeatAt(float time)
        {
            int beat=0;
            while(beat+1<RiverBeats.Length && time>=RiverBeats[beat+1].at) beat++;
            return beat;
        }

        static Rect RiverCrop(int beat,float phase,float aspect,float cellW,float cellH)
        {
            const float pad=9;
            var shot=RiverBeats[beat];
            float t=SmoothStep(0,1,phase);
            float width=Min(cellW-2*pad,(cellH-2*pad)*aspect)*Lerp(shot.from,shot.to,t);
            float height=width/aspect;
            // Keep the pan gentle even on square screens with lots of excess art.
            var centre=(shot.start+shot.end)*.5f;
            var travel=Vector2.Lerp(shot.start,shot.end,t)-centre;
            float spareX=cellW-2*pad-width, spareY=cellH-2*pad-height;
            return new Rect(pad+spareX*centre.x+Min(spareX,width*.35f)*travel.x,
                pad+spareY*centre.y+Min(spareY,height*.35f)*travel.y,width,height);
        }

        const float InkTime=37.5f;
        const float RevealTime=InkTime+.25f;
        const float RunningTime=RevealTime+1.5f;
        bool InFilm=>riverFilm.IsValid();

        void PrepareSkiff()
        {
            if(!town.SoloJourney || !town.OpenMeadow) return;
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

        void EndFilm()
        {
            if(!InFilm) return;
            world.StopRiverContact();
            ReleaseMemories();
            riverFilm.Destroy();
            world.Focus(landing.x,landing.y);
            world.Size=zoom;
            world.Refresh(0,true);
        }

        void RunFilm(float dt)
        {
            if(filmTime+dt>=RunningTime) EndFilm();
            else riverFilm.Evaluate(dt);
        }

        void SampleRiver(float t)
        {
            // The wheel falls silent after the flood. Only Signe’s mallet remains.
            if(nature && t>filmTime && t-filmTime<.25f)
            {
                bool Crossed(float cue)=>filmTime<cue && t>=cue;
                if(Crossed(RiverBeats[2].at+1) || Crossed(RiverBeats[2].at+1.5f))
                    world.RiverContact(true);
                if(t<RiverBeats[2].at && FloorToInt((filmTime+.35f)/.9f)!=FloorToInt((t+.35f)/.9f))
                    world.RiverContact(false);
            }
            filmTime=t;
            if(t>=InkTime) ReleaseMemories();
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
            Box(frame,Color.black,0);
            void Painting(int beat,float phase,float alpha)
            {
                var sheet=RiverSheet(beat/3,tall);
                float cellW=tall ? sheet.width/3f : sheet.width;
                float cellH=tall ? sheet.height : sheet.height/3f;
                var crop=RiverCrop(beat,phase,aspect,cellW,cellH);
                if(tall) crop.x+=beat%3*cellW;
                else crop.y+=beat%3*cellH;
                Sprite(frame,sheet,crop,new Color(1,1,1,alpha));
            }
            int beat=RiverBeatAt(time);
            float start=RiverBeats[beat].at;
            float end=beat+1<RiverBeats.Length ? RiverBeats[beat+1].at : InkTime;
            float local=time-start;
            const float blend=.75f;
            if(beat>0 && local<blend)
            {
                float previous=start-RiverBeats[beat-1].at;
                Painting(beat-1,(local+previous)/(previous+blend),1);
            }
            Painting(beat,local/(end-start+blend),beat==0 ? 1 :
                SmoothStep(0,1,Min(local,InkTime-time)/blend));
            float linger=beat==4 || beat==5 ? 1.5f : 0;
            float reveal=beat==1 ? 1.25f : .45f;
            float opacity=Clamp01(Min((local-reveal)*2,(end-time-linger)*2.5f));
            if(opacity<=0) return;
            string line=W<H*1.5f ? RiverBeats[beat].line : beat switch
            {
                0=>"Signe and I would spend entire summers\ndrawing the village we’d build one day.",
                1=>"But I wanted to see what lay beyond the hills.\n“Back by the first snow,” I promised.",
                2=>"Eleven winters passed. A flood took the mill wheel.\nOne by one, the families left.",
                3=>"“Runa, I think it’s time I left too.\nDo you remember the village we drew?”",
                _=>RiverBeats[beat].line
            };
            int size=Clamp(FloorToInt(Min(W/19,H/21)),17,32);
            float baseline=Clamp(H*.095f,42,82);
            bool above=beat==0 && !tall;
            float shade=baseline+size*3;
            float captionY=above ? baseline : H-baseline;
            for(int i=0;i<16;i++)
            {
                float y=H-shade+i*shade/18;
                Box(above ? Rect.MinMaxRect(frame.x,frame.y,frame.xMax,H-y) : Rect.MinMaxRect(frame.x,y,frame.xMax,frame.yMax),new Color(.02f,.06f,.1f,.075f*opacity),0);
            }
            Label(13,captionY-2*size+2,W-24,4*size,line,size,true,new Color(0,0,0,opacity),titleFont);
            Label(12,captionY-2*size,W-24,4*size,line,size,true,new Color(1,.96f,.86f,opacity),titleFont);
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
            if(filmTime<InkTime) MemoryPanel(filmTime);
            else Box(fullScreen,new Color(0,0,0,1-SmoothStep(0,1,InverseLerp(RevealTime,RunningTime,filmTime))),0);
            FilmSkip();
        }
    }
}
