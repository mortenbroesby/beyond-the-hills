using System;

namespace Hills
{
    public enum Pathway { None, Trade, Farming, Craft, Exploration }

    public partial class Town
    {
        public int GatheringDay, ChoiceDay;
        public Pathway Direction;
        public bool Gathering => GatheringDay==Day;
        public bool Dances(Worker w) => (Gathering || AtFair(w) && FairHost==TradeDistrict.Farming) && w.Task==Work.Square && w.X==SquareX && w.Z==SquareZ && w.Steps==0;

        public bool ChooseDirection(Pathway choice)
        {
            if(GatheringDay==0 || Direction!=Pathway.None || choice<Pathway.Trade || choice>Pathway.Exploration)
                return false;
            ChoiceDay=Day;
            Direction=choice;
            DirectionGift();
            return true;
        }

        void DirectionGift()
        {
            if(ChoiceDay==0 || (Day-ChoiceDay)%3!=0) return;
            switch(Direction)
            {
                case Pathway.Trade: Coins=(int)Math.Min(int.MaxValue,Coins+3L); break;
                case Pathway.Farming: MixedSeeds=(int)Math.Min(int.MaxValue,MixedSeeds+2L); break;
                case Pathway.Craft: if(SpareFurniture<int.MaxValue) SpareFurniture++; break;
            }
        }

        internal bool ValidGathering() => ValidDistricts() &&
            (GatheringDay==0 || OpenMeadow && FoundedVillage && SquareOpen && GatheringDay>0 && GatheringDay<=Day) &&
            (Direction==Pathway.None ? ChoiceDay==0 :
                (uint)Direction<=4 && GatheringDay>0 && ChoiceDay>=GatheringDay && ChoiceDay<=Day);
    }
}
