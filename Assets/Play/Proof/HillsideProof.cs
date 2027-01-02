#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        (int day,int tick) placeTime;

        ProofAction CapturePlaces(int step)
        {
            if(step==1)
            {
                temporary=true;
                var valley=Town.RiverMeadow(9,Difficulty.Normal,true,false);
                Array.Fill(valley.Discovered,-1);
                valley.DayTick=Town.DaySeconds*5;
                valley.SetStock(Good.Plank,8);
                if(!valley.BuildRoad(0,1,6,0)) throw new Exception(valley.PlanRoad(0,1,6,0).Issue);
                if(!valley.BuildBridge(6)) throw new Exception(valley.BridgeIssue(6));
                for(int i=0;i<1800 && !valley.Bridges.Contains(6);i++) valley.Tick(.05f);
                if(!valley.Bridges.Contains(6) || !valley.ValidBridges()) throw new Exception("Check both landings");
                lightOptions=ValleyLight.All;
                StartValley(null,valley);
                paused=true;
                placeTime=(town.Day,town.DayTick);
                return ProofAction.Hold;
            }
            if((town.Day,town.DayTick)!=placeTime) throw new Exception("Time moved between reference views");
            if(step==66) return ProofAction.Finish;
            int index=step-2,angle=index%8*45;
            bool close=index%16<8;
            var (place,x,z,size)=(index/16) switch
            {
                0 => ("Meadow",-5,-1,3.2f),
                1 => ("Woodland",20,8,4f),
                2 => ("Crossing",town.RiverX(6),6,5f),
                _ => ("Street",3,1,4f)
            };
            world.RotateMap(angle-world.Yaw);
            world.Focus(x,z);
            world.Size=zoom=close ? size : 10;
            world.Refresh(0,true);
            LandscapeView($"{place}{(close ? "Close" : "Village")}{angle}.jpg",1280,720);
            return ProofAction.Hold;
        }

        // Regenerate the Play cards from a fixed morning in the actual player.
        ProofAction CaptureLandscapes(int step)
        {
            if(step==1 || step==3)
            {
                bool hills=step==3;
                var valley=Town.RiverMeadow(9,Difficulty.Normal,true,hills);
                Array.Fill(valley.Discovered,-1);
                StartValley(null,valley);
                world.Focus(hills ? -14 : 4,hills ? -13 : 0);
                world.Size=zoom=hills ? 11 : 9;
                world.Refresh(0,true);
            }
            if(step==2 || step==4) LandscapeView(step==2 ? "MeadowView.jpg" : "HighlandsView.jpg",768,384);
            return ProofAction.Hold;
        }

        void LandscapeView(string file,int width,int height)
        {
            var view=world.View;
            var previous=view.targetTexture;
            var active=RenderTexture.active;
            var target=RenderTexture.GetTemporary(width,height,24);
            var shot=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            try
            {
                view.targetTexture=target;
                view.Render();
                RenderTexture.active=target;
                shot.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,file),shot.EncodeToJPG(94));
            }
            finally
            {
                view.targetTexture=previous;
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);
                Destroy(shot);
            }
        }

        ProofAction CheckLakes(int step)
        {
            if(step<1 || step>12) return ProofAction.Hold;
            bool highlands=step>6;
            int angle=(step-1)%6;
            if(angle==0)
            {
                var valley=Town.RiverMeadow(9,Difficulty.Normal,true,highlands);
                Array.Fill(valley.Discovered,-1);
                StartValley(null,valley);
            }
            bool broad=highlands ? angle==5 : angle!=5;
            bool close=angle==4;
            int yaw=close ? 45 : (angle%4)*90;
            world.RotateMap(yaw-world.Yaw);
            world.Focus(broad ? (close ? -42 : -54) : (close ? -43 : -49),broad ? 29 : -52);
            world.Size=zoom=close ? 7 : 19;
            world.Refresh(0,true);
            world.VerifyLakeBanks();
            Shot((highlands ? "Highlands" : "Meadow")+(broad ? "Lake" : "Tarn")+yaw);
            return ProofAction.Hold;
        }

        Mesh firstShutters;
        Mesh sharedShutters;
        int previousDetail;

        ProofAction CheckHomeFittings(int frame)
        {
            if(frame==0) return ProofAction.Hold;
            if(frame==117)
            {
                CheckLargerHomes(1);
                int full=town.Sites.FindIndex(h=>h.Occupants==6);
                if(full<1) throw new Exception("Missing full household");
                SelectSite(full,true);
                Shot("SixResidents");
                return ProofAction.Hold;
            }
            if(frame==118) return ProofAction.Finish;
            int step=(frame-1)%29;
            var kind=((frame-1)/29) switch {
                0=>Kind.Longhouse, 1=>Kind.LoftHouse, 2=>Kind.Cottage, _=>Kind.FamilyCottage
            };
            if(step==0)
            {
                var village=Town.NewVillage(9,Difficulty.Easy);
                village.TakeCharge();
                village.AcknowledgeMail();
                village.Trees.Clear();
                village.DayTick=1400;
                village.SetStock(Good.Plank,16);
                village.SetStock(Good.Stone,6);
                StartValley(null,village);
                SeedStudy(Study.Sawing);
                SeedStudy(Study.Joinery);
                int homeX=kind==Kind.Longhouse ? -6 : -5;
                if(!town.Place(kind,homeX,0) || !town.Place(Kind.Carpenter,0,-6))
                    throw new Exception("Place "+kind+" and carpenter");
                nature=true;
                reduced=false;
            }
            var home=town.Sites[1];
            int beds=Site.CapacityOf(kind);
            void Wait(Func<bool> done,float dt=.05f)
            {
                for(int n=0;n<600 && !done();n++) Advance(dt);
                if(!done()) throw new Exception(kind+" phase "+step+" "+home.Status+" "+town.Sites[2].Status);
            }
            Mesh View(string name)
            {
                bool loft=kind==Kind.LoftHouse;
                float size=loft ? 3f : kind==Kind.Longhouse ? 2.64f : 2.36f;
                world.Focus(home.X,home.Z);
                world.Size=zoom=narrow ? (kind==Kind.Longhouse ? 6.05f : 4.65f) : size;
                world.Refresh(0,reduced);
                world.View.transform.position+=Vector3.up*(loft ? 1.62f : .91f);
                world.UpdateAtmosphere(0,reduced,nature);
                toast="";
                Shot(kind+name);
                return world.CottageDetail(1);
            }
            void CheckOrder(bool finished)
            {
                if(!town.ValidHomes() || home.Occupants!=2 || town.Beds!=beds || home.Furnished!=finished ||
                    town.Available(Good.Plank)!=homePlanks || town.FurnishedHomes!=(finished ? 1 : 0))
                    throw new Exception("Home order "+kind+" "+step+" "+home.Status);
            }
            switch(step)
            {
                case 0:
                    Wait(()=>home.Stage>=1,.35f);
                    if(home.Complete || View("Building")) throw new Exception("Shutters on frame");
                    break;
                case 1:
                    Wait(()=>home.Complete && town.Sites[2].Complete,.75f);
                    Advance(.25f);
                    if(!town.ValidHomes() || home.Occupants!=2 || beds==6 && home.Status!="Six beds")
                        throw new Exception("Capacity "+kind+" "+home.Status+" "+home.Occupants);
                    // Isolate occupancy between ticks. Restore the actual pair before ordering.
                    paused=true;
                    homeFaces=home.ResidentFaces;
                    home.ResidentFaces=0;
                    if(View("Vacant")) throw new Exception("Vacant shutters");
                    break;
                case 2:
                    home.ResidentFaces=homeFaces & -homeFaces;
                    firstShutters=View("First");
                    if(!firstShutters) throw new Exception("Missing shutters");
                    break;
                case 3:
                    home.ResidentFaces=homeFaces;
                    sharedShutters=View("Shared");
                    if(!sharedShutters || sharedShutters.vertexCount<=firstShutters.vertexCount)
                        throw new Exception("Missing flower boxes");
                    break;
                case 4:
                    homePlanks=town.Available(Good.Plank)-1;
                    SelectSite(2,true);
                    PressOrder(MapCommand.Furnish,"Table · 1 plank");
                    if(town.OrderFurniture(2,1)) throw new Exception("Duplicate furniture order");
                    Back();
                    CheckOrder(false);
                    paused=false;
                    Wait(()=>town.Workers.Exists(w=>w.Task==Work.DeliverFurniture));
                    world.VerifyTrades();
                    if(!Save() || world.ServiceContacts.table!=0) throw new Exception("Loaded save");
                    break;
                case 5:
                    StartValley(saved);
                    break;
                case 6:
                    CheckOrder(false);
                    var carrier=town.Workers.Find(w=>w.Task==Work.DeliverFurniture);
                    if(carrier==null) throw new Exception("Missing delivery");
                    Wait(()=>carrier.Steps>0 && carrier.Path.Count-carrier.Cursor==1);
                    world.VerifyTrades();
                    sharedShutters=View("Approach");
                    if(home.Furnished || !sharedShutters || world.ServiceContacts.table!=0)
                        throw new Exception("Premature delivery");
                    break;
                case 7:
                    Wait(()=>home.Furnished);
                    CheckOrder(true);
                    var fitted=View("Fitted");
                    if(!fitted || fitted.vertexCount<=sharedShutters.vertexCount || world.ServiceContacts.table!=1 ||
                        !Save()) throw new Exception("Fitting "+kind+" "+world.ServiceContacts);
                    break;
                case 8:
                    StartValley(saved);
                    paused=true;
                    break;
                case 9:
                    CheckOrder(true);
                    if(!View("Recovered") || world.ServiceContacts.table!=0) throw new Exception("Recovery");
                    break;
                case >=10 and <=17:
                    world.RotateMap(45);
                    Advance(.05f);
                    if(!View("Turn"+step) || world.ServiceContacts.table!=0) throw new Exception("Paused table");
                    break;
                case 18:
                    town.DayTick=3000;
                    View("Evening");
                    world.CheckHearth(kind!=Kind.LoftHouse,false);
                    break;
                case 19:
                    reduced=true;
                    View("Steady");
                    world.CheckHearth(false,true);
                    break;
                case 20:
                    reduced=false;
                    home.ResidentFaces=0;
                    if(View("Left")) throw new Exception("Old household");
                    world.CheckHearth(false,false);
                    break;
                case 21:
                    home.ResidentFaces=homeFaces;
                    if(!View("Return") || world.ServiceContacts.table!=0) throw new Exception("Household replay");
                    CheckOrder(true);
                    break;
                case 22:
                    SelectSite(1,true);
                    if(SelectedSite!=home || Personal) throw new Exception("Household inspector");
                    Shot(kind+"Beds");
                    break;
                case 23:
                    RefreshScreen();
                    var daily=siteLayer.Q<SiteAction>("Daily");
                    var remove=siteLayer.Q<SiteAction>("Remove");
                    if(daily==null || remove==null || daily.Bounds.Overlaps(remove.Bounds) ||
                        siteLayer.Q<SiteAction>("Suspend")!=null) throw new Exception("Home actions "+kind);
                    PressOrder(MapCommand.Daily,"Meals and homes");
                    if(panel!=Panel.Daily) throw new Exception("Missing meals");
                    Shot(kind+"Meals");
                    break;
                case 24:
                    Back();
                    if(panel!=Panel.Map || SelectedSite!=home) throw new Exception("Lost home");
                    CheckOrder(true);
                    Shot(kind+"Back");
                    break;
                case 25:
                    Back();
                    if(panel!=Panel.Map || site>=0) throw new Exception("Return from home");
                    CheckOrder(true);
                    Shot(kind+"Map");
                    break;
                case 26:
                    SelectSite(1,true);
                    PressOrder(MapCommand.Remove,"Demolish");
                    if(panel!=Panel.Remove) throw new Exception("Missing demolition confirmation");
                    Shot(kind+"Confirm");
                    break;
                case 27:
                    Back();
                    if(panel!=Panel.Map || town.Sites[1]!=home) throw new Exception("Cancel demolition");
                    CheckOrder(true);
                    SelectSite(2,true);
                    Shot(kind+"Shop");
                    break;
                case 28:
                    Back();
                    CheckOrder(true);
                    break;
            }
            return ProofAction.Hold;
        }

        long homeFaces;
        int homePlanks;

        ProofAction CheckHouseholdWindows(int step)
        {
            if(step==1)
            {
                temporary=true;
                StartValley(null,Town.HillsideVillage());
            }
            if(step>=16 && step<=19)
            {
                if(step==16)
                {
                    StartValley(null,Town.RiverMeadow(9,Difficulty.Easy,true));
                    world.Focus(6,-1);
                    world.Size=zoom=2.7f;
                }
                else world.RotateMap(90);
                world.Refresh(0,true);
                for(int i=0;i<town.Sites.Count;i++)
                {
                    var home=town.Sites[i];
                    bool expected=home.Complete && home.IsHome && home.Occupants>0;
                    if((world.CottageDetail(i)!=null)!=expected)
                        throw new Exception("Unexpected household at site "+i);
                }
                Shot("Village"+step);
                return ProofAction.Hold;
            }
            if(step<2 || step>15) return ProofAction.Hold;
            bool family=step>=9;
            int phase=(step-2)%7;
            int index=town.Sites.FindIndex(s=>family ? s.Kind==Kind.FamilyCottage : s.Kind==Kind.Cottage && s.X==-4);
            var site=town.Sites[index];
            if(phase==0)
            {
                world.Focus(site.X,site.Z);
                world.Size=zoom=family ? 3.2f : 2.45f;
                previousDetail=0;
            }
            // Isolate exterior updates without advancing the settlement clock.
            site.ResidentFaces=phase switch { 0 or 6=>0, 1 or 5=>1, 4=>12, _=>3 };
            site.Furnished=phase==3;
            world.Refresh(0,true);
            var mesh=world.CottageDetail(index);
            if(phase is 0 or 6)
            {
                if(mesh) throw new Exception("Vacant home still decorated");
            }
            else
            {
                if(!mesh || phase<=3 && mesh.vertexCount<=previousDetail)
                    throw new Exception("Missing household detail at phase "+phase);
                if(phase==1) firstShutters=mesh;
                if(phase==2) sharedShutters=mesh;
                if(phase==4 && mesh==sharedShutters) throw new Exception("Stale household palette");
                if(phase==5 && mesh!=firstShutters) throw new Exception("Shutters changed on return");
                previousDetail=mesh.vertexCount;
            }
            Shot((family ? "Family" : "Turf")+phase);
            return ProofAction.Hold;
        }

        ProofAction CheckThreshold(int step)
        {
            if(step==1)
            {
                temporary=true;
                StartValley(null,Town.HillsideVillage());
                world.Focus(-4,-7.5f);
                world.Size=zoom=1.65f;
            }
            if(step>=2 && step<=6)
            {
                if(step>2) world.RotateMap(step==5 ? -90 : 30);
                world.Refresh(0,true);
                Shot("Door"+step);
            }
            if(step==7)
            {
                world.Focus(-13,-8.5f);
                world.Size=zoom=2.1f;
                world.Refresh(0,true);
                Shot("Porch");
            }
            if(step==8) world.VerifyThresholds();
            return ProofAction.Hold;
        }

        ProofAction CheckHillside(int step)
        {
            void View(int x,int z,float size)
            {
                world.Focus(x,z);
                world.Size=zoom=size;
                world.Refresh(0,reduced);
            }
            void CheckPick()
            {
                var cell=world.Ground(-5.25f,-13.25f);
                var actual=world.GroundAt(world.View.WorldToScreenPoint(cell));
                if(Vector2.Distance(actual,new Vector2(cell.x,-cell.z))>.02f)
                    throw new Exception("Upland picking failed "+actual);
            }
            switch(step)
            {
                case 1:
                    highlands=true;
                    StartMeadow(false);
                    if(temporary || !town.SoloJourney || !world.Sculpted || !Save() || ValleySave.Load()==null)
                        throw new Exception("Missing personal highlands");
                    Shot("SoloMeadow");
                    break;
                case 2:
                    StartMeadow(true);
                    if(temporary || panel!=Panel.Planner || !world.Sculpted || ValleySave.Load()?.ChoosingMayor!=true)
                        throw new Exception("Missing village highlands");
                    Shot("VillageMeadow");
                    break;
                case 3:
                    Map();
                    if(town.ShapeLand(-5,-13,Earthwork.Raise,0)!=null || !Save())
                        throw new Exception("Meadow earthworks");
                    StartValley(ValleySave.Load());
                    if(town.LandRevision!=1 || !world.Sculpted) throw new Exception("Meadow recovery");
                    View(-9,-10,10);
                    Shot("Meadow");
                    break;
                case 4:
                    temporary=true;
                    saved=null;
                    StartValley(null,Town.HillsideVillage());
                    View(-9,-10,9);
                    if(!Save()) throw new Exception("Missing fixture");
                    break;
                case 5: Shot("Arrival"); break;
                case 6:
                    world.VerifyHillside();
                    CheckPick();
                    View(-13,-9,4);
                    Shot("Inset");
                    break;
                case 7: View(-4,-8,4); Shot("Base"); break;
                case 8: View(-9,-14,5); Shot("Crest"); break;
                case 9:
                    world.RotateMap(45);
                    View(-9,-10,8);
                    Shot("Ridge");
                    break;
                case 10:
                    world.ToggleRelief();
                    world.Refresh(0,reduced);
                    CheckPick();
                    world.VerifyHillside();
                    Shot("Classic");
                    break;
                case 11:
                    world.RotateMap(-45);
                    world.ToggleRelief();
                    View(-5,-13,6);
                    SubmitButton(hudLayer.Q<Button>("Land"));
                    ConsumeMapCommand();
                    if(tool!=Tool.Landscape) throw new Exception("Missing landscaping controls");
                    Pick(world.View.WorldToScreenPoint(world.Ground(-5,-13)));
                    if(target!=new Vector2Int(-5,-13)) throw new Exception("Land selection");
                    break;
                case 12: Shot("Landscape"); break;
                case 13:
                    int height=town.Rise(-5,-13);
                    ApplyLand();
                    if(town.Rise(-5,-13)!=height+1 || !Save()) throw new Exception("Raise or save failed");
                    CheckPick();
                    Shot("Raised");
                    break;
                case 14:
                    // The newly raised sample now drops two steps to the south.
                    float y=world.Ground(-5,-13).y;
                    float upper=y-world.Ground(-5,-12.75f).y;
                    float lower=y-world.Ground(-5,-12.25f).y;
                    if(upper<.10f || lower>.70f || upper>=lower)
                        throw new Exception($"Pinched slope at {upper}, {lower}");
                    if(town.ShapeLand(-5,-13,Earthwork.Lower,0)!=null) throw new Exception("Lower slope");
                    world.Refresh(0,reduced);
                    if(Mathf.Abs(world.Ground(-5,-13).y-y+.4f)>.001f) throw new Exception("Slope failed to recede");
                    if(town.ShapeLand(-5,-13,Earthwork.Raise,0)!=null) throw new Exception("Recreate slope");
                    world.Refresh(0,reduced);
                    brush=Earthwork.Ramp;
                    MarkLand(target.Value);
                    break;
                case 15: Shot("Ramp"); break;
                case 16:
                    StartValley(saved);
                    if(!town.Hillside || town.LandRevision!=1) throw new Exception("Lost hillside");
                    View(-17,-7,5);
                    world.Preview(-17,-7,Kind.Cottage,true);
                    Shot("NewHome");
                    break;
                case 17:
                    world.HidePreview();
                    ExecuteMap(MapCommand.Role,0);
                    break;
                case 18:
                    if(ShowProofStick)
                    {
                        steering=true;
                        thumb=new Vector2(26,-15);
                        Shot("Drag");
                    }
                    break;
                case 19:
                    steering=false;
                    thumb=Vector2.zero;
                    Shot("Resident");
                    break;
                case 20:
                    if(!Personal) throw new Exception("Resident controls unavailable");
                    RequestVillage();
                    break;
                case 21: View(-15,-14,12); Shot("Highlands"); break;
                case 22:
                    View(-7,-3,6);
                    ExecuteMap(MapCommand.Sculpt,0);
                    brush=Earthwork.Level;
                    MarkLand(new Vector2Int(-7,-3));
                    ApplyLand();
                    if(town.LandRevision!=1) throw new Exception("Leaked partial edit into wheat");
                    break;
                case 23: toast=""; Shot("Fields"); break;
                case 24:
                    Map();
                    View(-21,-17,9);
                    Shot("Summit");
                    break;
                case 25:
                    View(-13,-9,4);
                    world.RotateMap(135);
                    Shot("Rear");
                    break;
                case 26:
                    world.RotateMap(-135);
                    View(-9,-9,9);
                    Shot("Village");
                    break;
                case 27:
                    if(!town.CanPlace(Kind.FamilyCottage,-6,-11) || !town.InsetHome(-6,-11,Kind.FamilyCottage,0))
                        throw new Exception("Unavailable hillside cottage");
                    View(-6,-11,5);
                    world.Preview(-6,-11,Kind.FamilyCottage,true);
                    Shot("BankPreview");
                    break;
                case 28: case 29: case 30: case 31: case 32:
                    world.HidePreview();
                    int cuts=step switch {28=>0,29=>5,30=>9,31=>18,_=>27};
                    town.Sites.Find(s=>s.Kind==Kind.Quarry).QuarryCuts=cuts;
                    View(-9,-9,3);
                    world.CheckExcavation(cuts);
                    Shot("Quarry"+cuts);
                    break;
                case 33:
                    world.RotateMap(135);
                    View(-9,-9,3);
                    Shot("QuarryRear");
                    break;
                case 34:
                    world.RotateMap(-135);
                    if(!town.Demolish(town.Sites.FindIndex(s=>s.Kind==Kind.Quarry)))
                        throw new Exception("Quarry removal");
                    View(-9,-9,3);
                    world.CheckExcavation(-1);
                    Shot("QuarryRemoved");
                    break;
                case 35:
                    ReturnToTitle();
                    Open(Panel.Landscapes);
                    Shot("Maps");
                    break;
                case 36: case 37:
                    if(step==37) { ReturnToTitle(); Open(Panel.Landscapes); }
                    GuestAction("River Meadow");
                    if(step==36) Shot("MeadowChoice");
                    GuestAction(step==36 ? "Start as Runa" : "Start with a village");
                    if(InFilm) SkipOpening();
                    if(town.SoloJourney!=(step==36) || world.Sculpted || !Save() || ValleySave.Load()?.Town.Hillside!=false)
                        throw new Exception("Flat opening");
                    Shot(step==36 ? "FlatRuna" : "FlatVillage");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
