using System;

namespace Hills
{
    public enum NetOffer { None, Fish, Knot }

    public partial class Town
    {
        public const int NettersZ=50, KnotTicks=20;
        public int NettersX => LandingX(NettersZ)-2;
        public NetOffer NetGift;
        public int NetDay;
        public Season NetSeason => SeasonOn(NetDay);

        public bool VisitNetters(NetOffer offer)
        {
            if(!OnFoot || !AtSecret(Secret.Netters) || NetGift!=NetOffer.None ||
                offer is not (NetOffer.Fish or NetOffer.Knot)) return false;
            if(offer==NetOffer.Fish)
            {
                if(SoloJourney && PersonalFish==int.MaxValue) return false;
                TakeCatch(Workers[Controlled]);
            }
            NetGift=offer;
            NetDay=Day;
            return true;
        }

        void TakeCatch(Worker w)
        {
            if(SoloJourney) PersonalFish++;
            else
            {
                w.Catch=true;
                w.GoHome();
            }
        }

        public int Fish, SmokedFish;
        public bool CanSmoke => HallReady && Learned(Study.Smoking) && Fish>=2 && Available(Good.Log)>0;

        public bool SmokeFish()
        {
            if(!CanSmoke || !Take(Good.Log,1)) return false;
            Fish-=2;
            SmokedFish+=3;
            Today.Consume(Good.Log);
            Today.Fresh.Used+=2;
            Today.Fresh.Made+=3;
            return true;
        }

        public bool SaunaDeck(int x,int z)
        {
            foreach(var s in Sites)
                if(s.Kind==Kind.Sauna && InParcel(x,z,s.X,s.Z)) return true;
            foreach(var s in Dismantling)
                if(s.Kind==Kind.Sauna && InParcel(x,z,s.X,s.Z)) return true;
            return false;
        }

        public bool FishingSpot(int x,int z) => FishingBank(x,z) && !SaunaDeck(x,z);

        public bool FishingBank(int x,int z) => Known(x,z) && !Water(x,z) && !AcrossRiver(x,z) &&
            (SeaDistance(x,z)==1 || (RiverDistance(x,z)==1 &&
                (Math.Abs(x-RiverX(z))>DeckReach(z) || (!Bridges.Contains(z) && BridgeBuilder?.PickupZ!=z))));

        // Skip occupied decks. Prefer the same bank
        // so a nearby hut never needs a detour across the bridge.
        bool Shore(int x,int z,int range,out int px,out int pz)
        {
            px=pz=0;
            int best=range*range+1, side=x<RiverX(z) ? -1 : 1;
            int sx=0,sz=0;
            void Consider(int i,int j)
            {
                int distance=(i-x)*(i-x)+(j-z)*(j-z);
                if(distance>=best || !FishingSpot(i,j)) return;
                best=distance;
                sx=i;
                sz=j;
            }
            for(int j=z-range;j<=z+range;j++)
            {
                if(!OpenMeadow) Consider(RiverX(j)+side*(HalfWidth(j)+1),j);
                else for(int i=x-range;i<=x+range;i++)
                    if((i-RiverX(j))*side>0 && RiverDistance(i,j)==1) Consider(i,j);
            }
            if(Definition.Coast.HasValue)
                for(int i=x-range;i<=x+range;i++) Consider(i,Land.ShoreZ(i));
            px=sx;
            pz=sz;
            return best<=range*range;
        }

        const int HutRange=6;

        // A fisher walks straight to the bank and takes the catch to the hall.
        public (int X,int Z,bool Sea,int WalkTicks) FishingTrip(int x,int z,int facing)
        {
            if(Sites.Count==0 || !Shore(x,z,HutRange,out int sx,out int sz)) return (0,0,false,-1);
            var routes=navigation ??= new RouteSearch();
            var walls=Body(x,z,facing);
            int hall=Cell(HomeX,HomeZ),bank=Cell(sx,sz);
            int there=routes.Find(this,hall,bank,null,false,walls);
            int back=there<0 ? -1 : routes.Find(this,bank,hall,null,false,walls);
            return (sx,sz,SeaDistance(sx,sz)==1,back<0 ? -1 : there+back);
        }

        // One attempt per sweep. The ordinary catch clock continues even on a miss.
        public const int ReelPass=32, ReelMargin=5;
        public int ReelTicks,ReelAttempt;
        public bool PersonalCast => GuidingHero && ShoreCast;
        bool ShoreCast => Adventurer>=0 && Workers[Adventurer].Task==Work.Fishing && Workers[Adventurer].SiteIndex==-1;
        public bool Reeling => PersonalCast && ReelTicks>0;
        public int FloatPosition => ReelTicks/ReelPass%2==0 ? ReelTicks%ReelPass : ReelPass-ReelTicks%ReelPass;
        public int ReelTarget => (ReelTicks/ReelPass%4) switch { 0=>16, 1=>12, 2=>20, _=>14 };
        public bool ReelReady => Reeling && ReelAttempt==0 && Math.Abs(FloatPosition-ReelTarget)<=CatchMargin;

