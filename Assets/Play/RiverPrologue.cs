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
        const float RunningTime=21;
        bool InFilm=>riverFilm.IsValid();

        void BeginRiver()
        {
            if(reduced) return;
            landing=world.Centre;
            Vector3 Stream(int z)=>new Vector3(town.RiverX(z),0,z);
            // Set the bow towards the near shore before cutting to the clearing.
            var shore=Stream(1)-Vector3.right*Max(0,town.HalfWidth(1)-.68f);
            glide=new BezierCurve(Stream(-6),Stream(-4),Stream(0),shore);
            riverFilm=PlayableGraph.Create("A letter at the bend");
            riverFilm.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            shot=ScriptPlayable<RiverShot>.Create(riverFilm);
            shot.GetBehaviour().Owner=this;
            var output=ScriptPlayableOutput.Create(riverFilm,"Skiff and courier");
            output.SetSourcePlayable(shot);
            riverFilm.Play();
            riverFilm.Evaluate(0);
        }

        void EndFilm(bool deliver)
        {
            if(!InFilm) return;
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
            float drift=SmoothStep(0,1,InverseLerp(0,11,t));
            Vector3 hull=CurveUtility.EvaluatePosition(glide,drift);
            Vector3 tangent=CurveUtility.EvaluateTangent(glide,drift);
            Vector2 point=new Vector2(hull.x,hull.z);
            float reveal=SmoothStep(0,1,InverseLerp(11,17,t));
            float release=SmoothStep(0,1,InverseLerp(17,21,t));
            Vector2 focus=t<11 ? point+new Vector2(1,-2)*(1-drift) :
                landing+new Vector2(-1,1)*(1-reveal);
            world.Focus(focus.x,focus.y);
            float safeWidth=1.38f/Max(.25f,world.View.aspect);
            world.Size=t<11 ? Lerp(8,Max(1.92f,safeWidth),drift) :
                Lerp(Lerp(4,Max(1.78f,safeWidth),reveal),zoom,release);
            world.Refresh(dt,false,0);
            Vector3 bank=world.Ground(0,1);
            var fly=new BezierCurve(bank+new Vector3(-5,3,-4),bank+new Vector3(-1,2,-2),
                bank+new Vector3(1.7f,1.2f,1.5f),bank+new Vector3(.65f,.14f,-.2f));
            float u=Clamp01((t-11)/6.7f);
            world.StageRiver(t,point,new Vector2(tangent.x,tangent.z),
                CurveUtility.EvaluatePosition(fly,u),CurveUtility.EvaluateTangent(fly,u));
        }

        void FilmHud()
        {
            float t=filmTime;
            float fade=Max(1-Clamp01(t/1.35f),1-Clamp01(Abs(t-11)/.85f));
            Box(fullScreen,new Color(.024f,.062f,.092f,fade),0);
            if(t>1.3f && t<8)
            {
                float a=Min(Clamp01(t-1.3f),Clamp01(8-t));
                Label(1,H-121,W,49,"Beyond the bend",30,true,new Color(0,0,0,a),titleFont);
                Label(0,H-123,W,49,"Beyond the bend",30,true,new Color(1,.95f,.8f,a),titleFont);
            }
            if(t>12 && t<18)
            {
                Outline(new Rect((W-342)/2,H-103,342,74),Ink,Brass,16);
                Label(0,H-99,W,64,"The mill had fallen silent.\nSomeone still knew my name.",17,true,Cream);
            }
            if(MailButton(W-110,14,96,"Skip")) EndFilm(false);
        }

        void Envelope()
        {
            float x=(W-356)/2,y=(H-272)/2;
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            JournalPaper(new Rect(x,y,356,272));
            StoryFace(x+139,y+15,78,"Signe");
            Label(x,y+98,356,35,"A letter for Runa",24,true,Pen,titleFont);
            Label(x,y+135,356,30,"From Signe at the trading post",16,true,Sepia);
            Rule(x+18,y+182,320);
            Outline(new Rect(x+155,y+159,46,46),new Color32(148,39,26,255),Sepia,23,2);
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
