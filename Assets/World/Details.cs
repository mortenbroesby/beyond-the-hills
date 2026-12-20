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

        void Flowers(System.Random random,HashSet<Vector2Int> used)
        {
            // Small colonies share a species and leave gaps between patches.
            int extent=(Town.Radius+1)*Town.Subdivisions;
            for(int i=0;i<420;i++)
            {
                int gx=random.Next(-extent,extent),gz=random.Next(-extent,extent);
                int tile=random.Next(8,12), count=random.Next(2,5);
                for(int j=0;j<count;j++)
                {
                    var area=new GridFootprint(gx+random.Next(-1,2),gz+random.Next(-1,2),1,1);
                    float x=area.CentreX,z=area.CentreZ;
                    if(Abs(x-8)<1.5f || !Reserve(used,area)) continue;
                    float width=Width*(.68f+.31f*(float)random.NextDouble());
                    var habitat=Habitat(x,z);
                    int flower=habitat.r>.54f ? 8 : habitat.g>.54f ? 9 : habitat.b>.5f ? 11 : tile;
                    var patch=Detail(j==0 ? 11 : flower,x,z,width);
                    groves.Add((patch,area,false));
                }
            }

            // Keep stones and reeds in the river reserve, clear of the bridge.
            for(int gz=-extent;gz<=extent;gz++)
            {
                float z=Town.FineCentre(gz);
                if(Abs(z)<1.02f) continue;
                float bend=8-.18f*Sin(z*.82f)-.12f*Sin(z*1.7f);
                float bank=1.08f+.14f*Cos(z*.98f);
                for(int side=-1;side<=1;side+=2)
                {
                    int gx=Town.Fine(Clamp(bend+side*bank,6.75f,9.25f));
                    var area=new GridFootprint(gx,gz,1,1);
                    if(!Reserve(used,area)) continue;
                    float width=Width*(.85f+.39f*(float)random.NextDouble());
                    // Group stones into outcrops and leave stretches of open water.
                    float bankMix=PerlinNoise(11+side*7,z*.63f+46);
                    if(bankMix<.37f) continue;
                    if(random.Next(3)==0) Detail(gz%4==0 ? 8 : 10,area.CentreX,z,width);
                    else
                    {
                        width*=.60f+1.62f*InverseLerp(.36f,.81f,bankMix);
                        Place(gz%3==0 ? "Yard" : "Riverside",3,area.CentreX+side*(.4f*bankMix-.15f),z,width,width*.35f);
                    }
                }
            }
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
