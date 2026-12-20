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

    public partial class Town
    {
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
