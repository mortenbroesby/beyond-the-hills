using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        enum TradeSound { Axe, Saw, Skip, Kiln, Anvil, Basket, Soil, Splash, Plane, Page, Table, Peg, FrameSaw, Ratchet, Release, Fuel, Steam, Clutch }

        // At most one voice for each kind of contact. Simultaneous blows
        // share the nearest sound instead of adding volume across the map.
        struct Voice
        {
            public float Gain;
            public AudioSource Source;
            public Site Site;
            public Vector2 Point;
#if VALLEY_PROOF
            [System.NonSerialized] public int Played;
#endif
        }
        readonly Voice[] tradeVoices=new Voice[(int)TradeSound.Clutch+1];

        // Field contacts are outdoors even if the worker has an enterable hut.
        float TradeGain(TradeSound sound,Vector2 point,Site site) =>
            WorkVolume(point,sound is TradeSound.Axe or TradeSound.Basket or TradeSound.Soil or TradeSound.Splash ? null : site);

        void TradeContact(TradeSound sound,Vector2 point,Site site)
        {
            if(!audible || workDelta<=0 || workDelta>LiftTime || site?.Suspended==true) return;
            float gain=TradeGain(sound,point,site);
            ref var voice=ref tradeVoices[(int)sound];
            if(gain<=voice.Gain) return;
            voice.Gain=gain;
            voice.Site=site;
            voice.Point=point;
        }

        // A successful job can reset SiteIndex and redirect the worker in one tick.
        // Keep the contact at the plot, away from the gate and the hall.
        bool OutdoorWork(Walker actor,Worker w)
        {
            var last=actor.Outdoor;
            bool present=w.SiteIndex>0 && w.Task is (Work.Forage or Work.Replant or Work.Fishing) &&
                w.Steps==0 && w.X==w.PickupX && w.Z==w.PickupZ;
            var site=present ? town.Sites[w.SiteIndex] : null;
            if(present && w.Task==Work.Forage && w.X==site.GateX && w.Z==site.GateZ) site=null;
            if(site==null && last.site==null) return false;
            if(last.site!=null && site!=last.site)
            {
                if(last.job==Work.Fishing && w.Catch) TradeContact(TradeSound.Splash,last.tile,last.site);
                else if((last.job==Work.Forage && w.Basket) || (last.job==Work.Replant && w.WoodBasket!=WoodLoad.None))
                    TradeContact(TradeSound.Basket,last.tile,last.site);
                else if(last.job==Work.Replant && !last.tree && firTiles.TryGetValue(last.tile,out var tree) && tree.Cultivated)
                    TradeContact(TradeSound.Soil,last.tile,last.site);
            }
            var tile=new Vector2Int(w.PickupX,w.PickupZ);
            actor.Outdoor=site==null ? default : (site,w.Task,tile,w.Task==Work.Replant && firTiles.ContainsKey(tile));
            return site!=null && w.Task!=Work.Fishing;
        }

        void PlayTradeSounds()
        {
            const float close=.39f;
            float total=0;
            for(int i=0;i<tradeVoices.Length;i++)
            {
                ref var v=ref tradeVoices[i];
                if(v.Gain>0) total+=close*v.Gain;
                else if(v.Source && v.Source.isPlaying)
                {
                    if(!audible || v.Site?.Suspended==true || TradeGain((TradeSound)i,v.Point,v.Site)<=0)
                        v.Source.Stop();
                    else total+=v.Source.volume;
                }
            }
            if(total==0) return;
            // Keep the relative distances of new hits. Never swell a fading tail.
            float scale=total>2*close ? 2*close/total : 1;
            for(int i=0;i<tradeVoices.Length;i++)
            {
                ref var v=ref tradeVoices[i];
                if(v.Gain==0)
                {
                    if(scale<1 && v.Source && v.Source.isPlaying) v.Source.volume*=scale;
                    continue;
                }
                if(!v.Source)
                {
                    var sound=(TradeSound)i;
                    v.Source=Root(sound+" contact",0,0).gameObject.AddComponent<AudioSource>();
                    v.Source.playOnAwake=false;
                    v.Source.clip=Keep(TradeClip(sound));
                }
                v.Source.volume=v.Gain*close*scale;
                v.Source.Play();
                v.Gain=0;
#if VALLEY_PROOF
                v.Played++;
#endif
            }
        }

        // Use the same wood and water as the valley, independent of work orders.
        AudioSource riverVoice;
        AudioClip riverKnock,riverSplash;

        internal void RiverContact(bool wood)
        {
            if(!riverVoice)
            {
                riverVoice=gameObject.AddComponent<AudioSource>();
                riverVoice.playOnAwake=false;
                riverKnock=Keep(TradeClip(TradeSound.Peg));
                riverSplash=Keep(TradeClip(TradeSound.Splash));
            }
            riverVoice.PlayOneShot(wood ? riverKnock : riverSplash,wood ? .36f : .27f);
        }

        internal void StopRiverContact()
        {
            if(riverVoice) riverVoice.Stop();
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
                    TradeSound.Clutch => (.52f*Sin(875*t)+.18f*n)*Exp(-51*t)+
                        (.33f*Sin(1830*t)+.23f*low)*Exp(-42*Abs(t-.082f)),
                    TradeSound.Steam => (.38f*n+.22f*low)*Sin(PI*t*4)*Exp(-8*t),
                    TradeSound.Fuel => (.61f*Sin(602*t)+.46f*low)*Exp(-29*t)
                        +(.31f*Sin(1120*t)+.29f*n)*Exp(-71*Abs(t-.074f)),
                    TradeSound.Ratchet => (.35f*n+.21f*Sin(5220*t))*Exp(-98*t)
                        +(.25f*n+.28f*low)*Exp(-129*Abs(t-.042f)),
                    TradeSound.Release => (.42f*low+.35f*Sin(1420*t))*Exp(-29*t)
                        +(.3f*n+.24f*Sin(4620*t))*Exp(-60*Abs(t-.083f)),
                    TradeSound.Axe => .56f*Sin(910*t)*Exp(-34*t)+.41f*n*Exp(-95*t),
                    TradeSound.Saw => (.22f*n+.64f*low)*Sin(PI*t*4)*(.74f+.26f*Sin(970*t)),
                    TradeSound.Basket => (.21f*n+.46f*low)*(Exp(-52*Abs(t-.048f))+Exp(-62*Abs(t-.132f))),
                    TradeSound.Soil => (.65f*Sin(623*t)+.41f*low)*Exp(-37*t)+.44f*low*Exp(-32*Abs(t-.105f)),
                    TradeSound.Splash => (.21f*n+.83f*low)*Exp(-14*Abs(t-.048f))+
                        .21f*Sin(930*t+11100*t*t)*Exp(-78*Abs(t-.026f))+
                        .12f*Sin(4100*t+12900*t*t)*Exp(-90*Abs(t-.097f))+
                        .08f*Sin(9300*t+3900*t*t)*Exp(-110*Abs(t-.155f)),
                    TradeSound.Plane => (.23f*n+.46f*low)*Sin(PI*t*4)*(.8f+.2f*Sin(771*t)),
                    TradeSound.Peg => .52f*Sin(1430*t)*Exp(-47*t)+.21f*Sin(2870*t)*Exp(-78*t)
                        +.36f*n*Exp(-163*t),
                    TradeSound.FrameSaw => (.24f*n+.69f*low+.072f*Sin(8800*t))*Sin(PI*t*4)*(.57f+.43f*Sin(166*t+330*t*t)),
                    TradeSound.Page => (.15f*n+.31f*low)*(Exp(-18*Abs(t-.08f))+Exp(-62*Abs(t-.18f))),
                    TradeSound.Table => (.48f*Sin(1090*t)+.27f*n)*Exp(-52*t)+
                        (.24f*Sin(6410*t)+.22f*low)*Exp(-45*Abs(t-.078f)),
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
        internal void CheckCrowdedTools()
        {
            var before=TradeContacts;
            workDelta=.05f;
            TradeContact(TradeSound.Axe,Centre+Vector2.right*5,null);
            TradeContact(TradeSound.Axe,Centre,null);
            TradeContact(TradeSound.Axe,Centre+Vector2.right*3,null);
            PlayTradeSounds();
            if(tradeVoices[0].Source.volume!=.39f) throw new System.Exception("Nearest axe");
            TradeContact(TradeSound.Saw,Centre,null);
            TradeContact(TradeSound.Skip,Centre+Vector2.right*5,null);
            TradeContact(TradeSound.Anvil,Centre,null);
            PlayTradeSounds();
            float saw=tradeVoices[1].Source.volume,skip=tradeVoices[2].Source.volume;
            float sum=saw+skip+tradeVoices[(int)TradeSound.Anvil].Source.volume;
            if(tradeVoices[0].Source.isPlaying) sum+=tradeVoices[0].Source.volume;
            if(TradeContacts!=(before.axe+1,before.saw+1,before.skip+1) ||
                skip<=0 || Abs(saw-2*skip)>.0001f || sum>.7801f)
                throw new System.Exception($"Crowded trades {TradeContacts} {saw} {skip} {sum}");
            Debug.Log($"Busy tools saw={saw} skip={skip} total={sum}");
        }

        internal int ToolHits
        {
            get
            {
                int count=0;
                foreach(var v in tradeVoices) count+=v.Played;
                return count;
            }
        }

        internal void CheckQuietTools(int expected)
        {
            if(ToolHits!=expected) throw new System.Exception("Repeated trade on pause or mute");
            foreach(var v in tradeVoices)
                if(v.Source && v.Source.isPlaying) throw new System.Exception("Trade still playing");
        }

        internal int SaunaSounds => tradeVoices[(int)TradeSound.Steam].Played;

        internal (int hammer,int saw,int plane) BenchSounds =>
            (tradeVoices[(int)TradeSound.Peg].Played,tradeVoices[(int)TradeSound.FrameSaw].Played,
                tradeVoices[(int)TradeSound.Plane].Played);

        internal (int plane,int page,int table) ServiceContacts =>
            (tradeVoices[(int)TradeSound.Plane].Played,tradeVoices[(int)TradeSound.Page].Played,
                tradeVoices[(int)TradeSound.Table].Played);

        internal (int baskets,int trees,int fish) OutdoorContacts =>
            (tradeVoices[(int)TradeSound.Basket].Played,tradeVoices[(int)TradeSound.Soil].Played,
                tradeVoices[(int)TradeSound.Splash].Played);

        internal (int fires,int blows) FurnaceContacts =>
            (tradeVoices[(int)TradeSound.Kiln].Played,tradeVoices[(int)TradeSound.Anvil].Played);

        internal (int axe,int saw,int skip) TradeContacts =>
            (tradeVoices[0].Played,tradeVoices[1].Played,tradeVoices[2].Played);
#endif
    }
}
