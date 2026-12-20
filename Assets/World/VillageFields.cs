using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        MeshRenderer keeper;
        public const int KeeperZ=-2;
        public Vector2 KeeperPoint => View.WorldToScreenPoint(Ground(Town.CrossingX,KeeperZ)+View.transform.up*.64f);

        void RiverKeeper()
        {
            if(!town.KeeperAwake) return;
            if(!keeper)
            {
                var rock=Root("River keeper",Town.CrossingX,KeeperZ);
                keeper=Draw("Keeper",quad,paint,rock);
            }
            int pose=town.OfferingDay==town.Day ? 0 : town.OfferingUnderway ? 3 : 2;
            Frame(keeper,"StoneTroll",new Rect(pose%2*627+4,pose/2*627+4,619,619),
                1.94f,new Vector2(.5f,.14f));
        }

        static int FieldStage(int ticks) => ticks==0 ? 0 : ticks<Site.NeedsCare ? 1 :
            ticks==Site.NeedsCare ? 2 : ticks<Site.Ripe ? 3 : 4;

        void FieldRows(Transform house,Site site)
        {
            for(int i=0;i<2;i++)
            {
                int side=i==0 ? -1 : 1;
                if(RouteAt(site.X+side,site.Z+1)) continue;
                var row=Root("Field "+(i+1),site.X+side,site.Z+1);
                row.SetParent(house,true);
                var soil=Draw("Soil",quad,shade,row);
                soil.transform.localRotation=Quaternion.Euler(90,0,0);
                soil.transform.localPosition=new Vector3(-.46f,.012f,-.46f);
                soil.transform.localScale=new Vector3(.92f,.92f,1);
                props.Clear();
                props.SetFloat("_Bed",2);
                soil.SetPropertyBlock(props);
                int stage=FieldStage(site.Beds[i]);
                if(stage==0) continue;
                for(int j=0;j<4;j++)
                {
                    var crop=Draw("Wheat",Wheat(stage==4 ? 2 : stage==1 ? 0 : 1),solidSurface,row).transform;
                    crop.localPosition=new Vector3(j%2==0 ? -.215f : .215f,0,j<2 ? -.215f : .215f);
                    crop.localRotation=Quaternion.Euler(0,90*j,0);
                    crop.localScale=new Vector3(1,stage==2 ? .55f : 1,1);
                }
            }
        }
    }
}
