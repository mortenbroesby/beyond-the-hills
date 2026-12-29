#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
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
            if(step!=2 && step!=4) return ProofAction.Hold;
            var view=world.View;
            var previous=view.targetTexture;
            var active=RenderTexture.active;
            var target=RenderTexture.GetTemporary(768,384,24);
            var shot=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            try
            {
                view.targetTexture=target;
                view.Render();
                RenderTexture.active=target;
                shot.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,step==2 ? "MeadowView.jpg" : "HighlandsView.jpg"),shot.EncodeToJPG(94));
            }
            finally
            {
                view.targetTexture=previous;
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);
                Destroy(shot);
            }
            return ProofAction.Hold;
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
                    if(InFilm) GuestAction("Skip");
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
