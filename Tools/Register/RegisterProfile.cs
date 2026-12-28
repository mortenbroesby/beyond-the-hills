#if REGISTER_PROFILE && VALLEY_PROFILE && !UNITY_EDITOR
using System.Collections;
using Unity.Profiling;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        IEnumerator RegisterProfile()
        {
            for(int round=0;round<3;round++)
            for(int trial=0;trial<2;trial++)
            {
                nativeRegister=(round+trial)%2==1;
                registerList=null;
                registerScroll=null;
                peopleSource.Clear();
                rowsMade=rowsBound=0;
                string name=(nativeRegister ? "native" : "paper")+round;
                yield return Restart(-1);
                yield return RegisterWindow(name+".idle",false);
                double start=Now;
                Open(Panel.People);
                yield return null;
                double open=Now-start;
                yield return RegisterWindow(name+".still",false);
                yield return RegisterWindow(name+".scroll",true);
                if(peopleOffset<listLimit-2) throw new System.Exception("Incomplete roster scroll");
                profile=town.Workers.Count-1;
                for(int i=0;i<10;i++) yield return null;
                start=Now;
                Back();
                yield return null;
                double back=Now-start;
                for(int i=0;i<10;i++) yield return null;
                if(panel!=Panel.People || profile>=0 || peopleOffset<listLimit-2)
                    throw new System.Exception("Lost roster position");
                start=Now;
                Back();
                yield return null;
                double close=Now-start;
                Debug.Log($"PROFILE book {name} rows {rowsMade} binds {rowsBound} openUs {System.Math.Round(open*1e6)} backUs {System.Math.Round(back*1e6)} closeUs {System.Math.Round(close*1e6)}");
                yield return Measure(name+".travel",0,true,120);
            }
        }

        IEnumerator RegisterWindow(string name,bool scroll)
        {
            const int n=120;
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
            for(int i=0;i<30;i++) yield return null;
            bool observed=false;
            double previous=Now;
            for(int i=0;i<n;i++)
            {
                if(scroll)
                {
                    float y=listLimit*i/(n-1);
                    if(nativeRegister) registerScroll.scrollOffset=new Vector2(0,y);
                    else peopleOffset=y;
                }
                yield return null;
                double current=Now;
                frames[i]=current-previous;
                previous=current;
                if(gc.Valid)
                {
                    allocations[i]=gc.LastValue;
                    observed|=allocations[i]>0;
                }
            }
            Report(name+".frame",frames,n);
            Report(name+".gc",allocations,observed ? n : 0,1);
        }
    }
}
#endif
