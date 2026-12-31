using System;

namespace Hills
{
    [Serializable]
    public sealed class SnowExchange
    {
        public const int Limit=12;
        public Good Offer,Last;
        public int Duration,Ticks,FirstDay,LastDay;
        public int GrainLots,FlourLots,Harvested,Milled;

        // Zero means no arrival. Store the roster slot plus one, as for building teachers.
        public int Grower,GrowerDay,JoinedDay,LeftDay;

        public bool Dispatched => Duration>0;
        public Good Payment => Offer switch { Good.Grain=>Good.Plank, Good.Flour=>Good.Stone, _=>Good.None };
        public int Amount => Offer switch { Good.Grain=>3, Good.Flour=>2, _=>0 };
        public int Planks => Town.ExportBatch*GrainLots;
        public int Stone => Town.ExportBatch*FlourLots;
        public Good Specialty => GrainLots==FlourLots ? Last : GrainLots>FlourLots ? Good.Grain : Good.Flour;

        // The growers have one lot of each to start. Every later lot comes from dawn work.
        public int Grain => 3+Harvested-Milled-3*GrainLots;
        public int Flour => 2+Milled-2*FlourLots;

        internal void Produce()
        {
            if(LastDay==0) return;
            int grain=Math.Min(Specialty==Good.Grain ? 3 : 1,Limit-Grain);
            int flour=Math.Min(Specialty==Good.Flour ? 2 : 1,Limit-Flour);
            Harvested+=grain+flour;
            Milled+=flour;
        }

        internal void Clear()
        {
            Offer=Good.None;
            Ticks=Duration=0;
        }

        bool ValidGrower(Town t)
        {
            if(Grower==0) return GrowerDay==0 && JoinedDay==0 && LeftDay==0;
            if(FirstDay<=0 || GrowerDay<=FirstDay || GrowerDay>t.Day || !t.InRoster(Grower-1)) return false;
            if(JoinedDay==0) return LeftDay==0 && !t.VisitingPair && t.WaitingFace==Grower-1;
            if(!t.WelcomedNeighbour || JoinedDay<GrowerDay || JoinedDay>t.Day) return false;
            if(LeftDay!=0 && (LeftDay<JoinedDay || LeftDay>t.Day)) return false;
            return t.Workers.Exists(w=>w.Face==Grower-1 && w.AdultSince==JoinedDay)==(LeftDay==0);
        }

        internal bool Valid(Town t)
        {
            bool history=LastDay!=0;
            if(!ValidGrower(t)) return false;
            if(Offer is not (Good.None or Good.Grain or Good.Flour) ||
                Last is not (Good.None or Good.Grain or Good.Flour) ||
                Duration<0 || Duration>Town.Cells*64 || Ticks<0 || Ticks>Duration ||
                Dispatched && Offer==Good.None || Offer!=Good.None && LastDay==t.Day) return false;
            if((history || Offer!=Good.None) && (!t.OpenMeadow || !t.FoundedVillage || t.SnowGift==SnowOffer.None))
                return false;
            if(Dispatched)
            {
                // A closure can change the current path. A flat, unobstructed round trip is a lower bound.
                var gate=t.SecretAt(Secret.Snowstead);
                int dx=Math.Abs(gate.X-t.HomeX),dz=Math.Abs(gate.Z+1-t.HomeZ);
                if(Duration<2*(13*Math.Min(dx,dz)+9*Math.Abs(dx-dz))) return false;
            }
            if(!history) return FirstDay==0 && Last==Good.None && GrainLots==0 && FlourLots==0 && Harvested==0 && Milled==0;
            long days=t.Day-(long)FirstDay;
            long lots=(long)GrainLots+FlourLots;
            return FirstDay>=t.SnowDay && LastDay>=FirstDay && LastDay<=t.Day &&
                GrainLots>=0 && FlourLots>=0 && lots<=LastDay-(long)FirstDay+1 &&
                (lots==1)==(FirstDay==LastDay) &&
                (Last==Good.Grain && GrainLots>0 || Last==Good.Flour && FlourLots>0) &&
                Harvested>=0 && Harvested<=days*4 && Milled>=0 && Milled<=Harvested &&
                Milled<=days*2 && Harvested-Milled<=days*3 &&
                3L+Harvested-Milled-3L*GrainLots is >=0 and <=Limit &&
                2L+Milled-2L*FlourLots is >=0 and <=Limit;
        }
    }

