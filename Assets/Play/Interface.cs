using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Pine=new Color32(23,61,49,255), Cream=new Color32(255,246,218,255),
            Moss=new Color32(57,99,74,255), Gold=new Color32(244,197,107,255);
        Texture2D vista,logo,harvest,nordic,workshops,wash;
        Texture2D[] folk;
        float scale,W,H;
        bool narrow => W<730;
        bool more;
        readonly List<Rect> zones=new List<Rect>();
        GUIStyle font;
        void LoadArt()
        {
            wash=new Texture2D(96,64,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp };
            for(int y=0;y<64;y++)
                for(int x=0;x<96;x++)
                {
                    float r=new Vector2((x-38)/57f,(y-41)/41f).magnitude;
                    Color c=Cream;
                    c.a=.88f*SmoothStep(0,1,(1-r)*2.5f);
                    wash.SetPixel(x,y,c);
                }
            wash.Apply(false,true);
            folk=new[]{Resources.Load<Texture2D>(ValleyWorld.FolkSheet(0)),Resources.Load<Texture2D>(ValleyWorld.FolkSheet(4))};
            vista=Resources.Load<Texture2D>("Vista");
            logo=Resources.Load<Texture2D>("Logo");
            harvest=Resources.Load<Texture2D>("Harvest");
            nordic=Resources.Load<Texture2D>("Nordic");
            workshops=Resources.Load<Texture2D>("Workshops");
        }

        static void Sprite(Rect r,Texture2D sheet,Rect region)
        {
            GUI.DrawTextureWithTexCoords(r,sheet,new Rect(region.x/sheet.width,1-region.yMax/sheet.height,
                region.width/sheet.width,region.height/sheet.height));
        }
        void Portrait(int index,float x,float y,float size)
        {
            Rect region=ValleyWorld.FolkFrame(index,false,1);
            region.x+=48;
            region.height=region.width=154;
            Sprite(new Rect(x,y,size,size),folk[index/4],region);
        }
        void Icon(float x,float y,float size,int tile) =>
            Sprite(new Rect(x,y,size,size),harvest,ValleyWorld.HarvestCell(tile));

        bool Tab(float x,float y,float width,string name,bool selected=false)
        {
            var r=new Rect(x,y,width,44);
            bool highlight=selected || r.Contains(Event.current.mousePosition);
            if(highlight) Box(r,Pine,9);
            Label(x,y,width,44,name,narrow?14:17,true,highlight ? Cream : Pine);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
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
            scale=Min(Screen.width/390f,Screen.height/560f);
            W=Screen.width/scale; H=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            if(!playing)
            {
                GUI.DrawTexture(new Rect(0,0,W,H),vista,ScaleMode.ScaleAndCrop);
                var mark=narrow ? new Rect(W/2-175,12,350,232) : new Rect(19,5,403,269);
                GUI.DrawTexture(new Rect(mark.center.x-242,0,540,374),wash);
                GUI.DrawTexture(mark,logo,ScaleMode.ScaleToFit);
                if(panel==Panel.Title)
                {
                    float y=H-232,x=narrow?W/2-130:54;
                    Card(x,y,260,218);
                    if(Button(x+10,y+10,240,saved==null?"Play":"Continue",true)) StartValley(saved);
                    if(Button(x+10,y+61,240,saved==null?"How to play":"New valley"))
                    { returnPanel=Panel.Title; Open(saved==null ? Panel.Guide : Panel.StartOver); }
                    if(Button(x+10,y+112,240,"Settings")) Settings();
#if UNITY_WEBGL
                    Label(x+10,y+160,240,48,"Local browser save",16);
#else
                    if(Button(x+10,y+163,240,"Quit")) { returnPanel=Panel.Title; Open(Panel.Quit); }
#endif
                }
            }
            else if(panel==Panel.Map) Hud();
            if(panel!=Panel.Map && panel!=Panel.Title) Dialog();
            if(Time.unscaledTime<toastUntil && toast.Length>0 && (panel==Panel.Map || panel==Panel.Settings))
            {
                float width=Min(W-24,520);
                Box(new Rect((W-width)/2,72,width,46),Pine);
                Label((W-width)/2+6,72,width-12,46,toast,16,true,Cream);
            }

        }

        string Goal()
        {
            for(Kind k=Kind.Woodcutter;k<=Kind.Bakery;k++)
            {
                if(!town.Sites.Exists(s=>s.Kind==k)) return "Build a "+k+"   •   "+Jobs[(int)k];
            }
            if(town.Recipe) return town.BakeBiscuits ? "Keep the bakery supplied with bread" : "Four loaves delivered   •   Biscuits unlocked";
            return $"Bring four loaves to the hall   •   {town.Available(Good.Bread)} / 4";
        }
        static readonly string[] Jobs={"Village stores","Cut logs","Saw logs into planks","Gather stone","Grow grain","Mill grain into flour","Bake flour into bread"};
        void Hud()
        {
            bool mini=W<760;
            int[] goods=mini ? (Personal ? GardenGoods : BuildingGoods) : AllGoods;
            float slot=mini ? 56 : 70;
            Card(9,10,goods.Length*slot+8,48);
            for(int i=0;i<goods.Length;i++)
            {
                float left=13+i*slot;
                int item=goods[i];
                Icon(left,mini?20:17,mini?28:34,item-1);
                Label(left+(mini?27:33),12,slot-(mini?27:33),44,town.Stock[item].ToString(),mini?15:18,true);
            }
            if(GUI.Button(new Rect(9,10,goods.Length*slot+8,48),GUIContent.none,GUIStyle.none)) Open(Panel.Goods);
            Card(W-186,10,177,48);
            if(Tab(W-184,12,70,paused?"Resume":"Pause",paused)) paused=!paused;
            if(Tab(W-114,12,42,speed+"x")) speed=speed==1 ? 3 : speed==3 ? 6 : 1;
            if(Tab(W-72,12,61,"Menu")) Settings();
            if(debug) Label(12,120,360,40,$"{1/Max(.001f,Time.unscaledDeltaTime):0} fps    {age:0}s    {town.Sites.Count} sites    {world.Size:0.0} zoom",17,true,Cream);

            float x=W/2-185,y=H-65;
            if(!narrow)
            {
                Card(W-121,y,112,54);
                if(Tab(W-117,y+5,52,"−")) Magnify(.8f);
                if(Tab(W-65,y+5,52,"+")) Magnify(1.25f);
            }
            if(Personal) { GardenBar(x,y); return; }
            if(tool!=Tool.Inspect)
            {
                bool place=tool==Tool.Place;
                bool ok=target.HasValue && (!place || town.CanPlace(blueprint,target.Value.x,target.Value.y));
                Card(x,y-38,370,92);
                Label(x+8,y-35,354,38,place ? blueprint+"   /   "+(ok?"Meadow selected":"Tap open land") :
                    !roadStart.HasValue?"Tap the start of your road":"Tap the end of your road",16,true);
                if(Button(x+6,y+4,209,place?"Build here":"Lay road",true,ok)) ConfirmTool();
                if(Button(x+221,y+4,143,"Cancel")) Map();
                return;
            }
            if(site>=0 || follow>=0) { Inspector(); return; }
            Card(x,y,370,54);
            if(Button(x+5,y+5,90,"Build",true)) Open(Panel.Construct);
            if(Tab(x+96,y+5,87,"Road")) RoadMode();
            if(Tab(x+183,y+5,101,"People")) Open(Panel.People);
            if(Tab(x+284,y+5,81,"More",more)) more=!more;
            if(more)
            {
                Card(x,y-59,370,54);
                if(Tab(x+4,y-54,108,"Buildings")) Open(Panel.Buildings);
                if(Tab(x+112,y-54,82,"Goods")) Open(Panel.Goods);
                if(Tab(x+194,y-54,85,"Guide")) Open(Panel.Guide);
                if(Tab(x+279,y-54,86,"Home")) Centre();
            }
            if(tip && !(Time.unscaledTime<toastUntil && toast.Length>0))
            {
                float width=Min(W-22,390);
                if(Button((W-width)/2,68,width,Goal()+"   ×",false,true,14,38)) tip=false;
            }
        }

        static readonly int[] AllGoods={1,2,3,4,5,6,7}, BuildingGoods={2,3,6}, GardenGoods={4,5,6};

        void Inspector()
        {
            float x=narrow ? W/2-158 : 22,y=H-270;
            Card(x-10,y-6,336,260);
            if(Button(x+264,y+2,50,"×")) { Deselect(); return; }
            void Title(string s) => Label(x,y,260,48,s,23,true);
            void Info(string s) => Label(x,y+48,316,49,s,17);
            if(follow>=0)
            {
                Worker worker=town.Workers[follow];
                Portrait(follow,x+7,y,48);
                Title(worker.Name); Info(worker.Status);
                Label(x,y+103,316,55,"Carrying   /   "+worker.Cargo);
                if(Button(x,y+150,316,"Play as "+worker.Name,true)) PlayAs();
                if(Button(x,y+200,316,"Next villager")) SelectWorker((follow+1)%town.Workers.Count);
            }
            else
            {
                var s=town.Sites[site];
                Title(s.Kind+"   "+(site+1)); Info(s.Suspended?"Suspended":s.Status);
                Label(x,y+96,316,45,s.Complete ? Jobs[(int)s.Kind] : $"Plank {s.Planks}/1    Stone {s.Stones}/{Town.StoneCost(s.Kind)}    {s.Progress:P0}");
                if(!s.Complete)
                {
                    Box(new Rect(x+8,y+136,300,7),new Color(.86f,.79f,.62f),4);
                    if(s.Progress>0) Box(new Rect(x+8,y+136,s.Progress*300,7),Moss,4);
                }
                if(site==0) { if(Button(x,y+150,316,"Inventory")) Open(Panel.Goods); return; }
                if(Button(x,y+150,155,town.Priority==site?"Prioritised":"Prioritise",town.Priority==site)) town.Prioritize(site);
                if(Button(x+161,y+150,155,s.Suspended?"Resume":"Suspend")) town.Suspend(site);
                bool bakery=s.Complete && s.Kind==Kind.Bakery;
                if(Button(x,y+200,bakery?110:316,s.Complete?"Demolish":"Cancel construction")) Open(Panel.Remove);
                if(bakery && Button(x+116,y+200,200,town.Recipe?"Biscuits   /   "+(town.BakeBiscuits?"On":"Off"):"Needs 4 bread",town.BakeBiscuits,town.Recipe))
                    town.BakeBiscuits=!town.BakeBiscuits;
            }
        }
    }
}
