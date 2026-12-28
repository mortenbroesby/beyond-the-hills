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
        const int ChartRadius=34, ChartReach=43;
        int chartOriginX;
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
        // Keep the central 69 cells and extend the arch side by 18 cells.
        const float ChartScale=2.94f;
        Vector2 chartRight, chartDown;
        Vector2 ChartOffset(float x,float z) =>
            ChartScale*(x*new Vector2(chartRight.x,chartDown.x)+z*new Vector2(chartRight.y,chartDown.y));

        Vector2 ChartPoint(Rect map,float x,float z) => map.center+ChartOffset(x-chartOriginX,z);

        void ChartTerrain(Rect rect)
        {
            chartOriginX=(ChartReach-ChartRadius)*System.Math.Sign(town.SecretAt(Secret.Ruins).X);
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
                chartPaint.SetFloat("_MinGrade",Town.MinGrade);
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
            const int stride=ChartReach*2+3, rows=ChartRadius*2+3;
            if(!chartGrid) chartGrid=new Texture2D(stride,rows,TextureFormat.RGBA32,false,true)
                { wrapMode=TextureWrapMode.Clamp, name="Surveyed cells" };
            var pixels=chartGrid.GetPixelData<Color32>(0);
            for(int row=0;row<rows;row++)
                for(int col=0;col<stride;col++)
                {
                    int x=chartOriginX+col-ChartReach-1,z=row-ChartRadius-1;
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
                        (byte)((known ? town.Rise(x,z) : 0)-Town.MinGrade),(byte)links);
                }
            chartGrid.Apply(false);
        }

        // Make room for a return message beside the chart or above it on tall phones.
        bool ChartAtLeft => W>=600;
        const float MapWidth=356;
        Rect AdventureBounds => new Rect(ChartAtLeft ? 16 : (W-MapWidth)/2,H-490,MapWidth,482);
        bool InlineChartNotice => atlas && !ChartAtLeft && H<680 && ShowingNotice;

        bool ChartFrame(Rect bounds,string title,out Rect map)
        {
            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            float x=bounds.x,y=bounds.y;
            Outline(bounds,Binding,JournalBrass,20,2);
            Picture(new Rect(x+10,y+5,46,46),mapIcon);
            if(title!=null) Label(x+56,y+3,244,50,title,21,true,Cream);
            map=new Rect(x+14,y+56,328,192);
            if(Dismiss(new Rect(bounds.xMax-54,y+6,48,44))) return true;
            Outline(new Rect(map.x-2,map.y-2,332,196),Ink,JournalBrass,2);
            ChartTerrain(map);
            return false;
        }

        void MapNumber(Vector2 point,string key)
        {
            Outline(new Rect(point.x-11,point.y-11,22,22),Binding,JournalBrass,11);
            Label(point.x-11,point.y-11,22,22,key,15,true,Cream);
        }

        void MeadowMap()
        {
            bool hall=town.FoundedVillage;
            int homeX=hall ? town.HallX : town.StopX, homeZ=hall ? town.HallZ : town.StopZ;
            bool inn=town.Known(town.InnX,town.InnZ), post=town.Known(town.PostX,Town.PostZ);
            bool home=(hall || town.HasStop) && town.Known(homeX,homeZ);
            bool pass=town.OpenMeadow && town.Known(Town.BakerX,Town.BakerZ);
            int count=(inn?1:0)+(post?1:0)+(home?1:0)+(pass?1:0);
            float stride=count==4 ? 48 : 52;
            float height=(count==4 ? 368 : 382)+stride*Max(1,count);
            var frame=new Rect((W-MapWidth)/2,(H-height)/2,MapWidth,height);
            if(ChartFrame(frame,"River Meadow",out var map)) { Map(); return; }
            if(DungeonRoute(map)) return;
            var key=new Rect(frame.x+10,map.yMax+61,336,stride*Max(1,count)+12);
            JournalPaper(key);
            if(count==0) Label(key.x,key.y,key.width,key.height,"No landmarks discovered",16,true,Sepia);
            var player=town.Workers[town.Player];
            var here=ChartPoint(map,player.X,player.Z);
            var arch=town.SecretAt(Secret.Ruins);
            var door=ChartPoint(map,arch.X,arch.Z);
            if((here-door).sqrMagnitude<20*20) here=door+(map.center-door).normalized*21;
            int row=0;
            bool Landmark(int gx,int gz,string name,string shortName,bool village=false)
            {
                var point=ChartPoint(map,gx,gz);
                string number=(row+1).ToString();
                if((point-here).sqrMagnitude<15*15) here=point+new Vector2(12,-10);
                MapNumber(point,number);
                float top=key.y+6+row*stride;
                if(row>0) Box(new Rect(key.x+15,top-3,306,1),new Color32(164,117,60,130),0);
                row++;
                MapNumber(new Vector2(key.x+26,top+23),number);
                Label(key.x+42,top,119,44,name,17,true,Pen);
                if(shortName=="baker")
                {
                    if(!MailButton(key.x+168,top,156,"Hill pass")) return false;
                    OpenPass(true);
                    return true;
                }
                if(!MailButton(key.x+168,top,156,(Personal ? "Walk to " : "View ")+shortName,
                    enabled:!Personal || town.CanArrangePack)) return false;
                if(Personal && village) WalkFromLetter(town.HomeX,town.HomeZ);
                else if(Personal) WalkFromLetter(gx,gz+1);
                else { Map(); Deselect(); world.Focus(gx,gz); }
                return true;
            }
            if(pass && Landmark(Town.BakerX,Town.BakerZ,"Hill baker","baker")) return;
            if(inn && Landmark(town.InnX,town.InnZ,"Lantern Inn","inn")) return;
            if(post && Landmark(town.PostX,Town.PostZ,"Trading post","post")) return;
            if(home && Landmark(homeX,homeZ,hall?"Village hall":"Camp",hall?"hall":"camp",hall)) return;
            if(map.Contains(here))
            {
                Box(new Rect(here.x-5,here.y-5,10,10),Ink,5);
                Box(new Rect(here.x-4,here.y-4,8,8),Cream,4);
            }
            float bottom=key.yMax+(count==4 ? 0 : 5);
            bool split=hall || !town.HasStop;
            Label(map.x,bottom,split?156:328,46,map.Contains(here) ? "●  Runa" : "Runa off map",16,true,Cream);
            if(!hall && !town.HasStop) Label(key.x+168,bottom,156,46,"No camp yet",16,false,Gold);
            if(hall && MailButton(key.x+168,bottom,156,"Adventure map",true))
            {
                Map();
                OpenAtlas();
            }
        }

        // Keep the 46-point tap areas separate even when a turn brings two pins close.
        Rect ScoutTarget(Rect map,Landmark place)
        {
            var point=ChartPoint(map,place.X,place.Z);
            foreach(var neighbour in Town.Places)
            {
                if(place.X==neighbour.X && place.Z==neighbour.Z) continue;
                var delta=point-ChartPoint(map,neighbour.X,neighbour.Z);
                if(Abs(delta.x)>=46 || Abs(delta.y)>=46) continue;
                if(Abs(delta.x)>Abs(delta.y)) point.x+=Sign(delta.x)*(47-Abs(delta.x))/2;
                else point.y+=Sign(delta.y)*(47-Abs(delta.y))/2;
            }
            return new Rect(point.x-23,point.y-23,46,46);
        }

        bool DungeonRoute(Rect map)
        {
            var arch=town.SecretAt(Secret.Ruins);
            var point=ChartPoint(map,arch.X,arch.Z);
            var pin=point;
            if(atlas)
            {
                // Leave each scout target intact when the arch projects beside it.
                foreach(var place in Town.Places)
                {
                    var other=ScoutTarget(map,place).center;
                    if(Abs(pin.x-other.x)>=45 || Abs(pin.y-other.y)>=45) continue;
                    pin.x=other.x+Sign(pin.x-map.center.x)*45;
                }
            }
            pin.x=Clamp(pin.x,map.x+22,map.xMax-22);
            pin.y=Clamp(pin.y,map.y+22,map.yMax-22);
            if((point-pin).sqrMagnitude>16*16)
                Box(new Rect(point.x-4,point.y-4,8,8),Gold,4);
            Outline(new Rect(pin.x-15,pin.y-15,30,30),Warning,Gold,15,2);
            ActionIcon(pin.x-11,pin.y-11,22,MarkArt.Door);
            bool ready=town.CanWalkToLandmark;
            bool arrived=ready && town.GuidingHero && town.AtSecret(Secret.Ruins);
            string label=arrived ? "Enter dungeon" : ready ? "Walk to dungeon" :
                town.Hero?.Adventurer==true ? "Runa is away" : "Runa is busy";
            bool tapped=ready && ActionAt(new Rect(pin.x-22,pin.y-22,44,44),"Dungeon");
            if(!MailButton(map.x,map.yMax+5,map.width,label,arrived,ready) && !tapped) return false;
            if(arrived) BeginExpedition();
            else
            {
                string issue=town.WalkToDungeon();
                if(issue!="") { Notice(issue); return true; }
                CloseTrail();
                Deselect();
                FocusResident();
                Notice("Walking to the dungeon");
            }
            return true;
        }

        void AdventureMap()
        {
            var bounds=AdventureBounds;
            zones.Add(bounds);
            bool river=!Personal && town.RiverSource>=0 && town.RiverCraft==RegionalCraft.None;
            if(ChartFrame(bounds,river ? null : "Paths beyond the bridge",out var map)) { Deselect(); return; }
            if(river)
            {
                Label(bounds.x+54,bounds.y+5,100,46,"River notes",17,true,Gold);
                RiverButton(bounds.x+154,bounds.y+5,146);
                if(panel!=Panel.Map) return;
            }
            Vector2 Point(float a,float b) => ChartPoint(map,a,b);
            foreach(var site in town.Sites)
            {
                if(site.Kind==Kind.Hall || Abs(site.X-chartOriginX)>ChartReach || Abs(site.Z)>ChartRadius) continue;
                var roof=Point(site.X,site.Z);
                Box(new Rect(roof.x-4,roof.y-3,8,6),Ink,1);
                Box(new Rect(roof.x-3,roof.y-2,6,4),site.Complete ? Cream : Brass,1);
            }
            if(Abs(town.HallX-chartOriginX)<=ChartReach && Abs(town.HallZ)<=ChartRadius)
            {
                var hall=Point(town.HallX,town.HallZ);
                Emblem(hall.x-13,hall.y-13,26,7);
            }
            var hero=town.Hero;
            for(int i=0;i<Town.Places.Length;i++)
            {
                var p=Town.Places[i];
                var pt=Point(p.X,p.Z);
                var hit=ScoutTarget(map,p);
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
            if(hero!=null && Abs(hero.X-chartOriginX)<=ChartReach && Abs(hero.Z)<=ChartRadius)
            {
                var pos=Point(hero.X,hero.Z);
                Box(new Rect(pos.x-14,pos.y-14,28,28),Gold,14);
                Portrait(town.Workers.IndexOf(hero),pos.x-13,pos.y-13,26);
            }
            if(DungeonRoute(map)) return;
            float x=map.x,y=map.yMax+54;
            JournalPaper(new Rect(x-4,y,336,119));
            float actions=y+124;
            var place=Town.Places[journey];
            string title=town.Known(place.X,place.Z) ? place.Name : place.Rumour;
            string stock=journey==1 ? "" : "  ·  "+(journey==0 ? town.Slate : town.IronSeams)+" seams";
            Label(x,y+6,328,26,title+stock,19,true,Pen);
            bool notes=town.RiverSource<0 && town.BeyondRiver(journey);
            if(InlineChartNotice) Label(x+5,y+30,318,34,toast,14,true,Pen);
            else Label(x,y+33,328,26,notes ? place.Reward+" + river notes" : "Bring home  ·  "+place.Reward,16,false,Pen);
            if(hero!=null)
            {
                Label(x,y+62,328,45,hero.Name+"  ·  "+hero.Status,16,true,Sepia);
                if(MailButton(x,actions,160,"Follow",true))
                {
                    SelectWorker(town.Workers.IndexOf(hero));
                    zoom=6;
                }
                if(MailButton(x+168,actions,160,hero.Task==Work.Explore ? "Recall" : "Returning",false,hero.Task==Work.Explore))
                    town.RecallHero();
                return;
            }
            if(!town.Workers.Exists(w=>w.Face==candidateFace)) NextHero();
            int index=town.Workers.FindIndex(w=>w.Face==candidateFace);
            bool ready=index>=0 && town.Eligible(town.Workers[index]);
            string blocked=town.BlockedJourney(journey);
            string price=journey==0 ? "Free scouting trip" : $"1 {place.Price.ToString().ToLowerInvariant()}  ·  {town.Available(place.Price)} in hall";
            if(journey==1) price+="  ·  Supper "+town.SupperCost;
            Label(x,y+62,328,23,price,16,false,Pen);
            if(!Personal && town.HallReady && town.AcrossRiver(place.X,place.Z))
            {
                bool building=town.BridgeBuilder!=null;
                Label(x,y+86,328,24,building ? "Bridge underway · Wait for the builder" :
                    "Compare crossings before spending",15,true,Sepia);
                if(MailButton(x,actions,328,"Plan bridge",true,!building,16)) BridgeMode(journey);
                return;
            }
            Label(x,y+86,328,24,blocked!="" ? blocked : ready ?
                index==town.Adventurer ? "Hero · No village worker needed" : "One less worker until your scout returns" :
                "Choose a free scout",15,true,Sepia);
            if(index>=0) Portrait(index,x,actions+2,42);
            if(MailButton(x+46,actions,122,index<0 ? "Waiting" : town.Workers[index].Name+"  ›",size:16)) NextHero();
            if(MailButton(x+174,actions,154,index>=0 && index==town.Adventurer ? "Send hero" : "Send scout",true,ready && blocked=="",16))
                town.SendHero(index,journey);
        }
    }
}
