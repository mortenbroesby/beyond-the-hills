using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Pine=new Color32(23,61,49,255), Cream=new Color32(255,246,218,255),
            Moss=new Color32(57,99,74,255), Gold=new Color32(244,197,107,255);
        Texture2D vista,logo;
        float scale,W,H;
        readonly List<Rect> zones=new List<Rect>();
        GUIStyle font;
        void LoadArt() { vista=Resources.Load<Texture2D>("Vista"); logo=Resources.Load<Texture2D>("Logo"); }
        bool OverInterface(Vector2 p)
        {
            p=new Vector2(p.x,Screen.height-p.y)/scale;
            foreach(var r in zones) if(r.Contains(p)) return true;
            return false;
        }
        void Box(Rect r,Color color,float radius=10) =>
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
        void Card(float x,float y,float w,float h)
        {
            Rect r=new Rect(x,y,w,h);
            if(Event.current.type==EventType.Repaint) zones.Add(r);
            Box(new Rect(x,y+3,w,h),new Color(0,0,0,.24f),15);
            Box(r,Pine,15);
            Box(new Rect(x+2,y+2,w-4,h-4),Cream,13);
        }
        void Label(float x,float y,float w,float h,string s,int size=18,bool bold=false,Color? c=null)
        {
            font.fontSize=size;
            font.normal.textColor=c??Pine;
            font.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
            GUI.Label(new Rect(x,y,w,h),s,font);
        }
        bool Button(float x,float y,float w,string s,bool active=false,bool enabled=true,int size=18,float h=44)
        {
            var r=new Rect(x,y,w,h);
            bool hot=enabled && r.Contains(Event.current.mousePosition);
            Box(r,!enabled ? new Color(.78f,.78f,.69f) : active ? Gold : hot ? Moss : Pine);
            Label(x,y,w,h,s,size,true,active || !enabled ? Pine : Cream);
            return enabled && GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void OnGUI()
        {
            if(Event.current.type==EventType.Layout) return;
            if(Event.current.type==EventType.Repaint) zones.Clear();
            if(font==null) font=new GUIStyle(GUI.skin.label){ alignment=TextAnchor.MiddleCenter,wordWrap=true,padding=new RectOffset() };
            scale=Min(Screen.width/1050f,Screen.height/620f);
            W=Screen.width/scale; H=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            if(!playing)
            {
                GUI.DrawTexture(new Rect(0,0,W,H),vista,ScaleMode.ScaleAndCrop);
                GUI.DrawTexture(new Rect(16,6,440,294),logo,ScaleMode.ScaleToFit);
                if(panel==Panel.Title)
                {
                    float y=H-232;
                    Card(54,y,260,218);
                    if(Button(64,y+10,240,saved==null?"Play":"Continue",true)) StartValley(saved);
                    if(Button(64,y+61,240,saved==null?"How to play":"New valley"))
                    { returnPanel=Panel.Title; Open(saved==null ? Panel.Guide : Panel.StartOver); }
                    if(Button(64,y+112,240,"Settings")) Settings();
#if UNITY_WEBGL
                    Label(64,y+160,240,48,"Local browser save",16);
#else
                    if(Button(64,y+163,240,"Quit")) { returnPanel=Panel.Title; Open(Panel.Quit); }
#endif
                }
            }
            else if(panel==Panel.Map) Hud();
            if(panel!=Panel.Map && panel!=Panel.Title) Dialog();
            if(Time.unscaledTime<toastUntil && toast.Length>0 && (panel==Panel.Map || panel==Panel.Settings))
            {
                Box(new Rect(W/2-260,72,520,45),Pine);
                Label(W/2-254,72,508,45,toast,16,true,Cream);
            }
            if(H>W) Label(0,H/2-40,W,80,"Rotate to landscape for a wider view",24,true,Cream);
        }

        string Goal()
        {
            if(town.Journey==Journey.ToLookout) return "Follow your hero up to the lookout";
            if(town.Lookout) return "Lookout reached   •   Keep growing your valley";
            if(town.Journey==Journey.Fight) return "Guardian at the bridge   •   Open Hero";
            if(town.Journey==Journey.Mill || town.Journey==Journey.Bank) return "Hero   •   Return to the hall";
            for(Kind k=Kind.Woodcutter;k<=Kind.Bakery;k++)
            {
                if(!town.Sites.Exists(s=>s.Kind==k)) return "Build a "+k+"   •   "+Jobs[(int)k];
            }
            if(town.Recipe) return town.Available(Good.Biscuit)>0 || town.GoingFar ? "Hero   •   Reach the lookout" :
                town.BakeBiscuits ? "Keep four bread in stock for the biscuit recipe" : "Select your bakery and enable biscuits";
            return town.Available(Good.Bread)>=2 ? "Hero   •   Cross the bridge to find the old mill" : "Supply the hero   •   Bring bread to the hall";
        }
        static readonly string[] Jobs={"Village stores","Cut logs","Saw logs into planks","Gather stone","Grow grain","Mill grain into flour","Bake flour into bread"};
        void Hud()
        {
            Card(12,10,682,55);
            for(int i=1;i<=7;i++)
                if(Button(18+(i-1)*96,16,94,$"{(Good)i}  {town.Stock[i]}",false,true,16,43)) Open(Panel.Goods);
            Card(W-344,10,332,55);
            if(Button(W-338,16,96,paused?"Resume":"Pause",paused)) paused=!paused;
            if(Button(W-237,16,64,speed+"x")) speed=speed==1 ? 3 : speed==3 ? 6 : 1;
            if(Button(W-168,16,72,"Save") && Save()) Notice("Valley saved");
            if(Button(W-91,16,73,"Menu")) Settings();
            if(debug) Label(12,120,400,40,$"{1/Max(.001f,Time.unscaledDeltaTime):0} fps    {age:0}s    {town.Sites.Count} sites    {world.Size:0.0} zoom",17,true,Cream);
            float x=(W-1020)/2,y=H-70;
            Card(x,y,1020,60);
            if(Button(x+8,y+8,110,"Build",true)) Open(Panel.Construct);
            if(Button(x+124,y+8,98,"Road",tool==Tool.Road)) RoadMode();
            if(Button(x+228,y+8,98,"Hero",hero)) SelectHero();
            if(Button(x+332,y+8,98,"People")) Open(Panel.People);
            if(Button(x+436,y+8,128,"Buildings")) Open(Panel.Buildings);
            if(Button(x+570,y+8,90,"Goods")) Open(Panel.Goods);
            if(Button(x+666,y+8,92,"Guide")) Open(Panel.Guide);
            if(Button(x+764,y+8,108,"Home")) Centre();
            if(Button(x+878,y+8,64,"-",false,true,26)) Magnify(.8f);
            if(Button(x+948,y+8,64,"+",false,true,22)) Magnify(1.25f);
            if(tool!=Tool.Inspect)
            {
                bool place=tool==Tool.Place;
                bool ok=target.HasValue && (!place || town.CanPlace(blueprint,target.Value.x,target.Value.y));
                x=W/2-340; y-=68;
                Card(x,y,680,60);
                Label(x+8,y,390,60,place ? blueprint+"   •   "+(ok?"Meadow selected":"Tap open land") :
                    !roadStart.HasValue?"Tap the start of your road":"Tap the end  •  Roads travel faster",18,true);
                if(Button(x+400,y+8,150,place?"Build here":"Lay road",true,ok)) ConfirmTool();
                if(Button(x+556,y+8,116,"Cancel")) Map();
                return;
            }
            if(tip && !(Time.unscaledTime<toastUntil && toast.Length>0))
            {
                Card(W/2-240,72,480,42);
                if(Button(W/2-236,76,472,Goal()+"   ×",false,true,16,34)) tip=false;
            }
            if(hero || site>=0 || follow>=0) Inspector();
        }

        void Inspector()
        {
            float x=22,y=H-336;
            Card(x-10,y-6,336,260);
            if(Button(x+264,y+2,50,"×")) { Deselect(); return; }
            void Title(string s) => Label(x,y,260,48,s,23,true);
            void Info(string s) => Label(x,y+48,316,49,s,17);
            if(hero)
            {
                var j=town.Journey;
                Title("Hero   /   "+j);
                if(j==Journey.Home)
                {
                    Info(town.Recipe?"One biscuit fuels a longer hike.":"Take 2 bread to fight or offer 4 for safe passage.");
                    if(Button(x,y+100,316,"Scout the river")) town.Scout();
                    if(town.Recipe)
                    {
                        if(Button(x,y+150,316,"Lookout   •   1 biscuit",true,town.Available(Good.Biscuit)>0)) town.DepartFar();
                    }
                    else
                    {
                        if(Button(x,y+150,316,"Old mill   •   2 bread",true,town.Available(Good.Bread)>=2)) town.Depart(false);
                        if(!town.Passage && Button(x,y+200,316,"Make offering   •   4 bread",false,town.Available(Good.Bread)>=4)) town.Depart(true);
                    }
                }
                else
                {
                    if(j==Journey.Fight)
                    {
                        Info($"Hearts {town.Hearts}   /   Guardian {town.GuardianStrength}\nBlow in {town.BlowIn:0.0}s   •   Dodge below 0.9s");
                        if(Button(x,y+100,155,"Strike",true,town.StrikeTicks==0)) town.Strike();
                        if(Button(x+161,y+100,155,town.DodgeSide!=0?"Dodging":"Dodge",true,town.BlowTicks<=18 && town.DodgeSide==0)) town.Dodge();
                        if(Button(x,y+150,316,paused?"Resume battle":"Tactical pause")) paused=!paused;
                    }
                    else Info(j==Journey.Peak?"The valley is yours. Continue building!":j==Journey.Mill?"Carry the recipe home to the bakery.":j==Journey.Bank?"A guardian watches the bridge. Return for bread.":"Following the riverside trail");
                    if(Button(x,y+200,316,"Return home",false,j!=Journey.Returning)) { town.ReturnHome(); paused=false; }
                }
            }
            else if(follow>=0)
            {
                Worker worker=town.Workers[follow];
                Title(worker.Name); Info(worker.Status);
                Label(x,y+103,316,55,"Carrying   /   "+worker.Cargo);
                if(Button(x,y+200,316,"Next villager")) SelectWorker((follow+1)%town.Workers.Count);
            }
            else
            {
                var s=town.Sites[site];
                Title(s.Kind+"   "+(site+1)); Info(s.Suspended?"Suspended":s.Status);
                Label(x,y+96,316,45,s.Complete ? Jobs[(int)s.Kind] : $"Plank {s.Planks}/1    Stone {s.Stones}/{Town.StoneCost(s.Kind)}    {s.Progress:P0}");
                if(site==0) { if(Button(x,y+150,316,"Inventory")) Open(Panel.Goods); return; }
                if(Button(x,y+150,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site)) town.Prioritize(site);
                if(Button(x+161,y+150,155,s.Suspended?"Resume":"Suspend")) town.Suspend(site);
                if(!s.Complete && Button(x,y+200,316,"Cancel construction")) Open(Panel.Remove);
                if(s.Complete && s.Kind==Kind.Bakery && Button(x,y+200,316,town.Recipe?"Biscuits   /   "+(town.BakeBiscuits?"On":"Off"):"Find recipe at old mill",town.BakeBiscuits,town.Recipe))
                    town.BakeBiscuits=!town.BakeBiscuits;
            }
        }
    }
}
