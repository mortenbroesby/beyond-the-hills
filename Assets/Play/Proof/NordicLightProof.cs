#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        public void CheckVillageLight()
        {
            // The test cottage faces +Z. Sample the apron one tile past the door
            // and an equally distant point across the lane.
            Color At(float x,float z) => lightMap.GetPixelBilinear(
                .5f+(x-fieldCentre.x)*Density/FieldSize,.5f+(z-fieldCentre.y)*Density/FieldSize);
            if(At(-4,2).g<=At(-3,1).g) throw new Exception("Light should follow the cottage gate");
            if(At(-4,.5f).r<.4f) throw new Exception("Missing shade at the front sill");
            if(solidSurface.GetVector("_Sun").y<=1) throw new Exception("Short sunset shadow");
        }
    }

    public sealed partial class ValleyGame
    {
        ProofAction CheckNordic(int step)
        {
            void Press(string title)
            {
                SubmitButton(dialogRoot.Q<Button>(title) ?? throw new Exception("Missing "+title));
                RefreshScreen();
            }
            void Capture(string title,ValleyLight mask=ValleyLight.All)
            {
                world.Lighting=mask;
                world.Refresh(0,reduced);
                toast="";
                Shot(title);
            }
            switch(step)
            {
                case 1:
                    var all=ValleyLight.Depth|ValleyLight.Sun|ValleyLight.Lamps|ValleyLight.Finish;
                    string key="proof-light-"+Guid.NewGuid();
                    try
                    {
                        if(ReadLighting(key)!=all || ValleyLight.All!=all) throw new Exception("Lighting defaults");
                        PlayerPrefs.SetInt(key,0);
                        if(ReadLighting(key)!=ValleyLight.Original) throw new Exception("Respect Original");
                        PlayerPrefs.SetInt(key,(int)ValleyLight.Lamps|4|16);
                        if(ReadLighting(key)!=ValleyLight.Lamps) throw new Exception("Saved subset");
                    }
                    finally { PlayerPrefs.DeleteKey(key); }
                    lightOptions=all;
                    difficulty=Difficulty.Easy;
                    chosenValley=Valley.Meadow;
                    BeginVillageProof();
                    town.RegisterSite(new Site {Kind=Kind.Cottage,Complete=true,X=-4,Z=0});
                    town.RegisterSite(new Site {Kind=Kind.Woodcutter,Complete=true,X=0,Z=-4});
                    Settings();
                    break;
                case 2: Shot("Settings"); break;
                case 3: Press("Lighting"); break;
                case 4:
                    string before=JsonUtility.ToJson(town);
                    if(world.Lighting!=ValleyLight.All || dialogRoot.Q<Button>("Mist and sunbeams")!=null ||
                        dialogRoot.Q<Button>("Weather details")!=null) throw new Exception("Lighting choices");
                    Press("Ambient shadows");
                    if(world.Lighting!=(ValleyLight.All ^ ValleyLight.Depth)) throw new Exception("Light mix");
                    Press("Original");
                    if(world.Lighting!=ValleyLight.Original) throw new Exception("Original");
                    Press("All effects");
                    if(world.Lighting!=ValleyLight.All || before!=JsonUtility.ToJson(town)) throw new Exception("Changed village");
                    break;
                case 5: Shot("Lighting"); break;
                case 6:
                    Press("Resume valley");
                    if(panel!=Panel.Map) throw new Exception("Return from lighting");
                    FrameWorkshop(-1,-1,5);
                    break;
                case >=7 and <=14:
                    int k=(step-7)/2;
                    town.DayTick=(k switch { 0=>town.SunriseHour-3, 1=>9, 2=>town.SunsetHour-4, _=>20 })*200;
                    Capture((step%2==1?"Before":"After")+new[]{"Dawn","Noon","Sunset","Night"}[k],
                        step%2==1 ? ValleyLight.Original : ValleyLight.All);
                    break;
                case >=15 and <=18:
                    town.DayTick=1700;
                    var pass=new[]{ValleyLight.Depth,ValleyLight.Sun,ValleyLight.Lamps,ValleyLight.Finish}[step-15];
                    Capture(pass.ToString(),pass);
                    break;
                case 19:
                    town.DayTick=(town.SunsetHour-4)*200;
                    world.RotateMap(37);
                    Capture("ObliqueSunset");
                    world.CheckVillageLight();
                    break;
                case 20:
                    world.RotateMap(-37);
                    break;
                case 21:
                    town.Day=2;
                    if(town.WeatherToday!=Weather.Rain) throw new Exception("Expected rain");
                    Capture("Rain");
                    break;
                case 22:
                    town.Day=3;
                    town.DayTick=600;
                    Capture("AfterRain");
                    break;
                case 23:
                    town.Day=43;
                    while(town.WeatherToday!=Weather.Snow) town.Day++;
                    town.DayTick=1850;
                    Capture("Snow");
                    break;
                case 24:
                    reduced=true;
                    Capture("Reduced");
                    world.CheckPrecipitation(false);
                    break;
                case 25:
                    reduced=false;
                    town.Day=45;
                    while(town.Day%3!=0 || town.WeatherToday!=Weather.Clear) town.Day++;
                    town.DayTick=4100;
                    Capture("Aurora");
                    break;
                case 26:
                    StartValley(null,Town.ElectricVillage());
                    Advance((Town.NightTick-town.DayTick)/20f+6);
                    FrameWorkshop(-6,0,6);
                    if(town.LightsOn==0) throw new Exception("Missing light");
                    Capture("Lit");
                    break;
                case 27: case 28:
                    town.SetBlackout(step==27);
                    if((town.LightsOn==0)!=(step==27)) throw new Exception("Power state");
                    Capture(step==27 ? "Dark" : "Restored");
                    world.VerifyDistrict();
                    break;
                case 29:
                    FrameWorkshop(-10,-6,16);
                    Capture("Wide");
                    break;
                case 30: case 31: case 32:
                    world.Turn(1);
                    Capture("Bearing"+world.Bearing);
                    break;
                case 33:
                    StartValley(null,Town.NewJourney(9));
                    WalkIntoCave();
                    world.CaveFrame(town.Cave,.04f,false);
                    Shot("CaveEntry");
                    break;
                case 34:
                    world.CaveFrame(town.Cave,1,false);
                    Shot("CaveSettled");
                    break;
                case 35:
                    EndExpedition();
                    Capture("Emerging");
                    break;
                case 36:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true));
                    town.Day=2;
                    town.DayTick=1800;
                    world.Size=zoom=24;
                    world.Focus(11,-10);
                    Capture("RainBoundary");
                    world.CheckRainCoverage();
                    break;
                case 37:
                    town.Day=18;
                    town.DayTick=4200;
                    FrameWorkshop(0,0,4);
                    Capture("SummerNight");
                    break;
                case 38:
                    town.Day=33;
                    town.DayTick=1700;
                    Capture("Autumn");
                    break;
                case 39: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        // Interleaved offscreen camera timings. A one-pixel read fences each render,
        // so these costs include readback, not UI, simulation or display pacing.
        ProofAction CheckLightCost(int step)
        {
            if(step==1)
            {
                lightOptions=ValleyLight.Original;
                StartValley(null,Town.ElectricVillage());
                Advance((Town.NightTick-town.DayTick)/20f+6);
                FrameWorkshop(-6,0,9);
            }
            if(step!=4) return ProofAction.Hold;
            var view=world.View;
            var previous=view.targetTexture;
            var active=RenderTexture.active;
            var target=RenderTexture.GetTemporary(view.pixelWidth,view.pixelHeight,24);
            var pixel=new Texture2D(1,1,TextureFormat.RGBA32,false);
            var times=new[]{new double[48],new double[48]};
            try
            {
                view.targetTexture=target;
                for(int block=0;block<8;block++)
                {
                    int mode=(block+1)/2%2;
                    world.Lighting=mode==0 ? ValleyLight.Original : ValleyLight.All;
                    for(int i=-4;i<12;i++)
                    {
                        double start=Time.realtimeSinceStartupAsDouble;
                        world.Refresh(1f/60);
                        view.Render();
                        RenderTexture.active=target;
                        pixel.ReadPixels(new Rect(0,0,1,1),0,0,false);
                        if(i>=0) times[mode][block/2*12+i]=(Time.realtimeSinceStartupAsDouble-start)*1000;
                    }
                }
                for(int i=0;i<2;i++)
                {
                    Array.Sort(times[i]);
                    Debug.Log($"VALLEY LIGHT {target.width}x{target.height} {(i==0?"Original":"All")} median {times[i][24]:F2} ms p90 {times[i][43]:F2} ms");
                }
            }
            finally
            {
                view.targetTexture=previous;
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);
                Destroy(pixel);
            }
            return ProofAction.Finish;
        }
    }
}
#endif
