using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Keep both voices outside the world so a restore never restarts the tune.
        const float FadeSeconds=2.5f;
        readonly string[] pieces={"Rowan","Loom","Tide","Embers"};
        readonly System.Random shuffle=new System.Random();
        int remaining;
        AudioSource tune, outgoing;
        float blend, gain, previousLevel;
        bool heardTune;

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
            previousLevel=tune.volume;
            (tune,outgoing)=(outgoing,tune);
            tune.Stop();
            tune.clip=Resources.Load<AudioClip>(name);
            tune.loop=!village;
            tune.volume=0;
            tune.Play();
            heardTune=false;
            blend=0;
        }

        void UpdateMusic(float dt,bool village,bool enabled)
        {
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
            tune.volume=gain*Mathf.Sqrt(blend);
            outgoing.volume=previousLevel*gain*Mathf.Sqrt(1-blend);
            if(blend>=1 && outgoing.clip)
            {
                outgoing.Stop();
                outgoing.clip=null;
            }
        }
    }
}
