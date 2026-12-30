using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly MeshFilter[] roomUnits=new MeshFilter[Site.LogCapacity];
        int shownUnits;
        (Kind kind,int grain,int flour,Good output,int ready,BatchStep step,int baking) lastStock;
        readonly MeshRenderer[] roomLoaves=new MeshRenderer[3];
        public string RoomStock { get; private set; }

        public bool HitRoomStock(Vector2 pixel)
        {
            var ray=inside.ScreenPointToRay(pixel);
            for(int i=0;i<shownUnits;i++)
                if(roomUnits[i].GetComponent<MeshRenderer>().bounds.IntersectRay(ray)) return true;
            foreach(var item in roomLoaves)
                if(item && item.enabled && item.gameObject.activeInHierarchy && item.bounds.IntersectRay(ray)) return true;
            return false;
        }

        void ShowRoomStock(Site site,BatchStep step)
        {
            int grain=site.Kind==Kind.Windmill ? site.Stores[(int)Good.Grain] : 0;
            int flour=site.Kind==Kind.Bakery ? site.Stores[(int)Good.Flour] : 0;
            int ready=site.Kind is Kind.Farm or Kind.Windmill or Kind.Bakery ? site.ReadyCount : 0;
            int baking=step==BatchStep.Baking ? OvenCount(site) : 0;
            var stock=(site.Kind,grain,flour,site.Ready,ready,step,baking);
            if(lastStock==stock) return;
            lastStock=stock;
            for(int i=0;i<roomLoaves.Length;i++)
            {
                if(i<baking && !roomLoaves[i])
                {
                    var item=roomLoaves[i]=Draw("Oven loaf",loaf,equipment,roomWalls[1]);
                    item.transform.localScale=Vector3.one*.6f;
                }
                if(!roomLoaves[i]) continue;
                roomLoaves[i].enabled=i<baking;
                if(i<baking) roomLoaves[i].transform.localPosition=new Vector3(
                    (i-(baking-1)*.5f)*.3f,.68f-loaf.bounds.min.y*.6f,-.464f);
            }
            int previous=shownUnits;
            shownUnits=0;
            RoomStock=null;
            float top=.55f;
            void Stack(Good good,int amount)
            {
                if(amount==0) return;
                RoomStock+=(RoomStock==null ? "In · " : " · ")+$"{good} ×{amount}";
                if(step!=BatchStep.Waiting)
                {
                    amount--;
                    if(step==BatchStep.Grinding) PlaceUnit(good,.04f,.78f,0,.26f,.31f,meal);
                    if(step==BatchStep.Kneading) PlaceUnit(good,.18f,.555f,0,.34f,.33f,dough);
                }
                for(int i=0;i<amount;i++)
                    top+=PlaceUnit(good,-.525f,top,.22f,.385f,.39f);
            }
            Stack(Good.Grain,grain);
            Stack(Good.Flour,flour);
            if(ready>0)
            {
                RoomStock=(RoomStock==null ? "" : RoomStock+" · ")+$"Ready · {site.Ready} ×{ready}";
                if(site.Kind==Kind.Farm)
                    PlaceUnit(Good.Grain,-.145f,.597f,0,.70f,.47f);
                else
                {
                    top=.32f;
                    for(int i=0;i<ready;i++)
                        top+=PlaceUnit(site.Ready,-.525f,top,-.22f,.385f,.39f);
                }
            }
            for(int i=shownUnits;i<previous;i++) roomUnits[i].gameObject.SetActive(false);
        }

        // Reuse the carrier's mesh, aligned to the board even for off-centre loads.
        float PlaceUnit(Good good,float x,float y,float z,float width,float depth,Mesh working=null)
        {
            var mesh=working ? working : SolidLoad(good);
            if(!mesh || shownUnits>=roomUnits.Length) return 0;
            var unit=roomUnits[shownUnits];
            if(!unit)
                unit=roomUnits[shownUnits]=Draw("Room supply",mesh,equipment,station).GetComponent<MeshFilter>();
            shownUnits++;
            unit.sharedMesh=mesh;
            unit.gameObject.SetActive(true);
            var bounds=mesh.bounds;
            float scale=Min(width/bounds.size.x,depth/bounds.size.z);
            var size=Vector3.one*scale;
            unit.transform.localScale=size;
            unit.transform.localPosition=new Vector3(x,y,z)-Vector3.Scale(size,
                new Vector3(bounds.center.x,bounds.min.y,bounds.center.z));
            return bounds.size.y*size.y;
        }

#if VALLEY_PROOF
        public Vector2 StockPixel => inside.WorldToScreenPoint(roomUnits[0].GetComponent<MeshRenderer>().bounds.center);

        public void CheckRoomStock(params Good[] expected)
        {
            for(int i=0;i<roomUnits.Length;i++)
            {
                var unit=roomUnits[i];
                bool visible=unit && unit.gameObject.activeInHierarchy;
                if(visible!=(i<expected.Length) || visible && unit.sharedMesh!=
                    (i==0 && lastStock.step==BatchStep.Kneading && expected[i]==Good.Flour ? dough :
                     i==0 && lastStock.step==BatchStep.Grinding && expected[i]==Good.Grain ? meal : SolidLoad(expected[i])))
                    throw new System.Exception($"Room stock {layout.House.Kind} slot {i}, expected {expected.Length}, saw {shownUnits}");
                if(!visible) continue;
                var bounds=unit.GetComponent<MeshRenderer>().bounds;
                var offset=bounds.center-station.position;
                if(Abs(offset.x)+bounds.extents.x>.75f || Abs(offset.z)+bounds.extents.z>.50f)
                    throw new System.Exception("Stock outside station");
            }
        }
#endif
    }
}
