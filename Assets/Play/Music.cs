using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Keep music voices outside the world so a restore never restarts the tune.
        const float FadeSeconds=2.5f;
        readonly string[] pieces={"Rowan","Loom","Tide","Embers"};
        readonly System.Random shuffle=new System.Random();
        int remaining;
        AudioSource tune, outgoing, dangerTheme;
        float dangerBlend;
        float blend, gain, previousLevel;
        bool heardTune, playingDanger;

        string NextPiece()
        {
            if(remaining==0) remaining=pieces.Length;
            int pick=shuffle.Next(remaining);
            // At a round boundary the last piece played is still in slot zero.
            if(remaining==pieces.Length && pick==0 && tune.clip && pieces[0]==tune.clip.name)
                pick=shuffle.Next(1,remaining);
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
            bool danger=cave?.Danger==true;
            // Fade between rooms, but never carry combat music out of the dungeon.
            if(cave?.Active!=true) dangerBlend=0;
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

        void UpdateMusic(float dt,bool village,bool enabled)
        {
            if(!nature && openingBell && openingBell.isPlaying) openingBell.Stop();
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
            float level=MixDanger(dt,village ? town?.Cave : null);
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
