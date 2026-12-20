using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        public static Rect HarvestCell(int tile)
        {
            // Inset the atlas cells so lower mip levels don't bleed across the gutters.
            return new Rect(tile%4*313.5f+6,tile/4*313.5f+6,301.5f,301.5f);
        }

        Transform Detail(int tile,float x,float z,float width,Transform parent=null)
        {
            var root=Root("Yard detail",x,z);
            if(parent) root.SetParent(parent,true);
            Frame(Draw("Detail",quad,parent ? paint : lowPaint,root),"Harvest",HarvestCell(tile),width,
                new Vector2(.5f,.14f),sway:tile==8 || tile==9 || tile==11 ? .033f : 0);
            if(width>.52f) Shadow(root,width*.38f);
            return root;
        }

        void Reeds(System.Random random,int x,int z)
        {
            if(!town.FishingSpot(x,z) || Abs(z-town.CrossingZ)<2 || random.Next(3)!=0) return;
            float side=Sign(x-town.RiverX(z));
            var reed=Place(z%3==0 ? "Yard" : "Riverside",3,x-side*.21f,z,.64f,.22f);
            // Bank cells are reserved, so they bypass the occupied-yard filter.
            groves.Add((reed,Town.StepArea(x,z),false));
        }

        bool RouteAt(int x,int z) => town.Road(x,z);

        readonly Dictionary<Good,Mesh> yardStock=new();

        void Outfit(Transform house,Site site)
        {
            void Stock(Good item,int side)
            {
                if(RouteAt(site.X+side,site.Z+1)) return;
                if(!yardStock.TryGetValue(item,out var shape))
                {
                    shape=Keep(new BuildingModel().YardStock(item));
                    yardStock.Add(item,shape);
                }
                var stack=Draw("Stock",shape,solidSurface,house);
                stack.transform.localPosition=new Vector3(side,0,-1);
            }
            if(!site.Complete)
            {
                if(site.Stage<2 && site.Planks>0) Stock(Good.Plank,-1);
                if(site.Stage==0 && site.Stones>0) Stock(Good.Stone,1);
                return;
            }
            switch(site.Kind)
            {
                case Kind.Woodcutter: Stock(Good.Log,-1); break;
                case Kind.Sawmill: Stock(Good.Plank,1); break;
                case Kind.Quarry: Stock(Good.Stone,-1); break;
                case Kind.Farm: FieldRows(house,site); break;
                case Kind.Windmill: Stock(Good.Grain,1); break;
            }
        }
    }
}
