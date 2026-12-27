using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Keep music voices outside the world so a restore never restarts the tune.
        const float FadeSeconds=2.5f;
        readonly string[] pieces={"Rowan","Loom","Tide","Embers","Snowmelt","Footbridge"};
        readonly System.Random shuffle=new System.Random();
        int remaining;
        bool firstPiece=true;
        AudioSource tune, outgoing, dangerTheme;
        float dangerBlend;
        float blend, gain, previousLevel;
        bool heardTune, playingDanger;

        string NextPiece()
        {
            int start=0;
            if(remaining==0)
            {
                remaining=pieces.Length;
                // Keep the excluded piece in the bag for later in this round.
                string previous=firstPiece && !proof ? PlayerPrefs.GetString(MusicKey+".opener") :
                    tune.clip ? tune.clip.name : null;
                int skip=System.Array.IndexOf(pieces,previous);
                if(skip>=0)
                {
                    (pieces[0],pieces[skip])=(pieces[skip],pieces[0]);
                    start=1;
                }
            }
            int pick=shuffle.Next(start,remaining);
            if(firstPiece && !proof)
            {
                PlayerPrefs.SetString(MusicKey+".opener",pieces[pick]);
                PlayerPrefs.Save();
            }
            firstPiece=false;
            remaining--;
            (pieces[pick],pieces[remaining])=(pieces[remaining],pieces[pick]);
            return pieces[remaining];
        }

        AudioSource MusicVoice()
        {
            var voice=gameObject.AddComponent<AudioSource>();
            voice.playOnAwake=false;
            voice.spatialBlend=0;
            return voice;
        }

        void ChangeTune(bool village)
        {
            string name=village ? NextPiece() : "FjordLights";
            previousLevel=Mathf.Sqrt(blend);
            (tune,outgoing)=(outgoing,tune);
            tune.Stop();
            tune.clip=Resources.Load<AudioClip>(name);
            tune.loop=!village;
            tune.volume=0;
            tune.Play();
            heardTune=false;
            blend=0;
        }

        AudioSource openingBell;

        void PlayOpeningBell()
        {
            if(!nature) return;
            if(!openingBell)
            {
                const int rate=24000;
                var samples=new float[rate*2];
                for(int i=0;i<samples.Length;i++)
                {
                    float t=(float)i/rate;
                    float phase=2*Mathf.PI*392*t;
                    float tone=Mathf.Sin(phase)+.35f*Mathf.Sin(phase*1.501f)+
                        .2f*Mathf.Sin(phase*2.71f)*Mathf.Exp(-5*t);
                    samples[i]=.29f*tone*Mathf.Exp(-2.8f*t)*Mathf.Min(1,Mathf.Min(t*200,(2-t)*10));
                }
                openingBell=MusicVoice();
                openingBell.clip=AudioClip.Create("Opening bell",samples.Length,1,rate,false);
                openingBell.clip.SetData(samples,0);
            }
            openingBell.Play();
        }

        float MixDanger(float dt,TrollCave cave)
        {
            // The score belongs to the expedition. Health still follows nearby threats.
            bool danger=cave?.Active==true;
            if(!danger) dangerBlend=0;
            if(danger && !dangerTheme)
            {
                dangerTheme=MusicVoice();
                dangerTheme.clip=Resources.Load<AudioClip>("Frostwatch");
                dangerTheme.loop=true;
            }
            if(!dangerTheme) return gain;
            if(danger && !playingDanger)
            {
                dangerTheme.volume=0;
                dangerTheme.Play();
                playingDanger=true;
            }
            dangerBlend=Mathf.MoveTowards(dangerBlend,danger && dangerTheme.isPlaying ? 1 : 0,dt/FadeSeconds);
            dangerTheme.volume=gain*Mathf.Sqrt(dangerBlend);
            if(!danger && playingDanger && dangerBlend==0)
            {
                dangerTheme.Stop();
                playingDanger=false;
            }
            return gain*Mathf.Sqrt(1-dangerBlend);
        }

        AudioSource tableSong;
        float tableBlend;

        float MixTable(float dt,float level,bool seated)
        {
            if(seated && !tableSong)
            {
                tableSong=MusicVoice();
                tableSong.loop=true;
                tableSong.clip=Resources.Load<AudioClip>("Loom");
            }
            if(!tableSong) return level;
            if(seated && !tableSong.isPlaying)
            {
                tableSong.volume=0;
                if(tune.clip==tableSong.clip) tableSong.time=tune.time;
                tableSong.Play();
            }
            tableBlend=Mathf.MoveTowards(tableBlend,seated && tableSong.isPlaying ? 1 : 0,dt);
            tableSong.volume=tableBlend*level;
            if(!seated && tableBlend==0) tableSong.Stop();
            return level*(1-tableBlend);
        }

        void UpdateMusic(float dt,bool village,bool enabled)
        {
            if(!nature && openingBell && openingBell.isPlaying) openingBell.Stop();
#if UNITY_WEBGL && !UNITY_EDITOR
            if(awaitingOpening) return;
            if(needsMusicGesture)
            {
                if(!village && panel==Panel.Title && enabled) return;
                needsMusicGesture=false;
            }
            if(browserTheme)
            {
                if(!enabled || !village && tune)
                {
                    ValleyFadeMusic(0);
                    browserTheme=false;
                }
                else if(!village)
                {
                    browserTheme=ValleyFadeMusic(1)!=0;
                    if(browserTheme) return;
                }
            }
#endif
            if(!enabled && gain==0) return;
            if(!tune)
            {
                tune=MusicVoice();
                outgoing=MusicVoice();
            }
            gain=Mathf.MoveTowards(gain,enabled ? 1 : 0,dt*4);
            if(gain==0)
            {
                tune.Stop();
                outgoing.Stop();
                if(tableSong) tableSong.Stop();
                tableBlend=0;
                if(dangerTheme) dangerTheme.Stop();
                dangerBlend=0;
                playingDanger=false;
                blend=0;
                tune.clip=outgoing.clip=null;
                return;
            }
            // Follow actual playback, even when a browser delays the first sound.
            if(enabled && (!tune.clip || tune.loop==village ||
                (village && (tune.time>=tune.clip.length-FadeSeconds || heardTune && !tune.isPlaying))))
                ChangeTune(village);
            if(tune.isPlaying)
            {
                heardTune=true;
                blend=Mathf.Min(1,blend+dt/FadeSeconds);
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            if(browserTheme) browserTheme=ValleyFadeMusic(Mathf.Sqrt(1-blend))!=0;
#endif
            float level=MixDanger(dt,village ? town?.Cave : null);
            bool bySquare=village && town!=null && town.Gathering && world &&
                (Personal ? town.AtSquare : Vector2.Distance(world.Centre,new Vector2(town.SquareX,town.SquareZ))<7);
            level=MixTable(dt,level,village && town!=null && !town.Cave.Active && (town.AtTable || bySquare));
            tune.volume=level*Mathf.Sqrt(blend);
            outgoing.volume=previousLevel*level*Mathf.Sqrt(1-blend);
            if(blend>=1 && outgoing.clip)
            {
                outgoing.Stop();
                outgoing.clip=null;
            }
        }
    }
}
