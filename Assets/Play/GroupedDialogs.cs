using System;
using UnityEngine;
using UnityEngine.UIElements;
using Control = UnityEngine.UIElements.Button;
using TextLabel = UnityEngine.UIElements.Label;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool GroupedPanel => panel is Panel.Settings or Panel.StartOver or Panel.Remove or Panel.Quit;
        PanelSettings dialogSettings;
        VisualElement dialogRoot;
        Panel? shownDialog;
        (float,float,float,Vector2) dialogLayout;
        TextLabel saveStatus;
        Control restoreButton;
        ValleySave displayedSave;
        string displayedNotice;

        void OnDestroy()
        {
            if(!dialogSettings) return;
            Destroy(dialogSettings.themeStyleSheet);
            Destroy(dialogSettings);
        }

        void CreateDialogSurface()
        {
            dialogSettings=ScriptableObject.CreateInstance<PanelSettings>();
            dialogSettings.scaleMode=PanelScaleMode.ConstantPixelSize;
            dialogSettings.themeStyleSheet=ScriptableObject.CreateInstance<ThemeStyleSheet>();
            var host=new GameObject("Valley interface");
            host.transform.SetParent(transform);
            host.SetActive(false);
            var document=host.AddComponent<UIDocument>();
            document.panelSettings=dialogSettings;
            host.SetActive(true);
            var documentRoot=document.rootVisualElement;
            documentRoot.StretchToParentSize();
            documentRoot.pickingMode=PickingMode.Ignore;
            documentRoot.styleSheets.Add(Resources.Load<StyleSheet>("Dialogs"));
            CreateScreen(documentRoot);
            dialogRoot=Layer(documentRoot);
        }

        void SyncDialog()
        {
            if(!GroupedPanel)
            {
                if(shownDialog.HasValue) ClearDialog();
                return;
            }
            if(scale<=0) return;
            var layout=(W,H,scale,hudOrigin);
            if(shownDialog!=panel || dialogLayout!=layout)
            {
                if(dialogRoot==null) CreateDialogSurface();
                ClearDialog();
                shownDialog=panel;
                dialogLayout=layout;
                BuildDialog();
            }
            if(saveStatus!=null)
            {
                string notice=ShowingNotice ? toast : "";
                if(displayedSave==saved && displayedNotice==notice) return;
                displayedSave=saved;
                displayedNotice=notice;
                restoreButton.SetEnabled(saved!=null);
                saveStatus.text=ShowingNotice ? toast :
                    saved==null ? "Autosave every minute of valley time" : "Last save   /   "+saved.When;
            }
        }

        void ClearDialog()
        {
            dialogRoot.Clear();
            shownDialog=null;
            saveStatus=null;
            restoreButton=null;
            displayedSave=null;
            displayedNotice=null;
        }

        static VisualElement Part(VisualElement parent,string style)
        {
            var item=new VisualElement();
            item.AddToClassList(style);
            parent.Add(item);
            return item;
        }

        TextLabel Caption(VisualElement parent,string text,int size,string style=null)
        {
            var label=new TextLabel(text) { pickingMode=PickingMode.Ignore };
            label.AddToClassList("caption");
            if(style!=null) label.AddToClassList(style);
            label.style.unityFont=lettering;
            label.style.fontSize=size;
            parent.Add(label);
            return label;
        }

        Image Artwork(VisualElement parent,Texture2D sheet,Rect crop)
        {
            var image=new Image { image=sheet, scaleMode=ScaleMode.StretchToFill,
                pickingMode=PickingMode.Ignore, sourceRect=crop };
            parent.Add(image);
            return image;
        }

        Control Face(VisualElement parent,string name,Action action)
        {
            var owner=panel;
            var button=new Control(()=> { if(panel==owner) action(); }) { name=name };
            button.AddToClassList("face");
            parent.Add(button);
            return button;
        }

        void ActionArt(Control button,bool primary)
        {
            float v=!primary ? 2 : panel==Panel.Settings ? 202 : 302;
            Artwork(button,carved,new Rect(322,v,340,96)).AddToClassList("middle");
            Artwork(button,carved,new Rect(300,v,24,96)).AddToClassList("left");
            Artwork(button,carved,new Rect(660,v,24,96)).AddToClassList("right");
        }

        Control DialogAction(VisualElement parent,string text,Action action,bool primary=false,int size=17)
        {
            var button=Face(parent,text,action);
            ActionArt(button,primary);
            Caption(button,text,size);
            if(parent.childCount==1) button.AddToClassList("leading");
            return button;
        }

        void BuildDialog()
        {
            bool settings=panel==Panel.Settings;
            bool columns=settings && playing && !narrow;
            float width=columns ? 666 : narrow ? 330 : 450;
            float height=panel==Panel.Remove ? 350 : !settings ? 230 : playing && !columns ? 636 : 470;
            // Keep the frame within the safe area even on a square window.
            float unit=Mathf.Min(scale,H*scale/(height+70));
            dialogSettings.scale=unit;
            if(!playing)
            {
                var view=new Image { image=TitlePainting, scaleMode=ScaleMode.ScaleAndCrop };
                view.StretchToParentSize();
                dialogRoot.Add(view);
            }
            Part(dialogRoot,"shade").StretchToParentSize();
            var body=Part(dialogRoot,"dialog");
            body.style.width=width;
            body.style.height=height;
            body.style.left=(hudOrigin.x+W*scale/2)/unit-width/2;
            body.style.top=(hudOrigin.y+H*scale/2)/unit-height/2;
            string heading=panel switch {
                Panel.Settings=>"Settings", Panel.StartOver=>"New valley",
                Panel.Remove=>town.Sites[site].Complete ? "Demolish building" : "Cancel build", _=>"Quit"
            };
            var title=Caption(body,heading,settings ? 29 : narrow ? 21 : 25,"heading");
            if(settings) Caption(body,VersionLabel,14,"version");
            else title.style.top=17;
            var close=Face(body,"Close",Back);
            close.AddToClassList("close");
            Artwork(close,carved,new Rect(2,2,100,96)).StretchToParentSize();
            Caption(close,"×",24);
            if(settings) SettingsContent(body,columns);
            else ConfirmationContent(body);
        }

        void Group(VisualElement parent,string title)
        {
            var group=Part(parent,"group");
            Caption(group,title,13);
            Part(group,"rule");
        }

        void SettingRow(VisualElement parent,string title,Func<bool> read,Action toggle)
        {
            var row=Face(parent,title,toggle);
            Caption(row,title,18,"option");
            var track=Part(row,"track");
            var paint=Artwork(track,carved,new Rect(106,202,190,96));
            paint.StretchToParentSize();
            var state=Caption(track,"",16);
            var knob=Part(track,"knob");
            void Refresh()
            {
                bool on=read();
                paint.sourceRect=new Rect(106,on?202:2,190,96);
                paint.tintColor=on ? Color.white : new Color(.72f,.75f,.8f);
                track.style.flexDirection=on ? FlexDirection.Row : FlexDirection.RowReverse;
                knob.style.backgroundColor=on ? (Color)new Color32(240,213,158,255) : (Color)new Color32(147,164,173,255);
                state.text=on?"On":"Off";
            }
            row.clicked+=Refresh;
            Refresh();
        }

        void SettingsContent(VisualElement body,bool columns)
        {
            var layout=Part(body,columns?"columns":"stack");
            var options=columns ? Part(layout,"column") : layout;
            if(columns) options.AddToClassList("leading");
            Group(options,"AUDIO");
            SettingRow(options,"Music",()=>music,()=>TogglePreference("music",ref music));
            SettingRow(options,"Nature sounds",()=>nature,()=>TogglePreference("nature",ref nature));
            Group(options,"CONTROLS");
            SettingRow(options,"Reduce motion",()=>reduced,()=>TogglePreference("less-motion",ref reduced));
            SettingRow(options,"Reverse wheel zoom",()=>reverse,()=>TogglePreference("reverse",ref reverse));
            Group(options,"VILLAGE");
            SettingRow(options,"Automatic building",()=>playing ? town.Planning : autoBuild,()=>
            {
                if(!playing) autoBuild=!autoBuild;
                else if(!town.SetPlanning(!town.Planning)) Notice("Choose a steward in Council.");
            });
            if(playing)
            {
                var saves=columns ? Part(layout,"column") : layout;
                Group(saves,"CHECKPOINT");
                saveStatus=Caption(saves,"",16,"status");
                var buttons=columns ? saves : Part(saves,"pair");
                DialogAction(buttons,"Save now",()=> { if(Save()) Notice("Valley saved"); });
                if(columns) buttons.AddToClassList("saves");
                restoreButton=DialogAction(buttons,"Restore save",()=> { if(saved!=null) StartValley(saved); });
                DialogAction(saves,"Save and return to title",()=>
                {
                    if(!Save()) return;
                    ClearScene();
                    Open(Panel.Title);
                });
            }
            var footer=Part(body,"footer");
            DialogAction(footer,"About & roadmap",OpenRoadmap,size:narrow?15:17);
            DialogAction(footer,playing?"Resume valley":"Back",Back,true,playing ? 17 : 20);
        }

        string RemovalSummary(Site s)
        {
            int planks=s.Planks,goods=s.ReadyCount+s.Baskets;
            foreach(int count in s.Stores) goods+=count;
            foreach(var chest in s.Chests)
            {
                if(chest.Built) planks++;
                if(s.Floor[chest.Cell]==Furnishing.Store)
                    foreach(var item in chest.Slots) goods+=item.Count;
            }
            int residents=town.Workers.FindAll(w=>town.HomeOf(w)==s).Count;
            int workers=town.Workers.FindAll(w=>(w.SiteIndex==site && w.Task is not (Work.Visit or Work.Sleeping or Work.Rest)) ||
                (w.Face>=0 && (w.Face==s.HutFace || w.Face==s.HarvestFace))).Count;
            string action=s.Complete ? "Dismantle" : "Cancel";
            return $"{action} {s.Kind}?\nBeds in use {residents} · Staff released {workers}\n"+
                $"Planks {planks} · Stone {s.Stones}\nStored items {goods}"+(s.Furnished ? " · 1 furniture set" : "")+
                "\nWorkers haul from the gate."+
                (town.Planning ? "\nSteward waits a day to replace it." : "");
        }

        void ConfirmationContent(VisualElement body)
        {
            bool removal=panel==Panel.Remove;
            var building=removal ? town.Sites[site] : null;
            bool blocked=removal && (site==0 || building.HasBelongings);
            string message=panel==Panel.StartOver ? "Replace your saved settlement with a new valley?" :
                !removal ? "Leave Beyond the Hills?" :
                site==0 ? "The village hall is protected." :
                blocked ? "Empty the private chests first.\n\nGuide Runa inside and move your belongings into her pack. Public goods will be crated at the gate." :
                RemovalSummary(building);
            var description=Caption(body,message,removal ? 17 : 19,"message");
            if(removal) description.style.height=194;
            var footer=Part(body,"footer");
            if(blocked && site>0)
                DialogAction(footer,"Visit chest",()=>
                {
                    if(!GuideForRecovery()) return;
                    SelectSite(town.Sites.IndexOf(building),false);
                    if(town.AtDoor(building)) EnterRoom(building);
                    else Notice(town.MoveTo(building.X,building.Z+1));
                });
            else DialogAction(footer,"Go back",Back);
            DialogAction(footer,"Confirm",()=>
            {
                if(panel==Panel.Quit) Application.Quit();
                else if(panel==Panel.StartOver) Open(Panel.Maps);
                else if(site>=0 && site<town.Sites.Count && town.Sites[site]==building && !building.HasBelongings)
                {
                    if(!building.Complete) town.Cancel(site);
                    else if(!town.Demolish(site)) Notice("Cannot demolish this workshop yet.");
                    Deselect();
                    Map();
                }
            },true).SetEnabled(!blocked);
        }
    }
}
