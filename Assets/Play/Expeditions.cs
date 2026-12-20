using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool atlas;
        int journey, candidateFace;
        Texture2D chart;
        readonly Color32[] chartPixels=new Color32[Town.Cells];
        int chartDiscovery, chartTrails, chartRoads;

        void OpenAtlas()
        {
            SelectSite(0,false);
            atlas=true;
            journey=Max(0,town.Destination);
            candidateFace=-1;
            NextHero();
            toast="";
        }

        void NextHero()
        {
            int count=town.Workers.Count;
            int start=town.Workers.FindIndex(w=>w.Face==candidateFace);
            for(int i=1;i<=count;i++)
            {
                var w=town.Workers[(start+i)%count];
                if(town.Eligible(w)) { candidateFace=w.Face; return; }
            }
            candidateFace=-1;
        }

        // North stays at the top of the chart even when the village camera turns.
        void ChartTerrain(Rect rect)
        {
            if(Event.current.type!=EventType.Repaint) return;
            if(!chart || chartDiscovery!=town.DiscoveryRevision || chartTrails!=town.TrailRevision || chartRoads!=town.MapRevision)
            {
                const int width=Town.Width;
                if(!chart) chart=new Texture2D(width,width,TextureFormat.RGBA32,false);

                for(int z=-Town.Radius;z<=Town.Radius;z++)
                    for(int x=-Town.Radius;x<=Town.Radius;x++)
                    {
                        bool known=town.Known(x,z);
                        float ridge=PerlinNoise(31+x*.105f,42+z*.105f);
                        float height=known ? world.Ground(x,z).y : 0;
                        Color tint=known ? Color.Lerp(new Color32(41,85,58,255),new Color32(218,190,103,255),ridge+height*.18f)
                            : Color.Lerp(new Color32(21,34,44,255),new Color32(57,86,91,255),ridge);
                        if(known && (!town.Known(x-1,z) || !town.Known(x+1,z) ||
                            !town.Known(x,z-1) || !town.Known(x,z+1))) tint=Gold;
                        if(known && town.Edges(x,z)!=0) tint=Ink;
                        if(known && x==Town.CrossingX && z!=0) tint=new Color32(70,166,200,255);
                        if(known && town.Road(x,z)) tint=Gold;
                        chartPixels[(Town.Radius-z)*width+x+Town.Radius]=tint;
                    }
                chart.SetPixels32(chartPixels);
                chart.Apply();
                chartDiscovery=town.DiscoveryRevision;
                chartTrails=town.TrailRevision;
                chartRoads=town.MapRevision;
            }
            GUI.DrawTexture(rect,chart);
        }

        void AdventureMap()
        {
            float x=narrow ? W/2-158 : 38, y=H-451;
            StonePanel(new Rect(x-6,y-3,328,420));
            Label(x,y,266,42,"Paths beyond the bridge",21,true,Gold);
            if(Dismiss(new Rect(x+264,y,50,44))) { Deselect(); return; }
            var map=new Rect(x,y+47,316,183);
            ChartTerrain(map);
            Vector2 Point(float a,float b) => map.center+new Vector2(a*map.width,b*map.height)/Town.Width;
            Label(map.x+3,map.y+3,28,21,"N",15,true,Gold);
            for(int i=0;i<8;i++) Box(new Rect(map.x+16-i,map.y+24+i*2,2+i*2,2),Gold,0);
            foreach(var site in town.Sites)
            {
                if(site.Kind==Kind.Hall) continue;
                var roof=Point(site.X,site.Z);
                Box(new Rect(roof.x-4,roof.y-3,8,6),Ink,1);
                Box(new Rect(roof.x-3,roof.y-2,6,4),site.Complete ? Cream : Brass,1);
            }
            var hall=Point(0,0);
            Emblem(hall.x-16,hall.y-16,32,7);
            var hero=town.Hero;
            for(int i=0;i<Town.Places.Length;i++)
            {
                var p=Town.Places[i];
                var pt=Point(p.X,p.Z);
                var hit=new Rect(pt.x-23,pt.y-23,46,46);
                Box(hit,Ink,23);
                Box(new Rect(pt.x-21,pt.y-21,42,42),journey==i ? Gold : Brass,21);
                Box(new Rect(pt.x-18,pt.y-18,36,36),Pine,18);
                if(i==1) Emblem(pt.x-16,pt.y-16,32,5);
                else Icon(pt.x-16,pt.y-16,32,i==0 ? 2 : 7);
                if(!town.Known(p.X,p.Z)) Label(pt.x+10,pt.y-26,21,24,"?",20,true,Gold);
                if(GUI.Button(hit,GUIContent.none,GUIStyle.none) && hero==null) journey=i;
            }
            if(hero!=null)
            {
                var pos=Point(hero.X,hero.Z);
                Box(new Rect(pos.x-14,pos.y-14,28,28),Gold,14);
                Portrait(town.Workers.IndexOf(hero),pos.x-13,pos.y-13,26);
            }
            var place=Town.Places[journey];
            string title=town.Known(place.X,place.Z) ? place.Name : place.Rumour;
            string stock=journey==1 ? "" : "  ·  "+(journey==0 ? town.Slate : town.IronSeams)+" seams";
            Label(x,y+234,316,30,title+stock,19,true,Gold);
            Label(x,y+262,316,26,"Bring home  ·  "+place.Reward,16);
            if(hero!=null)
            {
                Label(x,y+294,316,45,hero.Name+"  ·  "+hero.Status,16,true);
                if(Button(x,y+353,152,"Follow",true))
                {
                    SelectWorker(town.Workers.IndexOf(hero));
                    zoom=6;
                }
                if(Button(x+160,y+353,156,hero.Task==Work.Explore ? "Recall" : "Returning",false,hero.Task==Work.Explore))
                    town.RecallHero();
                return;
            }
            if(!town.Workers.Exists(w=>w.Face==candidateFace)) NextHero();
            int index=town.Workers.FindIndex(w=>w.Face==candidateFace);
            bool ready=index>=0 && town.Eligible(town.Workers[index]);
            string blocked=town.BlockedJourney(journey);
            string price=journey==0 ? "Free scouting trip" : $"1 {place.Price.ToString().ToLowerInvariant()}  ·  {town.Available(place.Price)} in hall";
            if(journey==1) price+="  ·  Supper "+town.SupperCost;
            Label(x,y+289,316,26,price,16);
            Label(x,y+315,316,26,blocked!="" ? blocked : ready ? "One less worker until your hero returns" : "Choose a free villager",15,true,Gold);
            if(index>=0) Portrait(index,x,y+354,42);
            if(Button(x+44,y+353,116,index<0 ? "Waiting" : town.Workers[index].Name+"  ›",size:16)) NextHero();
            if(Button(x+167,y+353,149,"Send hero",true,ready && blocked=="",16))
                town.SendHero(index,journey);
        }
    }
}
