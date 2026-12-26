using System;

namespace Hills
{
    public partial class Town
    {
        public const int PartyGrain=2;
        const int RoadTicks=12*20, UnloadTicks=4*20, ApproachLimit=7;

        // Zero means no letter sent. The final tick is retained after delivery.
        public int InvitationTick, ApproachCells;
        public bool InvitationSent => InvitationTick>0;
        public bool PartyArrived => InvitationTick==1+RoadTicks+UnloadTicks;
        public bool UnloadingCart => InvitationTick>RoadTicks && !PartyArrived;
        public string InvitationStatus => !InvitationSent ? "A letter from Marta" :
            PartyArrived ? "Marta and Erik · Tending camp" :
            UnloadingCart ? "Unloading two sacks of grain" : "Marta and Erik are on their way";

        // The cart parks along the clear back edge of the shelter. Show the last
        // unobstructed stretch of its approach, even at the boundary of the map.
        int ClearApproach(int direction)
        {
            int length=0;
            int z=StopZ-1;
            for(int i=2;i<=ApproachLimit+1;i++)
            {
                int x=StopX+direction*i;
                if(!Inside(x,z) || Occupied(StepArea(x,z))) break;
                length++;
            }
            return length;
        }

        public bool InviteSettlers()
        {
            if(!SoloJourney || SeekingHome || InvitationSent || !AtFire) return false;
            int west=ClearApproach(-1),east=ClearApproach(1);
            ApproachCells=west>=east ? -west : east;
            InvitationTick=1;
            return true;
        }

        void StepInvitation()
        {
            if(!InvitationSent || PartyArrived) return;
            InvitationTick++;
            if(PartyArrived) CampGrain+=PartyGrain;
        }

        public float RemainingApproach => ApproachCells*Math.Max(0,1-(InvitationTick-1+(float)Fraction)/RoadTicks);

        public bool ValidInvitation()
        {
            if(InvitationTick==0) return ApproachCells==0;
            return InvitationTick>0 && InvitationTick<=1+RoadTicks+UnloadTicks && SoloJourney &&
                Sites.Count==1 && !TemporaryFire && ApproachCells>=-ApproachLimit && ApproachCells<=ApproachLimit;
        }
    }
}
