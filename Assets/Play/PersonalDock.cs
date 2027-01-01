using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        readonly List<NearbyActionTarget> nearbyWork=new();
        NearbyActionTarget? suggestion, markedWork, chosenWork;
        float focusSince;
        bool choosingTarget, drewWork;
        int choiceStart, pressGeneration;

        bool InWorkView(int x,int z)
        {
            var p=world.View.WorldToScreenPoint(world.Ground(x,z));
            var h=HudPoint(p);
            return p.z>0 && h.x>8 && h.x<W-8 && h.y>72 && h.y<H-85 &&
                (!TouchControls || Vector2.Distance(h,StickCentre)>62);
        }

        void ClearSuggestion()
        {
            if(markedWork.HasValue && world && !resourceCell.HasValue && gardenTool==PlotKind.Walk && tool==Tool.Inspect)
                world.HideGarden();
            markedWork=suggestion=null;
            choosingTarget=false;
            choiceStart=0;
        }

        void MarkWork(NearbyActionTarget t)
        {
            if(markedWork==t) return;
            markedWork=t;
            var plant=t.CropPlot ?? t.Tree;
            world.ShowSpot(plant?.GX ?? Town.Fine(t.X),plant?.GZ ?? Town.Fine(t.Z),
                t.CropPlot!=null ? PlotKind.Harvest : t.Tree!=null ? PlotKind.Fell : PlotKind.Gather,t.Ready);
        }

        static string WorkVerb(NearbyActionTarget t) =>
            t.IsFish ? "Fish" : t.CropPlot!=null ? "Harvest" : t.Patch!=null ? "Pick seeds" :
            "Cut "+t.Tree.Species.ToString().ToLowerInvariant();

        void FieldSubject(float x,float y,MarkArt art,Crop crop)
        {
            if(crop!=Crop.None && crop!=Crop.Wheat)
            {
                for(int i=0;i<GemMine.Levels;i++)
                {
                    if(Town.RootCrop(i)!=crop) continue;
                    rootDrawers??=Illustration("RootDrawers",t=>rootDrawers=t);
                    if(rootDrawers)
                    {
                        ProduceArt(i,new Rect(x,y+3,40,34));
                        return;
                    }
                    break;
                }
                art=MarkArt.Gather;
            }
            ActionIcon(x,y,40,art);
        }

        sealed class FieldBadge : VisualElement
        {
            public FieldBadge() => AddToClassList("field-badge");
        }

        sealed class FieldMedallion : VisualElement
        {
            public FieldMedallion() => AddToClassList("field-medallion");
        }

        sealed class FieldSpark : VisualElement
        {
            public FieldSpark() => AddToClassList("field-spark");
        }

        // A ready verb and its consequence share one target. Drop the badge before wrapping text.
        void FieldCommand(Rect r,string verb,string detail,MarkArt art,Crop crop=Crop.None,int gem=-1,bool enabled=true)
        {
            ActionPlate(r,enabled && r.Contains(pointer),enabled);
            float mid=r.center.y-1.5f;
            float left=r.x+6,span=r.width-12;
            float verbWidth=Measure(verb,20,600).x;
            float needed=Max(verbWidth,detail==null ? 0 : Measure(detail,14,600).x);
            // Single-line actions already show the subject in the selection heading.
            if(detail!=null && needed<=r.width-64)
            {
                Visual<FieldBadge>(new Rect(r.x+8,mid-22,44,44));
                if(gem>=0) GemIcon(gem,r.x+30,mid,40,true);
                else FieldSubject(r.x+10,mid-20,art,crop);
                left=r.x+54;
                span=r.width-64;
                if(enabled && r.width>=205 && needed<=span-34)
                {
                    span-=34;
                    Visual<FieldSpark>(new Rect(r.xMax-44,mid-8,28,16));
                }
            }
            else if(enabled && detail==null && needed<=r.width-100)
            {
                Visual<FieldSpark>(new Rect(r.x+16,mid-8,28,16));
                Visual<FieldSpark>(new Rect(r.xMax-44,mid-8,28,16));
            }
            int size=verbWidth<=span ? 20 : 16;
            Label(left,mid-(detail==null ? 15 : 26),span,30,verb,size,true,enabled ? Ink : Cream,titleFont);
            if(detail!=null) Label(left,mid+1,span,21,detail,14,true,enabled ? Ink : Cream);
        }

        // The hit element is replaced when its subject changes, even for two identical labels.
        bool WorkButton(Rect r,string title,NearbyActionTarget t,bool primary,string result=null)
        {
            if(PhoneField && primary)
            {
                var art=t.IsFish ? MarkArt.Fish : t.CropPlot!=null ? MarkArt.Wheat :
                    t.Patch!=null ? MarkArt.Seed : MarkArt.Axe;
                FieldCommand(r,title,result,art,t.CropPlot?.Crop ?? Crop.None);
            }
            else if(t.IsFish && !PhoneField) DockKey(r,MarkArt.Fish,TouchControls ? title : title+"  [F]");
            else WorkPlate(r,title,primary,result);
            return ActionAt(r,title,subject:t) && !steering && !pinching && !dragging && stickInput==Vector2.zero;
        }

        void WorkPlate(Rect r,string title,bool primary,string result)
        {
            ActionPlate(r,r.Contains(pointer),primary);
            string caption=primary && !fieldKit && !TouchControls ? title+"  [F]" : title;
            if(fieldKit && result!=null)
            {
                Label(r.x+2,r.y+4,r.width-4,32,caption,14,true,Ink);
                Label(r.x+3,r.y+35,r.width-6,38,result,13,true,Ink);
            }
            else if(result==null) Label(r.x,r.y,r.width,r.height,caption,16,true,primary ? Ink : Cream);
            else
            {
                Label(r.x,r.y+4,r.width,29,caption,18,true,Ink);
                Label(r.x,r.y+30,r.width,24,result,14,true,Ink);
            }
        }

        void ChooseWork(float x,float y,float width)
        {
            int count=nearbyWork.Count;
            if(choiceStart>=count) choiceStart=0;
            int rows=Min(3,count-choiceStart);
            float row=Max(50,46/scale+4);
            float top=y-row*(rows+1);
            HudPanel(x,top,width,y-top+4);
            for(int i=0;i<rows;i++)
            {
                var t=nearbyWork[choiceStart+i];
                var ground=t.CropPlot is Plot crop ? world.Ground(Town.FineCentre(crop.GX),Town.FineCentre(crop.GZ)) :
                    world.Ground(t.X,t.Z);
                var point=HudPoint(world.View.WorldToScreenPoint(ground));
                string number=(choiceStart+i+1).ToString();
                if(point.y<top || point.x<x-14)
                {
                    Box(new Rect(point.x-13,point.y-13,26,26),Ink,12);
                    Label(point.x-13,point.y-13,26,26,number,15,true,Gold);
                }
                if(WorkButton(new Rect(x+6,top+4+i*row,width-12,row-4),number+"   "+(t.CropPlot?.Crop.ToString() ?? WorkVerb(t)),t,false))
                {
                    ClearWorldChoice();
                    resourceCell=new Vector2Int(t.X,t.Z);
                    selectedTree=t.Tree;
                    chosenWork=t;
                    MarkWork(t);
                    return;
                }
            }
            if(count>3 && Button(x+6,y-row+3,width/2-8,"Next",size:15,h:row-4))
                choiceStart=choiceStart+3<count ? choiceStart+3 : 0;
            if(Button(x+width/2+2,y-row+3,width/2-8,"Cancel",size:15,h:row-4)) ClearWorldChoice();
        }

        bool fieldKit;
        bool TwoKitCommands => town.SoloJourney;
        float KitPitch=>TwoKitCommands ? (DockWidth-80)/2 : (DockWidth-2)/3;

        sealed class KitSurface : VisualElement
        {
            public KitSurface() => generateVisualContent+=context=>
            {
                var pen=context.painter2D;
                float right=contentRect.width-2;
                float rise=contentRect.height-148;
                pen.fillColor=FjordInk;
                pen.strokeColor=Brass;
                pen.lineWidth=1.6f;
                pen.BeginPath();
                pen.MoveTo(new Vector2(2,rise+80));
                // Stick centre in this surface is (67,80 + rise). Follow its circle,
                // then share horizontal tangents at the saddle and the rail.
                pen.BezierCurveTo(new Vector2(2,rise+44.1f),new Vector2(31.1f,rise+15),new Vector2(67,rise+15));
                pen.BezierCurveTo(new Vector2(84,rise+15),new Vector2(91,rise+20),new Vector2(108,rise+20));
                pen.BezierCurveTo(new Vector2(133,rise+20),new Vector2(143,2),new Vector2(178,2));
                pen.LineTo(new Vector2(right-22,2));
                pen.BezierCurveTo(new Vector2(right,2),new Vector2(right,14),new Vector2(right,28));
                pen.LineTo(new Vector2(right,rise+126));
                pen.BezierCurveTo(new Vector2(right,rise+143),new Vector2(right-6,rise+145),new Vector2(right-20,rise+145));
                pen.LineTo(new Vector2(67,rise+145));
                pen.BezierCurveTo(new Vector2(31.1f,rise+145),new Vector2(2,rise+115.9f),new Vector2(2,rise+80));
                pen.ClosePath();
                pen.Fill();
                pen.Stroke();
            };
        }

        void KitFrame(float rise=0)
        {
            if(!TouchControls || DockLeft>150) HudPanel(DockLeft-5,H-148-rise,DockWidth+7,142+rise);
            else
            {
                Visual<KitSurface>(new Rect(3,H-150-rise,W-6,148+rise));
                zones.Add(new Rect(3,H-130,W-6,126));
            }
            zones.Add(new Rect(DockLeft,H-150-rise,DockWidth,146+rise));
            Rule(DockLeft,H-82,DockWidth-(fieldKit ? 77 : 6));
        }

        Rect KitAction => new Rect(W-84,H-(TwoKitCommands ? 114 : 155),77,77);

        void KitMedallion(Rect hit,bool enabled)
        {
            var face=new Rect(hit.x+2,hit.y+2,hit.width-4,hit.height-4);
            if(enabled) Visual<FieldMedallion>(face);
            else Box(face,Pine,face.width/2);
        }

        void DockKey(Rect hit,MarkArt icon,string caption)
        {
            if(fieldKit) KitMedallion(hit,true);
            else ActionPlate(hit,hit.Contains(pointer),true);
            float size=fieldKit ? 44 : 36;
            ActionIcon(hit.center.x-size/2,hit.y+(fieldKit ? 5 : 0),size,icon);
            Label(hit.x,hit.y+(fieldKit ? 45 : 34),hit.width,22,caption,fieldKit ? 15 : 14,true,Ink);
        }

        void SelectionHeading(float x,float y,float width,MarkArt icon,string title,string note,Crop crop=Crop.None)
        {
            // Leave room for the curve under the left shoulder of the portrait header.
            float span=Min(width-84,156);
            float left=x+(width-span+62)/2;
            Outline(new Rect(left-58,y+4,46,46),Pine,Brass,23);
            FieldSubject(left-55,y+7,icon,crop);
            Label(left,y,span,25,title,18,true,Gold,titleFont);
            Label(left,y+23,span,32,note,14,true,Cream);
        }

        // Repeat the dial's brass rim on the smaller painted field icons.
        static readonly Color Enamel=new Color32(20,54,67,255), SeaGlass=new Color32(93,165,157,255);
        void FieldIcon(float cx,float cy,float size,MarkArt art)
        {
            float radius=size/2;
            Visual<FieldBadge>(new Rect(cx-radius,cy-radius,size,size));
            ActionIcon(cx-radius+1,cy-radius+1,size-2,art);
        }

        // Expand a visible face to include the satin artwork's clear margins.
        static Rect SatinTarget(float x,float y,float width,float height) =>
            new Rect(x-2,y-1,width+4,height+5);

        static Rect FieldRow(float x,float y,float width,float height=70) =>
            SatinTarget(x+8,y+8,width-16,height-16);

        bool PhoneField => TouchControls && panel==Panel.Map && MeadowControls;
        string FieldBook => !PhoneField ? "Actions" : town.SoloJourney ? "Overview" : "Ledger";

        // The three hit rectangles stay put when the shelf above them changes.
        bool FieldShortcuts()
        {
            float x=DockLeft,width=DockWidth,pitch=(width-8)/3;
            HudPanel(x,H-80,width,73);
            bool Key(int index,MarkArt art,string name)
            {
                var hit=new Rect(x+5+pitch*index,H-75,pitch-2,62);
                if(index>0) Box(new Rect(hit.x-1,hit.y+10,1,42),Moss,0);
                FieldIcon(hit.center.x,hit.y+21,42,art);
                Label(hit.x,hit.y+41,hit.width,21,name,15,true,Cream,titleFont);
                return ActionAt(hit,name);
            }
            if(panel==Panel.Cave)
            {
                if(Key(0,MarkArt.Pack,"Pack")) InspectMine(MinePage.Runa);
                else if(Key(1,MarkArt.Tools,"Actions")) InspectMine(MinePage.Actions);
                else if(Key(2,MarkArt.Compass,"Chart")) InspectMine(MinePage.Chart);
                else return false;
                return true;
            }
            if(Key(0,MarkArt.Pack,"Pack")) { Open(Panel.Pack); return true; }
            bool build=Key(1,MarkArt.Tools,"Build");
            if(!build && !Key(2,town.SoloJourney ? MarkArt.Home : MarkArt.Hall,FieldBook)) return false;
            ClearWorldChoice();
            skyMenu=choosingWork=false;
            neighbourPage=-1;
            if(build && town.FoundedVillage) ExecuteMap(MapCommand.Build,0);
            else trailPage=build ? TrailPage.Build : TrailPage.Actions;
            return true;
        }

        // Leave movement and work as separate choices, even for an unreachable target.
        Rect FieldSelection(MarkArt icon,string title,string note,bool landing=false,Crop crop=Crop.None)
        {
            float x=DockLeft,w=DockWidth,y=H-256;
            HudPanel(x,landing ? y-52 : y,w,landing ? 228 : 176);
            SelectionHeading(x,y+3,w,icon,title,note,crop);
            if(landing && Button(x+6,y-45,w-12,"Harbour",size:16,h:46))
            {
                ClearWorldChoice();
                OpenHarbour();
            }
            if(Button(x+6,y+61,w/2-8,"Walk here",size:15,h:48) && resourceCell is Vector2Int cell)
            {
                ClearWorldChoice();
                Notice(town.MoveTo(cell.x,cell.y));
            }
            if(Button(x+w/2+2,y+61,w/2-8,"Cancel",size:15,h:48)) ClearWorldChoice();
            return SatinTarget(x+8,y+113,w-16,55);
        }

        bool DockCommands(out Rect hit)
        {
            float x=DockLeft,y=H-75,buttons=inlineWork ? 376 : narrow ? 101 : 119;
            hit=fieldKit ? KitAction : new Rect(x+buttons+5,y-1,DockWidth-buttons-10,Max(60,44/scale));
            if(CommandSlot(x+(fieldKit ? 0 : 5),y,MarkArt.Pack,"Pack"))
            {
                ClearWorldChoice();
                Open(Panel.Pack);
                return true;
            }
            if(!CommandSlot(x+(fieldKit ? KitPitch : narrow ? 55 : 63),y,MarkArt.Tools,"Actions")) return false;
            ClearWorldChoice();
            skyMenu=choosingWork=false;
            neighbourPage=-1;
            trailPage=TrailPage.Actions;
            return true;
        }

        void PersonalDock(string activity,bool inspect=false)
        {
            if(!PhoneField && !inspect && town.SoloJourney && MeadowControls && DockLeft<=150)
            {
                fieldKit=stackedWork=true;
                KitFrame();
            }
            float x=DockLeft,width=DockWidth,y=H-80;
            bool settled=!paused && !pinching && !steering && !dragging && stickInput==Vector2.zero && !skyMenu;
            NearbyActionTarget? action=null;
            bool crowd=false;
            if(inspect || (!WalkingHud && settled && !town.HasTarget && town.CanArrangePack && !town.Independent &&
                !town.PersonalCast && !town.AtFire && !town.AtPost && !town.AtInn &&
                pickedNeighbour==null && !choosingWork && neighbourPage<0 && site<0))
            {
                drewWork=true;
                if(inspect && resourceCell is Vector2Int cell)
                    action=chosenWork?.CropPlot!=null ? town.PreviewCrop(chosenWork.Value.CropPlot) :
                        chosenWork?.Patch!=null ? town.PreviewPatch(chosenWork.Value.Patch) :
                        selectedTree!=null ? town.PreviewTree(selectedTree) : town.PreviewBank(cell.x,cell.y);
                else
                {
                    town.NearbyActions(nearbyWork,InWorkView);
                    crowd=nearbyWork.Count>1;
                    var candidate=nearbyWork.Count==1 ? nearbyWork[0] : (NearbyActionTarget?)null;
                    if(suggestion!=candidate)
                    {
                        ClearSuggestion();
                        suggestion=candidate;
                        focusSince=Time.unscaledTime;
                    }
                    if(!crowd) choosingTarget=false;
                    if(Time.unscaledTime-focusSince>=.15f) action=candidate;
                }
                if(action.HasValue && !action.Value.IsFish) MarkWork(action.Value);
            }
            else ClearSuggestion();

            bool cutting=!WalkingHud && town.HasTarget && town.Tool==PlotKind.Fell && town.PackHarvest && !town.Independent;
            string detail=cutting && town.ChopTicks==0 ? "Walking to the tree" : activity;
            bool outOfView=action is NearbyActionTarget visible && !InWorkView(visible.X,visible.Z);
            string result=null;
            if(outOfView) detail="Bring the target back into view";
            else if(action is NearbyActionTarget ready && ready.Ready)
                result=ready.IsFish ? (ready.ToPack ? "Catch to pack" : "Catch to hall") :
                    ready.CropPlot!=null ? ready.CropPlot.Crop+" to hall" :
                    ready.Patch!=null ? "Shared seeds" :
                    ready.Tree.Logs>1 ? "Pack + ground" : "1 log to pack";
            else if(action is NearbyActionTarget t)
            {
                if(town.SoloJourney || inspect) detail=t.Issue;
                else result=t.Issue;
            }
            else if(crowd && !choosingTarget && town.SoloJourney) detail="Tap a target or choose below";
            personalTray=true;
            Rect hit=default;
            if(PhoneField && FieldShortcuts()) return;
            if(inspect)
            {
                bool landing=action is NearbyActionTarget fish && fish.IsFish &&
                    town.LandingVisible(fish.Z) && fish.X==town.LandingX(fish.Z);
                if(!PhoneField) KitFrame(landing ? 112 : 58);
                if(!PhoneField && landing && Button(x+6,H-254,width-12,"Harbour",size:16,h:47))
                {
                    ClearWorldChoice();
                    OpenHarbour();
                    return;
                }
                if(action is NearbyActionTarget target)
                {
                    var (icon,name)=target.IsFish ? (MarkArt.Fish,"Fishing spot") :
                        target.CropPlot!=null ? (MarkArt.Wheat,target.CropPlot.Crop.ToString()) :
                        target.Patch!=null ? (MarkArt.Seed,"Seed patch") :
                        (MarkArt.Axe,target.Tree.Species.ToString());
                    if(PhoneField)
                    {
                        hit=FieldSelection(icon,name,detail ?? result,landing,target.CropPlot?.Crop ?? Crop.None);
                        if(!resourceCell.HasValue) return;
                    }
                    else SelectionHeading(x,H-201,width,icon,name,detail ?? result);
                }
                if(!PhoneField)
                {
                    float row=H-139;
                    if(Button(x+6,row,width/2-8,"Walk here",size:15,h:48) && resourceCell is Vector2Int walk)
                    {
                        ClearWorldChoice();
                        Notice(town.MoveTo(walk.x,walk.y));
                        return;
                    }
                    if(Button(x+width/2+2,row,width/2-8,"Cancel",size:15,h:48)) { ClearWorldChoice(); return; }
                }
            }
            else if(PhoneField)
            {
                activityHeight=0;
                bool command=action.HasValue || crowd || cutting;
                if(command || !string.IsNullOrEmpty(detail))
                {
                    float inset=workTab ? WorkTabWidth : 0;
                    float top=y-(stackedWork && !workTab ? 70 : 0);
                    activityHeight=(command ? 70 : 0)+(string.IsNullOrEmpty(detail) ? 0 : 44);
                    HudPanel(x+inset,top-activityHeight,width-inset,activityHeight);
                    if(!string.IsNullOrEmpty(detail))
                        Label(x+inset+5,top-activityHeight,width-inset-10,44,detail,14,true,Gold);
                    hit=FieldRow(x+inset,top-70,width-inset);
                    if(crowd && choosingTarget) ChooseWork(x,top-activityHeight,width);
                }
            }
            else
            {
                activityHeight=string.IsNullOrEmpty(detail) ? 0 : 36;
                float top=(fieldKit ? H-156 : y)-activityHeight;
                if(!inlineWork && !stackedWork) HudPanel(x,top,width,H-7-top,activityHeight);
                else if(activityHeight>0) HudPanel(x,top,width,activityHeight);
                if(activityHeight>0) Label(x+4,top,width-8,activityHeight,detail,14,true,Gold);
                if(crowd && choosingTarget) ChooseWork(x,top,width);
            }
            if(!PhoneField && DockCommands(out hit)) return;
            float primary=hit.width;
            if(action is NearbyActionTarget work)
            {
                if(!work.Ready || !settled || outOfView)
                {
                    zones.Add(hit);
                    if(inspect) Outline(hit,Ink,Line,14);
                    Label(hit.x+2,hit.y,hit.width-4,hit.height,inspect ? WorkVerb(work) : result ?? WorkVerb(work),14,true,Cream);
                }
                else if(WorkButton(hit,WorkVerb(work),work,true,inspect ? null : result))
                {
                    string issue=town.StartNearbyAction(work,inspect,InWorkView);
                    ClearWorldChoice();
                    if(!string.IsNullOrEmpty(issue)) Notice(issue);
                }
            }
            else if(cutting)
            {
                if(Button(hit.x,hit.y,primary,"Stop",size:16,h:hit.height)) town.StopCutting();
            }
            else if(crowd)
            {
                if(Button(hit.x,hit.y,primary,"Choose",true,size:16,h:hit.height)) choosingTarget=!choosingTarget;
            }
            else if(!PhoneField)
            {
                DockKey(hit,MarkArt.Gather,"Gather");
                if(!ActionAt(hit,"Gather")) return;
                trailPage=TrailPage.Gather;
                skyMenu=false;
            }
        }
    }
}
