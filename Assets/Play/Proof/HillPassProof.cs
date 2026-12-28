#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckShape(int step)
        {
            void Aim(int x,int z,float size)
            {
                world.Focus(x,z);
                world.Size=zoom=size;
                world.Refresh(.1f);
                RefreshScreen();
            }
            void Point() => Pick(world.View.WorldToScreenPoint(world.Ground(-2,7)));
            switch(step)
            {
                case 1:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    town.SetStock(Good.Plank,8);
                    Aim(5,2,12);
                    Shot("Reach"); break;
                case 2:
                    BridgeMode();
                    if(target?.y!=6) throw new Exception("New river span "+target);
                    Shot("BridgeSite"); break;
                case 3:
                    GuestAction("Build bridge");
                    for(int i=0;i<1800 && !town.Bridges.Contains(6);i++) town.Tick(.05f);
                    if(!town.Bridges.Contains(6)) throw new Exception("Bridge not built");
                    Aim(12,6,narrow ? 9 : 5);
                    var river=world.transform.Find("Meadow and stream").GetComponent<MeshFilter>().sharedMesh;
                    if(!Array.Exists(river.vertices,p=>p.x==12 && p.z==-6 && p.y<-.15f))
                        throw new Exception("River must sit below the landings");
                    var deck=world.transform.Find("Bridge/Timber crossing");
                    if(!deck || deck.GetComponent<MeshRenderer>().bounds.min.y>-.28f)
                        throw new Exception("Bridge piers miss the water");
                    world.VerifyMillStyles();
                    Shot("Crossing"); break;
                case 4:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    Aim(-2,7,5); ExecuteMap(MapCommand.Build,0); Shot("Book"); break;
                case 5: GuestAction("Land"); GuestAction("1 × 1"); Point(); Shot("Raise"); break;
                case 6:
                    GuestAction("Cancel");
                    if(town.Rise(-2,7)!=0) throw new Exception("Cancelled earthwork");
                    ExecuteMap(MapCommand.Build,0); GuestAction("Land"); GuestAction("1 × 1");
                    Point(); GuestAction("Apply"); Aim(-2,7,4); Shot("Raised"); break;
                case 7:
                    if(town.Rise(-2,7)!=1 || Mathf.Abs(world.Ground(-2,7).y-.5f)>.001f ||
                        Mathf.Abs(world.Ground(-1.82f,7.18f).y-.5f)>.001f || !Save())
                        throw new Exception("Half-level landing");
                    StartValley(saved);
                    if(town.Rise(-2,7)!=1) throw new Exception("Lost elevation");
                    PlaceMode(Kind.Cottage); Aim(-2,7,5); Point(); Shot("Slope"); break;
                case 8: GuestAction("Dig yard");
                    if(town.Rise(-2,7)!=0) throw new Exception("Excavate to low side"); Aim(-2,7,5); Shot("Level"); break;
                case 9:
                    GuestAction(world.NeedsClearing(Town.Yard(-2,7,Kind.Cottage)) ? "Clear & build" : "Build here");
                    if(!town.Sites.Exists(s=>s.X==-2 && s.Z==7)) throw new Exception("Site");
                    Shot("Foundation"); break;
                case 10: case 11: case 12: case 13:
                    Map(); Deselect();
                    if(step>10) world.Turn(1,true);
                    Aim(-8,-10,13);
                    Shot("Slope"+step); break;
                case 14:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    Aim(-2,7,5); ExecuteMap(MapCommand.Build,0); GuestAction("Land");
                    GuestAction("Ledge"); Point(); Shot("Ledge"); break;
                case 15:
                    GuestAction("Apply"); GuestAction("Lower"); GuestAction("1 × 1");
                    Point(); GuestAction("Apply"); GuestAction("Fill"); Point(); Shot("Gap"); break;
                case 16:
                    GuestAction("Apply"); GuestAction("Done");
                    if(town.Rise(-2,7)!=2 || !Save()) throw new Exception("Fill");
                    if(Mathf.Abs(world.Ground(-3.38f,6).y-1)>.01f || world.Ground(-2,8).y<.49f ||
                        Mathf.Abs(world.Ground(-2.32f,8).y-world.Ground(-1.68f,8).y)>.01f ||
                        world.Ground(-2.32f,8).y>.51f)
                        throw new Exception("Ledge shoulder or approach");
                    Aim(-2,7,4); Shot("Filled"); break;
                case 17: case 18: case 19:
                    world.Turn(1,true);
                    Aim(-2,7,4); Shot("Shelf"+step); break;
                case 20:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    if(!town.Shape(Town.Brush(-2,7,0),Grade.Lower,0))
                        throw new Exception("Cut below the meadow");
                    UpdateChartGrid();
                    int col=ChartReach+1-2-chartOriginX,row=ChartRadius+1+7;
                    Color32 cut=chartGrid.GetPixel(col,row), meadow=chartGrid.GetPixel(col+1,row);
                    if(cut.b+1!=meadow.b || cut.b+Town.MinGrade!=-1)
                        throw new Exception("Map cut must be lower than meadow");
                    Aim(-2,7,3); Shot("Cut"); break;
                case 21:
                    if(!town.Shape(Town.Brush(-2,7,0),Grade.Fill,0) ||
                        !town.Shape(Town.Brush(-2,7,1),Grade.Raise,0) ||
                        !town.Shape(Town.Brush(-2,7,0),Grade.Raise,1))
                        throw new Exception("Build two walkable levels");
                    Aim(-2,7,4);
                    var top=world.Ground(-2,7);
                    var hit=world.GroundAt(world.View.WorldToScreenPoint(top));
                    if(top.y!=1 || world.Ground(-2,8).y!=.5f || Vector2.Distance(hit,new Vector2(-2,7))>.01f)
                        throw new Exception("Pick the upper terrace");
                    Shot("Benches"); break;
                case 22:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    if(!town.Shape(Town.Brush(-1,7,2),Grade.Raise,0) ||
                        !town.Shape(Town.Brush(-1,7,1),Grade.Raise,1))
                        throw new Exception("Grade a broad terrace");
                    Aim(-1,7,narrow ? 6 : 4); Shot("Yard"); break;
                case 23:
                    town.SetStock(Good.Plank,8);
                    if(!town.Place(Kind.Cottage,-1,7)) throw new Exception("Terrace cottage");
                    var cottage=town.Sites[town.Sites.Count-1];
                    for(int i=0;i<2400 && !cottage.Complete;i++) town.Tick(.05f);
                    if(!cottage.Complete || !Save()) throw new Exception("Build on the terrace");
                    StartValley(saved);
                    Aim(-1,7,narrow ? 6 : 4); Shot("TerraceHome"); break;
                case 24:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,false));
                    if(!town.Shape(Town.Brush(-3,7,0),Grade.Raise,0)) throw new Exception("Raise high side");
                    PlaceMode(Kind.Cottage); Aim(-2,7,5); Point(); GuestAction("Foundation");
                    Aim(-2,7,narrow ? 5 : 4); Shot("Piers"); break;
                case 25:
                    GuestAction("Rotate"); GuestAction("Cancel");
                    if(town.Rise(-3,7)!=1 || town.Rise(-2,7)!=0 || town.Sites.Exists(s=>s.Foundation)) throw new Exception("Changed cancelled yard");
                    town.SetStock(Good.Plank,8);
                    PlaceMode(Kind.Cottage); Aim(-2,7,5); Point(); GuestAction("Foundation");
                    GuestAction(world.NeedsClearing(Town.Yard(-2,7,Kind.Cottage)) ? "Clear & build" : "Build here");
                    var raised=town.Sites[town.Sites.Count-1];
                    if(!raised.Foundation) throw new Exception("Missing supports");
                    Map(); Deselect();
                    for(int i=0;i<2400 && !raised.Complete;i++) town.Tick(.05f);
                    if(!raised.Complete || !Save()) throw new Exception("Finish raised cottage "+raised.Status);
                    StartValley(saved);
                    if(!town.Sites.Exists(s=>s.Foundation && s.Complete) || town.Rise(-3,7)!=1 || town.Rise(-2,7)!=0 ||
                        town.Rise(-2,8)!=0) throw new Exception("Restore supported cottage");
                    Aim(-2,7,4); world.VerifyFoundations(); Shot("RaisedHome"); break;
                case 26:
                    world.Turn(1,true); Aim(-2,7,3); Shot("RaisedSide"); break;
                case 27:
                    int index=town.Sites.FindIndex(s=>s.Foundation);
                    if(!town.Demolish(index) || !town.Dismantling.Exists(d=>d.Foundation) || !Save())
                        throw new Exception("Dismantle on piers");
                    StartValley(saved);
                    for(int i=0;i<2400 && town.Dismantling.Count>0;i++) town.Tick(.05f);
                    if(town.Dismantling.Count!=0 || town.Rise(-3,7)!=1 || town.Rise(-2,7)!=0 || town.Rise(-2,8)!=0)
                        throw new Exception("Lost underlying slope");
                    Aim(-2,7,3); Shot("RecoveredSlope"); break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPass(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void View(float x,float z,float size,string shot)
            {
                framingResident=false;
                world.Size=zoom=size;
                world.Focus(x,z);
                world.Refresh(.1f);
                RefreshScreen();
                Shot(shot);
            }
            void Arrive()
            {
                for(int i=0;i<1800 && town.HasTarget;i++) town.Tick(.05f,busy:true);
                if(!town.CanArrangePack) throw new Exception("Path to pass");
                world.Refresh(.1f);
                FocusResident(true);
                world.Refresh(.1f);
            }
            switch(step)
            {
                case 3: GuestAction("Map"); Shot("PassMap"); break;
                case 4: GuestAction("Hill pass"); Shot("Directions"); break;
                case 5: GuestAction("Walk to baker"); Arrive();
                    if(!town.AtBaker) throw new Exception("Reach the oven");
                    Shot("Arrival"); break;
                case 6: View(-16.8f,-18,narrow?3.5f:2.4f,"Oven"); break;
                case 7: case 8: case 9:
                    world.Turn(1,true);
                    View(-16.8f,-18,narrow?3.5f:2.4f,"Turn"+step); break;
                case 10: world.Turn(1,true); GuestAction("Talk to baker"); Shot("Trade"); break;
                case 11: GuestAction("1 log for 1 loaf");
                    if(town.BakerDay!=town.Day || !Save()) throw new Exception("Offer a log");
                    world.Refresh(.42f);
                    Shot("Traded"); break;
                case 12: GuestAction("Walk to the falls"); Arrive();
                    if(!town.AtHill) throw new Exception("Reach the shelf");
                    View(-11,-12,7,"Falls"); break;
                case 13: GuestAction("Cabin site"); Shot("Cost"); break;
                case 14: GuestAction("Back");
                    for(int i=0;i<3;i++)
                    {
                        GuestAction("Actions"); GuestAction("Gather"); GuestAction("Cut fir");
                        for(int tick=0;tick<1200 && town.Timber<=i;tick++) town.Tick(.05f,busy:true);
                        if(town.Timber!=i+1) throw new Exception("Felling on the hill");
                    }
                    if(town.MoveTo(Town.HillX,Town.HillZ+1)!="") throw new Exception("Return");
                    Arrive(); GuestAction("Cabin site"); Shot("Build"); break;
                case 15: GuestAction("Dig and build · 3 logs"); Advance(3); Shot("Earth"); break;
                case 16: GuestAction("Cancel work"); GuestAction("Cabin site"); GuestAction("Dig and build · 3 logs");
                    Advance(8); if(!Save()) throw new Exception("Save during dig"); Shot("Footings"); break;
                case 17: StartValley(saved); Advance(4); View(-13,-12,3.8f,"Frame"); break;
                case 18: Advance(5);
                    if(!town.SoloCabin || !town.Sites[0].Hillside || !Save()) throw new Exception("Hillside completion");
                    View(-13,-12,3.8f,"Turf"); break;
                case 19: GuestAction("Enter cabin"); Shot("Inside"); break;
                case 20: StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true)); Shot("Village"); break;
                case 21: GuestAction("Map"); Shot("VillageMap"); break;
                case 22: GuestAction("Hill pass"); GuestAction("Walk to baker"); Arrive(); Shot("VillageVisit"); break;
                case 23: GuestAction("Talk to baker"); Shot("VillageOffer"); break;
                case 24:
                    GuestAction("1 log for 1 loaf");
                    world.Refresh(.82f);
                    GuestAction("Back");
                    View(-16.8f,-18,narrow?3.5f:2.4f,"AfterTrade"); break;
                case 25: View(-10,-10,13,"MorningPass"); break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
