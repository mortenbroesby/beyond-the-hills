namespace Hills
{
    public enum Favour { None, Roof, Traveller }
    public enum Answer { Waiting, First, Second, Declined }

    public partial class Town
    {
        public Answer RoofReply, TravellerReply;
        public Favour Request => !OpenMeadow || !FoundedVillage || !HallReady ? Favour.None :
            Day is 4 or 5 ? Favour.Roof : Day is 9 or 10 ? Favour.Traveller : Favour.None;
        public Answer Reply => Request==Favour.Roof ? RoofReply : TravellerReply;

        public bool CanHelp(Favour favour,Answer choice)
        {
            if(favour==Favour.None || favour!=Request || Reply!=Answer.Waiting) return false;
            if(choice==Answer.Declined) return true;
            if(choice is not (Answer.First or Answer.Second)) return false;
            if(favour==Favour.Roof)
                return MixedSeeds<=int.MaxValue-3 && (choice==Answer.First ? SparePlanks>0 : FirSeeds>0);
            return Coins<=int.MaxValue-4 && (choice==Answer.First ? Remedies>0 : Roots>0 &&
                NextSupper(Villagers,1).Served>=CoveredAtNextSupper());
        }

        public bool Respond(Favour favour,Answer choice)
        {
            if(!CanHelp(favour,choice)) return false;
            if(favour==Favour.Roof)
            {
                if(choice==Answer.First && !Take(Good.Plank,1)) return false;
                if(choice==Answer.Second) FirSeeds--;
                if(choice!=Answer.Declined) MixedSeeds+=3;
                RoofReply=choice;
            }
            else
            {
                if(choice==Answer.First) Remedies--;
                if(choice==Answer.Second) Roots--;
                if(choice!=Answer.Declined) Coins+=4;
                TravellerReply=choice;
            }
            return true;
        }

        internal bool ValidRequests() =>
            (uint)RoofReply<=3 && (uint)TravellerReply<=3 &&
            (RoofReply==Answer.Waiting || OpenMeadow && FoundedVillage && Day>=4) &&
            (TravellerReply==Answer.Waiting || OpenMeadow && FoundedVillage && Day>=9);
    }
}
