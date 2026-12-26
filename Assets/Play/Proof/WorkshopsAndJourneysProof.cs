#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckWorkshopsAndJourneys()
        {
            switch(frame)
            {
                case 29: Shot("Construction"); break;
                case 36:
                    Advance(98);
                    zoom=8.7f; world.Focus(-2,-1);
                    break;
                case 38: toast=""; FrameWorkshop(-7,3.5f,3.3f); Shot("TimberLodge"); break;
                case 40: FrameWorkshop(-9,-5.5f,3.25f); Shot("StoneYard"); break;
                case 42: FrameWorkshop(0,-.5f,3.45f); Shot("NordicHall"); break;
                case 44:
                    world.Size=zoom=narrow ? 16 : 9;
                    world.Focus(-2,-1);
                    if(!world.transform.Find("Sawmill/Waterwheel")) throw new Exception("No solid wheel beside river");
                    Shot("Settlement");
                    break;
                case 45: orders=true; Shot("VillageCommands"); break;
                case 46: orders=false; Settings(); Shot("Settings"); break;
                case 47: SelectSite(2,false); CheckInspectorCommand(); Shot("Workshop"); break;
                case 48: Map(); Deselect(); zoom=3.8f; world.Focus(6,3); break;
                case 50:
                    toast="";
                    world.Turn(3);
                    FrameWorkshop(6.1f,3.5f,3.55f);
                    Shot("Wheel");
                    break;
                case 51:
                    var wheel=world.transform.Find("Sawmill/Waterwheel");
                    var beforeWheel=wheel.localRotation;
                    float WheelAngle()=>Quaternion.Angle(beforeWheel,wheel.localRotation);
                    world.Refresh(.5f,true);
                    world.Refresh(0);
                    if(WheelAngle()>.01f) throw new Exception("Wheel moved during pause or reduced motion");
                    world.Refresh(.75f);
                    if(WheelAngle()<22) throw new Exception("Stationary waterwheel");
                    town.Sites[2].Suspended=true;
                    world.Refresh(.5f);
                    town.Sites[2].Suspended=false;
                    if(WheelAngle()>23) throw new Exception("Suspended wheel moved");
                    Debug.Log("VALLEY waterwheel turns and holds on pause, suspension and reduced motion");
                    Shot("WheelTurning");
                    break;
                case 52: case 53: case 54: case 55:
                    world.Turn(1);
                    FrameWorkshop(6.1f,3.5f,3.55f);
                    world.VerifyFoundations();
                    Shot("MillBearing"+(frame-52));
                    break;
                case 56:
                    world.Turn(-3);
                    FrameWorkshop(6.1f,3.5f,3.55f);
                    world.VerifyMillStyles();
                    break;
                case 57:
                    foreach(float span in new[]{2.4f,7.5f,16f,24f}) { world.Size=span; world.VerifyFoundations(); }
                    world.Size=zoom; Shot("Mill"); break;
                case 58: FrameWorkshop(0,-5.5f,3.4f); break;
                case 59: Shot("Farm"); break;
                case 60: FrameWorkshop(-4,-1.5f,3.25f); break;
                case 61: Shot("Bakery"); break;
                case 62:
                    int elapsed=0;
                    while(!town.Workers.Exists(w=>w.Task==Work.Processing && w.Product==Good.Flour) && elapsed<160)
                    {
                        Advance(1);
                        elapsed++;
                    }
                    var rotor=world.transform.Find("Windmill/Sails");
                    if(!rotor || elapsed>=160) throw new Exception("No milling");
                    var still=rotor.localRotation;
                    world.Refresh(.5f,true);
                    if(rotor.localRotation!=still) throw new Exception("Sails moved in reduced motion");
                    world.Refresh(.5f);
                    if(Quaternion.Angle(still,rotor.localRotation)<18) throw new Exception("Stationary sails");
                    Debug.Log("VALLEY milling turns sails and reduced motion holds them still");
                    FrameWorkshop(5,-4.5f,3.9f);
                    toast="";
                    Shot("Milling");
                    break;
                case 63:
                    Advance(160);
                    if(!town.Recipe || town.Available(Good.Bread)<4) throw new Exception("bread");
                    town.BakeBiscuits=true;
                    Advance(150);
                    if(town.Available(Good.Biscuit)<1) throw new Exception("bakery");
                    if(!town.BuildRoad(0,1,5,1)) throw new Exception("road");
                    Centre(); toast="";
                    break;
                case 64:
                    if(Personal || world.transform.Find("Hill keeper") || Resources.Load<Texture2D>("StoneTroll"))
                        throw new Exception("Unexpected encounter after harvest");
                    SelectSite(4,true);
                    toast="";
                    Shot("VillageFields");
                    break;
                case 65:
                    SelectSite(0,true);
                    Shot("HallAfterHarvest");
                    break;
                case 66:
                    Deselect();
                    if(!Save()) throw new Exception("Field checkpoint");
                    beforeJourney=saved;
                    break;
                case 67:
                    // Hauling can occupy both night workers. Allow the next shift to arrive.
                    for(int i=0;i<1400 && town.Hero==null;i++)
                    {
                        town.SendHero(town.Workers.FindIndex(town.Eligible),2);
                        Advance(.05f);
                    }
                    if(town.Hero==null || town.Hero.Cargo!=Good.Biscuit || !Save()) throw new Exception("Pack biscuit: "+town.BlockedJourney(2)+" at "+town.DayTick);
                    string journeyKey=ValleySave.Prefix+PlayerPrefs.GetInt(ValleySave.Prefix+"head");
                    string intact=PlayerPrefs.GetString(journeyKey);
                    saved.Town.Hero.Cargo=Good.Bread;
                    PlayerPrefs.SetString(journeyKey,CheckpointStore.Encode(saved));
                    if(ValleySave.Load()?.Town.Hero!=null) throw new Exception("Accepted wrong provision");
                    PlayerPrefs.SetString(journeyKey,intact);
                    saved=ValleySave.Load();
                    StartValley(saved);
                    for(int i=0;i<800 && !town.FindInTransit;i++) Advance(.05f);
                    if(!town.FindInTransit || town.Ore!=0 || !Save()) throw new Exception("Ore before home");
                    StartValley(saved);
                    OpenAtlas();
                    Shot("IronTor");
                    return ProofAction.Hold;
                case 68:
                    Advance(40);
                    if(town.Hero!=null || town.Ore!=2) throw new Exception("Ore delivery");
                    Debug.Log("VALLEY journey with bakery provisions and both legs restored passed");
                    StartValley(beforeJourney);
                    beforeJourney=null;
                    Centre();
                    toast="";
                    Debug.Log("VALLEY village fields and hall after harvest passed");
                    break;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
