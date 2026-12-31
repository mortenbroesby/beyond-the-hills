#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        double openingStart;
        int openingTick,untrainedCast;

        ProofAction CheckTimedOpening(int step)
        {
            hints=false;
            bool solo=scenario is "opening-mill" or "quiet-camp";
            int Now() => (town.Day-1)*Town.DaySeconds*20+town.DayTick;
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"{scenario} {step} {detail} day {town.Day}/{town.DayTick} {panel}");
            }
            void Record(string outcome)
            {
                double elapsed=Time.realtimeSinceStartupAsDouble-openingStart;
                int ticks=Now()-openingTick;
                float normal=ticks/(20*SimulationClock.ClockRate);
                Debug.Log($"MEADOW TRIAL {scenario} {outcome} elapsed={elapsed:F2}s ticks={ticks} normal={normal:F2}s");
                Check(elapsed>0 && elapsed<=1800 && ticks>0 && normal<=1800,"half hour");
            }
            void Switch()
            {
                bool wasPersonal=Personal;
                RefreshScreen();
                Check(roleKey!=null,"missing role tab at site "+site);
                SubmitButton(roleKey);
                RefreshScreen();
                Check(Personal!=wasPersonal,"role switch");
            }
            void MillJournal()
            {
                GuestAction("Journal");
                GuestAction("River lamp");
                GuestAction("Mill story");
            }
            void Cast()
            {
                GuestAction("Actions");
                GuestAction("Tools");
                GuestAction($"Fish once  ·  Skill {town.Workers[town.Player].FishingSkill}/3");
            }
            void DeliverCatch()
            {
                var carrier=town.Workers[town.Player];
                int before=town.Fish, fresh=town.Today.Fresh.Made;
                for(int i=0;i<1800 && carrier.Catch;i++) Advance(.05f);
                Check(!carrier.Catch && town.Fish>before && town.Today.Fresh.Made>fresh,"hall delivery");
            }
            void Resume()
            {
                Check(Save(),"checkpoint");
                StartValley(saved);
            }
            void ResumeMorning()
            {
                Resume();
                Check(town.Day==2 && !town.MoonUp && town.Phase=="Morning","daylight after reload");
                Debug.Log($"MEADOW MORNING {scenario} {town.Hour:00}:{town.Minute:00} sunrise={town.SunriseHour:00}:00");
            }
            void Capture(string name)
            {
                toast="";
                world.Refresh(0,true);
                RefreshScreen();
                Shot(name);
            }
            if(step==1) openingStart=Time.realtimeSinceStartupAsDouble;
            if(step<=2)
            {
                var result=solo ? CheckMeadow(step) : CheckVillageStart(step,true);
                if(step==2) openingTick=Now();
                return result;
            }
            if(solo)
            {
                if(step<=6) return CheckMeadow(step);
                if(scenario=="quiet-camp")
                {
                    if(step==7)
                    {
                        ResumeMorning();
                        Check(!town.SupperPromised && town.SeekingHome && town.Timber==1,"free morning");
                        GuestAction("Actions");
                        GuestAction("Gather");
                        GuestAction("Fish");
                        Advance(20);
                        Check(town.PersonalFish==1 && !town.InvitationSent,"another catch");
                        GuestAction("Pack");
                        Capture("Morning");
                    }
                    else Record("solo fishing");
                    return ProofAction.Hold;
                }
                if(step<=14) return CheckMeadow(step);
                if(step==15)
                {
                    for(int i=0;i<800 && !town.HallReady;i++) Advance(.05f);
                    Check(town.HallReady && town.SupperShared && town.GuidingHero && town.CanArrangePack,"home "+town.Workers[town.Player].Status);
                    GuestAction("Actions");
                    GuestAction("Tools");
                    GuestAction("Village life");
                    GuestAction("My supper");
                    Capture("Home");
                }
                // Keep the mill journey, without its separate camera and full-pack stress cases.
                if(step is >=16 and <=21) return CheckMillStory(step+2);
                if(step==22)
                {
                    StartValley(saved);
                    for(int i=0;i<Town.BatchTicks && !town.FlourReady;i++) Advance(.05f);
                    Check(town.FlourReady,"flour");
                    Capture("Ready");
                }
                if(step==23)
                {
                    if(town.HelpingVillage) GuestAction("Take over");
                    MillJournal();
                    if(!town.AtMill)
                    {
                        GuestAction("Walk to the mill");
                        ArriveAtRumour();
                        MillJournal();
                    }
                    Check(town.AtMill && town.FlourReady,"collect after automatic work");
                    Capture("Collect");
                }
                if(step is 24 or 25) return CheckMillStory(step+13);
                if(step==26)
                {
                    Check(town.Mill==MillStage.Partner && town.CanPlanMillRounds && town.Available(Good.Flour)==2,"partner");
                    Record("Nils and two flour");
                    MillJournal();
                    Capture("Partner");
                }
                return ProofAction.Hold;
            }

            if(step==3) return CheckVillageStart(step,true);
            if(step==4)
            {
                GuestAction("Plan woodcutter");
                Check(target.HasValue && blueprint==Kind.Woodcutter,"yard plan");
                GuestAction("Build here");
                Check(town.Sites[^1].Kind==Kind.Woodcutter && !town.Sites[^1].Complete,"order");
                Capture("Order");
                return ProofAction.Hold;
            }
            Site Yard() => town.Sites.Find(s=>s.Kind==Kind.Woodcutter);
            if(scenario=="quiet-yard")
            {
                if(step==5)
                {
                    Advance(Town.DaySeconds-town.DayTick*.05f);
                    // The calendar rolls over at 03:00, before the spring sunrise.
                    Advance((town.SunriseHour-town.Hour)*(Town.DaySeconds/24));
                    ResumeMorning();
                    Check(town.Hour==town.SunriseHour && town.Minute==0,"sunrise");
                    Check(Yard().Complete && Yard().Logs>0 && town.LastSupper==town.LastDiners,"working yard");
                    Capture("Dawn");
                }
                if(step==6)
                {
                    if(town.NewLetter(Letter.Signe)) GuestAction("Later");
                    Switch();
                    Check(Personal && !town.SupperPromised && town.NetDay==0,"free morning");
                    if(town.HelpingVillage) GuestAction("Take over");
                    Cast();
                    Check(toast=="Finish delivery first" && town.Workers[town.Player].Catch,"keep morning catch");
                    Shot("InTransit");
                    return ProofAction.Hold;
                }
                if(step==7)
                {
                    DeliverCatch();
                    Cast();
                }
            }
            else
            {
                if(step==5)
                {
                    Back(); // Close the selected construction site to reveal the role tab.
                    Switch();
                    FollowRumourCard(Secret.Netters);
                    GuestAction(town.Known(CurrentClue.X,CurrentClue.Z) ? "Walk there" : "Follow the rumour");
                    ArriveAtRumour();
                    Check(town.AtSecret(Secret.Netters) && town.NetDay==0,"arrival");
                    Cast();
                    var beginner=town.Workers[town.Player];
                    untrainedCast=beginner.Timer;
                    Check(beginner.Task==Work.Fishing && beginner.FishingSkill==0 && untrainedCast==160,"first cast");
                    GuestAction("Stop");
                    GuestAction("Meet the Netters");
                    Capture("Lesson");
                }
                if(step==6)
                {
                    GuestAction("Learn the knot");
                    Resume();
                    Check(town.NetGift==NetOffer.Knot,"lesson");
                    Cast();
                    var trained=town.Workers[town.Player];
                    Check(trained.FishingSkill==0 && trained.Timer==untrainedCast-20,"same skill");
                    Debug.Log($"MEADOW KNOT {untrainedCast} to {trained.Timer}");
                }
            }
            int castStep=scenario=="quiet-yard" ? 7 : 6;
            var runa=town.Workers[town.Player];
            if(step==castStep)
            {
                int ticks=(scenario=="quiet-yard" ? 160 : 140)-20*runa.FishingSkill;
                Check(runa.Task==Work.Fishing && runa.Timer==ticks,"cast "+runa.Status+" "+runa.Timer);
                Debug.Log($"MEADOW CAST {ticks} ticks at skill {runa.FishingSkill}");
                for(int i=0;i<500 && town.ReelTicks<5;i++) Advance(.05f);
                Check(town.ReelTicks>=5,"bank");
                world.Focus(runa.X,runa.Z);
                Capture("Cast");
            }
            if(step==castStep+1)
            {
                for(int i=0;i<240 && !runa.Catch;i++) Advance(.05f);
                Check(runa.Catch,"catch");
                Capture("Caught");
            }
            if(step==castStep+2)
            {
                DeliverCatch();
                Switch();
                world.Focus(Yard().X,Yard().Z);
                SelectSite(town.Sites.IndexOf(Yard()),true);
                Capture("Delivery");
            }
            if(step==castStep+3 && scenario=="quiet-yard") Record("yard and fish");
            if(step==castStep+3 && scenario=="opening-knot")
            {
                Check(Yard().Complete && Yard().Logs>0,"logs during outing "+Yard().Status);
                Resume();
                Check(town.Fish>0 && town.NetGift==NetOffer.Knot && Yard().Logs>0,"return");
                Record($"Reedbank, {town.Fish} fish and {Yard().Logs} logs");
                SelectSite(0,true);
                PressOrder(MapCommand.Daily);
                Capture("Return");
            }
            return ProofAction.Hold;
        }
    }
}
#endif
