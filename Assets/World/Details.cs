using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        Mesh squareMesh;
        void SquareFittings(Transform house)
        {
            if(!squareMesh) squareMesh=Keep(new BuildingModel().Square());
            Draw("Village square",squareMesh,solidSurface,house);
            if(!town.VisitorWaiting) return;
            var guest=new ResidentRig(town.WaitingFace,town.VisitorName);
            guest.Pose(0,0,Good.None,0);
            var figure=Draw(town.VisitorName+" waiting",Keep(guest.Skin),figureKnit,house).transform;
            figure.localPosition=new Vector3(1,.03f,-1.28f);
            figure.localRotation=Quaternion.Euler(0,-120,0);
            Draw("Travelling bag",basket,figureWood,house).transform.localPosition=new Vector3(1,.15f,-1.75f);
        }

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

        sealed class Rack
        {
            public Transform House;
            public Site Site;
            public readonly List<Transform> Pieces=new List<Transform>();
            public int Count=-1,Inputs;
            public float Arrival;
        }

        readonly List<Rack> racks=new List<Rack>();
        Mesh stackedLog,diningSet,sawLog;

        // Only the first log is on the blade. A handcart can leave a second one.
        void ShowTradeRack(Rack rack)
        {
            var site=rack.Site;
            var kind=site.Kind;
            int count=kind switch
            {
                Kind.Hall => Min(4,town.Fish),
                Kind.Sawmill => site.Logs+site.ReadyCount,
                _ => town.Firing(site) ? 1 : 0
            };
            if(count==rack.Count && (kind!=Kind.Sawmill || rack.Inputs==site.Logs)) return;
            rack.Count=count;
            rack.Inputs=site.Logs;
            for(int n=0;n<Max(count,rack.Pieces.Count);n++)
            {
                if(n>=count) { rack.Pieces[n].gameObject.SetActive(false); continue; }
                Mesh mesh;
                Vector3 at;
                if(kind==Kind.Hall)
                {
                    mesh=trout;
                    at=new Vector3((n%2-.5f)*.42f,.504f,.19f*(n/2)-.09f);
                }
                else if(kind==Kind.Sawmill)
                {
                    if(n==0 && site.Logs>0) { mesh=sawLog; at=Vector3.zero; }
                    else if(n<site.Logs) { mesh=log; at=new Vector3(-.83f,.11f+.21f*(n-1),-.51f); }
                    else { mesh=plank; at=new Vector3(.83f,.055f+.105f*(n-site.Logs),-.52f); }
                }
                else if(kind==Kind.Kiln) { mesh=log; at=new Vector3(.53f,.315f,-.14f); }
                else { mesh=charge; at=new Vector3(-.57f,.895f,-.11f); }
                if(n==rack.Pieces.Count)
                    rack.Pieces.Add(Draw("Delivery",mesh,solidSurface,rack.House).transform);
                var item=rack.Pieces[n];
                item.GetComponent<MeshFilter>().sharedMesh=mesh;
                item.localPosition=at;
                item.gameObject.SetActive(true);
            }
        }

#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
        public void VerifyTrades()
        {
            foreach(var actor in walkers)
            {
                var w=actor.Resident;
                bool atBank=w.Task==Work.Fishing && w.X==w.PickupX && w.Z==w.PickupZ;
                bool chop=w.Task==Work.Chop && w.X==w.PickupX && w.Z==w.PickupZ;
                bool mining=w.Task==Work.Processing && w.Product is Good.Stone or Good.Copper;
                bool firing=w.Task==Work.Fire && town.Firing(town.Sites[w.SiteIndex]);
                bool smith=firing && w.Metal==MetalLoad.Charge;
                if(firing && (actor.Solid.enabled || actor.Bundle.enabled))
                    throw new System.Exception("Batch still in hands");
                Mesh tool=chop ? axe : mining ? pickaxe : smith ? hammer : null;
                if(tool && (!actor.Hammer.enabled || actor.ToolFilter.sharedMesh!=tool))
                    throw new System.Exception("Missing tool "+tool.name);
                Mesh held=atBank ? rod : w.Catch ? trout : w.Cargo==Good.Stone ? quarryStone :
                    w.Cargo==Good.Copper ? copperLoad :
                    w.Metal==MetalLoad.Iron ? bars : null;
                if(held && (!actor.Solid.enabled || actor.Filter.sharedMesh!=held || actor.Solid.transform.localScale!=Vector3.one))
                    throw new System.Exception("Missing load "+held.name);
            }
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                int Visible(Mesh mesh)
                {
                    int count=0;
                    foreach(var piece in houses[i].GetComponentsInChildren<MeshFilter>())
                        if(piece.sharedMesh==mesh) count++;
                    return count;
                }
                if(!s.Complete)
                {
                    if(Visible(plank)!=(s.Stage<2 ? s.Planks : 0)) throw new System.Exception("Staged planks");
                    if(Visible(quarryStone)!=(s.Stage==0 ? s.Stones : 0)) throw new System.Exception("Staged stone");
                    continue;
                }
                if(s.Kind==Kind.Hall && Visible(trout)!=Min(town.Fish,4)) throw new System.Exception("Fresh fish");
                if(s.Kind==Kind.Sawmill && (Visible(sawLog)+Visible(log)!=s.Logs || Visible(plank)!=s.ReadyCount))
                    throw new System.Exception("Mill stock");
                if(Town.Furnace(s.Kind) && Visible(s.Kind==Kind.Kiln ? log : charge)!=(town.Firing(s) ? 1 : 0))
                    throw new System.Exception("Furnace charge");
            }
        }
#endif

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
                if(!rack.House || !rack.House.gameObject.activeInHierarchy) { racks.RemoveAt(i); continue; }
                if(rack.Site.Kind is Kind.Hall or Kind.Sawmill or Kind.Kiln or Kind.Blacksmith)
                {
                    ShowTradeRack(rack);
                    continue;
                }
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

        void Outfit(Transform house,Site site)
        {
            if(!site.Complete)
            {
                if(site.Stage<2)
                    for(int i=0;i<site.Planks;i++) Draw("Delivered plank",plank,solidSurface,house)
                        .transform.localPosition=new Vector3(-.86f,.055f+.12f*i,-.48f);
                if(site.Stage==0)
                    for(int i=0;i<site.Stones;i++) Draw("Delivered stone",quarryStone,solidSurface,house)
                        .transform.localPosition=new Vector3(.88f,.1f+.22f*i,-.48f);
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
                case Kind.Sawmill:
                    if(!sawLog) sawLog=Keep(new BuildingModel().SawLog());
                    goto case Kind.Kiln;
                case Kind.Kiln:
                case Kind.Blacksmith:
                    racks.Add(new Rack { House=house, Site=site });
                    break;
                case Kind.Farm: FieldRows(house,site); AddShelf(house,site,false); break;
                case Kind.Hall:
                    if(town.SquareOpen) SquareFittings(house);
                    if(!breadShelf) breadShelf=Keep(new BuildingModel().BreadShelf());
                    var tray=Draw("Fresh catch",breadShelf,solidSurface,house).transform;
                    tray.localPosition=new Vector3(-1.50f,0,.32f);
                    tray.localScale=new Vector3(1,1,.65f);
                    tray.localRotation=Quaternion.Euler(0,90,0);
                    racks.Add(new Rack { House=tray,Site=site });
                    goto case Kind.Bakery;
                case Kind.Bakery:
                case Kind.Windmill:
                    AddShelf(house,site,true);
                    AddShelf(house,site,false);
                    break;
            }
        }
    }
}
