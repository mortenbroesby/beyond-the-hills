namespace Hills
{
    public partial class Town
    {
        public TickChanges Tick(float seconds,float steerX=0,float steerZ=0,bool busy=false)
        {
            var batch=new SimulationClock(Fraction,seconds);
            Fraction=batch.Fraction;
            if(batch.Steps==0) return default;

            var start=new TickStart(this);
            TickChanges changes=default;
            // Keep steering underground for this entire advance, even after an exit.
            float caveX=0,caveZ=0;
            if(Cave.Active)
            {
                caveX=steerX;
                caveZ=steerZ;
                steerX=steerZ=0;
            }
            for(int step=0;step<batch.Steps;step++)
                StepValley(steerX,steerZ,busy,caveX,caveZ,ref changes);
            start.Finish(this,ref changes);
            return changes;
        }

        // The headless harness implements these hooks. Other builds omit the calls.
        partial void ObserveEntry();
        partial void ObserveDispatch(bool finished);

        // One 20 Hz step. Dawn and supper precede deliveries. Workers finish
        // their current action before night rest and the next assignment.
        void StepValley(float steerX,float steerZ,bool busy,float caveX,float caveZ,ref TickChanges changes)
        {
            if(FoundedVillage && GuidingHero && (steerX!=0 || steerZ!=0)) ResumeRuna();
            if(Cave.Active) StepCave(caveX,caveZ);
            // Record visibility before dawn wakes sleepers. Their first visible
            // foot position must clear walls before they count as stationary.
            foreach(var w in Workers) w.SetPreviousFoot(w.FootX,w.FootZ,w.Task!=Work.Sleeping);
            ObserveEntry();
            DailyLife();
            AdvancePickup();
            AdvanceSnowTrade();
            AdvanceSkiff();
            GrowPlots();
            GrowFields();
            GrowBerries();
            PlanConstruction(ref changes);
            if(HasPowerEquipment)
            {
                AllocatePower(true);
                foreach(var mill in Sites)
                    if(mill.Feeder && FeederPowered(mill)) Feed(mill);
            }
            StepWorkers(steerX,steerZ,ref changes);
            if(OpenMeadow) { StepKitchen(); StepRunaCare(); }
            if(SoloJourney) HandWork();
            if(GrindingTicks>1) GrindingTicks--;
            EndShift();
            SpaceWorkers(false);
            ObserveDispatch(false);
            if(!SoloJourney) ScheduleWork();
            ObserveDispatch(true);
            if(FoundedVillage)
            {
                MeetNeighbours();
                IdleHelp(GuidingHero && (busy || steerX!=0 || steerZ!=0));
            }
            else if(SettlersComing) StepInvitation();
        }
    }
}
