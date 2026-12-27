#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckMovementAndGear()
        {
            switch(frame)
            {
                case 237:
                    Debug.Log("VALLEY listener peak "+peak);
                    if((music || nature) && peak<=.00001f) throw new Exception("No audio output");
                    StartSettlementProof();
                    Village();
                    zoom=world.Size=19; world.Focus(0,0);
                    break;
                case 239:
                    if(town.Known(-30,20)) throw new Exception("Camera revealed distant ground");
                    if(Resources.Load<Texture2D>("Visitors")) throw new Exception("Animal artwork still bundled");
                    Shot("Habitats"); break;
                case 240:
                    world.Size=zoom=narrow ? 19 : 9;
                    for(int interval=0;interval<4;interval++)
                    {
                        world.Refresh(45);
                        if(world.transform.Find("Woodland visitor")) throw new Exception("Temporary visitor spawned");
                    }
                    Debug.Log("VALLEY woodland clear of temporary visitors");
                    frame=249;
                    break;
                case 250:
                    StartSettlementProof();
                    StartTutorial(Lesson.Iron);
                    toast="";
                    break;
                case 252: Shot("IronLesson"); break;
                case 253:
                    if(!town.Equip(Gear.Pickaxe)) throw new Exception("Lesson pickaxe");
                    Advance(38);
                    town.Suspend(1);
                    if(town.NextOrder().Site!=1 || !Personal) throw new Exception("Mayor focus");
                    Open(Panel.Mayor);
                    break;
                case 255: Shot("Plan"); break;
                case 256:
                    town.Suspend(1);
                    Map();
                    Advance(600);
                    PackMineLogs(2);
                    if(!town.HeadToMine())
                        throw new Exception("Two braces");
                    Advance(24);
                    if(!town.Descend() || !town.MineOre()) throw new Exception("Middle seam");
                    Advance(3);
                    if(!town.Descend() || !town.MineOre()) throw new Exception("Lower seam");
                    Advance(3);
                    if(town.Workers[0].Ore!=5) throw new Exception("Two hauls");
                    town.Veins[2]=1;
                    if(!town.CanChip) throw new Exception("Partial haul");
                    break;
                case 258: Shot("Chip"); break;
                case 259:
                    if(!town.ChipOre()) throw new Exception("Chip ore");
                    Advance(1);
                    if(!Save()) throw new Exception("Save partial swing");
                    StartValley(saved);
                    Advance(3);
                    if(town.Tutorial!=Lesson.Iron || town.Workers[0].Ore!=6 || town.Veins[2]!=0 || town.MiningDuration!=54)
                        throw new Exception("Restore partial swing");
                    Back();
                    town.MoveTo(0,1);
                    Advance(24);
                    if(!town.Transfer(Good.Log,false) || !town.UnloadOre() || !town.Refine() || !town.Recycle() || !town.Equip(Gear.Hammer) || !town.Upgrade())
                        throw new Exception("Iron hammer");
                    neighbour=town.Controlled;
                    Open(Panel.Trades);
                    break;
                case 261: Shot("Practice"); break;
                case 262:
                    // Tending and harvest trips can take the last free neighbour.
                    for(int tick=0;tick<600 && !town.CanExchangeTool(neighbour);tick++)
                    {
                        int candidate=town.Workers.FindIndex(w=>w.Task==Work.Idle);
                        if(town.CanExchangeTool(candidate)) { neighbour=candidate; break; }
                        Advance(.05f);
                    }
                    if(!town.CanExchangeTool(neighbour)) throw new Exception("Available neighbour");
                    break;
                case 264: Shot("Exchange"); break;
                case 265:
                    if(!town.ExchangeTool(neighbour) || !town.Workers[neighbour].IronTool || !Save())
                        throw new Exception("Give iron tool");
                    StartValley(saved);
                    if(!town.Workers[neighbour].IronTool || town.Workers[0].Gear!=Gear.None ||
                        town.Workers[0].Practice[(int)Gear.Pickaxe]!=Worker.Trained || town.Tutorial!=Lesson.Iron)
                        throw new Exception("Restore training and gift");
                    Debug.Log("VALLEY steward, iron guidance, partial mining, practice and iron handoff passed");
                    StartSettlementProof();
                    TakeCharge(false);
                    Advance(3*Town.DaySeconds);
                    if(town.Workers[1].Warnings!=3 || !Save()) throw new Exception("Save warnings");
                    StartValley(saved);
                    Open(Panel.Daily);
                    break;
                case 267: Shot("Warnings"); break;
                case 268:
                    Map();
                    Advance(Town.DaySeconds);
                    if(town.Workers.Count!=7 || town.DepartureDay!=5 || !Save()) throw new Exception("Departure");
                    StartValley(saved);
                    if(town.Workers.Count!=7 || town.Workers[town.Player].Name!="Marta")
                        throw new Exception("Restore residents");
                    Open(Panel.Daily);
                    break;
                case 270: Shot("Departure"); break;
                case 271:
                    Debug.Log("VALLEY hardship, warnings and departure restore passed");
                    StartSettlementProof();
                    TakeCharge(false);
                    toast="";
                    if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Cottage site");
                    SelectSite(1,true);
                    world.Size=zoom=2.7f;
                    Deselect();
                    FrameWorkshop(-5,-.5f,3.25f);
                    if(town.Sites[1].Stage!=0) throw new Exception("Missing stakes");
                    Shot("Stakes");
                    break;
                case 272: case 274: case 276: case 278:
                    int stage=(frame-270)/2;
                    for(int tick=0;tick<200 && town.Sites[1].Stage<stage;tick++) Advance(.05f);
                    if(town.Sites[1].Stage!=stage) throw new Exception("Missing stage "+stage);
                    world.VerifyStage(1);
                    break;
                case 273: Shot("Foundation"); break;
                case 275: Shot("TimberFrame"); break;
                case 277: Shot("Enclosure"); break;
                case 279:
                    var home=town.Sites[1];
                    if(home.Occupants!=2 || !home.HasStore || Array.FindAll(home.Floor,f=>f==Furnishing.Bed).Length!=2)
                        throw new Exception("New cottage not ready for its occupants");
                    Shot("FinishedCottage");
                    break;
                case 280:
                    // Check the whole figure and load on either side of the cottage.
                    var passer=town.Workers[0];
                    var person=world.transform.Find(passer.Name);
                    foreach(var load in new[]{Good.Plank,Good.Log,Good.Grain})
                    foreach(bool near in new[]{true,false})
                    {
                        passer.Cargo=load;
                        passer.ClearPreviousFoot();
                        passer.OffsetX=passer.OffsetZ=0;
                        passer.X=-5+(near ? 1.25f : -1.25f);
                        passer.Z=near ? .75f : -1.75f;
                        world.Refresh(0);
                        if(person.Find("Walk").localPosition.sqrMagnitude>.0001f)
                            throw new Exception("Carrier moved off path beside cottage");
                        foreach(string part in new[]{"Walk","Timber"})
                        {
                            var piece=person.Find(part);
                            if(!piece.GetComponent<Renderer>().enabled) throw new Exception("Hidden "+part);
                            foreach(var vertex in PosedMesh(piece).vertices)
                            {
                                var local=piece.TransformPoint(vertex)-world.Ground(-5,0);
                                if(Mathf.Abs(local.x)<.96f && Mathf.Abs(local.z-.5f)<.68f)
                                    throw new Exception("Inside cottage "+part+" "+load+" "+local);
                            }
                        }
                    }
                    Debug.Log("VALLEY cottage stages and wall depth passed");
                    break;
                case 281: case 282: case 283: case 284:
                case 285: case 286: case 287: case 288:
                case 289: case 290: case 291: case 292:
                case 293: case 294: case 295: case 296:
                    // Exercise the real world renderer after the economy proof.
                    Deselect();
                    var marta=town.Workers[0];
                    var model=world.transform.Find(marta.Name).Find("Walk");
                    var mesh=PosedMesh(model);
                    if(frame==281) Debug.Log("VALLEY resident vertices "+mesh.vertexCount);
                    if(mesh.name!="Marta" || mesh.bounds.size.z<.2f) throw new Exception("Flat resident");
                    int sampleIndex=frame-281;
                    int bearing=sampleIndex%8;
                    var direction=Quaternion.Euler(0,45*bearing,0)*Vector3.back;
                    if(sampleIndex==0) { marta.X=2; marta.Z=3; }
                    marta.X+=direction.x*.15f;
                    marta.Z-=direction.z*.15f;
                    marta.OffsetX=marta.OffsetZ=0;
                    marta.Task=Work.Out;
                    marta.SetPreviousFoot(marta.X-direction.x*.06f, marta.Z+direction.z*.06f);
                    marta.Cargo=sampleIndex<8 ? Good.None : Good.Log;
                    world.Focus(marta.X+.5f,marta.Z-.5f);
                    zoom=world.Size=.85f;
                    // Give the first posed walker time to turn from any bearing.
                    world.Refresh(sampleIndex==0 ? .35f : .1f);
                    if(Vector3.Dot(model.forward,direction)<.999f) throw new Exception("Resident facing "+bearing+" "+model.forward+" expected "+direction);
                    var tool=model.parent.Find("Work tool").GetComponent<MeshFilter>().sharedMesh;
                    if(tool.name!="Forged hammer" || tool.bounds.size.y>=mesh.bounds.size.y/3 ||
                        tool.bounds.size.z>.15f || !tool.bounds.Contains(Vector3.zero))
                        throw new Exception("Hammer scale or grip");
                    var carried=model.parent.Find("Timber");
                    if(sampleIndex>=8)
                    {
                        // The log tilts with the stride. Check actual palm contact in its frame.
                        if(!carried.GetComponent<MeshRenderer>().enabled) throw new Exception("Hidden timber");
                        foreach(int side in new[]{-1,1})
                        {
                            var palm=model.Find(side<0 ? "LHand" : "RHand");
                            var support=new Vector3(side*.174f,-.098f,0);
                            if(Vector3.Distance(carried.InverseTransformPoint(palm.position),support)>.0001f)
                                throw new Exception("Timber lost grip "+bearing+" "+palm.name);
                        }
                    }
                    Shot("Marta"+sampleIndex);
                    return ProofAction.Hold;
                case 297: case 298: case 299:
                    // Reuse the staged carrier to exercise both sides of the solid hall.
                    var carrier=town.Workers[0];
                    carrier.ClearPreviousFoot();
                    carrier.X=frame==299 ? -2 : 0;
                    carrier.Z=frame==297 ? 1 : -2;
                    world.Focus(0,0);
                    zoom=world.Size=2.95f;
                    world.Refresh(0);
                    var figure=world.transform.Find(carrier.Name);
                    if(figure.Find("Walk").localPosition.sqrMagnitude>.0001f)
                        throw new Exception("Painted wall adjustment at solid hall");
                    Shot(frame==297 ? "HallGate" : frame==298 ? "HallBehind" : "HallSide");
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
