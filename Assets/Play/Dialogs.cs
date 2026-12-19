using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void Dialog()
        {
            Box(new Rect(0,0,W,H),new Color(.02f,.11f,.08f,.52f),0);
            float width=narrow ? 344 : 660;
            float x=(W-width)/2,y=H/2-259;
            Card(x-12,y-10,width+24,540);
            Label(x,y,width-54,54,panel==Panel.Construct?"Build a workshop":panel==Panel.StartOver?"Start a new valley?":panel.ToString(),28,true);
            if(Button(x+width-52,y,52,"×"))
            {
                if(panel==Panel.Guide && !playing) Open(Panel.Title); else Back();
                return;
            }
            y+=65;
            switch(panel)
            {
                case Panel.Construct:
                    for(int i=1;i<=6;i++)
                    {
                        var k=(Kind)i;
                        float dx=x+(i-1)%2*(width/2+4),dy=y+(i-1)/2*126;
                        var row=new Rect(dx,dy,width/2-4,120);
                        bool hot=row.Contains(Event.current.mousePosition);
                        Box(row,hot?Gold:new Color(.94f,.89f,.75f),13);
                        bool legacy=i==1 || i==2 || i==6;
                        int tile=i==6 ? 2 : legacy ? i-1 : i-2;
                        Rect sample=legacy ? ValleyWorld.Nordic[tile] :
                            new Rect(tile%3*512+2,tile/3*512+2,508,508);
                        if(narrow)
                        {
                            Sprite(new Rect(dx+9,dy+3,66,64),legacy?nordic:workshops,sample);
                            Label(dx,dy+64,168,26,k.ToString(),16,true);
                            Label(dx,dy+87,168,26,Jobs[i],13);
                            Icon(dx+83,dy+8,26,1);
                            Label(dx+112,dy+8,30,26,"1",15,true);
                            if(Town.StoneCost(k)>0)
                            {
                                Icon(dx+83,dy+34,26,2);
                                Label(dx+112,dy+34,30,26,"2",15,true);
                            }
                            if(GUI.Button(row,GUIContent.none,GUIStyle.none)) PlaceMode(k);
                            continue;
                        }
                        Sprite(new Rect(dx+5,dy+11,102,98),legacy?nordic:workshops,sample);
                        Label(dx+106,dy+10,215,36,k.ToString(),22,true);
                        Label(dx+106,dy+43,215,34,Jobs[i],16);
                        float pos=dx+(Town.StoneCost(k)>0 ? 155 : 184);
                        Icon(pos,dy+81,30,1);
                        Label(pos+31,dy+81,22,30,"1",17,true);
                        if(Town.StoneCost(k)>0)
                        {
                            Icon(pos+63,dy+81,30,2);
                            Label(pos+94,dy+81,22,30,"2",17,true);
                        }
                        if(GUI.Button(row,GUIContent.none,GUIStyle.none)) PlaceMode(k);
                    }
                    Label(x,y+377,width,76,"Workers deliver supplies. The hall keeps planks for a woodcutter and sawmill.",narrow?15:18,true);
                    break;
                case Panel.Guide:
                    string[] lines={
                        "Build a woodcutter and sawmill to replenish planks. Add a quarry to supply stone. Leave room around the hall.",
                        "A farm grows grain. A windmill grinds it. A bakery turns flour into bread. Select a building to prioritise or suspend it.",
                        "Workers take jobs at the hall. Follow them under People. Lay faster roads between gates. Roads bend along the first axis.",
                        "Deliver four loaves to the hall to unlock biscuits. Select the bakery to switch recipes. Each biscuit uses two loaves.",
                        "Choose Play as under People. Walk, plant grain and harvest when golden. Zoom out or choose Village to return.",
                        "Drag to pan. Pinch or scroll to zoom. Home recentres. Space pauses. Menus stop time. Tap the goal to hide it."
                    };
                    for(int i=0;i<lines.Length;i++) Label(x,y+i*75,width,74,lines[i],narrow?14:19,i%2==0);
                    break;
                case Panel.Settings:
                    void Toggle(string name,string key,ref bool value,int i)
                    {
                        if(Button(x,y+i*58,width,name+"    /    "+(value?"On":"Off"),value))
                        {
                            value=!value; PlayerPrefs.SetInt(key,value?1:0); PlayerPrefs.Save();
                        }
                    }
                    Toggle("Reduce motion","less-motion",ref reduced,0);
                    Toggle("Reverse wheel zoom","reverse",ref reverse,1);
                    if(!playing) tip=PlayerPrefs.GetInt("tips",1)==1;
                    Toggle("Show next goal","tips",ref tip,2);
                    if(playing)
                    {
                        if(Button(x,y+186,width/2-4,"Save now") && Save()) Notice("Valley saved");
                        if(Button(x+width/2+4,y+186,width/2-4,"Restore save",false,saved!=null)) StartValley(saved);
                        Label(x,y+236,width,50,saved==null?"Autosave every minute of valley time":"Last save   /   "+saved.When);
                        if(Button(x,y+300,width,"Save and return to title") && Save()) { ClearScene(); Open(Panel.Title); }
                    }
                    if(Button(x,y+405,width,playing?"Resume valley":"Back",true)) Back();
                    break;
                case Panel.StartOver:
                case Panel.Remove:
                case Panel.Quit:
                    Label(x,y+70,width,160,panel==Panel.StartOver?"Replace your saved settlement with a new valley?":
                        panel==Panel.Remove?(town.Sites[site].Complete ? "Demolish this "+town.Sites[site].Kind+"?" : "Remove this unfinished site? Workers will recover the materials."):"Leave Beyond the Hills?",24);
                    if(Button(x,y+290,width/2-4,"Go back")) Back();
                    if(Button(x+width/2+4,y+290,width/2-4,"Confirm",true))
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
                    float col=(width-125)/3;
                    for(int i=0;i<3;i++)
                        Label(x+125+i*col,y,col,42,i==0?"Hall":i==1?"Carried":"Held",16,true);
                    for(int i=1;i<=7;i++)
                    {
                        float row=y+i*54;
                        Icon(x,row+5,38,i-1);
                        Label(x+39,row,86,48,((Good)i).ToString(),16,true);
                        Label(x+125,row,col,48,town.Stock[i].ToString());
                        Label(x+125+col,row,col,48,town.Carried((Good)i).ToString());
                        Label(x+125+2*col,row,col,48,town.Reserved((Good)i).ToString());
                    }
                    break;
                default:
                    bool people=panel==Panel.People;
                    int count=people?town.Workers.Count:town.Sites.Count;
                    const int perPage=8;
                    for(int i=page*perPage;i<Min((page+1)*perPage,count);i++)
                    {
                        var name=people?town.Workers[i].Name+"    /    "+town.Workers[i].Status:
                            $"{town.Sites[i].Kind} {i+1}    /    {town.Sites[i].Status}";
                        float rowY=y+i%perPage*50;
                        if(people) Portrait(i,x,rowY-3,49);
                        float inset=people?50:0;
                        if(Button(x+inset,rowY,width-inset,name,false,true,narrow?15:18) ||
                            (people && GUI.Button(new Rect(x,rowY,49,44),GUIContent.none,GUIStyle.none)))
                        {
                            if(people) SelectWorker(i); else SelectSite(i,true);
                            return;
                        }
                    }
                    if(count<=perPage) break;
                    if(Button(x,y+410,width*.34f,"Previous",false,page>0)) page--;
                    Label(x+width*.34f,y+410,width*.32f,44,$"{page+1} / {(count+perPage-1)/perPage}");
                    if(Button(x+width*.66f,y+410,width*.34f,"Next",false,(page+1)*perPage<count)) page++;
                    break;
            }
        }
    }
}
