using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool atlas;
        int journey, candidateFace;
        Texture2D chart;
        const int ChartRadius=34, ChartWidth=ChartRadius*2+1;
        readonly Color32[] chartPixels=new Color32[ChartWidth*ChartWidth];
        int chartDiscovery, chartRoads;

        void ReturnToAdventure()
        {
            OpenAtlas();
            if(town.Destination<0) journey=bridgeLead;
        }

        void OpenAtlas()
        {
            SelectSite(0,false);
            atlas=true;
            journey=Max(0,town.Destination);
            candidateFace=-1;
            if(town.Adventurer>=0 && town.Eligible(town.Workers[town.Adventurer])) candidateFace=Worker.HeroFace;
            else NextHero();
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

            if(!chart || chartDiscovery!=town.DiscoveryRevision || chartRoads!=town.MapRevision)
            {
                const int width=ChartWidth;
                if(!chart) chart=new Texture2D(width,width,TextureFormat.RGBA32,false);

                for(int z=-ChartRadius;z<=ChartRadius;z++)
                    for(int x=-ChartRadius;x<=ChartRadius;x++)
                    {
                        bool known=town.Known(x,z);
                        float ridge=PerlinNoise(31+x*.105f,42+z*.105f);
                        float height=known ? world.Ground(x,z).y : 0;
                        Color tint=known ? Color.Lerp(new Color32(41,85,58,255),new Color32(218,190,103,255),ridge+height*.18f)
                            : Color.Lerp(new Color32(21,34,44,255),new Color32(57,86,91,255),ridge);
                        if(known && (!town.Known(x-1,z) || !town.Known(x+1,z) ||
                            !town.Known(x,z-1) || !town.Known(x,z+1))) tint=Gold;
                        if(known && town.Water(x,z)) tint=town.Inside(x,z) ? Gold : new Color32(70,166,200,255);
                        if(known && town.Road(x,z)) tint=Gold;
                        chartPixels[(ChartRadius-z)*width+x+ChartRadius]=tint;
                    }
                chart.SetPixels32(chartPixels);
                chart.Apply();
                chartDiscovery=town.DiscoveryRevision;
                chartRoads=town.MapRevision;
            }
            Picture(rect,chart);
        }

        void AdventureMap()
        {
            float x=narrow ? W/2-158 : 38, y=H-451;
            PanelSurface(new Rect(x-6,y-3,328,420));
            if(!Personal && town.RiverSource>=0 && town.RiverCraft==RegionalCraft.None)
            {
                Label(x,y,110,42,"River notes",17,true,Gold);
                RiverButton(x+110,y,150);
                if(panel!=Panel.Map) return;
            }
            else Label(x,y,266,42,"Paths beyond the bridge",21,true,Gold);
            if(Dismiss(new Rect(x+264,y,50,44))) { Deselect(); return; }
            var map=new Rect(x,y+47,316,183);
            ChartTerrain(map);
            Vector2 Point(float a,float b) => map.center+new Vector2(a*map.width,b*map.height)/ChartWidth;
            Label(map.x+3,map.y+3,28,21,"N",15,true,Gold);
            for(int i=0;i<8;i++) Box(new Rect(map.x+16-i,map.y+24+i*2,2+i*2,2),Gold,0);
            foreach(var site in town.Sites)
            {
                if(site.Kind==Kind.Hall || Abs(site.X)>ChartRadius || Abs(site.Z)>ChartRadius) continue;
                var roof=Point(site.X,site.Z);
                Box(new Rect(roof.x-4,roof.y-3,8,6),Ink,1);
                Box(new Rect(roof.x-3,roof.y-2,6,4),site.Complete ? Cream : Brass,1);
            }
            if(Abs(town.HallX)<=ChartRadius && Abs(town.HallZ)<=ChartRadius)
            {
                var hall=Point(town.HallX,town.HallZ);
                Emblem(hall.x-16,hall.y-16,32,7);
            }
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
                if(ActionAt(hit) && hero==null) journey=i;
            }
            if(hero!=null && Abs(hero.X)<=ChartRadius && Abs(hero.Z)<=ChartRadius)
            {
                var pos=Point(hero.X,hero.Z);
                Box(new Rect(pos.x-14,pos.y-14,28,28),Gold,14);
                Portrait(town.Workers.IndexOf(hero),pos.x-13,pos.y-13,26);
            }
            // The lower left is clear of all three scout targets and the hall.
            bool available=town.CanEnterMappedCave;
            string dungeon=available ? "Enter dungeon" : hero?.Adventurer==true ? "Runa is away" : "Runa is busy";
            if(Button(map.x+5,map.yMax-49,139,dungeon,true,available,16))
            {
                BeginExpedition(true);
                return;
            }
            var place=Town.Places[journey];
            string title=town.Known(place.X,place.Z) ? place.Name : place.Rumour;
            string stock=journey==1 ? "" : "  ·  "+(journey==0 ? town.Slate : town.IronSeams)+" seams";
            Label(x,y+234,316,30,title+stock,19,true,Gold);
            bool notes=town.RiverSource<0 && town.BeyondRiver(journey);
            Label(x,y+262,316,26,notes ? place.Reward+" + river notes" : "Bring home  ·  "+place.Reward,16);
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
            if(!Personal && town.HallReady && town.AcrossRiver(place.X,place.Z))
            {
                bool building=town.BridgeBuilder!=null;
                Label(x,y+315,316,26,building ? "Bridge underway · Wait for the builder" :
                    "Compare crossings before spending",15,true,Gold);
                if(Button(x,y+353,316,"Plan bridge",true,!building,16)) BridgeMode(journey);
                return;
            }
            Label(x,y+315,316,26,blocked!="" ? blocked : ready ?
                index==town.Adventurer ? "Hero · No village worker needed" : "One less worker until your scout returns" :
                "Choose a free scout",15,true,Gold);
            if(index>=0) Portrait(index,x,y+354,42);
            if(Button(x+44,y+353,116,index<0 ? "Waiting" : town.Workers[index].Name+"  ›",size:16)) NextHero();
            if(Button(x+167,y+353,149,index>=0 && index==town.Adventurer ? "Send hero" : "Send scout",true,ready && blocked=="",16))
                town.SendHero(index,journey);
        }
    }
}
