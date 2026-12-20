using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Texture2D meadow;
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
            foreach(float side in new[]{.255f,.745f})
                Path(new Rect(x+w*side-3,fork-2,6,h*.20f));

            void Node(Study study,Kind building,float center,float bottom)
            {
                bool root=study==Study.Practice, chosen=inspected==study;
                float size=Min(128,h*.36f-16), span=root?166:Min(158,w*.47f);
                var plaque=new Rect(center-span/2,bottom-32,span,32);
                WorkshopPicture((int)building,new Rect(center-size/2,plaque.y-size+6,size,size));
                Inset(plaque,chosen?Pine:Cream);
                Label(plaque.x,plaque.y,span,30,StudyName(study),15,true,chosen?Cream:Ink);
                bool done=town.Learned(study);
                bool active=town.Scholar>=0 && town.Topic==study;
                if(done || active || (study!=Study.Practice && !town.Learned(Study.Practice)))
                {
                    float top=plaque.y-27;
                    Inset(new Rect(center+9,top,64,26),done?Moss:active?Gold:Walnut);
                    Label(center+9,top,64,24,done?"Learned":active?"Studying":"Locked",13,true,active?Ink:Cream);
                }
                if(GUI.Button(new Rect(plaque.x,plaque.y-size+6,span,size+26),GUIContent.none,GUIStyle.none))
                    inspected=study;
            }
            Node(Study.Practice,Kind.Hall,x+w*.5f,y+h*.46f);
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
                Study.Practice=>"Opens milling and sawing studies.",
                Study.Milling=>"Each grain yields 2 flour instead of 1.",
                _=>"Each log yields 3 planks instead of 2."
            };
            Inset(new Rect(x,y,width,height),Pine);
            if(!narrow)
            {
                if(scholar>=0) Portrait(scholar,x+width/2-53,y+26,106);
                else WorkshopPicture((int)Kind.Hall,new Rect(x+width/2-53,y+26,106,106));
                y+=152;
            }
            float gap=narrow?0:14;
            Label(x,y+5,width,30,StudyName(inspected),22,true,Gold);
            Label(x,y+35+gap,width,25,benefit,16);
            y+=62+2*gap;
            string status=!town.HallReady?"Build the hall to begin":locked?"Learn Workshop practice first":
                done?"Learned":scholar<0?"Needs one free villager":
                town.Workers[scholar].Name+" · "+StudyName(town.Topic);
            if(narrow && scholar>=0 && !done && !locked) Portrait(scholar,x+12,y,36);
            Label(x+20,y,width-40,34,status,16);
            y+=38+gap;
            Box(new Rect(x+18,y,width-36,7),Ink,3);
            if(work>0) Box(new Rect(x+18,y,(width-36)*work/cost,7),Gold,3);
            Label(x,y+9,width,22,done?"Study complete":
                (paused?"Time paused · ":"")+CeilToInt((cost-work)/20f)+" s of study left",15);
            y+=35+gap;
            string action=done?"Back to village":locked?"View Workshop practice":active?"Pause and release":
                scholar>=0?"Switch study":work>0?"Resume study":"Assign a villager";
            bool available=scholar>=0 || town.Workers.Exists(worker=>worker.Task==Work.Idle && !worker.Adventurer);
            bool enabled=done || locked || (town.HallReady && available);
            if(!enabled) action=town.HallReady?"Waiting for a villager":"Hall required";
            if(!Button(x+12,y,width-24,action,!active,enabled,17)) return;
            if(done) Map();
            else if(locked) inspected=Study.Practice;
            else if(active) town.PauseStudy();
            else town.StartStudy(inspected);
        }
    }
}
