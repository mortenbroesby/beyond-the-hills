using System;

namespace Hills
{
    public partial class Worker
    {
        public const int HeroFace=8;
        public bool Adventurer => Face==HeroFace;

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

        public bool HelpSurveyor(RoomVisit room)
        {
            if(Survey!=SurveyState.Searching || !TrustedCourier || !GuidingHero ||
                room?.Ruin!=this || !AtSecret(Secret.Cabin)) return false;
            var cabin=SecretAt(Secret.Cabin);
            Reveal(cabin.X+Math.Sign(cabin.X)*18,cabin.Z,10);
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
        public int PostX => -Math.Sign(CrossingX)*15;
        public const int PostZ=-5;
        public bool AtPost => CanArrangePack && Parent(Fine(Workers[Controlled].X))==PostX &&
            Parent(Fine(Workers[Controlled].Z))==PostZ+1;
        // The guest always joins last. Departures only remove townspeople.
        public int Adventurer => Workers.Count>0 && Workers[Workers.Count-1].Adventurer ? Workers.Count-1 : -1;
        public int Villagers => Adventurer<0 ? Workers.Count : Workers.Count-1;
        int WorkingPopulation => Villagers-(Controlled>=0 && Controlled<Villagers ? 1 : 0);

        public bool InviteHero()
        {
            if(!AtPost || Adventurer>=0) return false;
            var guest=new Worker { Name="Runa",Face=Worker.HeroFace,X=PostX,Z=PostZ+1 };
            guest.StandBy();
            Workers.Add(guest);
            return true;
        }

        public static int Price(Good good,bool buy) => good switch
        {
            Good.Log or Good.Stone or Good.Grain => buy ? 2 : 1,
            Good.Plank or Good.Flour => buy ? 4 : 2,
            Good.Bread => buy ? 5 : 3,
            Good.Biscuit => buy ? 7 : 4,
            _ => 0
        };

        public string TradeIssue(Good good,bool buy)
        {
            int price=Price(good,buy);
            if(price==0) return "No offer";
            if(!AtPost) return "Visit the post";
            if(buy)
            {
                if(Available(good)>=BinLimit) return "Stores full";
                if(Coins<price) return "Need "+(price-Coins)+" more";
            }
            else
            {
                if(Available(good)==0) return "None in store";
                if(good==Good.Plank && SparePlanks==0) return "Reserved";
                if(Coins>int.MaxValue-price) return "Purse full";
            }
            return "";
        }

        public bool Trade(Good good,bool buy)
        {
            if(TradeIssue(good,buy)!="") return false;
            Coins+=(buy ? -1 : 1)*Price(good,buy);
            Stock[(int)good]+=buy ? 1 : -1;
            return true;
        }
    }
}
