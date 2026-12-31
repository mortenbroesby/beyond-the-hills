using System;

namespace Hills
{
    public partial class Town
    {
        public const int PartyGrain=2, PartyPlanks=5, PartyStone=3, PartyLoaves=2;
        public bool FoundedVillage => !SoloJourney && PartyArrived;
        public bool SettlersComing => SoloJourney && InvitationSent;

        // A settled meadow has a history. Runa's own invitation still brings just the cart party.
        public static Town InhabitedVillage(int seed,Difficulty mode,bool appointMayor=false)
        {
            var t=NewVillage(seed,mode);
            t.OldWorks=Restoration.All;
            // Keep the first timber within walking distance along the western edge.
            t.Trees.Clear();
            t.Trees.Add(Fir(-9,-1,true));
            t.Trees.Add(Fir(-10,1,true));
            t.Trees.Add(Fir(-9,3,true));
            t.FinishedSite(Kind.Cottage,6,-1);
            t.FinishedSite(Kind.FamilyCottage,-6,-6);
            if(!t.Place(Kind.Cottage,0,-6)) throw new InvalidOperationException("No room for the cottage frame");
            var frame=t.Sites[t.Sites.Count-1];
            frame.Planks=new BuildingCost(frame.Kind).Planks;
            frame.Progress=.4f;
            frame.Status="Timber frame";
            t.SetStock(Good.Plank,PartyPlanks+1);
            if(!t.BuildSquare(0,3) || !t.BuildBonfire(-5,5) || !t.SetBedGoal(32)) throw new InvalidOperationException("Village square needs an open yard");
            while(t.Villagers<t.Beds) t.JoinVillage(t.NextNeighbour(),settled:true);
            t.SpaceWorkers(true);
            t.SetStock(Good.Bread,t.Villagers*2);
            // A small kitchen garden south of the turf cottage, ready to harvest by hand.
            for(int gx=6;gx<12;gx++)
            for(int gz=6;gz<9;gz++)
            {
                if(t.SpotIssue(gx,gz,PlotKind.Hoe)!=null) continue;
                var crop=gz==6 ? Crop.Turnip : gz==7 ? Crop.Carrot : Crop.Potato;
                int duration=crop.Seconds()*20;
                int age=duration*(9-gz)/3;
                t.Plots.Add(new Plot { GX=gx,GZ=gz,Kind=PlotKind.Plant,Crop=crop,Communal=true,
                    Age=age,Growth=age/(float)duration,Ripe=age==duration });
            }
            t.OpenDay();
            if(appointMayor) t.Appoint(0);
            return t;
        }

        public static Town NewVillage(int seed,Difficulty mode,bool appointMayor=false)
        {
            var t=NewJourney(seed,mode);
            t.RegisterSite(new Site {Kind=Kind.Hall,Complete=true,Progress=1,Status="Headquarters"});
            t.Sites[0].Furnish();
            t.UnpackStop();
            t.InvitationTick=1+RoadTicks+UnloadTicks;
            t.ReceiveSettlers();
            t.ReleaseControl();
            if(appointMayor) t.Appoint(0);
            return t;
        }

        public string HallIssue(int x,int z,int facing)
        {
            if(!SoloJourney || InvitationSent || BuildingStop || !CanArrangePack || (uint)facing>3)
                return "Stop walking to choose a site";
            if(!SoloCabin && Sites.Count>0 && Workers[Player].Room(Good.Log)==0) return "Make room for the shelter log";
            if(!YardInBounds(x,z,Kind.Hall,facing) || !Known(x,z)) return "Choose explored ground";
            if(NearBridge(x,z,Kind.Hall,facing)) return BridgeWarning;
            if(!LevelYard(x,z,Kind.Hall,facing) || RiverStrip(x,z)) return "Choose level land away from water";
            var runa=Workers[Player];
            if(!ClearYard(x,z,facing,Cell(Parent(Fine(runa.X)),Parent(Fine(runa.Z))),out bool blocked,Kind.Hall,replaceStop:!SoloCabin))
                return blocked ? "Leave a path to the entrance" : "Choose clear ground away from Runa";
            return "";
        }

        public bool OrderVillage(int x,int z,int facing)
        {
            if(HallIssue(x,z,facing)!="") return false;
            if(!SoloCabin && Sites.Count>0 && !Workers[Player].Add(Good.Log)) return false;
            if(!HasStop) UnpackStop();
            TemporaryFire=false;
            FireX=FireZ=0;
            if(SoloCabin)
            {
                var home=Sites[0];
                Sites.Clear();
                RegisterSite(new Site {Kind=Kind.Hall});
                RegisterSite(home);
            }
            else if(Sites.Count==0) RegisterSite(new Site {Kind=Kind.Hall});
            var hall=Sites[0];
            hall.X=x;
            hall.Z=z;
            hall.Facing=facing;
            hall.Suspended=true;
            hall.Status="Waiting for the cart";
            MapRevision++;
            int west=ClearApproach(-1),east=ClearApproach(1);
            ApproachCells=west>=east ? -west : east;
            InvitationTick=1;
            return true;
        }

        void ReceiveSettlers()
        {
            SoloJourney=false;
            Supply.Deposit(Good.Plank,PartyPlanks-(HallReady ? 1 : 0));
            if(!HallReady) FoundHall();
            CampGrain+=PartyGrain;
            Supply.Deposit(Good.Stone,PartyStone);
            Supply.Deposit(Good.Bread,PartyLoaves);
            Supply.Deposit(Good.Grain,CampGrain);
            Today.Transfer(Good.Grain,CampGrain);
            CampGrain=0;
            Fish+=PersonalFish;
            Today.Fresh.Personal+=PersonalFish;
            PersonalFish=0;

            roster=null;
            JoinVillage(0);
            JoinVillage(2);
            SpaceWorkers(true);
            MapRevision++;
        }

        const int RoadTicks=3*20, UnloadTicks=20, ApproachLimit=7;

        // Zero means no letter sent. The final tick is retained after delivery.
        public int InvitationTick, ApproachCells;
        public bool InvitationSent => InvitationTick>0;
        public bool PartyArrived => InvitationTick==1+RoadTicks+UnloadTicks;
        public bool UnloadingCart => InvitationTick>RoadTicks && !PartyArrived;
        public float ArrivalProgress => (InvitationTick-1f)/(RoadTicks+UnloadTicks);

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

        void StepInvitation()
        {
            if(!InvitationSent || PartyArrived) return;
            InvitationTick++;
            if(PartyArrived) ReceiveSettlers();
        }

        public float RemainingApproach
        {
            get
            {
                // Coast at a steady walk, then brake uniformly through the final quarter.
                // Integrate speed so wheels and escort feet share the same stopping point.
                const float brake=.25f;
                float left=Math.Max(0,1-(InvitationTick-1+(float)Fraction)/RoadTicks);
                float distance=left<brake ? left*left/(2*brake) : left-brake/2;
                return ApproachCells*distance/(1-brake/2);
            }
        }

        public bool ValidInvitation()
        {
            if(InvitationTick==0) return ApproachCells==0;
            return InvitationTick>0 && InvitationTick<=1+RoadTicks+UnloadTicks &&
                (SoloJourney ? !PartyArrived && (Sites.Count==1 || Sites.Count==2 && Sites[1].PersonalHome) : PartyArrived && Sites.Count>0) && !TemporaryFire && ApproachCells>=-ApproachLimit && ApproachCells<=ApproachLimit;
        }
    }
}
