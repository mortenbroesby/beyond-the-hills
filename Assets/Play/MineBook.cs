using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        enum MinePage { Clock, Runa, Chart, Gems, Actions }
        MinePage minePage;
        readonly System.Collections.Generic.Stack<MinePage> mineHistory=new();
        CaveTrail mappedGallery;
        Texture2D galleryInk;

        void InspectMine(MinePage next)
        {
            if(panel==Panel.CaveBook) mineHistory.Push(minePage);
            else mineHistory.Clear();
            minePage=next;
            Open(Panel.CaveBook);
        }

        void MineBook()
        {
            bool clock=minePage==MinePage.Clock;
            float w=Min(W-24,392),h=clock ? 226 : minePage==MinePage.Actions ? 322 : 474;
            float x=(W-w)/2,y=(H-h)/2;
            Outline(new Rect(x,y,w,h),Binding,JournalBrass,20,2);
            string title=minePage switch
            {
                MinePage.Clock=>$"{town.CurrentSeason} {town.SeasonDay}   ·   {town.Hour:00}:{town.Minute:00}",
                MinePage.Actions=>"Mine actions",
                MinePage.Chart=>town.Cave.Name,
                MinePage.Runa=>"Runa’s pack",
                _=>"Gemstones"
            };
            Label(x+10,y+6,w-20,44,title,21,true,Gold);
            if(MailButton(x+14,y+h-59,w-28,"Back")) { Back(); return; }
            if(minePage==MinePage.Actions)
            {
                Label(x+20,y+48,w-40,94,"Follow the tracks to a seam. Stop beside it to mine. Move to cancel. Break loose rock to uncover ladders.",17,false,Cream);
                if(MailButton(x+14,y+148,w-28,"Gallery map",true)) InspectMine(MinePage.Chart);
                else if(MailButton(x+14,y+202,w-28,"Gemstones")) InspectMine(MinePage.Gems);
                return;
            }
            if(clock)
            {
                if(MailButton(x+14,y+54,w-28,paused ? "Resume" : "Pause",true))
                { paused=!paused; Back(); return; }
                if(MailButton(x+14,y+108,w-28,showTrailTime ? "Hide time" : "Show time"))
                    TogglePreference(TrailTimeKey,ref showTrailTime);
                return;
            }

            if(!journalArt) journalArt=Resources.Load<Texture2D>("JournalArt");
            var paper=new Rect(x+12,y+54,w-24,h-126);
            JournalPaper(paper);
            if(minePage==MinePage.Gems) GemCollection(paper);
            else if(minePage==MinePage.Chart) MineChart(paper);
            else
            {
                var runa=town.Workers[town.Adventurer];
                Portrait(town.Adventurer,paper.x+14,paper.y+13,60);
                Label(paper.x+76,paper.y+14,paper.width-90,28,$"Health {town.Health} / 100",18,true,Pen);
                Label(paper.x+76,paper.y+41,paper.width-90,25,$"{runa.Packed} of {Town.PackSize} slots",16,false,Sepia);
                float pitch=(paper.width-22)/6;
                for(int i=0;i<Town.PackSize;i++)
                {
                    var r=new Rect(paper.x+13+i%6*pitch,paper.y+87+i/6*pitch,pitch-4,pitch-4);
                    DrawSlot(runa.Slots[i],i,r,false,i==runa.Equipped,false,false);
                }
                Label(paper.x+8,paper.yMax-43,paper.width-16,38,"Change equipment on the surface.",15,false,Pen);
            }
        }

        void MineChart(Rect paper)
        {
            var c=town.Cave;
            var floor=c.Floor;
            const int size=CaveTrail.Side,half=CaveTrail.Radius;
            if(mappedGallery!=floor)
            {
                if(!galleryInk) galleryInk=new Texture2D(size,size,TextureFormat.RGBA32,false)
                    { wrapMode=TextureWrapMode.Clamp };
                for(int z=-half;z<=half;z++)
                for(int x=-half;x<=half;x++)
                    galleryInk.SetPixel(x+half,z+half,floor.Floor(x,z) ? Binding : Color.clear);
                galleryInk.Apply(false);
                mappedGallery=floor;
            }
            var chart=new Rect(paper.center.x-141,paper.y+4,282,282);
            Picture(chart,galleryInk);
            Vector2 Point(float x,float z) => chart.center+new Vector2(x,-z)*(chart.width/size);
            void Pin(Vector2 pos,Color color)
            {
                Outline(new Rect(pos.x-7,pos.y-7,14,14),color,Cream,7,2);
            }
            var door=new Color32(171,51,30,255);
            Pin(Point(CaveTrail.DoorX,CaveTrail.DoorZ),door);
            Pin(Point(c.X,c.Z),Gold);
            Pin(new Vector2(paper.x+38,paper.yMax-41),Gold);
            Label(paper.x+49,paper.yMax-56,65,30,"Runa",16,true,Pen);
            Pin(new Vector2(paper.center.x-21,paper.yMax-41),door);
            Label(paper.center.x-8,paper.yMax-56,140,30,"Mosgrim’s door",16,true,Pen);
        }
    }
}
