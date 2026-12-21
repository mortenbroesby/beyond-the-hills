using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void VillageHud()
        {
            float width=Min(500,W-16), x=(W-width)/2;
            if(W>=874) VillageStocks(212,8,Min(500,W-466));
            else if(!ShowingNotice) VillageStocks(x,72,width);
            if(!ShowingNotice && town.Tutorial==Lesson.Village) RoleLesson();
            if(CanTurnMap)
            {
                float row=H-(W>=width+264 ? 76 : 232);
                TurnKey(W-124,row,-1);
                TurnKey(W-66,row,1);
            }
            VillageProject(x,H-169,width);

            float y=H-86, slot=(width-18)/5;
            Card(x,y,width,80);
            bool Tile(int index,int icon,string title)
            {
                var r=new Rect(x+10+slot*index,y+8,slot-2,64);
                bool hot=!Input.touchSupported && r.Contains(Event.current.mousePosition);
                Inset(r,index==0 ? Gold : hot ? Moss : index==1 ? Pine : Walnut);
                Emblem(r.center.x-19,r.y+3,38,icon);
                Label(r.x,r.y+40,r.width,21,title,15,true,index==0 ? Ink : Cream);
                return GUI.Button(r,GUIContent.none,GUIStyle.none);
            }
            if(Tile(0,0,"Build")) Open(Panel.Construct);
            if(Tile(1,1,"Road")) RoadMode();
            if(Tile(2,2,"People")) Open(Panel.People);
            if(Tile(3,12,"Goods")) Open(Panel.Goods);
            if(Tile(4,7,"More")) orders=true;
        }

        void VillageStocks(float x,float y,float width)
        {
            Card(x,y,width,62);
            float slot=(width-20)/4;
            void Stock(int index,Good good,string title)
            {
                float left=x+10+slot*index;
                var hit=new Rect(left,y+8,slot,46);
                if(index>0) Box(new Rect(left,y+14,1,34),Brass,0);
                bool housing=good==Good.None;
                if(housing) WorkshopPicture((int)Kind.Cottage,new Rect(left+4,y+15,32,32));
                else Icon(left+4,y+15,32,(int)good-1);
                string value=housing ? $"{town.Beds}/{town.Villagers}" : town.Available(good).ToString();
                Label(left+34,y+10,slot-34,18,title,14,true,Cream);
                Label(left+34,y+27,slot-34,24,value,18,true,Gold);
                if(GUI.Button(hit,GUIContent.none,GUIStyle.none))
                {
                    if(good==Good.Bread) OpenBread();
                    else Open(housing ? Panel.Daily : Panel.Goods);
                }
            }
            Stock(0,Good.Plank,"Planks");
            Stock(1,Good.Stone,"Stone");
            Stock(2,Good.Bread,"Bread");
            Stock(3,Good.None,"Beds");
        }

        void BuildingPreview(float x,float y,bool ok)
        {
            Card(x,y-86,370,142);
            if(Event.current.type==EventType.Repaint)
            {
                var cell=ok ? target.Value : Vector2Int.zero;
                GUI.DrawTexture(new Rect(x+10,y-78,55,55),world.BuildPortrait(blueprint,cell.x,cell.y));
            }
            string hint=ok ? "Site selected" : "Choose open land";
            if(blueprint==Kind.Warehouse && ok) hint="+144 public slots";
            if(blueprint==Kind.Fishery && !ok) hint="Near an explored bank";
            if(blueprint==Kind.Sawmill && ok)
                hint=town.MillBank(target.Value.x,target.Value.y)==0 ? "Foot treadle" : "Waterwheel";
            bool slope=target.HasValue && town.Known(target.Value.x,target.Value.y) &&
                !town.LevelYard(target.Value.x,target.Value.y);
            Label(x+66,y-80,294,29,slope ? "Slope · Choose level ground" :
                BuildingName(blueprint)+"  ·  "+hint,blueprint==Kind.School?15:17,true,Gold);
            int stone=Town.StoneCost(blueprint);
            void Supply(float left,Good good,int need,string name)
            {
                int available=town.Available(good);
                Icon(left,y-49,31,(int)good-1);
                Label(left+31,y-50,114,32,$"{need} {name}  ·  {available} free",14,true,
                    available<need ? Gold : Cream);
            }
            Supply(x+(stone>0 ? 64 : 136),Good.Plank,1,"plank");
            if(stone>0) Supply(x+210,Good.Stone,stone,"stone");
            bool missing=town.Available(Good.Plank)<1 || town.Available(Good.Stone)<stone;
            if(missing) Label(x+8,y-21,354,24,"Work will wait for supplies",14,true,Gold);
        }

        int PrioritySite()
        {
            int pending=-1;
            for(int i=1;i<town.Sites.Count;i++)
            {
                Site s=town.Sites[i];
                if(s.Suspended) return i;
                if(!s.Complete && (pending<0 || town.Priority==i)) pending=i;
            }
            return pending;
        }

        // A suggestion for manual planning. Only the player can commit a site.
        Kind SuggestedWorkshop()
        {
            if(!town.Sites.Exists(s=>s.Kind==Kind.Woodcutter)) return Kind.Woodcutter;
            if(!town.Sites.Exists(s=>s.Kind==Kind.Sawmill)) return Kind.Sawmill;
            if(town.Beds==0) return Kind.Cottage;
            if(!town.Sites.Exists(s=>s.Kind==Kind.Quarry)) return Kind.Quarry;
            if(!town.Sites.Exists(s=>s.Kind==Kind.Farm)) return Kind.Farm;
            if(!town.Sites.Exists(s=>s.Kind==Kind.Windmill)) return Kind.Windmill;
            if(!town.Sites.Exists(s=>s.Kind==Kind.Bakery)) return Kind.Bakery;
            return town.Beds<town.Villagers ? Kind.Cottage : Kind.Hall;
        }

        void VillageProject(float x,float y,float width)
        {
            if(!town.HallReady)
            {
                var camp=town.Sites[0];
                Card(x,y,width,80);
                Emblem(x+10,y+12,56,7);
                Label(x+66,y+6,width-175,28,camp.Suspended ? "Found the village" : "Village hall",18,true,Gold);
                Label(x+66,y+33,width-175,35,camp.Suspended ? (town.Planning ? town.NextOrder().Detail : "Build the hall · 1 plank") : $"{RoundToInt(100*camp.Progress)}% · {town.Crew(0)} working",15);
                if(camp.Suspended)
                {
                    if(Button(x+width-104,y+17,92,"Build",true,size:16)) { Centre(); town.FoundHall(); }
                }
                else
                {
                    CrewButton(0,x+width-104,y+17,92);
                    Box(new Rect(x+69,y+68,(width-183)*camp.Progress,4),Gold,2);
                }
                return;
            }
            int index=PrioritySite();
            Site work=index>0 ? town.Sites[index] : null;
            bool delegated=town.Planning;
            string planner=delegated ? town.Workers[town.Steward].Name+" plans" : "You plan";
            Kind kind=work!=null ? work.Kind : delegated ? Kind.Hall : SuggestedWorkshop();
            string title,detail,action;
            if(work!=null)
            {
                title=$"{kind} {index+1}";
                detail=work.Suspended ? "Paused · review work" : work.Status;
                action="Inspect";
            }
            else if(delegated)
            {
                title="Council";
                detail="See the next order";
                action="Council";
            }
            else if(kind==Kind.Hall)
            {
                title="Village";
                detail="Review meals and beds";
                action="Daily life";
            }
            else
            {
                title=kind.ToString();
                detail=kind switch {
                    Kind.Woodcutter=>"Logs for the sawmill",
                    Kind.Sawmill=>"Planks for construction",
                    Kind.Quarry=>"Stone for mills and ovens",
                    Kind.Farm=>"Grain for the windmill",
                    Kind.Windmill=>"Flour for the bakery",
                    Kind.Bakery=>"Bread for supper",
                    _=>"Add two beds"
                };
                action="Plan site";
            }
            Card(x,y,width,80);
            WorkshopPicture((int)kind,new Rect(x+11,y+12,56,56),work);
            Label(x+67,y+9,width-177,26,planner+" · "+title,16,true,Gold);
            Label(x+67,y+33,width-177,36,detail,15);
            if(work!=null && !work.Complete)
            {
                Box(new Rect(x+71,y+68,width-185,4),Ink,2);
                Box(new Rect(x+71,y+68,(width-185)*Clamp01(work.Progress),4),Gold,2);
            }
            if(!Button(x+width-104,y+17,92,action,false,true,16,46)) return;
            if(work!=null) SelectSite(index,true);
            else if(delegated) Open(Panel.Council);
            else if(kind==Kind.Hall) Open(Panel.Daily);
            else PlaceMode(kind);
        }
    }
}
