using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool atlas;
        int journey, candidateFace;
        Texture2D chartGrid;
        RenderTexture chart;
        Material chartPaint;
        const int ChartRadius=34, ChartWidth=ChartRadius*2+1;
        int chartDiscovery, chartRoads, chartBearing;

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

        // Orthographic ground axes in chart coordinates (positive Z points south).
        // Fit the diagonal of all 69 cells inside the chart with a half-unit border.
        const float ChartScale=3.35f;
        Vector2 chartRight, chartDown;
        Vector2 ChartOffset(float x,float z) =>
            ChartScale*(x*new Vector2(chartRight.x,chartDown.x)+z*new Vector2(chartRight.y,chartDown.y));

        void ChartTerrain(Rect rect)
        {
            var view=world.View.transform;
            chartRight=new Vector2(view.right.x,-view.right.z);
            chartDown=new Vector2(-view.up.x,view.up.z);
            int density=Clamp(CeilToInt(scale),2,3);
            int width=RoundToInt(rect.width)*density;
            if(!chart || chart.width!=width)
            {
                if(chart) Destroy(chart);
                chart=new RenderTexture(width,RoundToInt(rect.height)*density,0) { name="Adventure map" };
            }
            if(!chartGrid || chartDiscovery!=town.DiscoveryRevision || chartRoads!=town.MapRevision)
            {
                UpdateChartGrid();
                chartDiscovery=town.DiscoveryRevision;
                chartRoads=town.MapRevision;
                chartBearing=-1;
            }
            if(!chart.IsCreated() || chartBearing!=world.Bearing)
            {
                if(!chartPaint) chartPaint=new Material(Resources.Load<Shader>("AdventureChart"));
                chartPaint.SetVector("_Across",(Vector3)(chartRight/ChartScale));
                chartPaint.SetVector("_Down",(Vector3)(chartDown/(chartDown.sqrMagnitude*ChartScale)));
                chartPaint.SetVector("_North",(Vector3)ChartOffset(0,-1).normalized);
                chartPaint.SetVector("_Size",(Vector3)rect.size);
                var previous=RenderTexture.active;
                try { Graphics.Blit(chartGrid,chart,chartPaint); }
                finally { RenderTexture.active=previous; }
                chartBearing=world.Bearing;
            }
            Picture(rect,chart);
            Vector2 north=rect.position+new Vector2(32,32)+ChartOffset(0,-1).normalized*21;
            Label(north.x-10,north.y-10,20,20,"N",13,true,Gold);
        }

        // One extra sample around the perimeter keeps filtering centred on the outer cells.
        void UpdateChartGrid()
        {
            const int stride=ChartWidth+2;
            if(!chartGrid) chartGrid=new Texture2D(stride,stride,TextureFormat.RGBA32,false,true)
                { wrapMode=TextureWrapMode.Clamp, name="Surveyed cells" };
            var pixels=chartGrid.GetPixelData<Color32>(0);
            for(int row=0;row<stride;row++)
                for(int col=0;col<stride;col++)
                {
                    int x=col-ChartRadius-1,z=row-ChartRadius-1;
                    bool known=town.Known(x,z);
                    // Smooth only the discovery line. Unseen terrain never enters the texture.
                    int sight=known ? 12 : 0;
                    for(int j=-1;j<=1;j++)
                        for(int i=-1;i<=1;i++)
                            if((i!=0 || j!=0) && town.Known(x+i,z+j)) sight+=i*j==0 ? 2 : 1;
                    bool water=known && town.Water(x,z);
                    // Bridges join both banks east to west. Other links use the four road bits.
                    int links=!known ? 0 : water && town.Inside(x,z) ? 3 : town.RoadEdges(x,z);
                    pixels[row*stride+col]=new Color32((byte)(sight*255/24),water ? (byte)255 : (byte)0,
                        known ? (byte)town.Rise(x,z) : (byte)0,(byte)links);
                }
            chartGrid.Apply(false);
        }

        // Make room for a return message beside the chart or above it on tall phones.
        bool ChartAtLeft => W>=600;
        Rect AdventureBounds => new Rect(ChartAtLeft ? 32 : W/2-164,H-475,328,458);
        bool InlineChartNotice => atlas && !ChartAtLeft && H<660 && ShowingNotice;

        void MeadowMap()
        {
            float x=(W-328)/2, y=(H-458)/2;
            PanelSurface(new Rect(x,y,328,458));
            Label(x+12,y,260,46,"River Meadow",21,true,Gold);
            if(Dismiss(new Rect(x+276,y,48,44))) { Map(); return; }
            var map=new Rect(x,y+46,328,192);
            ChartTerrain(map);
            var player=town.Workers[town.Player];
            var here=map.center+ChartOffset(player.X,player.Z);
            bool Landmark(int row,int gx,int gz,string name,string shortName)
            {
                if(!town.Known(gx,gz)) return false;
                var point=map.center+ChartOffset(gx,gz);
                string key=(row+1).ToString();
                if((point-here).sqrMagnitude<15*15) here=point+new Vector2(12,-10);
                Box(new Rect(point.x-11,point.y-11,22,22),Pine,11);
                Label(point.x-11,point.y-11,22,22,key,16,true,Gold);
                float top=y+246+row*52;
                Label(x+8,top,153,44,key+" · "+name,16,true,Cream);
                if(!Button(x+166,top,154,(Personal ? "Walk to " : "View ")+shortName,
                    enabled:!Personal || town.CanArrangePack,size:16)) return false;
                if(Personal && row==2 && town.FoundedVillage) WalkFromLetter(town.HomeX,town.HomeZ);
                else if(Personal) WalkFromLetter(gx,gz+1);
                else { Map(); Deselect(); world.Focus(gx,gz); }
                return true;
            }
            if(Landmark(0,town.InnX,town.InnZ,"Lantern Inn","inn") ||
               Landmark(1,town.PostX,Town.PostZ,"Trading post","post")) return;
            if(town.FoundedVillage)
            {
                if(Landmark(2,town.HallX,town.HallZ,"Village hall","hall")) return;
            }
            else if(town.HasStop && Landmark(2,town.StopX,town.StopZ,"Camp","camp")) return;
            else if(!town.HasStop) Label(x+8,y+350,312,44,"No camp yet",16);
            if(map.Contains(here))
            {
                Box(new Rect(here.x-5,here.y-5,10,10),Ink,5);
                Box(new Rect(here.x-4,here.y-4,8,8),Cream,4);
            }
            Label(x+8,y+402,153,44,map.Contains(here) ? "●  Runa" : "Runa off map",16,true,Cream);
            if(town.FoundedVillage && Button(x+166,y+402,154,"Adventure map",size:16))
            {
                Map();
                OpenAtlas();
            }
        }

        void AdventureMap()
        {
            var bounds=AdventureBounds;
            float x=bounds.x+6, y=bounds.y+3;
            PanelSurface(bounds);
            if(!Personal && town.RiverSource>=0 && town.RiverCraft==RegionalCraft.None)
            {
                Label(x,y,110,42,"River notes",17,true,Gold);
                RiverButton(x+110,y,150);
                if(panel!=Panel.Map) return;
            }
            else Label(x,y,266,42,"Paths beyond the bridge",21,true,Gold);
            if(Dismiss(new Rect(x+264,y,50,44))) { Deselect(); return; }
            var map=new Rect(bounds.x,y+44,bounds.width,192);
            ChartTerrain(map);
            Vector2 Point(float a,float b) => map.center+ChartOffset(a,b);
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
                Emblem(hall.x-13,hall.y-13,26,7);
            }
            var hero=town.Hero;
            for(int i=0;i<Town.Places.Length;i++)
            {
                var p=Town.Places[i];
                var pt=Point(p.X,p.Z);
                var hit=new Rect(pt.x-23,pt.y-23,46,46);
                Box(new Rect(pt.x-20,pt.y-20,40,40),Ink,20);
                Box(new Rect(pt.x-18,pt.y-18,36,36),journey==i ? Gold : Brass,18);
                Box(new Rect(pt.x-15,pt.y-15,30,30),Pine,15);
                if(i==1) Emblem(pt.x-14,pt.y-14,28,5);
                else Icon(pt.x-14,pt.y-14,28,i==0 ? 2 : 7);
                bool known=town.Known(p.X,p.Z);
                if(!known)
                {
                    float badge=pt.x+Sign(pt.x-map.center.x)*15;
                    Box(new Rect(badge-8,pt.y-22,16,16),Ink,8);
                    Label(badge-8,pt.y-24,16,20,"?",16,true,Gold);
                }
                if(ActionAt(hit,known ? p.Name : p.Rumour) && hero==null) journey=i;
            }
            if(hero!=null && Abs(hero.X)<=ChartRadius && Abs(hero.Z)<=ChartRadius)
            {
                var pos=Point(hero.X,hero.Z);
                Box(new Rect(pos.x-14,pos.y-14,28,28),Gold,14);
                Portrait(town.Workers.IndexOf(hero),pos.x-13,pos.y-13,26);
            }
            // Keep the dungeon action outside the rotating destination targets.
            bool available=town.CanEnterMappedCave;
            string dungeon=available ? "Enter dungeon" : hero?.Adventurer==true ? "Runa is away" : "Runa is busy";
            if(Button(x,map.yMax+3,316,dungeon,false,available,16))
            {
                BeginExpedition(true);
                return;
            }
            y+=53;
            var place=Town.Places[journey];
            string title=town.Known(place.X,place.Z) ? place.Name : place.Rumour;
            string stock=journey==1 ? "" : "  ·  "+(journey==0 ? town.Slate : town.IronSeams)+" seams";
            Label(x,y+232,316,28,title+stock,19,true,Gold);
            bool notes=town.RiverSource<0 && town.BeyondRiver(journey);
            if(InlineChartNotice) Label(x,y+258,316,34,toast,14,true,Cream);
            else Label(x,y+262,316,26,notes ? place.Reward+" + river notes" : "Bring home  ·  "+place.Reward,16);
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
