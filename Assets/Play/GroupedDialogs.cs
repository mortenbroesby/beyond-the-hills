using System;
using UnityEngine;
using UnityEngine.UIElements;
using Control = UnityEngine.UIElements.Button;
using TextLabel = UnityEngine.UIElements.Label;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool SettingsPage => panel is Panel.Settings or Panel.Scenarios or Panel.Lighting;
        bool GroupedPanel => SettingsPage || panel is Panel.StartOver or Panel.Remove or Panel.Quit;
        Panel settingsOrigin,confirmationOrigin;

        bool cameraSettings,workBeforeSettings;
        void Settings()
        {
            settingsOrigin=panel;
            cameraSettings=playing && (panel==Panel.Room || panel==Panel.Map && (town.SoloJourney || CanTurnMap));
            workBeforeSettings=choosingWork;
            Open(Panel.Settings);
        }

        void ResumeSettingsOrigin()
        {
            Open(settingsOrigin);
            choosingWork=workBeforeSettings;
        }

        void RotateFromSettings(int direction)
        {
            ResumeSettingsOrigin();
            if(panel==Panel.Room) world.TurnRoom(direction);
            else TurnView(direction);
        }

        void ConfirmFrom(Panel confirmation)
        {
            confirmationOrigin=panel;
            Open(confirmation);
        }

        void CloseDialog()
        {
            switch(panel)
            {
                case Panel.Lighting: case Panel.Scenarios: Open(Panel.Settings); break;
                case Panel.Settings: ResumeSettingsOrigin(); break;
                case Panel.StartOver: Open(confirmationOrigin); break;
                case Panel.Quit: Open(confirmationOrigin); break;
                case Panel.Remove: Map(); break;
            }
        }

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
            ReleaseSkiff();
            ReleasePortraits();
            if(InFilm) riverFilm.Destroy();
            if(lanternGlass) Destroy(lanternGlass);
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
            documentRoot.styleSheets.Add(Resources.Load<StyleSheet>("SatinControls"));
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
                    saved==null ? "Autosave every minute of valley time" : SavedValleyLabel+"\nSaved "+saved.When;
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
            label.style.unityFont=style=="heading" ? titleFont : lettering;
            label.style.fontSize=size;
            parent.Add(label);
            return label;
        }

        Control Face(VisualElement parent,string name,Action action)
        {
            var owner=panel;
            var button=new Control { name=name };
            button.clicked+=()=>
            {
                if(panel==owner && button.panel!=null) action();
            };
            button.AddToClassList("face");
            FocusCue(button);
            parent.Add(button);
            return button;
        }

        Control DialogAction(VisualElement parent,string text,Action action,bool primary=false,int size=17)
        {
            var button=Face(parent,text,action);
            button.AddToClassList(!primary ? "secondary" : SettingsPage ? "primary" : "warning");
            Caption(button,text,size);
            if(parent.childCount==1) button.AddToClassList("leading");
            return button;
        }

        void ReturnAction(VisualElement parent,string text,bool primary=true,int size=17) =>
            DialogAction(parent,text,Back,primary,size);

        const int SettingsActionGap=8;

        void BuildDialog()
        {
            bool settings=SettingsPage;
            bool scenarios=panel==Panel.Scenarios;
            bool room=settings && settingsOrigin==Panel.Room;
            bool columns=settings && !narrow && !room && !scenarios;
            float width=columns || scenarios && !narrow ? 666 : narrow ? 330 : 450;
            bool protectedHall=panel==Panel.Remove && site==0;
            float height=panel==Panel.Remove && !protectedHall ? 350 : !settings ? 230 : !playing ? 478 : (columns ? 396 : 562)+(town.StressTest ? 54 : 0);
            if(settings && !playing) height=scenarios ? (narrow ? 471 : 296) : columns ? 274 : 440;
            if(room) height=396;
            if(settings) height+=52;
            if(settings && cameraSettings) height+=54;
            if(panel==Panel.Settings && (!playing || cameraSettings)) height+=SettingsActionGap;
            if(panel==Panel.Settings && playing && !room) height+=columns ? 0 : 55;
            if(panel==Panel.Lighting) { width=narrow ? 344 : 414; height=428; }
            // Keep the frame within the safe area even on a square window.
            float unit=Mathf.Min(scale,H*scale/(height+(settings && !playing ? 18 : 70)));
            dialogSettings.scale=unit;
            if(!playing) PaintOpening(new Rect(0,0,Screen.width/unit,Screen.height/unit),dialogRoot);
            Part(dialogRoot,"shade").StretchToParentSize();
            var body=Part(dialogRoot,"dialog");
            if(settings || playing) body.AddToClassList("satin");
            body.style.width=width;
            body.style.height=height;
            body.style.left=(hudOrigin.x+W*scale/2)/unit-width/2;
            body.style.top=(hudOrigin.y+H*scale/2)/unit-height/2;
            string heading=panel switch {
                Panel.Lighting=>"Lighting", Panel.Scenarios=>"Scenarios", Panel.Settings=>"Settings", Panel.StartOver=>town?.StressTest==true ? "Restart test" : "New valley",
                Panel.Remove=>protectedHall ? "Village hall" : town.Sites[site].Complete ? "Demolish building" : "Cancel build", _=>"Quit"
            };
            var crest=panel switch {
                Panel.Remove=>MarkArt.Anvil, Panel.StartOver or Panel.Scenarios=>MarkArt.Road,
                Panel.Quit=>MarkArt.Home, Panel.Lighting=>MarkArt.Power, _=>MarkArt.Journal
            };
            var tile=FjordRegion(crest);
            var icon=new Image { image=fjordActions, pickingMode=PickingMode.Ignore };
            icon.style.position=Position.Absolute;
            PositionAt(icon,new Rect(11,10,42,42));
            SetRegion(icon,new Rect(tile.x/fjordActions.width,1-tile.yMax/fjordActions.height,
                tile.width/fjordActions.width,tile.height/fjordActions.height));
            body.Add(icon);
            var title=Caption(body,heading,narrow ? 22 : 25,"heading");
            if(panel==Panel.Settings) title.style.top=10;
            if(settings) Caption(body,VersionLabel,14,"version");
            else title.style.top=17;
            var close=Face(body,"Close",Back);
            close.AddToClassList("close");
            if(settings || playing)
            {
                close.generateVisualContent+=context=>
                {
                    var p=context.painter2D;
                    var centre=close.contentRect.center;
                    p.lineWidth=3.4f;
                    p.lineCap=LineCap.Round;
                    p.strokeColor=Cream;
                    p.BeginPath();
                    p.MoveTo(centre+new Vector2(-7,-7));
                    p.LineTo(centre+new Vector2(7,7));
                    p.MoveTo(centre+new Vector2(-7,7));
                    p.LineTo(centre+new Vector2(7,-7));
                    p.Stroke();
                };
            }
            else
            {
                close.AddToClassList("secondary");
                Caption(close,"×",24);
            }
            if(settings && scenarios) ScenarioContent(body);
            else if(panel==Panel.Lighting) LightingContent(body);
            else if(settings) SettingsContent(body,columns);
            else ConfirmationContent(body);
        }

        void Group(VisualElement parent,string title)
        {
            var group=Part(parent,"group");
            Caption(group,title,14);
            Part(group,"rule");
        }

        void SettingRow(VisualElement parent,string title,Func<bool> read,Action toggle)
        {
            var row=Face(parent,title,toggle);
            Caption(row,title,18,"option");
            var track=Part(row,"track");
            var state=Caption(track,"",16);
            Part(track,"knob");
            void Refresh()
            {
                bool on=read();
                track.EnableInClassList("on",on);
                track.style.flexDirection=on ? FlexDirection.Row : FlexDirection.RowReverse;
                state.text=on?"On":"Off";
            }
            row.clicked+=Refresh;
            Refresh();
        }

        void ScenarioContent(VisualElement body)
        {
            Group(body,"TEMPORARY · RESETS ON EXIT");
            var row=narrow ? body : Part(body,"columns");
            var choices=narrow ? body : Part(row,"column");
            if(!narrow) choices.AddToClassList("leading");
            void Choice(string name,string detail,Func<Town> create,int x,int z,float size,bool chooseMayor=false,bool steam=false)
            {
                DialogAction(choices,name,()=>
                {
                    var settlement=create();
                    temporary=true;
                    saved=null;
                    StartValley(null,settlement);
                    if(steam)
                    {
                        town.AcknowledgeMail();
                        world.RotateMap(-29-world.Yaw);
                    }
                    world.Focus(x,z);
                    world.Size=zoom=Mathf.Max(size,size*.66f/Aspect);
                    if(chooseMayor) Open(Panel.Planner);
                    if(!Save()) Notice("Could not create trial checkpoint");
                });
                var label=Caption(choices,detail,15,"status");
                label.style.height=narrow ? 36 : 32;
            }
            Choice("Established village","4 residents · Grain and berries",Town.EstablishedVillage,1,7,6,chooseMayor:true);
            Choice("Electric city","Power grid · District trials",Town.ElectricVillage,-10,-6,16);
            if(!narrow) choices=Part(row,"column");
            Choice("Steam village","Boilers · Belts · Workshop drives",Town.SteamVillage,-10,-8,7,steam:true);
            Choice("Building rush","32 residents · 12 projects",Town.BuildingRush,-4,-5,12);
            ReturnAction(Part(body,"footer"),"Back to settings");
        }

        ValleyLight lightOptions;
        static string LightingKey => ValleySave.EditorScope+"nordic-light";

        void LightingContent(VisualElement body)
        {
            void Apply(ValleyLight mask)
            {
                lightOptions=mask;
#if !VALLEY_PROOF
                PlayerPrefs.SetInt(LightingKey,(int)mask);
#endif
                world.Lighting=mask;
                world.Refresh(0,reduced);
            }
            void Switch(string title,ValleyLight pass) =>
                SettingRow(body,title,()=>(lightOptions & pass)!=0,()=>Apply(lightOptions ^ pass));
            Group(body,"VALLEY LIGHTING");
            Switch("Ambient shadows",ValleyLight.Depth);
            Switch("Sun and clouds",ValleyLight.Sun);
            Switch("Lamplight and bloom",ValleyLight.Lamps);
            Switch("Surfaces and focus",ValleyLight.Finish);
            var pair=Part(body,"pair");
            pair.style.marginTop=8;
            DialogAction(pair,"Original",()=>{ Apply(ValleyLight.Original); shownDialog=null; });
            DialogAction(pair,"All effects",()=>{ Apply(ValleyLight.All); shownDialog=null; });
            DialogAction(Part(body,"footer"),"Resume valley",ResumeSettingsOrigin,true);
        }

        void SettingsContent(VisualElement body,bool columns)
        {
            var layout=Part(body,columns?"columns":"stack");
            layout.AddToClassList("settings-actions");
            var options=columns ? Part(layout,"column") : layout;
            if(columns) options.AddToClassList("leading");
            Group(options,"AUDIO");
            SettingRow(options,"Music",()=>music,()=>TogglePreference(MusicKey,ref music));
            SettingRow(options,"Nature sounds",()=>nature,()=>TogglePreference(NatureKey,ref nature));
            var audio=options;
            if(columns && !playing) options=Part(layout,"column");
            Group(options,"CONTROLS");
            SettingRow(options,"Village hints",()=>hints,()=>TogglePreference(HintsKey,ref hints));
            SettingRow(options,"Reduce motion",()=>reduced,()=>TogglePreference(MotionKey,ref reduced));
            SettingRow(options,"Reverse wheel zoom",()=>reverse,()=>TogglePreference(ReverseKey,ref reverse));
            if(cameraSettings)
            {
                var turns=Part(options,"pair");
                turns.style.marginTop=SettingsActionGap;
                DialogAction(turns,"Rotate left",()=>RotateFromSettings(-1),size:16).AddToClassList("tertiary");
                DialogAction(turns,"Rotate right",()=>RotateFromSettings(1),size:16).AddToClassList("tertiary");
            }
            if(settingsOrigin==Panel.Room)
            {
                ReturnAction(Part(body,"footer"),"Resume room");
                return;
            }
            if(playing)
            {
                var saves=columns ? Part(layout,"column") : layout;
                DialogAction(saves,"Lighting",()=>Open(Panel.Lighting)).AddToClassList("tertiary");
                Group(saves,temporary ? "TRIAL · RESETS ON EXIT" : town.StressTest ? "TEST SAVE" : "CHECKPOINT");
                saveStatus=Caption(saves,"",15,"status");
                var buttons=columns ? saves : Part(saves,"pair");
                DialogAction(buttons,temporary ? "Checkpoint" : "Save now",()=> { if(Save()) Notice(temporary ? "Trial checkpoint" : "Valley saved"); });
                if(columns) buttons.AddToClassList("saves");
                restoreButton=DialogAction(buttons,temporary ? "Retry" : "Restore save",()=> { if(saved!=null) StartValley(saved); });
                DialogAction(saves,temporary ? "Exit trial" : "Save and return to title",ReturnToTitle).AddToClassList("tertiary");
                if(town.StressTest) DialogAction(saves,"Restart 32-resident test",()=>ConfirmFrom(Panel.StartOver)).AddToClassList("tertiary");
            }
            if(!playing)
            {
                var scenarios=DialogAction(audio,"Scenarios",()=>Open(Panel.Scenarios));
                scenarios.style.marginTop=SettingsActionGap;
                scenarios.AddToClassList("tertiary");
            }
            var footer=Part(body,"footer");
            DialogAction(footer,"About & roadmap",OpenRoadmap,size:narrow?15:17);
            ReturnAction(footer,playing?"Resume valley":"Back",size:playing ? 17 : 20);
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
            return $"{action} {SiteName(s)}?\nBeds in use {residents} · Staff released {workers}\n"+
                $"Planks {planks} · Stone {s.Stones}\nStored items {goods}"+(s.Furnished ? " · 1 furniture set" : "")+
                "\nWorkers haul from the gate."+
                (town.Planning ? "\nThe mayor may replace it later." : "");
        }

        void ConfirmationContent(VisualElement body)
        {
            bool removal=panel==Panel.Remove;
            var building=removal ? town.Sites[site] : null;
            bool blocked=removal && (site==0 || building.HasBelongings || building.Motor || building.Adapter);
            string message=panel==Panel.StartOver && town?.StressTest==true ?
                "Replace only the test save with a fresh village of 32 residents?" :
                panel==Panel.StartOver ? "Replace this save?\n"+SavedValleyLabel :
                !removal ? "Leave Beyond the Hills?" :
                site==0 ? "The village hall is protected." :
                building.Adapter ? "Recover the steam adapter before demolition." :
                building.Motor ? "Recover the motor in Motor · Grid before demolition." :
                blocked ? "Empty the private chests first.\n\nGuide Runa inside and move your belongings into her pack. Public goods will be crated at the gate." :
                RemovalSummary(building);
            var description=Caption(body,message,removal ? 17 : 19,"message");
            if(removal && site!=0) description.style.height=194;
            var footer=Part(body,"footer");
            if(blocked && site>0 && !building.Adapter && !building.Motor)
                DialogAction(footer,"Visit chest",()=>
                {
                    if(!GuideForRecovery()) return;
                    SelectSite(town.Sites.IndexOf(building),false);
                    if(town.AtDoor(building)) EnterRoom(building);
                    else
                    {
                        var gate=town.VisitorGate(building);
                        Notice(town.MoveTo(gate.X,gate.Z));
                    }
                });
            else ReturnAction(footer,"Go back",false);
            string consequence=panel switch {
                Panel.Quit=>"Quit",
                Panel.StartOver=>town?.StressTest==true ? "Restart test" : "New valley",
                _=>building.Complete ? "Demolish" : "Cancel build"
            };
            var confirm=DialogAction(footer,consequence,()=>
            {
                if(panel==Panel.Quit) Application.Quit();
                else if(panel==Panel.StartOver && town?.StressTest==true) LoadCrowd(true);
                else if(panel==Panel.StartOver) Open(Panel.Landscapes);
                else if(site>=0 && site<town.Sites.Count && town.Sites[site]==building && !building.Adapter && !building.Motor && !building.HasBelongings)
                {
                    if(!building.Complete) town.Cancel(site);
                    else if(!town.Demolish(site)) Notice("Cannot demolish this workshop yet.");
                    Deselect();
                    Map();
                }
            },true);
            confirm.name="Confirm";
            confirm.SetEnabled(!blocked);
        }
    }
}
