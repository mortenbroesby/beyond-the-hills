using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        enum TradeSound { Axe, Saw, Skip, Kiln, Anvil }

        // At most one voice for each kind of contact. Simultaneous blows
        // share the nearest sound instead of adding volume across the map.
        struct Voice
        {
            public float Gain;
            public AudioSource Source;
            public Site Site;
            public Vector2 Point;
#if VALLEY_PROOF
            public int Played;
#endif
        }
        readonly Voice[] tradeVoices=new Voice[(int)TradeSound.Anvil+1];

        // The woodcutter is out at the tree, away from the lodge.
        float TradeGain(TradeSound sound,Vector2 point,Site site) =>
            WorkVolume(point,sound==TradeSound.Axe ? null : site);

        void TradeContact(TradeSound sound,Vector2 point,Site site)
        {
            if(!audible || workDelta<=0 || workDelta>LiftTime || site.Suspended) return;
            float gain=TradeGain(sound,point,site);
            ref var voice=ref tradeVoices[(int)sound];
            if(gain<=voice.Gain) return;
            voice.Gain=gain;
            voice.Site=site;
            voice.Point=point;
        }

        void PlayTradeSounds()
        {
            for(int i=0;i<tradeVoices.Length;i++)
            {
                ref var v=ref tradeVoices[i];
                if(v.Gain==0)
                {
                    if(v.Source && v.Source.isPlaying && (!audible || v.Site.Suspended ||
                        TradeGain((TradeSound)i,v.Point,v.Site)<=0))
                        v.Source.Stop();
                    continue;
                }
                if(!v.Source)
                {
                    var sound=(TradeSound)i;
                    v.Source=Root(sound+" contact",0,0).gameObject.AddComponent<AudioSource>();
                    v.Source.playOnAwake=false;
                    v.Source.clip=Keep(TradeClip(sound));
                }
                v.Source.volume=v.Gain*.39f;
                v.Source.Play();
                v.Gain=0;
#if VALLEY_PROOF
                v.Played++;
#endif
            }
        }

        static AudioClip TradeClip(TradeSound sound)
        {
            const int rate=22050;
            var noise=new System.Random(509);
            var samples=new float[rate/4];
            float low=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)rate;
                float n=(float)noise.NextDouble()*2-1;
                low=Lerp(low,n,.19f);
                samples[i]=sound switch
                {
                    TradeSound.Axe => .56f*Sin(910*t)*Exp(-34*t)+.41f*n*Exp(-95*t),
                    TradeSound.Saw => (.22f*n+.64f*low)*Sin(PI*t*4)*(.74f+.26f*Sin(970*t)),
                    TradeSound.Kiln => (.88f*low+.13f*n)*Sin(PI*t*4)*Exp(-5*t)+
                        .39f*n*Exp(-195*Abs(t-.034f))+.27f*n*Exp(-236*Abs(t-.119f)),
                    TradeSound.Anvil => (.39f*n+.21f*Sin(1010*t))*Exp(-112*t)+
                        (.17f*Sin(3150*t)+.13f*Sin(5790*t))*Exp(-41*t)+
                        (.15f*Sin(11800*t)+.12f*Sin(12430*t)+.09f*Sin(21190*t))*Exp(-19*t)+
                        .09f*Sin(16710*t)*Exp(-14*t),
                    _ => (.38f*n+.33f*Sin(2320*t))*Exp(-54*t)+
                         (.43f*n+.45f*low)*Exp(-58*Abs(t-.061f))
                };
            }
            var clip=AudioClip.Create(sound+" contact",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

#if VALLEY_PROOF
        internal (int fires,int blows) FurnaceContacts =>
            (tradeVoices[(int)TradeSound.Kiln].Played,tradeVoices[(int)TradeSound.Anvil].Played);

        internal (int axe,int saw,int skip) TradeContacts =>
            (tradeVoices[0].Played,tradeVoices[1].Played,tradeVoices[2].Played);
#endif
    }
}