        public bool Reel()
        {
            if(FightingFish || !Reeling || ReelAttempt!=0) return false;
            if(!ReelReady) { ReelAttempt=-1; return false; }
            ReelAttempt=1;
            var w=Workers[Controlled];
            // Let Cast own the final tick, skill gain and delivery.
            w.Timer=Math.Max(1,w.Timer-20);
            return true;
        }

        public bool ValidReel() => ValidLine() && (ReelTicks==0 ? ReelAttempt==0 :
            ReelTicks>0 && ReelTicks<160 && ReelAttempt>=-1 && ReelAttempt<=1 &&
            (GuidingHero || HelpingVillage) && ShoreCast && Workers[Adventurer].Timer<=160-ReelTicks);

        const int PersonalShoreRange=14;

        public bool FishFromShore()
        {
            if(Controlled<0 || Depth>0) return false;
            var w=Workers[Controlled];
            if(w.Task!=Work.Manual || !Shore(Parent(Fine(w.X)),Parent(Fine(w.Z)),PersonalShoreRange,out int x,out int z)) return false;
            BeginShoreCast(w,x,z);
            return true;
        }

        public bool FishFromShore(int x,int z)
        {
            if(!PreviewBank(x,z).Ready) return false;
            BeginShoreCast(Workers[Controlled],x,z);
            return true;
        }

        void BeginShoreCast(Worker w,int x,int z)
        {
            Independent=false;
            HasTarget=HeadingUnderground=PackHarvest=false;
            RowLeft=0;
            ChopTicks=0;
            Tool=PlotKind.Walk;
            ReelTicks=ReelAttempt=0;
            StartCast(w,-1,x,z);
        }

        public bool StopFishing()
        {
            if(Controlled<0 || Workers[Controlled].Task!=Work.Fishing) return false;
            var w=Workers[Controlled];
            Independent=false;
            ReelTicks=ReelAttempt=0;
            ClearLine();
            HelpingVillage=false;
            w.Timer=0;
            BeginManual(w);
            return true;
        }

        void StaffHut(Site hut,int index,Worker fisher)
        {
            if(fisher==null) { hut.Status="Needs a fisherman"; return; }
            hut.HutFace=fisher.Face;
            if(Controlled>=0 && Workers[Controlled]==fisher) { hut.Status="Under your control"; return; }
            if(fisher.Catch) { hut.Status="Bringing fish home"; return; }
            if(fisher.Task==Work.Fishing) { hut.Status=fisher.Status; return; }
            int supply=Fish+SmokedFish+Berries;
            foreach(var w in Workers) if(w.Catch || w.Basket || w.Task==Work.Fishing) supply++;
            if(supply>=Villagers) { hut.Status="Supper covered"; return; }
            if(fisher.Task!=Work.Idle) { hut.Status="Finishing another job"; return; }
            if(!Shore(hut.X,hut.Z,HutRange,out int x,out int z)) { hut.Status="Explore the shore"; return; }
            StartCast(fisher,index,x,z);
            hut.Status=fisher.Status;
        }

        void StartCast(Worker w,int index,int x,int z)
        {
            w.PickupX=x;
            w.PickupZ=z;
            w.SiteIndex=index;
            w.Task=Work.Fishing;
            w.Revision=-1;
            int ticks=160-20*w.FishingSkill;
            if(index<0 && w.Adventurer && NetGift==NetOffer.Knot) ticks-=KnotTicks;
            w.Timer=index<0 ? ticks : VillageWork(w,ticks);
            w.Status="Walking to the bank";
        }

        void Cast(Worker w)
        {
            if(!Walk(w,w.PickupX,w.PickupZ)) return;
            // Keep the pass clock across view changes. Only the player guiding Runa can pull.
            bool personal=w.SiteIndex==-1 && w.Adventurer;
            if(personal && FightingFish)
            {
                if(!FightTick(w)) return;
            }
            else if(personal && ++ReelTicks%ReelPass==0) ReelAttempt=0;
            if(w.Timer%20==0) w.Status=$"Fishing · {SimulationClock.NormalSeconds(w.Timer)}s";
            if(--w.Timer>0) return;
            if(personal) ReelTicks=ReelAttempt=0;
            if(w.Adventurer) HelpingVillage=false;
            w.FishingSkill=Math.Min(Worker.Trained,w.FishingSkill+1);
            if(SoloJourney)
            {
                PersonalFish++;
                BeginManual(w);
                return;
            }
            w.Catch=true;
            w.GoHome();
        }
    }
}
