#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckSauna(int step)
        {
            if(step==1)
            {
                chosenValley=Valley.Meadow;
                difficulty=Difficulty.Easy;
                StartValley(null,Town.NewVillage(9,difficulty));
                town.AcknowledgeMail();
                // Leave the founding timber reserve untouched by the first leisure project.
                town.SetStock(Good.Plank,8);
                town.SetStock(Good.Stone,4);
                town.KnowledgeTicks=40*Town.TicksPerPoint;
                town.SetFreeTime(false,0);
                nature=true;
                reduced=false;
                toast="";
                Open(Panel.Construct);
                PressPower("Village");
                int plan=Array.IndexOf(DisplayedProjects,(Kind?)Kind.Sauna)+2;
                buildOffset=PlanOffset(plan);
                TapPlan(plan);
                Shot("Unlock");
                return ProofAction.Hold;
            }
            if(step==2)
            {
                int plan=expandedPlan;
                TapPlan(plan,true);
                if(!town.Unlocked(Kind.Sauna) || town.Unlocked(Kind.Tavern) || town.KnowledgePoints!=0)
                    throw new Exception("Sauna plan must unlock independently");
                ChoosePlan(plan);
                if(tool!=Tool.Place || blueprint!=Kind.Sauna || !target.HasValue || town.Sites.Count!=1)
                    throw new Exception("Expected a movable bank suggestion");
                Shot("Shore");
                return ProofAction.Hold;
            }
            if(step==3)
            {
                ConfirmTool();
                if(town.Sites.Count!=2 || town.Sites[1].Kind!=Kind.Sauna) throw new Exception("Sauna order");
                Map();
                Deselect();
                var build=town.Sites[1];
                for(int i=0;i<1200 && !build.Complete;i++) town.Tick(.05f);
                if(!build.Complete) throw new Exception("Sauna construction: "+build.Status);
                town.DayTick=2400;
                town.Tick(19.95f);
                world.Refresh(0);
                if(!Save()) throw new Exception("Sauna save");
                StartValley(saved);
            }
            if(step==24) return ProofAction.Finish;
            // Each quiet case starts from the same checkpoint just before social time.
            if(step>=16 && step<=22) StartValley(saved);
            var sauna=town.Sites[1];
            int Guests()=>town.Workers.FindAll(w=>town.SaunaSeat(w,sauna)>=0).Count;
            world.Focus(sauna.X,sauna.Z);
            world.SetWorkSounds(true);
            if(step==4 || step>=16 && step<=21)
            {
                if(step==16) world.SetWorkSounds(false);
                if(step==17) world.Focus(-24,-24);
                bool quiet=step>=16 && step<=20;
                float seconds=step switch { 18=>0f,19=>1f,_=>.05f };
                town.Tick(.05f);
                world.Refresh(seconds,step==20,seconds);
                if(Guests()!=0 || !town.Workers.Exists(w=>w.Task==Work.Recreation) || world.SaunaSounds!=0)
                    throw new Exception("Sauna approach");
                bool single=false;
                for(int i=0;i<199 && Guests()<2;i++)
                {
                    town.Tick(.05f);
                    // Stagger the second pair by one walking tick to isolate the first seat.
                    if(step==21 && i==0) town.Workers.Find(w=>w.Task==Work.Recreation).Steps++;
                    single|=Guests()==1;
                    world.Refresh(.05f,step==20,seconds);
                    if(world.SaunaSounds!=(quiet || Guests()==0 ? 0 : 1))
                        throw new Exception($"Sauna arrival {step}, guests {Guests()}, sounds {world.SaunaSounds}");
                }
                if(Guests()!=2) throw new Exception("Waiting for two sauna visitors: "+Guests());
                world.SetWorkSounds(true);
                if(step==21 && (!single || !Save())) throw new Exception("Occupied sauna save");
            }
            if(step==23)
            {
                for(int i=0;i<440 && Guests()>0;i++) town.Tick(.05f);
                if(Guests()!=0 || sauna.Suspended || town.Workers.Exists(w=>w.Task==Work.Recreation))
                    throw new Exception("Sauna visit did not end");
            }
            if(step==13) SelectSite(1,true);
            if(step==14) { Map(); Deselect(); reduced=true; }
            if(step==15) { reduced=false; town.Suspend(1); town.Tick(.05f); }
            float yaw=90*sauna.Facing+(step>=4 && step<12 ? 45*(step-4) : 0);
            world.RotateMap(yaw-world.Yaw);
            world.Focus(sauna.X,sauna.Z);
            world.Size=zoom=step==12 ? (narrow ? 9f : 7.4f) : narrow ? 6.3f : 3.15f;
            world.Refresh(.12f,reduced);
            world.View.transform.position+=Vector3.up*.68f;
            world.UpdateAtmosphere(0,reduced,nature);
            world.CheckSauna(1,step is 3 or 15 or 23 ? 0 : 2,reduced);
            if(world.SaunaSounds!=(step is >=4 and <=15 or 21 ? 1 : 0))
                throw new Exception("Repeated sauna steam "+step);
            if(step>=16 && step<=21) return ProofAction.Hold;
            toast="";
            Shot(step switch {
                3=>"Ready",12=>"District",13=>"Guests",14=>"Reduced",15=>"Closed",
                22=>"Restored",23=>"Departed",
                _=>"Barrel"+(step-4)*45
            });
            return ProofAction.Hold;
        }
    }
}
#endif
