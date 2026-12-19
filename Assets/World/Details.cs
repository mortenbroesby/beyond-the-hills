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
            Frame(Draw("Detail",quad,paint,root),"Harvest",HarvestCell(tile),width,
                new Vector2(.5f,.14f),sway:tile==8 || tile==9 || tile==11 ? .033f : 0);
            if(width>.52f) Shadow(root,width*.38f);
            return root;
        }

        void Flowers(System.Random random)
        {
            float Unit() => (float)random.NextDouble();
            for(int i=0;i<165;i++)
            {
                float x=Unit()*31-15, z=Unit()*26-13;
                if(Abs(x-8)<1.15f || Abs(x-8)<3 && Abs(z)<1.4f) continue;
                int tile=random.Next(8,12);
                float size=tile==9 ? .25f : .45f;
                groves.Add(Detail(tile,x,z,size*(.85f+.85f*Unit())));
                if(i%2==0) groves.Add(Detail(11,x+.31f,z+.14f,.22f+Unit()*.23f));
            }
            for(int i=-18;i<19;i++)
            {
                float z=i*.52f;
                if(Abs(z)<1) continue;
                float bend=8-.18f*Sin(z*.82f)-.12f*Sin(z*1.7f);
                foreach(int side in new[]{-1,1})
                    Detail(i%4==0 ? 8 : 10,bend+side*(.91f+Unit()*.35f),z,.46f+Unit()*.4f);
            }
            Detail(14,5.75f,-1,.76f);
            Detail(8,5.95f,-.89f,.42f);
        }

        void Outfit(Transform house,Site site)
        {
            void Add(int tile,float dx,float dz,float width) => Detail(tile,site.X+dx,site.Z+dz,width,house);
            if(!site.Complete)
            {
                if(site.Planks>0) Add(1,-.82f,.9f,.65f);
                if(site.Stones>0) Add(2,.72f,.96f,.53f);
                return;
            }
            Add(8,-1.13f,-.45f,.58f);
            Add(9,-1.02f,-.17f,.37f);
            Add(11,.86f,1.02f,.39f);
            switch(site.Kind)
            {
                case Kind.Hall:
                    Add(12,-1.3f,-.87f,1.35f);
                    Add(15,1.14f,.82f,.87f);
                    Add(13,-1.63f,-.78f,.78f);
                    Add(8,-1.55f,-1.29f,.42f);
                    break;
                case Kind.Woodcutter: Add(0,-.7f,1,.85f); break;
                case Kind.Sawmill:
                    Add(1,.54f,1.25f,.73f);
                    var pool=Draw("Millpond",quad,shade,house);
                    pool.transform.localRotation=Quaternion.Euler(90,0,0);
                    pool.transform.localScale=new Vector3(1.7f,1.87f,1);
                    pool.transform.localPosition=new Vector3(-1.82f,.02f,-.79f);
                    props.Clear();
                    props.SetFloat("_Pool",1);
                    pool.SetPropertyBlock(props);
                    Add(11,-1.47f,.36f,.42f);
                    Add(10,-1.44f,-.92f,.51f);
                    break;
                case Kind.Quarry: Add(2,-.92f,1.14f,.83f); break;
                case Kind.Farm:
                    Add(12,-1.32f,-.51f,1.24f);
                    Add(13,-1.48f,.12f,.72f);
                    Add(3,.64f,1.06f,.59f);
                    break;
                case Kind.Windmill: Add(4,.59f,.99f,.57f); break;
                case Kind.Bakery: Add(9,.54f,1.15f,.57f); break;
            }
        }
    }
}
