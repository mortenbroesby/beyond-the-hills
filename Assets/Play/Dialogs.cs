using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly Color Walnut=new Color32(67,43,26,255);

        // The release job stamps the same version into both players.
        static string VersionLabel => "v" + Application.version;

        void Landing(float centre)
        {
            float x=centre-124,y=H-258;
            StonePanel(new Rect(x-10,y,268,217));
            bool Entry(float dy,int emblem,string text,bool primary=false)
            {
                var r=new Rect(x,y+dy,248,primary?52:46);
                bool hot=!Input.touchSupported && r.Contains(Event.current.mousePosition);
                Inset(r,primary ? (hot?Cream:Gold) : (hot?Moss:Pine));
                Emblem(x+9,r.center.y-19,38,emblem);
                Label(x+32,r.y,190,r.height,text,primary?25:20,true,primary?Ink:Cream);
                return GUI.Button(r,GUIContent.none,GUIStyle.none);
            }
            if(Entry(10,7,saved==null?"Play":"Continue",true)) { StartValley(saved); return; }
            if(Entry(68,saved==null?11:8,saved==null?"How to play":"New valley"))
            { returnPanel=Panel.Title; Open(saved==null ? Panel.Guide : Panel.StartOver); }
            if(Entry(119,14,"Settings")) Settings();
#if UNITY_WEBGL
            Label(x,y+168,174,42,"Saved in this browser",15,true);
#else
            if(Button(x+12,y+167,145,"Quit",false,true,17)) { returnPanel=Panel.Title; Open(Panel.Quit); }
#endif
            Label(x+174,y+168,74,42,VersionLabel,15,true,Gold);
        }

        void Dialog()
        {
            Box(new Rect(0,0,W,H),new Color(.02f,.08f,.055f,.57f),0);
            bool confirm=panel==Panel.StartOver || panel==Panel.Remove || panel==Panel.Quit;
            float width=narrow ? 330 : confirm || panel==Panel.Settings ? 440 : 612;
            float height=confirm ? 208 : panel==Panel.Settings && !playing ? 354 : 492;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            string title=panel switch {
                Panel.Construct=>"Build a workshop",Panel.StartOver=>"New valley",Panel.Remove=>"Remove building",
                Panel.Guide=>"How to play",_=>panel.ToString()
            };
            int emblem=panel switch {
                Panel.Construct=>0,Panel.People=>2,Panel.Buildings=>13,Panel.Goods=>12,Panel.Settings=>14,
                Panel.Guide=>11,Panel.StartOver=>8,Panel.Remove=>10,_=>7
            };
            Emblem(x+6,y+5,42,emblem);
            bool settings=panel==Panel.Settings;
            Label(x+48,y,width-96,settings?31:52,title,narrow?22:27,true,Gold);
            if(settings) Label(x+48,y+29,width-96,21,VersionLabel,15,true);
            if(Button(x+width-46,y+4,44,"×",false,true,24)) { Back(); return; }
            Box(new Rect(x+6,y+52,width-12,1),Brass,0);
            x+=5; width-=10; y+=58;
            switch(panel)
            {
                case Panel.Construct:
                    WorkshopMenu(x,y,width);
                    break;
                case Panel.Guide:
                    string[] lines={
                        "Build a woodcutter and sawmill for planks. Add a quarry for stone. Leave room around the hall.",
                        "A farm grows grain. A windmill grinds it. A bakery makes bread. Select a building to prioritise or suspend it.",
                        "Tap the troll and choose Decorate. Tap open ground to preview, then Place. Clear removes a decoration.",
                        "Bring four loaves to the hall to unlock biscuits. Select the bakery to switch recipes. Each biscuit uses two loaves.",
                        "Choose Play as under People. Gather wild seeds, plant grain or fell firs. Zoom out to return.",
                        "Drag to pan. Pinch or scroll to zoom. Tap the troll badge for tools. Home returns to the hall. Space pauses."
                    };
                    int[] images={0,13,5,12,5,3};
                    for(int i=0;i<lines.Length;i++)
                    {
                        float top=y+i*71;
                        Emblem(x,top+14,40,images[i]);
                        Label(x+46,top,width-46,70,lines[i],narrow?14:18);
                        if(i<5) Box(new Rect(x+48,top+70,width-55,1),Brass,0);
                    }
                    break;
                case Panel.Settings:
                    Preferences(x,y,width);
                    break;
                case Panel.StartOver:
                case Panel.Remove:
                case Panel.Quit:
                    Label(x,y,width,72,panel==Panel.StartOver?"Replace your saved settlement with a new valley?":
                        panel==Panel.Remove?(town.Sites[site].Complete ? "Demolish this "+town.Sites[site].Kind+"?" : "Remove this unfinished site? Workers will recover the materials."):"Leave Beyond the Hills?",19);
                    if(Button(x,y+86,width/2-4,"Go back")) Back();
                    else if(Button(x+width/2+4,y+86,width/2-4,"Confirm",true))
                    {
                        if(panel==Panel.Quit) Application.Quit();
                        else if(panel==Panel.Remove)
                        {
                            if(!town.Sites[site].Complete) town.Cancel(site);
                            else if(!town.Demolish(site)) Notice("Cannot demolish this workshop yet.");
                            Deselect(); Map();
                        }
                        else { StartValley(); Save(); }
                    }
                    break;
                case Panel.Goods:
                    float col=(width-116)/3;
                    for(int i=0;i<3;i++)
                        Label(x+116+i*col,y,col,42,i==0?"Hall":i==1?"Carried":"Held",16,true,Gold);
                    for(int i=1;i<=7;i++)
                    {
                        float row=y+42+(i-1)*50;
                        if(i%2==1) Box(new Rect(x,row,width,50),Walnut,4);
                        Icon(x+3,row+5,40,i-1);
                        Label(x+42,row,74,50,((Good)i).ToString(),16,true);
                        Label(x+116,row,col,50,town.Stock[i].ToString(),19,true,Gold);
                        Label(x+116+col,row,col,50,town.Carried((Good)i).ToString());
                        Label(x+116+2*col,row,col,50,town.Reserved((Good)i).ToString());
                    }
                    Label(x,y+392,width,32,$"Seeds available   ·   Grain {town.GrainSeeds}   Fir {town.FirSeeds}",16,true,Gold);
                    break;
                default:
                    DirectoryRows(x,y,width,panel==Panel.People);
                    break;
            }
        }

        void Preferences(float x,float y,float width)
        {
            void Toggle(string name,string key,ref bool value,int i)
            {
                var row=new Rect(x,y+i*52,width,49);
                bool hover=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Label(x,row.y,width-96,48,name,18,true,hover?Gold:Cream);
                float left=row.xMax-90;
                Inset(new Rect(left,row.y+5,86,39),value?Moss:Walnut);
                Label(left+(value?2:33),row.y+4,51,39,value?"On":"Off",16,true);
                Box(new Rect(left+(value?52:5),row.y+10,29,27),value?Gold:Cream,13);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))
                {
                    value=!value; PlayerPrefs.SetInt(key,value?1:0); PlayerPrefs.Save();
                }
            }
            Toggle("Music","music",ref music,0);
            Toggle("Nature sounds","nature",ref nature,1);
            Toggle("Reduce motion","less-motion",ref reduced,2);
            Toggle("Reverse wheel zoom","reverse",ref reverse,3);
            Box(new Rect(x+6,y+210,width-12,1),Brass,0);
            if(playing)
            {
                if(Button(x,y+230,width/2-4,"Save now") && Save()) Notice("Valley saved");
                if(Button(x+width/2+4,y+230,width/2-4,"Restore save",false,saved!=null)) { StartValley(saved); return; }
                Label(x,y+278,width,38,saved==null?"Autosave every minute of valley time":"Last save   /   "+saved.When,16);
                if(Button(x,y+320,width,"Save and return to title") && Save()) { ClearScene(); Open(Panel.Title); return; }
            }
            if(playing && Button(x,y+378,width/2-4,"How to play")) Open(Panel.Guide);
            if(Button(playing?x+width/2+4:x,y+(playing?378:230),playing?width/2-4:width,playing?"Resume valley":"Back",true)) Back();
        }

        void WorkshopPicture(int i,Rect dest)
        {
            bool legacy=i==1 || i==2 || i==6;
            int tile=i==0?0:i==6?2:legacy?i-1:i-2;
            Rect sample=legacy ? ValleyWorld.Nordic[tile] : new Rect(tile%3*512+2,tile/3*512+2,508,508);
            Sprite(dest,legacy?nordic:workshops,sample);
        }

        void WorkshopMenu(float x,float y,float width)
        {
            float w=width/2-4;
            for(int i=1;i<=6;i++)
            {
                var k=(Kind)i;
                float dx=x+(i-1)%2*(w+8),dy=y+(i-1)/2*124;
                var row=new Rect(dx,dy,w,118);
                bool hot=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Inset(row,hot?Moss:Walnut);
                bool needsStone=Town.StoneCost(k)>0;
                float side=narrow?70:108;
                WorkshopPicture(i,new Rect(dx+5,dy+4,side,side));
                float left=narrow?dx:dx+109, textWidth=narrow?w:w-111;
                Label(left,dy+(narrow?69:8),textWidth,26,k.ToString(),narrow?17:21,true,Gold);
                Label(left,dy+(narrow?91:39),textWidth,22,Jobs[i],narrow?13:15);
                float costX=narrow?dx+85:left+textWidth/2-(needsStone?57:25);
                float costY=dy+(narrow?(needsStone?6:20):74);
                Icon(costX,costY,30,1);
                Label(costX+31,costY,22,30,"1",17,true);
                if(needsStone)
                {
                    if(narrow) costY+=31; else costX+=60;
                    Icon(costX,costY,30,2);
                    Label(costX+31,costY,22,30,"2",17,true);
                }
                if(GUI.Button(row,GUIContent.none,GUIStyle.none)) { PlaceMode(k); return; }
            }
            float centre=x+width/2;
            Label(centre-152,y+375,104,44,"At the hall",17,true);
            Icon(centre-32,y+380,34,1);
            Label(centre+4,y+375,46,44,town.Available(Good.Plank).ToString(),19,true,Gold);
            Icon(centre+59,y+380,34,2);
            Label(centre+96,y+375,46,44,town.Available(Good.Stone).ToString(),19,true,Gold);
        }

        void DirectoryRows(float x,float y,float width,bool people)
        {
            int count=people?town.Workers.Count:town.Sites.Count;
            const int perPage=8;
            float stride=count>perPage?47:53;
            for(int i=page*perPage;i<Min((page+1)*perPage,count);i++)
            {
                var row=new Rect(x,y+i%perPage*stride,width,stride-3);
                bool hot=!Input.touchSupported && row.Contains(Event.current.mousePosition);
                Inset(row,hot?Moss:Walnut);
                if(people) Portrait(i,x+3,row.y+1,row.height-3);
                else WorkshopPicture((int)town.Sites[i].Kind,new Rect(x+5,row.y+2,row.height-5,row.height-5));
                string name=people?town.Workers[i].Name:$"{town.Sites[i].Kind} {i+1}";
                string status=people?town.Workers[i].Status:town.Sites[i].Status;
                float split=narrow?144:218;
                Label(x+49,row.y,split-49,row.height,name,narrow?15:19,true,Gold);
                Box(new Rect(x+split,row.y+9,1,row.height-19),Brass,0);
                Label(x+split+2,row.y,width-split-5,row.height,status,narrow?14:17);
                if(GUI.Button(row,GUIContent.none,GUIStyle.none))
                {
                    if(people) SelectWorker(i); else SelectSite(i,true);
                    return;
                }
            }
            if(count<=perPage) return;
            if(Button(x,y+380,width*.34f,"Previous",false,page>0)) page--;
            Label(x+width*.34f,y+380,width*.32f,44,$"{page+1} / {(count+perPage-1)/perPage}");
            if(Button(x+width*.66f,y+380,width*.34f,"Next",false,(page+1)*perPage<count)) page++;
        }
    }
}
