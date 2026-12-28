using System;

namespace Hills
{
    public partial class Town
    {
        public int BuildX, BuildZ, StopTicks;
        public bool BuildingHome;
        public bool BuildingStop => StopTicks>0;
        int WorkDuration => DiggingHill ? DigTicks : BuildingHome ? 100 : 50;
        public float StopProgress => BuildingStop ? 1f-StopTicks/(float)WorkDuration : 0;
        public int Timber => SoloJourney ? Workers[Player].Count(Good.Log) : 0;

        public bool LightFire(int x,int z) => BeginStop(x,z,false);
        public bool PitchCamp(int x,int z) => BeginStop(x,z,true);

        public bool AddTent()
        {
            if(!TemporaryFire || !AtFire || BuildingStop || Timber==0) return false;
            BuildX=FireX;
            BuildZ=FireZ;
            BuildingHome=true;
            StopTicks=WorkDuration;
            return true;
        }

        bool BeginStop(int x,int z,bool home)
        {
            if(BuildingStop || CampIssue(x,z)!="" || Timber==0) return false;
            BuildX=x;
            BuildZ=z;
            BuildingHome=home;
            StopTicks=WorkDuration;
            return true;
        }

        public void CancelBuilding()
        {
            if(DiggingHill && StopTicks<=DigTicks*3/5 && !SoloCabin) CutBank(false);
            BuildX=BuildZ=StopTicks=0;
            BuildingHome=DiggingHill=false;
        }

        bool ValidFoundingWork() => DiggingHill ?
            BuildingStop && BuildingHome && BuildX==HillX && BuildZ==HillZ && StopTicks<=DigTicks && HillIssue()=="" :
            BuildingStop
            ? StopTicks<=WorkDuration && Timber>0 && (TemporaryFire ?
                BuildingHome && AtFire && BuildX==FireX && BuildZ==FireZ : CampIssue(BuildX,BuildZ)=="")
            : StopTicks==0 && !BuildingHome && BuildX==0 && BuildZ==0;

        void HandWork()
        {
            if((Tool is PlotKind.Fell or PlotKind.Break) && !HasTarget)
            {
                Tool=PlotKind.Walk;
                PackHarvest=false;
            }
            if(!BuildingStop) return;
            if(!CanArrangePack) { CancelBuilding(); return; }
            if(Mode==Difficulty.Easy && SlowWork && DayTick%2!=0) return;
            if(DiggingHill && StopTicks==DigTicks*3/5+1) CutBank(true);
            if(--StopTicks>0) return;
            if(DiggingHill) FinishExcavation();
            else if(Timber>0 && (BuildingHome ? FinishCamp(BuildX,BuildZ) : FinishFire(BuildX,BuildZ)))
                Workers[Player].Spend(Good.Log,1);
            CancelBuilding();
        }

        Plot NearbyFir(int x,int z)
        {
            Plot best=null;
            int distance=int.MaxValue;
            foreach(var tree in Trees)
            {
                int tx=Parent(tree.GX),tz=Parent(tree.GZ);
                if(!tree.Ripe || !Known(tx,tz) || SpotIssue(tree.GX,tree.GZ,PlotKind.Fell)!=null) continue;
                int d=(tx-x)*(tx-x)+(tz-z)*(tz-z);
                if(d<distance) { best=tree; distance=d; }
            }
            return best;
        }

        public string ChopNearestFir()
        {
            if(!OnFoot) return "Finish your current task first";
            var w=Workers[Player];
            var tree=NearbyFir(Parent(Fine(w.X)),Parent(Fine(w.Z)));
            return tree==null ? "No mature fir in sight. Young firs need time." :
                Tend(tree.GX,tree.GZ,PlotKind.Fell,true);
        }

        public string SiteNotes(int x,int z)
        {
            var fir=NearbyFir(x,z);
            bool timber=fir!=null && Math.Abs(Parent(fir.GX)-x)+Math.Abs(Parent(fir.GZ)-z)<=10;
            bool water=Math.Abs(x-RiverX(z))-HalfWidth(z)<=8;
            int room=0;
            foreach(int offset in new[]{-4,4})
                if(Known(x+offset,z) && LevelYard(x+offset,z) && !Occupied(Yard(x+offset,z))) room++;
            return (water ? "Near water" : "Far from water")+" · "+(timber ? "Firs nearby" : "Long timber walk")+
                (room>0 ? " · Open land" : " · Tight fit");
        }

        public bool SupperPromised, SupperShared;
        bool ValidFavour() => !SupperShared || SupperPromised;

        public bool GrillHallFish()
        {
            if(!FoundedVillage || !GuidingHero || !HallReady || !AtHall || Fish<1) return false;
            Fish--;
            Today.Fresh.Used++;
            GrilledFish++;
            return true;
        }

        public bool AcceptFavour()
        {
            if(!OpenMeadow || !GuidingHero || !AtPost || SupperPromised || BuildingStop) return false;
            SupperPromised=true;
            return true;
        }

        public bool ShareSupper()
        {
            if(!OpenMeadow || !GuidingHero || !AtPost || !SupperPromised || SupperShared || GrilledFish<1 || BuildingStop) return false;
            GrilledFish--;
            SupperShared=true;
            return true;
        }
    }
}
