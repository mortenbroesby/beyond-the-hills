#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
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
                    // Begin the sighting sequence in fresh woodland. A full
                    // week of construction can cover every nearby clearing.
                    StartValley();
                    Village();
                    zoom=world.Size=19; world.Focus(0,0);
                    break;
                case 239:
                    if(town.Known(-30,20)) throw new Exception("Camera revealed distant ground");
                    Shot("Habitats"); break;
                case 244: world.Refresh(2.5f); Shot("FoxLooking"); break;
                case 245:
                    var fox=world.transform.Find("Woodland visitor/Visitor");
                    var paws=fox.localPosition;
                    var size=fox.localScale;
                    world.Refresh(3.7f);
                    if(!fox.gameObject.activeInHierarchy || fox.localScale!=size || fox.localPosition!=paws)
                        throw new Exception("Fox sank during departure");
                    Shot("FoxLeaving");
                    break;
                case 240: case 242: case 246: case 247:
                    world.Focus(0,0); world.Size=zoom=narrow ? 19 : 9;
                    world.Refresh(45); world.Refresh(1.3f);
                    var wildlife=world.transform.Find("Woodland visitor");
                    if(!wildlife || !wildlife.gameObject.activeSelf) throw new Exception("Missing woodland visitor");
                    world.Focus(wildlife.position.x,-wildlife.position.z);
                    zoom=world.Size=2.65f;
                    break;
                case 241: Shot("Hare"); break;
                case 243:
                    Shot("Fox");
                    break;
                case 248: Shot("Troll"); break;
                case 249: world.Refresh(1.5f); Shot("TrollAwake"); break;
                case 250:
                    world.Refresh(10);
                    if(world.transform.Find("Woodland visitor").gameObject.activeSelf) throw new Exception("Visitor lingered");
                    StartValley();
                    StartTutorial(Lesson.Iron);
                    toast="";
                    break;
                case 252: Shot("IronLesson"); break;
                case 253:
                    if(!town.Equip(Gear.Pickaxe)) throw new Exception("Lesson pickaxe");
                    Advance(36);
                    town.Suspend(1);
                    if(town.NextOrder().Site!=1 || !Personal) throw new Exception("Council focus");
                    Open(Panel.Council);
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
                    if(!town.UnloadOre() || !town.Refine() || !town.Recycle() || !town.Equip(Gear.Hammer) || !town.Upgrade())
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
                    StartValley();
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
                    StartValley();
                    TakeCharge(false);
                    toast="";
                    if(!town.Place(Kind.Cottage,-5,0)) throw new Exception("Cottage site");
                    SelectSite(1,true);
                    world.Size=zoom=2.7f;
                    Deselect();
                    FrameWorkshop(-5,-.5f,3.25f);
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
                case 279: Shot("FinishedCottage"); break;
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
                            if(!piece.GetComponent<MeshRenderer>().enabled) throw new Exception("Hidden "+part);
                            foreach(var vertex in piece.GetComponent<MeshFilter>().sharedMesh.vertices)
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
                    var mesh=model.GetComponent<MeshFilter>().sharedMesh;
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
                    var carried=model.parent.Find("Timber");
                    if(sampleIndex>=8 && (Vector3.Dot(model.right,carried.right)<.999f ||
                        Vector3.Distance(model.InverseTransformPoint(carried.position),new Vector3(0,.64f,.245f)*.95f)>.045f))
                        throw new Exception("Timber lost grip");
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
