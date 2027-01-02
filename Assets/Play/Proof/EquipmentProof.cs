#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Vector2? kitPress;

        ProofAction CheckTouchKit(int step)
        {
            switch(step)
            {
                case 1:
                    var solo=Town.NewJourney(9);
                    solo.AcknowledgeMail();
                    if(!solo.LightFire(0,0)) throw new Exception("Camp setup");
                    solo.Tick(6);
                    StartValley(null,solo);
                    break;
                case 3: Shot("Rest"); break;
                case 4:
                case 6:
                    var cook=hitLayer.Q<ScreenAction>("Cook") ?? throw new Exception("Cook absent");
                    if(PhoneField)
                    {
                        var face=artLayer.Q<GamePlate>(className:"field-command");
                        if(face?.resolvedStyle.backgroundImage.texture?.name!="FieldCommand" ||
                            !artLayer.Query<FieldBadge>().ToList().Exists(b=>face.worldBound.Contains(b.worldBound.center)))
                            throw new Exception("Cook needs the ready field face and painted kit");
                        var bounds=cook.key.Item1;
                        // Compact satin face excludes transparent margins.
                        if(Mathf.Abs(bounds.xMin+2-DockLeft-8)>.1f ||
                            Mathf.Abs(DockLeft+DockWidth-bounds.xMax+2-8)>.1f ||
                            Mathf.Abs(bounds.yMin+1-(H-150)-8)>.1f ||
                            Mathf.Abs(H-80-bounds.yMax+4-8)>.1f)
                            throw new Exception("Cook needs eight visible units on all four sides");
                    }
                    var r=cook.worldBound;
                    var point=r.center;
                    foreach(float fraction in new[]{.08f,.5f,.92f})
                        if(screen.panel.Pick(new Vector2(r.x+fraction*r.width,r.center.y))!=cook)
                            throw new Exception("Cook touch bounds");
                    var mouse=new Event { type=step==4 ? EventType.MouseDown : EventType.MouseUp,button=0,mousePosition=point };
                    using(EventBase press=step==4 ? PointerDownEvent.GetPooled(mouse) : PointerUpEvent.GetPooled(mouse))
                    {
                        press.target=cook;
                        proof=false;
                        try { cook.SendEvent(press); }
                        finally { proof=true; }
                    }
                    if(step==4) kitPress=cook.key.Item1.center;
                    else kitPress=null;
                    break;
                case 5:
                    var held=hitLayer.Q<ScreenAction>("Cook");
                    var cue=held.Q(className:"press-inset");
                    if(cue==null || cue.pickingMode!=PickingMode.Ignore || cue.resolvedStyle.opacity<.9f ||
                        held.key.Item1.center!=kitPress.Value || trailPage==TrailPage.Cook)
                        throw new Exception("Expected stationary Cook pressure before release");
                    if(!held.panel.visualTree.ClassListContains("pointer-focus"))
                        throw new Exception("Pointer must not draw a second focus outline");
                    var inset=held.WorldToLocal(cue.worldBound);
                    float right=held.layout.width-inset.xMax;
                    if(Mathf.Abs(inset.xMin-4)>1 || Mathf.Abs(right-4)>1 ||
                        Mathf.Abs(inset.xMin-right)>1 || Mathf.Abs(inset.yMin-3)>1 ||
                        Mathf.Abs(held.layout.height-inset.yMax-6)>1)
                        throw new Exception($"Uneven Cook inset {inset} inside {held.layout}");
                    Shot("Held");
                    break;
                case 7:
                    if(trailPage!=TrailPage.Cook || town.KitchenTicks!=0 || town.HasTarget)
                        throw new Exception("Cook release");
                    Shot("Recipes"); break;
                case 8:
                    CloseTrail();
                    if(!town.Workers[town.Player].Add(Good.Stone,4)) throw new Exception("Supply stack");
                    GuestAction("Pack");
                    break;
                case 10: Shot("Pack"); break;
                case 11:
                    var closeKey=hitLayer.Q<ScreenAction>(className:"dismiss");
                    if((closeKey!=null)==TouchControls) throw new Exception("Solo phone Pack needs one exit");
                    if(!TouchControls)
                    {
                        var closeRim=closeKey.Q(className:"press-inset") ?? throw new Exception("Pack close feedback");
                        var rimBounds=closeKey.WorldToLocal(closeRim.worldBound);
                        if(Vector2.Distance(rimBounds.center,closeKey.layout.size/2)>1.5f ||
                            Mathf.Abs(rimBounds.width-30)>1 || Mathf.Abs(rimBounds.height-30)>1)
                            throw new Exception("Centre the circular press cue inside Pack close");
                    }
                    bool hasKey=false,hasCount=false;
                    if(!panelArt.ClassListContains("pack-arrival") || viewport.parent!=panelArt ||
                        hitLayer.Q<ScreenAction>("Split")!=null || hitLayer.Q<ScreenAction>("Move")==null)
                        throw new Exception("Pack surface and available actions");
                    panelArt.Query<UnityEngine.UIElements.Label>().ForEach(label=>
                    {
                        hasKey|=label.text=="6";
                        hasCount|=label.text=="4";
                    });
                    if(hasKey==ShowProofStick || !hasCount) throw new Exception("Shortcut or stack visibility "+hasKey+" "+hasCount);
                    var resident=town.Workers[town.Controlled];
                    int stack=Array.FindIndex(resident.Slots,item=>item.Count==4);
                    if(stack<0) throw new Exception("Missing four-stone stack");
                    GuestAction("Slot "+SlotNumber(stack+1));
                    if(resident.Selected!=stack || hitLayer.Q<ScreenAction>("Split")==null ||
                        hitLayer.Q<ScreenAction>("Slot "+SlotNumber(stack+1)).Q(className:"press-inset")!=null)
                        throw new Exception("Stack selection should enable Split");
                    Shot("Stack");
                    break;
                case 12:
                    GuestAction("Split");
                    if(TouchControls && (hitLayer.Q<ScreenAction>("Done")!=null || hitLayer.Q<ScreenAction>("Smith")!=null))
                        throw new Exception("Finish or cancel a split before leaving");
                    GuestAction("Cancel");
                    reduced=true;
                    RefreshScreen();
                    var owner=town.Workers[town.Controlled];
                    if(owner.Slots[owner.Selected].Count!=4 || !screen.parent.ClassListContains("still-controls") ||
                        !panelArt.ClassListContains("instant") || movingSlot)
                        throw new Exception("Pack cancellation or motion preference");
                    var done=hitLayer.Q<ScreenAction>("Done");
                    done.Focus();
                    using(var key=KeyDownEvent.GetPooled('x',KeyCode.X,EventModifiers.None))
                    {
                        key.target=done;
                        done.SendEvent(key);
                    }
                    if(done.panel.visualTree.ClassListContains("pointer-focus") ||
                        done.panel.focusController.focusedElement!=done)
                        throw new Exception("Keyboard should restore the focus outline");
                    Shot("StillPack");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckKitUi(int step)
        {
            void Touch(GestureType type,Vector2 point) =>
                PackInput(new ListGesture {type=type,mousePosition=point});
            switch(step)
            {
                case 1:
                    CheckSawFeed(1);
                    var sawyer=town.Workers.Find(w=>w.SiteIndex==2 && w.Task==Work.Processing && w.Product==Good.Plank);
                    if(sawyer==null) throw new Exception("Missing operator");
                    int half=sawyer.Timer/2;
                    for(int i=0;i<half;i++) town.Tick(.05f);
                    world.Refresh(.2f);
                    SelectSite(2,true);
                    break;
                case 3:
                    if(SelectedSite?.Kind!=Kind.Sawmill) throw new Exception("Missing mill");
                    Shot("Sawmill");
                    break;
                case 4:
                    StartValley(null,Town.NewJourney(9));
                    Map();
                    var packer=town.Workers[town.Controlled];
                    if(!packer.Add(Good.Stone,4) || !packer.Add(Good.Plank,2) || !packer.Add(Good.Bread,2) ||
                        !packer.Add(Good.Flour,3) || !packer.Add(Good.Grain,3,true) || !packer.AddOre(2))
                        throw new Exception("Pack preview supplies");
                    Open(Panel.Pack);
                    break;
                case 6:
                    if(InsetFixture && Screen.width==390 && Screen.height==844 &&
                        (PackColumns!=5 || listLimit!=0 || hitLayer.Q<ScreenAction>("Slot 24")==null))
                        throw new Exception("Regular portrait must show all 24 slots");
                    if(InsetFixture && (Screen.width==320 || Screen.height==390) && (PackColumns!=4 || listLimit<=0))
                        throw new Exception("Compact Pack needs larger scrolling slots");
                    if(listOwner!=Panel.Pack || viewport.panel.Pick(viewport.worldBound.center)!=viewport)
                        throw new Exception("Missing pack scroll surface");
                    Shot("Pack");
                    break;
                case 7:
                    var worker=town.Workers[town.Controlled];
                    int selected=worker.Selected;
                    var grip=new Vector2(listArea.xMax-5,listArea.y+5);
                    Touch(GestureType.MouseDown,grip);
                    Touch(GestureType.MouseDrag,grip+Vector2.up*listArea.height);
                    Touch(GestureType.MouseUp,grip+Vector2.up*listArea.height);
                    if(packOffset!=listLimit || worker.Selected!=selected) throw new Exception("Drag must only scroll");
                    break;
                case 8:
                    var last=new Vector2(listArea.x+(PackColumns==5 ? 220 : 260),listArea.yMax-38);
                    Touch(GestureType.MouseDown,last);
                    Touch(GestureType.MouseUp,last);
                    if(town.Workers[town.Controlled].Selected!=Town.PackSize-1) throw new Exception("Last pack slot");
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Move")!=null || hitLayer.Q<ScreenAction>("Split")!=null)
                        throw new Exception("Empty positions cannot move or split");
                    Shot("LastSlot");
                    break;
                case 9:
                    PackInput(new ListGesture {type=GestureType.ScrollWheel,mousePosition=listArea.center,delta=Vector2.down*40});
                    if(packOffset!=0) throw new Exception("Wheel to first row");
                    RefreshScreen();
                    var pack=town.Workers[town.Controlled];
                    int source=Array.FindIndex(pack.Slots,item=>item.Count==4);
                    int empty=Array.FindIndex(pack.Slots,item=>item.Empty);
                    GuestAction("Slot "+SlotNumber(source+1));
                    GuestAction("Split");
                    GuestAction("Slot "+SlotNumber(empty+1));
                    if(pack.Slots[source].Count!=2 || pack.Slots[empty].Count!=2) throw new Exception("Split stone");
                    GuestAction("Move");
                    GuestAction("Slot "+SlotNumber(source+1));
                    if(pack.Slots[source].Count!=4 || !pack.Slots[empty].Empty) throw new Exception("Rejoin stack");
                    GuestAction("Smith");
                    GuestAction("Dismiss");
                    if(panel!=Panel.Pack || smithChoice!=Kit.None) throw new Exception("Smith must return to Pack");
                    GuestAction("Done");
                    if(panel!=Panel.Map) throw new Exception("Done must return to the field");
                    break;
                case 10:
                    StartSettlementProof();
                    Map();
                    Open(Panel.Pack);
                    break;
                case 12:
                    Shot("Stores");
                    break;
                case 13:
                    GuestAction("Craft");
                    if(panel!=Panel.Forge) throw new Exception("Pack to forge");
                    Shot("Recipes");
                    break;
                case 14:
                    var before=town.Quote(Gear.Pickaxe);
                    GuestAction("Pickaxe");
                    if(!recipeDetail || !recipe.Equals(before) || !town.Quote(Gear.Pickaxe).Equals(before))
                        throw new Exception("Browsing a tool changed its cost");
                    Shot("Pickaxe");
                    break;
                case 15:
                    Back();
                    if(narrow)
                    {
                        if(panel!=Panel.Forge || recipeDetail) throw new Exception("Back to recipes");
                        Back();
                    }
                    if(panel!=Panel.Pack) throw new Exception("Back from Craft");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckSawFeed(int step)
        {
            if(step==1)
            {
                StartSettlementProof();
                TakeCharge(false);
                reduced=false;
                if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-8,-1))
                    throw new Exception("Dry saw placement");
                for(int i=0;i<2000 && !town.Workers.Exists(w=>w.SiteIndex==2 && w.Task==Work.Processing && w.Product==Good.Plank);i++)
                    town.Tick(.05f);
                world.Refresh(.4f);
                toast="";
            }
            if(step>65) return TimberDelivery(step);
            AdvanceFrame(1f/24);
            var lever=world.transform.Find("Sawmill/Feed lever");
            if(!lever) throw new Exception("Missing feed");
            var before=lever.localRotation;
            if(step==65)
            {
                town.Suspend(2);
                world.Refresh(.13f);
                if(before!=lever.localRotation) throw new Exception("Unstaffed feed");
                town.SetStock(Good.Plank,0);
                town.Suspend(2);
                return ProofAction.Hold;
            }
            if(step%16==0)
            {
                var sawyer=town.Workers.Find(w=>w.SiteIndex==2 && w.Task==Work.Processing && w.Product==Good.Plank);
                if(sawyer==null || Vector3.Distance(world.transform.Find(sawyer.Name).position,lever.position)>.6f)
                    throw new Exception("Operator away from lever");
                var timber=world.transform.Find("Sawmill/Delivery");
                var cut=world.transform.Find("Sawmill/Sawn timber");
                float Length(Transform part) => part.GetComponent<MeshFilter>().sharedMesh.bounds.size.x*part.localScale.x;
                bool split=cut && cut.gameObject.activeSelf;
                float raw=Length(timber), sawn=split ? Length(cut) : 0;
                if(Mathf.Abs(raw+sawn-.66f)>.002f) throw new Exception($"Mill length {raw} + {sawn}");
                if(split && (Mathf.Abs(timber.localPosition.x+raw/2)>.002f ||
                    Mathf.Abs(cut.localPosition.x-sawn/2)>.002f))
                    throw new Exception("Raw and cut timber meet at the saw");
                if(!split && (step>=48 || timber.localPosition.x+raw/2>0))
                    throw new Exception("Missing cut at blade");
                world.Refresh(0,true);
                if((cut && cut.gameObject.activeSelf) || timber.localScale!=Vector3.one)
                    throw new Exception("Park timber with reduced motion");
                if(before!=lever.localRotation) throw new Exception("Reduced feed");
                world.Refresh(.08f);
                if(before==lever.localRotation) throw new Exception("Stalled feed");
                world.Turn(1);
            }
            world.Focus(-7,-.64f);
            world.Size=narrow ? 3.45f : 1.94f;
            if(step%8==0) Shot($"Feed{step:00}");
            return ProofAction.Hold;
        }

        ProofAction TimberDelivery(int step)
        {
            if(step==66)
            {
                for(int i=0;i<1200 && town.Sites[2].ReadyCount==0;i++) Advance(.05f);
                if(town.Sites[2].ReadyCount==0) throw new Exception("No mill output");
                Advance(.15f); // First board reaches the operator.
                world.CheckOutput(town.Sites[2]);
                world.RotateMap(35);
                FrameWorkshop(-8,-1,2.4f);
                Shot("Outfeed");
            }
            if(step==67)
            {
                for(int i=0;i<1200 && town.Available(Good.Plank)==0;i++) Advance(.05f);
                if(!town.Place(Kind.Cottage,-4,5)) throw new Exception("Build with the new boards");
                var home=town.Sites[3];
                bool Approaching(Worker w) => w.SiteIndex==3 && w.Cargo==Good.Plank && w.HammerPickup==0 &&
                    Math.Abs(w.X-home.GateX)+Math.Abs(w.Z-home.GateZ)<=2;
                for(int i=0;i<1200 && !town.Workers.Exists(Approaching);i++) Advance(.05f);
                if(!town.Workers.Exists(Approaching)) throw new Exception("Carrying to the cottage");
                world.VerifyTimber(Good.Plank);
                FrameWorkshop(home.GateX,home.GateZ,2.4f);
                Shot("Haul");
            }
            if(step==71) return ProofAction.Finish;
            if(step>=68)
            {
                var home=town.Sites[3];
                if(step==68)
                    for(int i=0;i<600 && home.Planks==0;i++) Advance(.05f);
                if(step==70)
                {
                    for(int i=0;i<600 && home.Progress<.55f;i++) Advance(.05f);
                    world.VerifyFrameLift(3);
                    if(!Save()) throw new Exception("Save during lift");
                    town.Suspend(3);
                    world.Refresh(.05f);
                    world.VerifyBoardStack(3,1);
                    StartValley(saved);
                    home=town.Sites[3];
                    world.Refresh(0);
                    world.VerifyFrameLift(3);
                    for(int i=0;i<600 && home.Progress<.62f;i++) Advance(.05f);
                }
                if(step==69) Advance(.45f);
                if(step==68) world.CheckRelease(3);
                if(step==70 && home.Stage!=2) throw new Exception("Missing frame");
                world.VerifyBoardStack(3,1,raised:step==70);
                FrameWorkshop(home.GateX,home.GateZ,2.2f);
                Shot(step==68 ? "Delivery" : step==69 ? "Stack" : "Frame");
            }
            return ProofAction.Hold;
        }

        ProofAction CheckEquipment()
        {
            switch(frame)
            {
                case 350:
                    StartSettlementProof();
                    TakeCharge(false);
                    reduced=false;
                    if(!town.Place(Kind.Woodcutter,-7,4) || !town.Place(Kind.Sawmill,-8,-1))
                        throw new Exception("Dry saw shed placement");
                    for(int i=0;i<1200 && !town.Workers.Exists(w=>w.Task==Work.Processing && w.Product==Good.Plank);i++)
                        Advance(.05f);
                    var lever=world.transform.Find("Sawmill/Treadle");
                    var blade=world.transform.Find("Sawmill/Blade");
                    if(!lever || !blade || world.transform.Find("Sawmill/Waterwheel")) throw new Exception("Dry saw drive");
                    var rest=lever.localRotation;
                    var stroke=blade.localPosition;
                    world.Refresh(.12f,true);
                    if(rest!=lever.localRotation || stroke!=blade.localPosition) throw new Exception("Moving reduced treadle");
                    world.Refresh(.12f);
                    if(rest==lever.localRotation || stroke==blade.localPosition) throw new Exception("Idle treadle");
                    FrameWorkshop(-8,-1.5f,3.25f);
                    toast="";
                    Shot("TreadleMill");
                    return ProofAction.Hold;
                case 351:
                    StartSettlementProof();
                    TakeCharge(false);
                    Deselect();
                    toast="";
                    // Staged cast view. Compare the same eight rigs and camera scale.
                    for(int i=0;i<8;i++)
                    {
                        var actor=town.Workers[i];
                        float along=(i-3.5f)*.281f;
                        actor.X=2+along;
                        actor.Z=3+along;
                        actor.OffsetX=actor.OffsetZ=0;
                        actor.Task=Work.Out;
                        actor.SetPreviousFoot(actor.X+.04f, actor.Z-.04f);
                    }
                    // Let the visual walkers catch up after placing the row.
                    world.Refresh(.35f);
                    world.Focus(2.42f,2.58f);
                    world.Size=zoom=narrow ? 3.9f : .985f;
                    for(int i=0;i<8;i++)
                    {
                        var root=world.transform.Find(town.Workers[i].Name);
                        var centre=world.View.WorldToViewportPoint(root.position+Vector3.up*.52f);
                        if(centre.x<0 || centre.x>1 || centre.y<0 || centre.y>1)
                            throw new Exception("Resident outside cast view "+root.name);
                    }
                    Shot("VillageCast");
                    return ProofAction.Hold;
                case 352:
                    StartSettlementProof();
                    town.SetStock(Good.Plank,9);
                    town.SetStock(Good.Stone,6);
                    town.Iron=1;
                    var packer=town.Workers[town.Controlled];
                    if(!town.Equip(Gear.Axe) || !town.Upgrade() || !town.Equip(Gear.Pickaxe) ||
                       !town.Equip(Gear.Hammer) || !packer.Add(Good.Log,7,true) || !packer.Add(Good.Grain,16,true) ||
                       !packer.Add(Good.Bread,3) || !packer.AddOre(8) || !packer.Add(Good.Stone,11) ||
                       !packer.Add(Good.Plank,4) || !packer.Add(Good.Flour,6) || !packer.Add(Good.Copper,2))
                        throw new Exception("Resident supplies");
                    QuickSelect(0);
                    if(packer.Gear!=Gear.Axe || !packer.IronTool) throw new Exception("Quick axe");
                    toast="";
                    Advance(.1f);
                    Shot("QuickSlots");
                    return ProofAction.Hold;
                case 353:
                    Open(Panel.Pack);
                    Shot("Backpack");
                    return ProofAction.Hold;
                case 354:
                    hallPage=narrow;
                    Shot("PackStores");
                    return ProofAction.Hold;
                case 355:
                    if(!town.MoveSlot(4,23,true) || !town.MoveSlot(1,5) || !town.SelectSlot(5) || !Save())
                        throw new Exception("Move split and save");
                    StartValley(saved);
                    var equipped=town.Workers[town.Controlled];
                    if(equipped.Selected!=5 || equipped.Equipped!=5 || equipped.Gear!=Gear.Pickaxe ||
                       !equipped.Slots[0].Iron || equipped.Slots[23].Fresh!=8 || equipped.Slots[4].Count!=8)
                        throw new Exception("Backpack checkpoint");
                    int oldSeeds=town.GrainSeeds;
                    if(!town.DepositAll() || equipped.Packed!=3 || town.GrainSeeds!=oldSeeds+16 || town.DepositAll())
                        throw new Exception("Bulk deposit and tool custody");
                    RequestVillage();
                    follow=town.Player;
                    PlayAs();
                    if(!Personal || town.Workers[town.Controlled]!=equipped || equipped.Gear!=Gear.Pickaxe || equipped.Selected!=5)
                        throw new Exception("Gear during handoff");
                    Debug.Log("VALLEY pack slots, upgraded tools, split, deposit, restore and role switch passed");
                    frame=409;
                    return ProofAction.Hold;
            }
            return ProofAction.Advance;
        }
    }
}
#endif
