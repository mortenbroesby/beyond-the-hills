namespace Hills
{
    public partial class Town
    {
        public const int IdleDelay=8*20;
        public int IdleTicks;
        public bool HelpingVillage;
        public bool DelegateGrowth;

        public void ResumeRuna()
        {
            IdleTicks=0;
            if(!HelpingVillage) return;
            HelpingVillage=false;
            var w=Workers[Player];
            if(w.Task!=Work.Fishing || w.Catch) return;
            w.Timer=0;
            w.Steps=w.Cursor=0;
            w.Path.Clear();
            if(GuidingHero) BeginManual(w);
            else w.StandBy();
        }

        public bool ValidHelp() => IdleTicks>=0 && IdleTicks<IdleDelay &&
            (FoundedVillage || IdleTicks==0 && !HelpingVillage) &&
            (!HelpingVillage || IdleTicks==0 && Workers[Player].Task==Work.Fishing &&
                Workers[Player].SiteIndex==-1 && !HasTarget && !Independent && Depth==0 && !Cave.Active);

        void IdleHelp(bool occupied)
        {
            if(HelpingVillage) return;
            var w=Workers[Player];
            if(occupied || !HallReady || DayTick>=NightTick || !w.Adventurer || w.Steps!=0 ||
                w.Task!=(GuidingHero ? Work.Manual : Work.Standby) || HasTarget || Independent ||
                Health<70 || CareTicks>0 || Care==CareAction.Home || KitchenTicks>0 ||
                Cave.Active || Depth>0 || Contract==ContractState.Carrying || w.Catch ||
                Fish+SmokedFish+Berries>=2*Villagers)
            { IdleTicks=0; return; }
            if(++IdleTicks<IdleDelay) return;
            IdleTicks=0;
            int x=Parent(Fine(w.X)),z=Parent(Fine(w.Z));
            if(!Shore(x,z,14,out int sx,out int sz) || TravelTime(x,z,sx,sz)<0 ||
                TravelTime(sx,sz,HomeX,HomeZ)<0) return;
            StartCast(w,-1,sx,sz);
            HelpingVillage=true;
        }

        // Use the ordinary cost, terrain checks and visitor admission rules.
        bool GrowCommunity()
        {
            if(!DelegateGrowth || !FoundedVillage || !HallReady) return false;
            if(SquareOpen)
            {
                if(VisitorWaiting && Villagers<BedGoal) WelcomeVisitor(false);
                return false;
            }
            if(Beds<2 || SparePlanks<1 || Sites.Exists(s=>!s.Complete || s.Suspended)) return false;
            var square=new ConstructionPlanner(LayoutSeed,PlanningRound,Supply)
                .FindYard(Kind.Hall,Parcel+1,Sites,(_,x,z)=>CanBuildSquare(x,z));
            if(!square.HasValue || !BuildSquare(square.Value.X,square.Value.Z)) return false;
            SetBedGoal(12);
            return true;
        }
    }
}
