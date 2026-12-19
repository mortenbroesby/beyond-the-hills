using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void Dialog()
        {
            Box(new Rect(0,0,W,H),new Color(.02f,.11f,.08f,.52f),0);
            float x=W/2-330,y=H/2-268;
            Card(x-16,y-10,692,560);
            Label(x,y,590,54,panel==Panel.Construct?"Build a workshop":panel==Panel.StartOver?"Start a new valley?":panel.ToString(),28,true);
            if(Button(x+608,y,52,"×"))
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
                        float dx=x+(i-1)%2*334,dy=y+(i-1)/2*132;
                        var row=new Rect(dx,dy,326,122);
                        bool hot=row.Contains(Event.current.mousePosition);
                        Box(row,hot?Gold:new Color(.94f,.89f,.75f),13);
                        bool legacy=i==1 || i==2 || i==6;
                        int tile=i==6 ? 2 : legacy ? i-1 : i-2;
                        Rect sample=legacy ? ValleyWorld.Nordic[tile] :
                            new Rect(tile%3*512+2,tile/3*512+2,508,508);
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
                    Label(x,y+390,660,78,"Queue in any order. Your last planks are protected for a woodcutter and sawmill. Workers fetch supplies automatically.",18,true);
                    break;
                case Panel.Guide:
                    string[] lines={
                        "Build a woodcutter and sawmill to replenish planks. Add a quarry to supply stone. Leave room around the hall.",
                        "A farm grows grain. A windmill grinds it. A bakery turns flour into bread. Select a building to prioritise or suspend it.",
                        "Workers take jobs at the hall. Follow them under People. Lay faster roads between gates. Roads bend along the first axis.",
                        "Send your hero to the old mill. Strike when ready and dodge just before each blow, or offer four bread to pass peacefully.",
                        "Bring home the recipe. Switch on biscuits at the bakery and stock four bread. Take a biscuit to the lookout to win.",
                        "Drag to pan. Pinch or scroll to zoom. Home recentres. Space pauses. Menus stop time. Tap the goal to hide it."
                    };
                    for(int i=0;i<lines.Length;i++) Label(x+10,y+i*76,640,72,lines[i],19,i%2==0);
                    break;
                case Panel.Settings:
                    void Toggle(string name,string key,ref bool value,int i)
                    {
                        if(Button(x,y+i*58,660,name+"    /    "+(value?"On":"Off"),value))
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
                        if(Button(x,y+186,326,"Save now") && Save()) Notice("Valley saved");
                        if(Button(x+334,y+186,326,"Restore save",false,saved!=null)) StartValley(saved);
                        Label(x,y+236,660,50,saved==null?"Autosave every minute of valley time":"Last save   /   "+saved.When);
                        if(Button(x,y+300,660,"Save and return to title") && Save()) { ClearScene(); Open(Panel.Title); }
                    }
                    if(Button(x,y+405,660,playing?"Resume valley":"Back",true)) Back();
                    break;
                case Panel.StartOver:
                case Panel.Remove:
                case Panel.Quit:
                    Label(x,y+70,660,160,panel==Panel.StartOver?"Replace your saved settlement with a new valley?":
                        panel==Panel.Remove?"Remove this unfinished site? Workers will recover the materials.":"Leave Beyond the Hills?",24);
                    if(Button(x,y+290,326,"Go back")) Back();
                    if(Button(x+334,y+290,326,"Confirm",true))
                    {
                        if(panel==Panel.Quit) Application.Quit();
                        else if(panel==Panel.Remove) { town.Cancel(site); Deselect(); Map(); }
                        else { StartValley(); Save(); }
                    }
                    break;
                case Panel.Goods:
                    Label(x,y,660,42,"Hall stock     /     Carried by workers     /     Reserved",19,true);
                    for(int i=1;i<=7;i++)
                    {
                        float row=y+i*54;
                        Icon(x+12,row+5,38,i-1);
                        Label(x+48,row,145,48,((Good)i).ToString(),20,true);
                        Label(x+180,row,140,48,town.Stock[i].ToString());
                        Label(x+340,row,140,48,town.Carried((Good)i).ToString());
                        Label(x+500,row,140,48,town.Reserved((Good)i).ToString());
                    }
                    break;
                default:
                    bool people=panel==Panel.People;
                    int count=people?town.Workers.Count:town.Sites.Count;
                    for(int i=page*7;i<Min(page*7+7,count);i++)
                    {
                        var name=people?town.Workers[i].Name+"    /    "+town.Workers[i].Status:
                            $"{town.Sites[i].Kind} {i+1}    /    {town.Sites[i].Status}";
                        if(Button(x,y+i%7*56,660,name))
                        {
                            if(people) SelectWorker(i); else SelectSite(i,true);
                            return;
                        }
                    }
                    if(Button(x,y+410,195,"Previous",false,page>0)) page--;
                    Label(x+195,y+410,270,44,$"{page+1} / {(count+6)/7}");
                    if(Button(x+465,y+410,195,"Next",false,(page+1)*7<count)) page++;
                    break;
            }
        }
    }
}
