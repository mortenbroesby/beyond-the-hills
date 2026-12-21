using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        static int FieldStage(int ticks) => ticks==0 ? 0 : ticks<Site.NeedsCare ? 1 :
            ticks==Site.NeedsCare ? 2 : ticks<Site.Ripe ? 3 : 4;

        void FieldRows(Transform house,Site site)
        {
            for(int i=0;i<2;i++)
            {
                int side=i==0 ? -1 : 1;
                if(ApronRoad(site,side)) continue;
                var row=new GameObject("Field "+(i+1)).transform;
                row.SetParent(house,false);
                row.localPosition=new Vector3(side,0,-1);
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
