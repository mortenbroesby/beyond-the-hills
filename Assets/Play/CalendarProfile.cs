#if VALLEY_PROFILE && !UNITY_EDITOR
using System;
using System.Collections;
using UnityEngine;
using static Hills.CalendarTrial;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        IEnumerator CalendarProfile(string phase)
        {
            ValleySave.Prefix="calendar-trial.";
            int index=phase=="calendar" ? -1 : Array.IndexOf(Routes,phase);
            Require(index>=0 || phase=="calendar","route "+phase);
            ValleySave resume=null;
            if(index>=0)
            {
                resume=ValleySave.Load();
                Require(resume!=null && resume.Sequence==1,"cold restart "+phase);
                var baseline=Begin(phase);
                FirstHalf(phase,baseline);
                var initial=Record(phase,resume.Town);
                Require(initial==Record(phase,baseline),"resume "+phase);
                Debug.Log("CALENDAR resume "+initial);
                yield return null;
                Finish(phase,baseline);
                StartValley(resume);
                Finish(phase,town);
                string result=Record(phase,town);
                Require(result==Record(phase,baseline),"continued "+phase);
                Debug.Log("CALENDAR continued "+result);

                // Replace the newer slot only, then both. Keep valid encodings.
                var latest=new ValleySave { Town=town, Size=9 }.Write();
                Require(latest!=null && latest.Sequence==2,"second slot");
                string prefix=ValleySave.Prefix;
                int active=PlayerPrefs.GetInt(prefix+"head");
                CheckpointTrial.Foreign(prefix+active,latest);
                var fallback=ValleySave.Load();
                Require(fallback!=null && fallback.Sequence==1 && Record(phase,fallback.Town)==initial,"fallback");
                CheckpointTrial.Foreign(prefix+(1-active),fallback);
                Require(ValleySave.Load()==null,"foreign build");
                Debug.Log("CALENDAR fallback 1 foreign rejected "+phase);
            }

            CheckpointTrial.Clear();
            if(++index<Routes.Length)
            {
                string next=Routes[index];
                var start=Begin(next);
                FirstHalf(next,start);
                var stored=new ValleySave { Town=start, X=start.HomeX, Z=start.HomeZ, Size=9 }.Write();
                Require(stored!=null && stored.Sequence==1 && Record(next,stored.Town)==Record(next,start),"publish "+next);
                Debug.Log("CALENDAR stored "+Record(next,start));
            }
            if(resume!=null)
            {
                Village();
                world.Focus(town.HomeX,town.HomeZ);
                world.Refresh(.3f,true);
                if(phase=="winter") Map();
                else
                {
                    Open(Panel.Families);
                    ReadHouseholds();
                    Require(householdMembers.Count>=town.Adults,"household list");
                    generationIndex=1;
                    page=phase=="week" ? 2 : 1;
                }
                RefreshScreen();
                yield return null;
                yield return null;
#if UNITY_STANDALONE_OSX
                string folder=Environment.GetEnvironmentVariable("VALLEY_CALENDAR_SHOTS");
                if(!string.IsNullOrEmpty(folder))
                    ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder,phase+".png"));
#endif
                yield return null;
                yield return null;
            }
            Debug.Log($"CALENDAR PASS {phase} {Screen.width}x{Screen.height} {Application.buildGUID}");
        }
    }
}
#endif
