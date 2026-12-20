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
            Label(x+8,y,width-16,56,"Practise in this valley. Skip any step or leave whenever you like.",17,true);
            void Topic(float top,Lesson lesson,int image,string title,string hint)
            {
                var rect=new Rect(x,y+top,width,84);
                Inset(rect,town.Tutorial==lesson ? Moss : Walnut);
                Emblem(x+6,rect.y+16,50,image);
                Label(x+57,rect.y+5,width-68,30,title,19,true,Gold);
                Label(x+57,rect.y+33,width-68,44,hint,15);
                if(GUI.Button(rect,GUIContent.none,GUIStyle.none)) StartTutorial(lesson);
            }
            if(Personal)
            {
                Topic(65,Lesson.Resident,4,"Life as a resident","Explore on foot, fish and use your pack.");
                Topic(155,Lesson.Harvest,5,"First harvest","Gather seeds, grow grain and bring it home.");
                Topic(245,Lesson.Iron,6,"Iron tools","Equip a pickaxe, mine ore and work the forge.");
            }
            else
            {
                Topic(65,Lesson.Village,7,"Run the village","Found the hall, make planks and plan a crossing.");
                Label(x+14,y+170,width-28,82,"For walking, fishing and harvest lessons, play as a resident and open Tools → Tutorials.",17);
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

        void RoleLesson()
        {
            int page=town.LessonPage;
            (int icon,string title,string hint,bool done) = Personal ? ResidentPage(page) : VillagePage(page);
            float width=Min(W-16,376),left=narrow ? (W-width)/2 : 8;
            float top=Personal || W>=874 ? 72 : 140;
            Card(left,top,width,144);
            Emblem(left+8,top+7,42,icon);
            Label(left+52,top+4,width-62,33,$"{page+1}/{Town.RolePages}   {title}",18,true,Gold);
            Label(left+10,top+40,width-20,48,hint,16);
            float step=(width-22)/3;
            if(Button(left+6,top+92,step,"Exit",size:16)) town.SetLesson(Lesson.Off);
            if(Button(left+11+step,top+92,step,"Back",false,page>0,16)) TurnLesson(-1);
            if(Button(left+16+step*2,top+92,step,page==Town.RolePages-1 ? "Finish" : done ? "Next" : "Skip step",true,true,16))
                TurnLesson(1);
        }

        (int,string,string,bool) ResidentPage(int page)
        {
            var w=town.Workers[town.Controlled];
            switch(page)
            {
                case 0:
                    return (4,"Take a walk",town.Walked ? "You’re moving. Walk into the mist to reveal more of the valley." :
                        Input.touchSupported ? "Drag the stick or tap open ground. Walk wherever you like." :
                        "Use WASD or click open ground. Walk into the mist to explore.",town.Walked);
                case 1:
                    if(w.Catch || w.FishingSkill>0)
                        return (12,"Your first catch","Each fish feeds one villager. Your next cast will be faster.",true);
                    if(w.Task==Work.Fishing)
                        return (12,"Fishing","Wait for a bite or move to stop. You’ll bring the catch home.",true);
                    return (12,"Fish from shore","Choose Fish to walk to a nearby shore. You can cast before the hall is built.",false);
                case 2:
                    return (5,"Wild seeds",town.FoundSeeds ? "You found seeds. Choose Sow in Tools to preview a planting spot." :
                        "Choose Find seeds, then Gather. Walking past a patch leaves it alone.",town.FoundSeeds);
                case 3:
                    return (7,"Carry a load",w.Packed>0 ? "The first six slots are on your quick bar. Select a tool there to equip it." :
                        "At home, open Pack. Choose stone in Hall stores and take one.",w.Packed>0);
                default:
                    return (11,"Choose your day","Zoom out and keep walking. Tap Village to plan, then tap your name to return.",true);
            }
        }

        (int,string,string,bool) VillagePage(int page)
        {
            if(page==0)
            {
                if(town.HallReady) return (7,"Your hall","The hall stores village supplies. Tap it to inspect your stock.",true);
                return (7,"From camp to hall",town.Sites[0].Suspended ?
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
                return (logs ? 0 : 13,logs ? "A supply of logs" : "Make planks",hint,site!=null);
            }
            if(page==3)
                return (2,"Cross the river",town.Bridges.Count>0 ? "A bridge is open. Plan a road across it to shorten the trip." :
                    town.BridgeBuilder!=null ? "Watch the builder fit the deck. The far bank opens when it’s finished." :
                    "With a spare plank, choose Build → Bridge and tap a narrow stretch of river.",town.Bridges.Count>0 || town.BridgeBuilder!=null);
            return (11,"Care for the village",town.PackedSupper ?
                "Tonight’s supper is packed. Tap the day to check beds and future meals." :
                "Tap the day to check supper. Fish feed one each and bread feeds two.",true);
        }
    }
}
