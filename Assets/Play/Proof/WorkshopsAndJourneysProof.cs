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
                case 45: orders=true; Shot("Council"); break;
                case 46: Settings(); Shot("Settings"); break;
                case 47: SelectSite(2,false); Shot("Workshop"); break;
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
                    if(!town.KeeperAwake || Personal) throw new Exception("No keeper after harvest");
                    SelectSite(4,true);
                    toast="";
                    Shot("VillageFields");
                    break;
                case 65:
                    Deselect();
                    world.Focus(Town.KeeperX,Town.KeeperZ);
                    for(int turn=0;turn<4;turn++)
                    {
                        world.Turn(1);
                        Pick(world.KeeperPoint);
                        if(!atKeeper) throw new Exception("Keeper bearing "+turn);
                        Deselect();
                    }
                    MeetKeeper();
                    Shot("RiverKeeper");
                    break;
                case 66:
                    int bread=town.Available(Good.Bread);
                    if(!Save()) throw new Exception("Field checkpoint");
                    beforeGift=saved;
                    for(int i=0;i<200 && !town.OfferingUnderway;i++)
                    {
                        SendLoaf(false);
                        Advance(.05f);
                    }
                    if(!town.OfferingUnderway || town.Available(Good.Bread)!=bread-1 || !Save())
                        throw new Exception("Missing offering");
                    StartValley(saved);
                    zoom=narrow ? 16 : 9;
                    Advance(14);
                    if(!town.Known(0,-24) || town.OfferingDay==0) throw new Exception("No far sight after restore");
                    foreach(int north in new[]{Town.KeeperZ,-24})
                    {
                        var v=world.View.WorldToViewportPoint(world.Ground(0,north));
                        if(v.x<=0 || v.x>=1 || v.y<=0 || v.y>=1) throw new Exception("Far sight camera");
                    }
                    toast="";
                    Shot("FarSight");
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
                    StartValley(beforeGift);
                    beforeGift=null;
                    Centre();
                    toast="";
                    Debug.Log("VALLEY village field, four keeper bearings and restored offering passed");
                    break;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
