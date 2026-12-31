#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal void CheckStreetWeather(bool still)
        {
            bool wet=town.WeatherToday!=Weather.Clear;
            if(precipitation.enabled!=(wet && !still) || plantSurface.GetFloat("_Breeze")!=(still ? 0 : 1) ||
                plantSurface.GetVector("_Seasons")[(int)town.CurrentSeason]!=1 ||
                solidSurface.GetVector("_SkyArc").z!=(still ? 0 : clock))
                throw new Exception("Street motion or season "+town.Day+" "+still);
            if(wet && !still && weatherSurface.GetFloat("_Snow")!=(town.WeatherToday==Weather.Snow ? 1 : 0))
                throw new Exception("Street precipitation");
        }
    }

    public sealed partial class ValleyGame
    {
        readonly double[][] streetFrames={new double[64],new double[64]};
        double streetStart;
        (int day,int tick) streetTime;

        void StreetClock(int day,int hour,Weather weather)
        {
            town.Day=day;
            town.DayTick=((hour<0 ? town.SunriseHour : hour)-3)*200;
            if(town.WeatherToday!=weather) throw new Exception($"Street day {day} expected {weather}");
        }

        ProofAction CheckStreet(int step)
        {
            if(step==1)
            {
                temporary=true;
                lightOptions=ValleyLight.All;
                var meadow=Town.RiverMeadow(9,Difficulty.Normal,true,false);
                if(!meadow.BuildRoad(0,1,6,0)) throw new Exception("Street road");
                // Keep both species in view through all four seasons without
                // blocking the road, doorstep or shared vegetable patch.
                foreach(var (x,z,kind) in new[]{(3,-3,WoodOrder.Birch),(6,2,WoodOrder.Fir)})
                {
                    int gx=Town.Fine(x),gz=Town.Fine(z);
                    string issue=meadow.SpotIssue(gx,gz,PlotKind.Sapling);
                    if(issue!=null) throw new Exception($"Street tree {kind} {issue}");
                    meadow.Trees.Add(new Plot {GX=gx,GZ=gz,Kind=PlotKind.Sapling,Species=kind,
                        Ripe=true,Growth=1,Cultivated=true,Age=kind.GrowthTicks()});
                }
                StartValley(null,meadow);
                paused=true;
                return ProofAction.Hold;
            }

            // Eight interleaved blocks. Four warm-up frames after each switch.
            // Sample consecutive Update intervals before any screenshot readback.
            int sample=step-2;
            if(sample<160)
            {
                double now=Time.realtimeSinceStartupAsDouble;
                int block=sample/20,n=sample%20,mode=(block+1)/2%2;
                if(n>=4) streetFrames[mode][block/2*16+n-4]=1000*(now-streetStart);
                streetStart=now;
                if(sample==0)
                {
                    StreetClock(4,12,Weather.Rain);
                    world.Focus(6,-1);
                    world.Size=zoom=Screen.width<Screen.height ? 6.6f : 4;
                    Debug.Log($"STREET device {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} target {Application.targetFrameRate}");
                }
                reduced=mode!=0;
                world.Refresh(1f/60,reduced,0);
                return ProofAction.Hold;
            }
            int shot=sample-160;
            if(shot==0)
                for(int i=0;i<2;i++)
                {
                    var ms=streetFrames[i];
                    Array.Sort(ms);
                    if(ms[0]<=0) throw new Exception("Missing frame sample");
                    Debug.Log($"STREET {i} median {(ms[31]+ms[32])/2:F2} p90 {ms[57]:F2} over33 {Array.FindAll(ms,t=>t>1000.0/30).Length}/64");
                }
            if(shot==64) return ProofAction.Finish;
            int scene=shot/8,angle=shot%8*45;
            if(shot==48)
            {
                StartValley(null,Town.ElectricVillage());
                paused=true;
            }
            if(angle==0)
            {
                switch(scene)
                {
                    case 0: StreetClock(5,-1,Weather.Clear); break;
                    case 1: StreetClock(4,12,Weather.Rain); break;
                    case 2: StreetClock(19,12,Weather.Clear); break;
                    case 3: StreetClock(33,12,Weather.Clear); break;
                    case 4: StreetClock(33,20,Weather.Clear); break;
                    case 5: StreetClock(50,12,Weather.Snow); break;
                    default:
                        StreetClock(33,23,Weather.Clear);
                        town.SetBlackout(scene==7);
                        if(town.LampLit(-2,4)!=(scene==6)) throw new Exception("Street lamp");
                        break;
                }
            }
            if(angle==0) streetTime=(town.Day,town.DayTick);
            int home=town.Sites.FindIndex(s=>scene<6 ? s.Kind==Kind.Cottage && s.X==6 :
                s.Kind==Kind.FamilyCottage && s.X==-5);
            world.RotateMap(angle-world.Yaw);
            if(scene<6) world.Focus(6,-1);
            else world.Focus(-4,2);
            world.Size=zoom=(scene<6 ? 4 : 5)*(Screen.width<Screen.height ? 1.65f : 1);
            string name=new[]{"Dawn","Rain","Summer","Autumn","Dusk","Snow","Lit","Blackout"}[scene]+angle;
            for(int i=0;i<2;i++)
            {
                reduced=i==1;
                world.Refresh(0,reduced,0);
                world.UpdateAtmosphere(0,reduced,false);
                world.CheckStreetWeather(reduced);
                if(scene>=6) world.VerifyDistrict();
                else world.VerifyGrove();
                if(home<0 || town.Sites[home].Occupants==0 || !world.CottageDetail(home) ||
                    scene<6 && !town.Road(6,0) || streetTime!=(town.Day,town.DayTick) || world.Yaw!=angle)
                    throw new Exception("Changed street "+name);
                if(!reduced || angle==45)
                    LandscapeView((reduced ? "Still" : "")+name+".jpg",Screen.width,Screen.height);
            }
            return ProofAction.Hold;
        }
    }
}
#endif
