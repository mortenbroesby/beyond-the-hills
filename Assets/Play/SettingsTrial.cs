#if VALLEY_SETTINGS_TRIAL
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using Control = UnityEngine.UIElements.Button;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool toolkitSettings;
        PanelSettings settingsPanel;
        VisualElement settingsRoot, settingsBody;
        Action refreshSettings;

        void StartSettingsTrial()
        {
            string capture=null;
#if UNITY_WEBGL
            toolkitSettings=new Uri(Application.absoluteURL).Query=="?ui=toolkit";
#else
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,"-settingsCapture");
            if(i>=0 && i+2<args.Length)
            {
                capture=args[i+1];
                toolkitSettings=args[i+2]=="toolkit";
            }
#endif
            StartCoroutine(ObserveSettings(capture));
        }

        void OnDestroy()
        {
            if(!settingsPanel) return;
            Destroy(settingsPanel.themeStyleSheet);
            Destroy(settingsPanel);
        }

        // The entire screen is retained so IMGUI cannot overpaint the buttons.
        void BuildSettings()
        {
            settingsPanel=ScriptableObject.CreateInstance<PanelSettings>();
            settingsPanel.scaleMode=PanelScaleMode.ConstantPixelSize;
            settingsPanel.themeStyleSheet=ScriptableObject.CreateInstance<ThemeStyleSheet>();
            var host=new GameObject("Title settings trial");
            host.transform.SetParent(transform);
            host.SetActive(false);
            var document=host.AddComponent<UIDocument>();
            document.panelSettings=settingsPanel;
            host.SetActive(true);
            var root=document.rootVisualElement;
            root.StretchToParentSize();
            root.pickingMode=PickingMode.Ignore;
            settingsRoot=new VisualElement();
            settingsRoot.StretchToParentSize();
            root.Add(settingsRoot);
            var view=new Image { image=fjord, scaleMode=ScaleMode.ScaleAndCrop };
            view.StretchToParentSize();
            settingsRoot.Add(view);
            var shade=new VisualElement();
            shade.StretchToParentSize();
            shade.style.backgroundColor=new Color(.01f,.045f,.085f,.55f);
            settingsRoot.Add(shade);

            settingsBody=new VisualElement();
            settingsBody.style.position=Position.Absolute;
            settingsBody.style.paddingTop=69;
            settingsBody.style.paddingLeft=settingsBody.style.paddingRight=15;
            settingsRoot.Add(settingsBody);
            var surround=new VisualElement();
            surround.style.position=Position.Absolute;
            surround.style.left=surround.style.right=-22;
            surround.style.top=-33;
            surround.style.bottom=-30;
            surround.style.backgroundImage=stone;
            surround.style.unitySliceTop=320;
            surround.style.unitySliceBottom=348;
            surround.style.unitySliceRight=surround.style.unitySliceLeft=594;
            surround.style.unitySliceScale=StoneScale;
            settingsBody.Add(surround);
            var grain=Art(new Rect(0,504,1024,516));
            grain.StretchToParentSize();
            settingsBody.Add(grain);

            Image Art(Rect crop)
            {
                var image=new Image { image=carved, scaleMode=ScaleMode.StretchToFill,
                    pickingMode=PickingMode.Ignore };
                image.sourceRect=crop;
                return image;
            }

            Control Face(string name, Action action)
            {
                var button=new Control(action) { name=name };
                button.style.height=46;
                button.style.flexDirection=FlexDirection.Row;
                button.style.alignItems=Align.Center;
                button.style.justifyContent=Justify.Center;
                button.RegisterCallback<PointerDownEvent>(_=>button.style.translate=new Translate(0,2));
                button.RegisterCallback<PointerCaptureOutEvent>(_=>button.style.translate=StyleKeyword.None);
                return button;
            }

            UnityEngine.UIElements.Label Caption(string text,int size)
            {
                var label=new UnityEngine.UIElements.Label(text) { pickingMode=PickingMode.Ignore };
                label.style.unityFont=lettering;
                label.style.fontSize=size;
                label.style.color=Cream;
                label.style.unityTextAlign=TextAnchor.MiddleCenter;
                return label;
            }

            var emblem=new Image { image=tools, scaleMode=ScaleMode.StretchToFill };
            float pitch=tools.width/4f;
            emblem.sourceRect=new Rect(2*pitch+2,3*pitch+2,pitch-4,pitch-4);
            emblem.style.position=Position.Absolute;
            emblem.style.width=emblem.style.height=44;
            emblem.style.left=12;
            emblem.style.top=12;
            settingsBody.Add(emblem);
            var heading=Caption("Settings",29);
            heading.style.position=Position.Absolute;
            heading.style.left=heading.style.right=56;
            heading.style.top=2;
            settingsBody.Add(heading);
            var version=Caption(VersionLabel,14);
            version.style.position=Position.Absolute;
            version.style.left=version.style.right=56;
            version.style.top=39;
            version.style.color=(Color)new Color32(190,201,206,255);
            settingsBody.Add(version);

            void Group(string title)
            {
                var group=new VisualElement();
                group.style.flexDirection=FlexDirection.Row;
                group.style.alignItems=Align.Center;
                group.style.height=28;
                var text=Caption(title,13);
                text.style.color=Gold;
                text.style.letterSpacing=2;
                group.Add(text);
                var rule=new VisualElement();
                rule.style.marginLeft=10;
                rule.style.flexGrow=1;
                rule.style.height=1;
                rule.style.backgroundColor=new Color(.95f,.71f,.38f,.46f);
                group.Add(rule);
                settingsBody.Add(group);
            }

            void Row(string title,Func<bool> read,Action toggle)
            {
                var button=Face(title,toggle);
                var caption=Caption(title,18);
                caption.style.flexGrow=1;
                caption.style.unityTextAlign=TextAnchor.MiddleLeft;
                button.Add(caption);
                var track=new VisualElement { pickingMode=PickingMode.Ignore };
                var surface=Art(new Rect(106,102,190,96));
                surface.StretchToParentSize();
                track.Add(surface);
                track.style.width=86;
                track.style.height=39;
                track.style.paddingLeft=track.style.paddingRight=8;
                track.style.marginLeft=6;
                track.style.alignItems=Align.Center;
                var state=Caption("",16);
                state.style.flexGrow=1;
                var knob=new VisualElement { pickingMode=PickingMode.Ignore };
                knob.style.width=24;
                knob.style.height=24;
                knob.style.borderBottomWidth=2;
                knob.style.borderBottomColor=new Color(.32f,.16f,.05f,.65f);
                knob.style.borderTopLeftRadius=knob.style.borderTopRightRadius=14;
                knob.style.borderBottomLeftRadius=knob.style.borderBottomRightRadius=14;
                track.Add(state);
                track.Add(knob);
                button.Add(track);
                button.RegisterCallback<PointerEnterEvent>(_=>caption.style.color=Gold);
                button.RegisterCallback<PointerLeaveEvent>(_=>caption.style.color=Cream);
                settingsBody.Add(button);
                refreshSettings+=()=>
                {
                    bool on=read();
                    surface.sourceRect=new Rect(106,on?102:302,190,96);
                    track.style.flexDirection=on ? FlexDirection.Row : FlexDirection.RowReverse;
                    knob.style.backgroundColor=on?Gold:Cream;
                    state.text=on?"On":"Off";
                };
            }

            Group("AUDIO");
            Row("Music",()=>music,()=>TogglePreference("music",ref music));
            Row("Nature sounds",()=>nature,()=>TogglePreference("nature",ref nature));
            Group("CONTROLS");
            Row("Reduce motion",()=>reduced,()=>TogglePreference("less-motion",ref reduced));
            Row("Reverse wheel zoom",()=>reverse,()=>TogglePreference("reverse",ref reverse));
            Group("VILLAGE");
            Row("Automatic building",()=>autoBuild,()=>TogglePreference(null,ref autoBuild));

            Control ActionButton(string title,Action action,Rect crop,int size)
            {
                var button=Face(title,action);
                var face=Art(crop);
                face.StretchToParentSize();
                button.Add(face);
                var label=Caption(title,size);
                if(title=="Back")
                {
                    label.style.color=Ink;
                    label.style.top=-3;
                }
                button.Add(label);
                return button;
            }

            var close=ActionButton("×",Back,new Rect(2,2,100,96),24);
            close.style.position=Position.Absolute;
            close.style.right=10;
            close.style.top=10;
            close.style.width=44;
            settingsBody.Add(close);
            var divider=new VisualElement();
            divider.style.marginTop=12;
            divider.style.height=1;
            divider.style.backgroundColor=Brass;
            settingsBody.Add(divider);
            var footer=new VisualElement();
            footer.style.flexDirection=FlexDirection.Row;
            footer.style.marginTop=12;
            var about=ActionButton("About & roadmap",OpenRoadmap,new Rect(300,2,384,96),15);
            var backButton=ActionButton("Back",Back,new Rect(688,202,324,96),20);
            about.style.flexGrow=backButton.style.flexGrow=1;
            about.style.flexBasis=backButton.style.flexBasis=0;
            about.style.marginRight=8;
            footer.Add(about);
            footer.Add(backButton);
            settingsBody.Add(footer);
            refreshSettings+=()=>about.Q<UnityEngine.UIElements.Label>().style.fontSize=narrow?15:17;
        }

        IEnumerator ObserveSettings(string capture)
        {
            if(capture!=null) { Application.runInBackground=true; Settings(); }
            var frames=new float[120];
            int n=0;
            (Panel,bool,bool,bool,bool,bool)? previous=null;
            (float,float,float,Vector2) layout=default;
            while(true)
            {
                yield return null;
                bool visible=panel==Panel.Settings && !playing;
                var state=(panel,music,nature,reduced,reverse,autoBuild);
                if(previous!=state)
                {
                    if(toolkitSettings && visible && settingsRoot==null) BuildSettings();
                    if(settingsRoot!=null)
                    {
                        settingsRoot.style.display=visible ? DisplayStyle.Flex : DisplayStyle.None;
                        if(visible) refreshSettings();
                    }
                    Debug.Log($"SETTINGS state {panel} {music} {nature} {reduced} {reverse} {autoBuild}");
                    previous=state;
                }
                if(visible && settingsBody!=null && scale>0 && layout!=(W,H,scale,hudOrigin))
                {
                    layout=(W,H,scale,hudOrigin);
                    settingsPanel.scale=scale;
                    float width=narrow ? 330 : 450;
                    settingsBody.style.width=width;
                    settingsBody.style.height=470;
                    settingsBody.style.left=hudOrigin.x/scale+(W-width)/2;
                    settingsBody.style.top=hudOrigin.y/scale+(H-470)/2;
                    refreshSettings();
                }
                if(!visible) { n=0; continue; }
                if(n>=30 && n<150) frames[n-30]=Time.unscaledDeltaTime*1000;
                if(++n!=150) continue;
                Array.Sort(frames);
                Debug.Log($"SETTINGS sample {Screen.width} {Screen.height} {frames[59]:F2} {frames[113]:F2}");
                if(capture!=null)
                {
                    ScreenCapture.CaptureScreenshot(capture);
                    yield return new WaitForSecondsRealtime(.5f);
                    Application.Quit();
                    yield break;
                }
            }
        }
    }
}
#endif