    public partial class Town
    {
        public SnowExchange SnowTrade=new SnowExchange();

        public bool GrowerWaiting => SnowTrade.Grower!=0 && SnowTrade.JoinedDay==0;
        public string GrowerName => SnowTrade.Grower==0 ? "" : ResidentName(SnowTrade.Grower-1);
        public bool IsSnowGrower(Worker w) => SnowTrade.JoinedDay>0 && SnowTrade.LeftDay==0 &&
            w.Face+1==SnowTrade.Grower && w.AdultSince==SnowTrade.JoinedDay;

        // Route queries are shared by the report and the simulation, never saved with a shipment.
        [NonSerialized] int snowRevision=-1, snowJourney;

        int SnowJourney()
        {
            if(snowRevision==MapRevision) return snowJourney;
            var village=SecretAt(Secret.Snowstead);
            int gate=Cell(village.X,village.Z+1),hall=Cell(HomeX,HomeZ);
            int outward=Route(hall,gate,null),back=Route(gate,hall,null);
            snowRevision=MapRevision;
            return snowJourney=outward<0 || back<0 ? 0 : outward+back;
        }

        public bool ProposeSnowTrade(Good offer)
        {
            if(!FoundedVillage || !OnFoot || SnowGift==SnowOffer.None || !AtSecret(Secret.Snowstead) ||
                SnowTrade.Offer!=Good.None || SnowTrade.LastDay==Day || offer is not (Good.Grain or Good.Flour)) return false;
            SnowTrade.Offer=offer;
            return true;
        }

        public string SnowTradeIssue()
        {
            var trade=SnowTrade;
            if(trade.Offer==Good.None) return trade.LastDay==Day ? "Trade again tomorrow" : "Visit Snowstead first";
            if(!HallReady || SnowJourney()==0) return "Reconnect the hall to Snowstead";
            if((trade.Offer==Good.Grain ? trade.Grain : trade.Flour)<trade.Amount) return "Waiting for Snowstead stock";
            if(StoredSuppers<2) return "Store two full suppers";
            var left=Projects().Left;
            if(trade.Payment==Good.Plank ? left.Planks<ExportBatch : left.Stone<ExportBatch)
                return trade.Payment==Good.Plank ? "Need two spare planks" : "Need two spare stone";
            if(DeliveryRoom(trade.Offer)<trade.Amount) return "Make room in stores";
            return "";
        }

        public bool DispatchSnowTrade()
        {
            if(Controlled>=0 || SnowTrade.Dispatched || SnowTradeIssue()!="") return false;
            SnowTrade.Duration=SnowTrade.Ticks=SnowJourney();
            return true;
        }

        public bool CancelSnowTrade()
        {
            if(Controlled>=0 || SnowTrade.Offer==Good.None) return false;
            SnowTrade.Clear();
            return true;
        }

        void AdvanceSnowTrade()
        {
            var trade=SnowTrade;
            if(!trade.Dispatched || SnowJourney()==0) return;
            // Try on arrival, then once a simulation second while waiting for stock or room.
            if(trade.Ticks>0)
            {
                if(--trade.Ticks>0) return;
            }
            else if(DayTick%20!=0) return;
            if(SnowTradeIssue()!="" || !Take(trade.Payment,ExportBatch)) return;
            Supply.Deposit(trade.Offer,trade.Amount);
            Today.Goods[(int)trade.Payment].Trade-=ExportBatch;
            Today.Goods[(int)trade.Offer].Trade+=trade.Amount;
            if(trade.Offer==Good.Grain) trade.GrainLots++;
            else trade.FlourLots++;
            if(trade.FirstDay==0) trade.FirstDay=Day;
            trade.Last=trade.Offer;
            trade.LastDay=Day;
            trade.Clear();
        }
    }
}
