using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        static readonly string SawmillLesson = SawmillHint();

        static string SawmillHint()
        {
            var batch=ProductionCatalog.Batch(Good.Plank);
            string logs=batch.Amount==1 ? "one log" : batch.Amount+" logs";
            string planks=batch.Yield==1 ? "one plank" : batch.Yield==2 ? "two planks" : batch.Yield+" planks";
            return $"Place a sawmill on level land. A worker turns {logs} into {planks}.";
        }

        void StartTutorial(Lesson lesson)
        {
            town.SetLesson(lesson);
            if(lesson!=Lesson.Off) Deselect();
            Open(Panel.Map);
            toast="";
        }

        void TutorialMenu(float x,float y,float width)
        {
            Label(x,y,width,29,Personal ? "On foot" : "In charge of the village",20,true,Gold,titleFont);
            Label(x,y+28,width,30,"Skip a step or leave whenever you like.",15);
            void Topic(float top,Lesson lesson,MarkArt image,string title,string hint)
            {
                var rect=new Rect(x,y+top,width,84);
                Outline(rect,town.Tutorial==lesson ? Moss : Pine,town.Tutorial==lesson ? Gold : Line,14,1);
                ActionIcon(x+6,rect.y+16,50,image);
                Label(x+57,rect.y+5,width-68,30,title,19,true,Gold,titleFont);
                Label(x+57,rect.y+33,width-68,44,hint,15);
                if(ActionAt(rect,title)) StartTutorial(lesson);
            }
            if(Personal)
            {
                Topic(65,Lesson.Resident,MarkArt.Boot,"Life as a resident","Explore on foot, fish and use your pack.");
                Topic(155,Lesson.Harvest,MarkArt.Wheat,"First harvest","Gather seeds, grow grain and bring it home.");
                Topic(245,Lesson.Iron,MarkArt.Pickaxe,"Iron tools","Equip a pickaxe, mine ore and work the forge.");
            }
            else
            {
                Topic(65,Lesson.Village,MarkArt.Hall,"Run the village","Found the hall, make planks and plan a crossing.");
                if(town.Adventurer>=0) Portrait(town.Adventurer,x+width/2-31,y+166,62);
                else ActionIcon(x+width/2-31,y+166,62,MarkArt.Boot);
                Label(x+14,y+234,width-28,88,$"For fishing, farming and mining, guide Runa and open {(TouchControls ? "Ledger" : "Actions")} → Tools → View and help → Tutorials.",16);
            }
            if(Button(x,y+353,width,town.Tutorial==Lesson.Off ? "Back to free play" : "End tutorial",size:17))
                StartTutorial(Lesson.Off);
        }

        // Reading or leaving a page never sends an order, changes roles or moves the camera.
        void TurnLesson(int delta)
        {
            int page=town.LessonPage+delta;
            if(page>=Town.RolePages) town.SetLesson(Lesson.Off);
            else town.LessonPage=Max(0,page);
        }

        void RoleLesson(float afterNotice=0)
        {
            int page=town.LessonPage;
            (MarkArt icon,string title,string hint,bool done) = Personal ? ResidentPage(page) : VillagePage(page);
            float width=Min(W-16,376),left=narrow ? (W-width)/2 : 8;
            float top=Max(BelowRole(left+width),afterNotice);
            Card(left,top,width,144);
            ActionIcon(left+10,top+5,37,icon);
            Label(left+49,top+4,width-131,35,title,19,true,Gold,titleFont);
            Label(left+width-79,top+3,70,25,$"{page+1} / {Town.RolePages}",14,true);
            for(int i=0;i<Town.RolePages;i++)
                Box(new Rect(left+width-75+i*13,top+31,10,4),i==page ? Gold : Moss,2);
            Label(left+10,top+40,width-20,48,hint,16);
            float step=(width-22)/3;
            if(Button(left+6,top+92,step,"Exit",size:16)) town.SetLesson(Lesson.Off);
            if(Button(left+11+step,top+92,step,"Back",false,page>0,16)) TurnLesson(-1);
            if(Button(left+16+step*2,top+92,step,page==Town.RolePages-1 ? "Finish" : done ? "Next" : "Skip step",true,true,16))
                TurnLesson(1);
        }

        (MarkArt,string,string,bool) ResidentPage(int page)
        {
            var w=town.Workers[town.Controlled];
            switch(page)
            {
                case 0:
                    return (MarkArt.Boot,"Take a walk",town.Walked ? "You’re moving. Walk into the mist to reveal more of the valley." :
                        TouchControls ? "Drag the stick to walk. Release it to stop." :
                        "Use WASD or the arrow keys. Walk into the mist to explore.",town.Walked);
                case 1:
                    if(w.Catch || w.FishingSkill>0)
                        return (MarkArt.Fish,"Your first catch","Each fish feeds one villager. Your next cast will be faster.",true);
                    if(w.Task==Work.Fishing)
                        return (MarkArt.Fish,"Fishing","Wait for a bite or move to stop. You’ll bring the catch home.",true);
                    return (MarkArt.Fish,"Fish from shore",$"At a riverbank, choose {(TouchControls ? "Ledger" : "Actions")} → Tools → Fish once.",false);
                case 2:
                    return (town.FoundSeeds ? MarkArt.Seed : MarkArt.Gather,"Wild seeds",town.FoundSeeds ? $"Choose {(TouchControls ? "Ledger" : "Actions")} → Tools → Sow to preview a planting spot." :
                        $"Choose {(TouchControls ? "Ledger" : "Actions")} → Tools → Gather, then confirm. Walking is safe.",town.FoundSeeds);
                case 3:
                    return (MarkArt.Pack,"Carry a load",w.Packed>0 ? "The first six slots are on your quick bar. Select a tool there to equip it." :
                        "At home, open Pack. Choose stone in Hall stores and take one.",w.Packed>0);
                default:
                    return (MarkArt.Tools,"Choose your day",TouchControls ? "Open Build to plan. Tap the cottage icon to manage staff." : "Open Actions → Build to plan. Tap the cottage icon to manage staff.",true);
            }
        }

        (MarkArt,string,string,bool) VillagePage(int page)
        {
            if(page==0)
            {
                if(town.HallReady) return (MarkArt.Hall,"Your hall","The hall stores village supplies. Tap it to inspect your stock.",true);
                return (MarkArt.Hall,"From camp to hall",town.Sites[0].Suspended ?
                    "Choose Build on the camp card. One plank raises the hall. You can also wait." :
                    "A worker is raising the hall. Watch the frame take shape.",!town.Sites[0].Suspended);
            }
            if(page==1 || page==2)
            {
                bool logs=page==1;
                Kind kind=logs ? Kind.Woodcutter : Kind.Sawmill;
                var site=town.Sites.Find(s=>s.Kind==kind);
                string hint=!town.HallReady ? "After the hall is ready, use Build to choose a level site." :
                    site==null ? logs ? "Select Build, then Woodcutter. Tap level land and confirm Build here." :
                        SawmillLesson :
                    !site.Complete ? "Follow the plank from the hall. Tap the site to inspect the job." :
                    logs ? "Tap the woodcutter to check logs and set village haulers. They supply sawmills." :
                        "The sawmill supplies new planks for homes and bridges.";
                return (logs ? MarkArt.Logs : MarkArt.Planks,logs ? "A supply of logs" : "Make planks",hint,site!=null);
            }
            if(page==3)
                return (MarkArt.Bridge,"Cross the river",town.Bridges.Count>0 ? "A bridge is open. Plan a road across it to shorten the trip." :
                    town.BridgeBuilder!=null ? "Watch the builder fit the deck. The far bank opens when it’s finished." :
                    "With a spare plank, choose Build → Bridge and tap a straight stretch of river.",town.Bridges.Count>0 || town.BridgeBuilder!=null);
            return (MarkArt.Meal,"Care for the village",town.PackedSupper ?
                "Tonight’s supper is packed. Tap the day to check beds and future meals." :
                "Tap the day to check supper. Fish feed one each and bread feeds two.",true);
        }
    }
}
