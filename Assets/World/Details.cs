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
            if(!town.FishingSpot(x,z) || town.Narrow(z) || random.Next(3)!=0) return;
            float side=Sign(x-town.RiverX(z));
            var reed=Place(z%3==0 ? "Yard" : "Riverside",3,x-side*.21f,z,.64f,.22f);
            // Bank cells are reserved, so they bypass the occupied-yard filter.
            groves.Add((reed,Town.StepArea(x,z),false));
        }

        bool RouteAt(int x,int z) => town.Road(x,z);

        readonly Dictionary<Good,Mesh> yardStock=new();

        sealed class Rack
        {
            public Transform House;
            public Site Site;
            public readonly List<Transform> Pieces=new List<Transform>();
            public int Count=-1;
            public float Arrival;
        }

        readonly List<Rack> racks=new List<Rack>();
        Mesh stackedLog,diningSet;

        static Vector3 RackSlot(int index)
        {
            int row=0;
            while(index>=6-row) { index-=6-row; row++; }
            // Fill the centre first so the first delivery clears the corner posts.
            int direction=(6-row)%2==0 ? 1 : -1;
            int col=(5-row)/2 + direction*(index%2==0 ? -index/2 : (index+1)/2);
            return new Vector3(-.82f+col*.252f+row*.126f,.37f+row*.217f,.34f+.016f*(index*3%5));
        }

        void StackLogs(float delta,bool reduced)
        {
            for(int i=racks.Count-1;i>=0;i--)
            {
                var rack=racks[i];
                if(!rack.House || !rack.House.gameObject.activeSelf) { racks.RemoveAt(i); continue; }
                bool berries=rack.Site.Kind==Kind.Forager;
                int count=berries ? town.WaitingBaskets(rack.Site) : rack.Site.Logs;
                if(count!=rack.Count)
                {
                    if(!berries && !stackedLog) stackedLog=Keep(new BuildingModel().StackedLog());
                    while(rack.Pieces.Count<count)
                        rack.Pieces.Add(Draw(berries ? "Berry basket" : "Stored fir",berries ? basket : stackedLog,solidSurface,rack.House).transform);
                    for(int n=0;n<rack.Pieces.Count;n++)
                    {
                        rack.Pieces[n].gameObject.SetActive(n<count);
                        rack.Pieces[n].localPosition=berries ? new Vector3((n-1)*.38f,.569f,-.06f) : RackSlot(n);
                    }
                    rack.Arrival=!berries && rack.Count>=0 && count==rack.Count+1 ? 0 : 1;
                    rack.Count=count;
                }
                if(rack.Arrival>=1) continue;
                float t=rack.Arrival=reduced ? 1 : Min(1,rack.Arrival+delta/.36f);
                var end=RackSlot(count-1);
                rack.Pieces[count-1].localPosition=Vector3.Lerp(new Vector3(0,.74f,-1),end,SmoothStep(0,1,t))
                    +Vector3.up*(1.6f*t*(1-t));
            }
        }

        bool ApronRoad(Site site,int side) => RouteAt(
            site.GateX+side*(site.GateZ-site.Z),site.GateZ-side*(site.GateX-site.X));

        void Outfit(Transform house,Site site)
        {
            void Stock(Good item,int side)
            {
                if(ApronRoad(site,side)) return;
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
            if(site.Furnished)
            {
                if(!diningSet) diningSet=Keep(new BuildingModel().DiningSet());
                // Keep the entrance and road clear, even with both apron lanes paved.
                Draw("Table and stools",diningSet,solidSurface,house).transform.localPosition=
                    new Vector3(-.84f,0,site.Kind==Kind.Cottage ? -.56f : -.62f);
            }
            switch(site.Kind)
            {
                case Kind.Forager:
                case Kind.Woodcutter: racks.Add(new Rack { House=house, Site=site }); break;
                case Kind.Sawmill: Stock(Good.Plank,1); break;
                case Kind.Quarry: Stock(Good.Stone,-1); break;
                case Kind.Farm: FieldRows(house,site); AddShelf(house,site,false); break;
                case Kind.Hall:
                case Kind.Bakery:
                case Kind.Windmill:
                    AddShelf(house,site,true);
                    AddShelf(house,site,false);
                    break;
            }
        }
    }
}
