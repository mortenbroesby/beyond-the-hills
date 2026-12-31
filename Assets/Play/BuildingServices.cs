using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        // Keep the existing storage addresses and job rules. Only a modeled building
        // has a room camera, steering and a surface for picking a placement cell.
        bool ManagingBuilding => visit!=null && !BuildingModel.Cutaway(visit);
        string LeaveBuilding => roomServices ? "Walk" : ManagingBuilding || villageRoom ? "Close" : "Outside";
        int furniturePage;

        void BeginFurnishing(Furnishing piece)
        {
            CancelPlacement();
            placing=piece;
            if(!ManagingBuilding && !roomServices && !(villageRoom && visit.House.IsHome)) return;
            for(int i=0;i<visit.Cells;i++)
            {
                if(!visit.Place(i,piece,preview:true)) continue;
                previewCell=i;
                canPlacePiece=true;
                return;
            }
            roomHint="No free space on this floor";
        }

        // Two full-sized actions per page stay above the building controls on short screens.
        void FurnitureChoices(float x,float y)
        {
            if(visit.Count==0 || selectedFurniture>=0 || placing!=Furnishing.None || usingRack ||
                gardenPage || confirmSleep || visit.Ruin!=null || visit.Merchant ||
                villageRoom && visit.House.RoomOrder!=Furnishing.None) return;
            int pages=(visit.Count+1)/2;
            furniturePage=Mathf.Min(furniturePage,pages-1);
            Card(x,y,364,59);
            float left=x+8,width=visit.Count==1 ? 348 : 171;
            if(pages>1)
            {
                if(Button(left,y+7,44,"‹")) furniturePage=(furniturePage+pages-1)%pages;
                if(Button(x+312,y+7,44,"›")) furniturePage=(furniturePage+1)%pages;
                left+=50;
                width=121;
            }
            int ordinal=0;
            for(int cell=0;cell<visit.Cells;cell++)
            {
                var piece=visit.ItemAt(cell);
                if(piece==Furnishing.None) continue;
                int index=ordinal++;
                if(index/2!=furniturePage) continue;
                string label=piece==Furnishing.Bed ? "Bed" : piece==Furnishing.Store ? "Public chest" : "Private chest";
                if(visit.Count>1 && !visit.House.PersonalHome) label=(index+1)+" · "+label;
                if(Button(left+(index%2)*(width+6),y+7,width,label,false,true,pages>1 ? 14 : 16))
                {
                    selectedFurniture=cell;
                    roomHint="";
                    return;
                }
            }
        }

        string SupplyStatus()
        {
            if(visit.House.Kind==Kind.Windmill) return world.RoomStock;
            var site=visit.House;
            if(!visit.HasRack) return null;
            if(site.ReadyCount>0) return $"Ready · {site.Ready} ×{site.ReadyCount}";
            var input=town.RackInput(site);
            if(input==Good.None || site.Stores[(int)input]==0) return null;
            return $"In · {input} ×{site.Stores[(int)input]}";
        }

        string BuildingActivity()
        {
            if(!ManagingBuilding) return world.RoomActivity;
            var site=visit.House;
            var first=town.InsideAtWork(site);
            if(first==null) return null;
            if(first.Task is Work.Gather or Work.Studying)
            {
                var second=town.InsideAtWork(site,first);
                if(first.Task==Work.Studying)
                    return second==null ? first.Name+" · Studying" :
                        town.InsideAtWork(site,first,second)==null ? "2 scholars at work" : "3 scholars at work";
                if(second!=null) return first.Name+" & "+second.Name+" · Sharing a loaf";
            }
            return first.Name+" · "+first.Status;
        }
    }
}
