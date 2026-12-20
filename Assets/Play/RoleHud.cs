using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void EnterValley()
        {
            if(saved==null) Open(Panel.Maps);
            else StartValley(saved);
        }

        bool teachRole;
        Difficulty difficulty=Difficulty.Normal;

        void BeginRole(bool village)
        {
            bool replace=saved!=null;
            StartValley(terrain:chosenValley,mode:difficulty);
            if(village)
            {
                ManageVillage();
                Centre();
                world.Size=zoom;
            }
            if(teachRole)
            {
                town.SetLesson(village ? Lesson.Village : Lesson.Resident);
                toast="";
            }
            teachRole=false;
            if(replace) Save();
        }

        void RoleChoice()
        {
            float width=narrow ? 326 : 636, height=narrow ? 512 : 460;
            float x=(W-width)/2,y=(H-height)/2;
            StonePanel(new Rect(x,y,width,height));
            Label(x,y,width,40,"How will you begin?",25,true,Gold);
            Label(x,y+40,width,32,ValleyName(chosenValley)+"  ·  Switch roles as you play.",16);
            float segment=(width-22)/3;
            for(int i=0;i<3;i++)
            {
                var choice=(Difficulty)i;
                if(Button(x+6+i*(segment+5),y+77,segment,choice.ToString(),difficulty==choice,size:17))
                    difficulty=choice;
            }
            string supplies=difficulty switch
            {
                Difficulty.Easy => "Village hall and bridge built.\nFirst supper packed.",
                Difficulty.Normal => "No buildings or bridges.\nFirst supper packed.",
                _ => "No buildings or bridges.\nFind food for the first supper."
            };
            Label(x+4,y+123,width-8,53,supplies,16,true,Cream);
            float span=narrow ? width-12 : width/2-12;
            bool Choice(bool village)
            {
                float left=x+6+(village && !narrow ? width/2 : 0);
                float top=y+181+(village && narrow ? 136 : 0);
                var r=new Rect(left,top,span,narrow ? 130 : 222);
                Inset(r,village ? Pine : Walnut);
                float art=narrow ? 84 : 96;
                var picture=new Rect(narrow ? left+9 : r.center.x-art/2,top+(narrow ? 20 : 6),art,art);
                if(village) Sprite(picture,workshops,new Rect(2,2,508,508));
                else Sprite(picture,folk[0],ValleyWorld.PortraitRegion(0));
                float a=narrow ? left+96 : left+10, b=r.xMax-a-10;
                Label(a,top+(narrow ? 6 : 102),b,62,village ?
                    "Plan roads and workshops.\nYou decide where to build." :
                    "Walk, gather and grow crops.\nLiv plans the village.",16);
                var button=new Rect(a,r.yMax-56,b,46);
                Inset(button,r.Contains(Event.current.mousePosition) && !Input.touchSupported ? Cream : Gold);
                Label(a,button.y,b,46,village ? "Village" : "Resident  ·  Marta",18,true,Ink);
                return GUI.Button(r,GUIContent.none,GUIStyle.none);
            }
            if(Choice(false)) { BeginRole(false); return; }
            if(Choice(true)) { BeginRole(true); return; }
            float bottom=y+height-52;
            if(Button(x+6,bottom,78,"Maps",size:15)) Back();
            float option=(width-100)/2;
            if(Button(x+89,bottom,option,"Free play",!teachRole,size:16)) teachRole=false;
            if(Button(x+94+option,bottom,option,"Tutorial",teachRole,size:16)) teachRole=true;
        }

        void RoleHeader()
        {
            float x=8, end=W-8;
            if(narrow) Card(x,8,W-16,58);
            else
            {
                Card(x,8,198,58);
                Card(end-240,8,240,58);
            }
            bool resident=Personal;
            float switchX=end-232, labelWidth=narrow ? switchX-x-50 : 138;
            if(resident) Portrait(town.Controlled,x+6,13,44);
            else Emblem(x+6,15,42,7);
            Label(x+48,12,labelWidth,24,resident ? town.Workers[town.Controlled].Name : "Village",18,true,Gold);
            Label(x+48,33,labelWidth,21,"Day "+town.Day+(narrow ? "" : " · "+town.Phase),14);
            Box(new Rect(x+53,55,labelWidth-12,3),Ink,1);
            Box(new Rect(x+53,55,(labelWidth-12)*town.DayTick/(Town.DaySeconds*20f),3),Gold,1);
            if(GUI.Button(new Rect(x+4,13,labelWidth+43,46),GUIContent.none,GUIStyle.none)) Open(Panel.Daily);
            if(Button(switchX,15,92,resident ? "Village  ›" : "Play as "+town.Workers[town.Player].Name,size:15))
            {
                if(resident) RequestVillage();
                else { follow=town.Player; PlayAs(); }
                return;
            }
            if(paused) Label(end-139,15,44,44,"Play",15,true,Gold);
            else for(int i=0;i<2;i++) Box(new Rect(end-124+i*9,26,5,21),Cream,1);
            if(GUI.Button(new Rect(end-139,15,44,44),GUIContent.none,GUIStyle.none)) paused=!paused;
            if(Tab(end-95,15,44,speed+"x")) speed=speed==1 ? 3 : speed==3 ? 6 : 1;
            Emblem(end-45,20,33,14);
            if(GUI.Button(new Rect(end-51,15,44,44),GUIContent.none,GUIStyle.none)) Settings();
        }

        void ResidentHud()
        {
            bool tending=gardenTool!=PlotKind.Walk;
            if(!ShowingNotice && town.Tutorial==Lesson.Resident) RoleLesson();
            if(!paused && !ShowingNotice && town.Tutorial is Lesson.Harvest or Lesson.Iron) ValleyLesson();
            if(CanTurnMap)
            {
                float row=H-(tending ? 175 : 71);
                TurnKey(W-(tending ? 142 : 244),row,-1);
                TurnKey(W-(tending ? 84 : 188),row,1);
            }
            if(tending) { GardenBar(); return; }
            WalkControls();
            HarvestShortcuts();
            float x=W-132,y=H-78;
            Card(x,y,124,72);
            if(CommandSlot(x+5,y+4,15,"Pack "+town.Workers[town.Controlled].Packed)) Open(Panel.Pack);
            if(CommandSlot(x+63,y+4,7,"Tools")) orders=true;
        }

        bool CommandSlot(float x,float y,int icon,string title)
        {
            var hit=new Rect(x,y,56,64);
            Icon(x+9,y+2,38,icon);
            Label(x,y+38,56,23,title,14,true,Cream);
            return GUI.Button(hit,GUIContent.none,GUIStyle.none);
        }
    }
}
