using System;

namespace Hills
{
    public partial class Worker
    {
        public const int AstridFace=8, HeroFace=9;
        public bool Adventurer => Face==HeroFace;
        public bool HasFlintPick => Adventurer;

        internal void StandBy()
        {
            Task=Work.Standby;
            Status="Awaiting orders";
            Steps=0;
            Revision=-1;
        }
    }

    public enum SurveyState { Unheard, Searching, Charted }
    public enum ContractState { Open, Carrying, Paid }

    public partial class Town
    {
        public ContractState Contract;
        public int HeroReputation;
        public const int ParcelPay=2;
        public SurveyState Survey;
        public bool TrustedCourier => HeroReputation>=3;
        public bool StartSearch()
        {
            if(!TrustedCourier || Survey!=SurveyState.Unheard || !GuidingHero || !AtPost) return false;
            Survey=SurveyState.Searching;
            return true;
        }

        public int SurveyChartOffset => Math.Sign(SecretAt(Secret.Cabin).X)*18;
        public string CabinFromHall => Math.Sign(SecretAt(Secret.Cabin).X-HallX) switch
        {
            -1 => "west of the hall",
            1 => "east of the hall",
            _ => "in line with the hall"
        };

        public bool HelpSurveyor(RoomVisit room)
        {
            if(Survey!=SurveyState.Searching || !TrustedCourier || !GuidingHero ||
                room?.Ruin!=this || !AtSecret(Secret.Cabin)) return false;
            var cabin=SecretAt(Secret.Cabin);
            Reveal(cabin.X+SurveyChartOffset,cabin.Z,10);
            Survey=SurveyState.Charted;
            return true;
        }

        public string HeroStanding => TrustedCourier ? "Trusted courier" :
            HeroReputation>0 ? "Courier" : "Newcomer";
        public bool GuidingHero => Controlled>=0 && Controlled==Adventurer;
        public string ParcelTitle => ((Day-1)%3) switch
        {
            0 => "The weaver’s colours",
            1 => "The chartmaker’s survey",
            _ => "The orchard keeper’s seeds"
        };

        // A sealed commission stays with Runa across handoffs. It is never
        // transferable stock, a sellable item or an expedition provision.
        public bool ValidContract()
        {
            if(!Enum.IsDefined(typeof(ContractState),Contract) || HeroReputation<0) return false;
            if(Survey!=SurveyState.Unheard && (!TrustedCourier || !Enum.IsDefined(typeof(SurveyState),Survey))) return false;
            if(Contract==ContractState.Open && HeroReputation==0) return true;
            if(Adventurer<0 || !HallReady) return false;
            return Contract==ContractState.Paid ? HeroReputation>0 && HeroReputation<=Day : HeroReputation<Day;
        }

        public bool AcceptParcel(int postedDay)
        {
            if(postedDay!=Day || Contract!=ContractState.Open || !GuidingHero || !AtPost || !HallReady) return false;
            Contract=ContractState.Carrying;
            return true;
        }

        public bool DeliverParcel()
        {
            if(Contract!=ContractState.Carrying || !GuidingHero || !AtHall || !HallReady ||
                Coins>int.MaxValue-ParcelPay) return false;
            Contract=ContractState.Paid;
            Coins+=ParcelPay;
            HeroReputation++;
            return true;
        }

        public int Coins;
        public const int DailySales=4, OrderSize=2;
        public int PostSales, OrderSales;
        static readonly Good[] Orders={Good.Bread,Good.Flour,Good.Copper,Good.Grain,Good.Plank,
            Good.Gold,Good.Stone,Good.Zinc,Good.Log};
        public Good OrderGood => Orders[(Day-1)%Orders.Length];
        public int SalesLeft => DailySales-PostSales;
        public int OrderLeft => Math.Min(SalesLeft,OrderSize-OrderSales);
        public int OrderBonus => Math.Min(2,Price(OrderGood,true)-Price(OrderGood,false));

        public int TradePrice(Good good,bool buy) => Price(good,buy)+
            (!buy && OrderLeft>0 && good==OrderGood ? OrderBonus : 0);

        public int PostX => -Math.Sign(CrossingX)*15;
        public const int PostZ=-5;
        public bool AtPost => CanArrangePack && BuildingDistanceSquared(PostX,PostZ)<=BuildingReachSquared;
        public RoomVisit EnterPost() => AtPost ? new RoomVisit(this,merchant:true) : null;
        // The guest always joins last. Departures only remove townspeople.
        public int Adventurer => Workers.Count>0 && Workers[Workers.Count-1].Adventurer ? Workers.Count-1 : -1;
        public int Villagers => Adults+Children.Count;
        public int Adults => Adventurer<0 ? Workers.Count : Workers.Count-1;
        int WorkingPopulation => ActiveAdults-(Controlled>=0 && Controlled<Adults ? 1 : 0);

        public static int Price(Good good,bool buy)
        {
            var item = ProductionCatalog.Item(good);
            return buy ? item.Buy : item.Sell;
        }

        public string TradeIssue(Good good,bool buy)
        {
            int price=TradePrice(good,buy);
            if(price==0) return "No offer";
            if(!AtPost) return "Visit the post";
            if(buy)
            {
                if(SpaceFor(good)==0) return "Stores full";
                if(Coins<price) return "Need "+(price-Coins)+" more";
            }
            else
            {
                if(SalesLeft<=0) return "More sales tomorrow";
                if(Available(good)==0) return "None in store";
                if(Transferable(good)==0) return "Reserved";
                if(Coins>int.MaxValue-price) return "Purse full";
            }
            return "";
        }

        public bool Trade(Good good,bool buy)
        {
            if(TradeIssue(good,buy)!="") return false;
            Coins+=(buy ? -1 : 1)*TradePrice(good,buy);
            if(buy) Supply.Deposit(good,1);
            else
            {
                Take(good,1);
                if(good==OrderGood && OrderLeft>0) OrderSales++;
                PostSales++;
                RecordExport(good);
            }
            Today.Goods[(int)good].Trade+=buy ? 1 : -1;
            return true;
        }
    }
}
