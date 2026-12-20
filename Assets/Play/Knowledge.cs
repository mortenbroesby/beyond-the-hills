using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D meadow,schoolArt;
        static readonly Color MutedText=new Color32(205,209,211,255);
        void LockedPanel(Rect r,bool focus=false)
        {
            Box(r,focus?Color.white:new Color32(112,117,118,255),5);
            Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),new Color32(47,51,53,255),4);
        }
        static string BuildingName(Kind kind) => kind switch
        {
            Kind.School=>"House of Learning",
            Kind.Fishery=>"Fisher hut",
            _=>kind.ToString()
        };
        Study inspected;

        void OpenKnowledge()
        {
            if(!meadow) meadow=Resources.Load<Texture2D>("Knowledge");
            inspected=town.Topic;
            Open(Panel.Knowledge);
        }

        static string StudyName(Study study) => study switch
        {
            Study.Practice=>"Workshop practice",
            Study.Milling=>"Improved milling",
            _=>"Efficient sawing"
        };

        void KnowledgeMap()
        {
            float width=narrow ? Min(W-52,450) : Min(W-60,824);
            float height=narrow ? Min(H-72,694) : 480;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            Label(x+44,y,width-88,46,"Village knowledge",24,true,Cream);
            if(Dismiss(new Rect(x+width-44,y,44,44))) { Map(); return; }
            y+=48;
            float w=narrow ? width : width-304, h=height-48-(narrow ? 196 : 0);
            GUI.DrawTexture(new Rect(x,y,w,h),meadow,ScaleMode.ScaleAndCrop);
            float fork=y+h*.52f;
            void Path(Rect r)
            {
                Box(r,Ink,2);
                Box(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),town.Learned(Study.Practice)?Gold:Cream,2);
            }
            Path(new Rect(x+w*.5f-3,y+h*.34f,6,h*.18f+3));
            Path(new Rect(x+w*.255f-3,fork-3,w*.49f+6,6));
            Path(new Rect(x+w*.255f-3,fork-2,6,h*.20f));
            Path(new Rect(x+w*.745f-3,fork-2,6,h*.20f));

            void Node(Study study,Kind building,float center,float bottom)
            {
                bool root=study==Study.Practice, chosen=inspected==study;
                float size=Min(128,h*.36f-16), span=root?166:Min(158,w*.47f);
                var plaque=new Rect(center-span/2,bottom-32,span,32);
                bool locked=!root && !town.Learned(Study.Practice);
                WorkshopPicture((int)building,new Rect(center-size/2,plaque.y-size+6,size,size),locked:locked);
                if(locked) LockedPanel(plaque,chosen);
                else Inset(plaque,chosen?Pine:Cream);
                Label(plaque.x,plaque.y,span,30,StudyName(study),15,true,locked?Color.white:chosen?Cream:Ink);
                bool done=town.Learned(study);
                bool active=town.Scholar>=0 && town.Topic==study;
                if(done || active || locked)
                {
                    float top=plaque.y-27;
                    var badge=new Rect(center+9,top,64,26);
                    if(locked) LockedPanel(badge);
                    else Inset(badge,done?Moss:Gold);
                    Label(center+9,top,64,24,done?"Learned":active?(town.ScholarPresent?"Studying":"Walking"):"Locked",13,true,active?Ink:Cream);
                }
                if(GUI.Button(new Rect(plaque.x,plaque.y-size+6,span,size+26),GUIContent.none,GUIStyle.none))
                    inspected=study;
            }
            Node(Study.Practice,Kind.School,x+w*.5f,y+h*.46f);
            Node(Study.Milling,Kind.Windmill,x+w*.255f,y+h*.94f);
            Node(Study.Sawing,Kind.Sawmill,x+w*.745f,y+h*.94f);
            StudyDetails(narrow?x:x+w+8,narrow?y+h+6:y,narrow?w:296,narrow?190:h);
        }

        void StudyDetails(float x,float y,float width,float height)
        {
            int scholar=town.Scholar;
            bool active=scholar>=0 && town.Topic==inspected;
            bool done=town.Learned(inspected);
            bool locked=inspected!=Study.Practice && !town.Learned(Study.Practice);
            int work=town.StudyTicks(inspected), cost=town.StudyCost(inspected);
            string benefit=inspected switch {
                Study.Practice=>"Unlocks the fisher hut and two studies.",
                Study.Milling=>"Each grain yields 2 flour instead of 1.",
                _=>"3 planks per log · Unlocks warehouse"
            };
            Inset(new Rect(x,y,width,height),Pine);
            if(!narrow)
            {
                if(scholar>=0) Portrait(scholar,x+width/2-53,y+26,106);
                else WorkshopPicture((int)Kind.School,new Rect(x+width/2-53,y+26,106,106));
                y+=152;
            }
            float gap=narrow?0:14;
            Label(x,y+5,width,30,StudyName(inspected),22,true,Gold);
            Label(x,y+35+gap,width,25,benefit,15);
            y+=62+2*gap;
            int school=town.SchoolIndex;
            Site house=school<0 ? null : town.Sites[school];
            bool ready=house!=null && house.Complete && !house.Suspended;
            string status=done?"Learned":locked?"Learn Workshop practice first":
                !town.HallReady?"Build the hall to begin":house==null?"Needs a House of Learning":
                house.Suspended?"School suspended":!house.Complete?"School under construction":
                scholar<0?"Needs one free villager":town.Workers[scholar].Name+" · "+
                (!town.ScholarPresent?"Walking to school":active?"At school":StudyName(town.Topic));
            if(narrow && scholar>=0 && !done && !locked) Portrait(scholar,x+12,y,36);
            Label(x+20,y,width-40,34,status,16);
            y+=38+gap;
            Box(new Rect(x+18,y,width-36,7),Ink,3);
            if(work>0) Box(new Rect(x+18,y,(width-36)*work/cost,7),Gold,3);
            Label(x,y+9,width,22,done?"Study complete":
                (paused?"Time paused · ":"")+Town.NormalSeconds(cost-work)+" s of study left",15);
            y+=35+gap;
            bool available=scholar>=0 || town.Workers.Exists(worker=>worker.Task==Work.Idle && !worker.Adventurer);
            Kind? reward=inspected switch {
                Study.Practice=>Kind.Fishery,
                Study.Sawing=>Kind.Warehouse,
                _=>(Kind?)null
            };
            string action;
            if(done) action=reward.HasValue ? "Build "+BuildingName(reward.Value).ToLowerInvariant() : "Back to village";
            else if(locked) action="View Workshop practice";
            else if(!town.HallReady) action="Found the village";
            else if(house==null) action="Build House of Learning · 1 plank";
            else if(!ready) action="View school";
            else if(active) action="Pause and release";
            else if(scholar>=0) action="Switch study";
            else if(!available) action="Waiting for a villager";
            else action=work>0?"Resume study":"Assign a villager";
            if(!Button(x+12,y,width-24,action,!active,done || locked || !ready || available,17)) return;
            if(done && reward.HasValue) PlaceMode(reward.Value);
            else if(done) Map();
            else if(locked) inspected=Study.Practice;
            else if(!town.HallReady) Open(Panel.Construct);
            else if(house==null) PlaceMode(Kind.School);
            else if(!ready) SelectSite(school,true);
            else if(active) town.PauseStudy();
            else town.StartStudy(inspected);
        }
    }
}
