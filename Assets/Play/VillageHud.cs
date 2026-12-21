using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void VillageHud()
        {
            showVillage=true;
            float width=Min(500,W-16);
            if(!ShowingNotice && town.Tutorial==Lesson.Village) RoleLesson();
            if(CanTurnMap)
            {
                float row=H-(W>=width+264 ? 76 : 149);
                TurnKey(W-124,row,-1);
                TurnKey(W-66,row,1);
            }
        }

        void BuildingPreview(float x,float y,bool ok)
        {
            Card(x,y-86,370,142);
            var cell=ok ? target.Value : Vector2Int.zero;
            Picture(new Rect(x+10,y-78,55,55),world.BuildPortrait(blueprint,cell.x,cell.y,planFacing));
            string hint=ok ? "Arrow marks door" : "Choose open land";
            if(blueprint==Kind.Warehouse && ok) hint="+144 public slots";
            if(blueprint==Kind.Fishery && !ok) hint="Near an explored bank";
            if(blueprint==Kind.Sawmill && ok)
                hint=town.MillBank(target.Value.x,target.Value.y)==0 ? "Foot treadle" : "Waterwheel";
            bool slope=target.HasValue && town.Known(target.Value.x,target.Value.y) &&
                !town.LevelYard(target.Value.x,target.Value.y);
            bool bridge=target.HasValue && town.NearBridge(target.Value.x,target.Value.y);
            Label(x+66,y-80,294,29,bridge ? "Leave one tile by the bridge" : slope ? "Slope · Choose level ground" :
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
    }
}
