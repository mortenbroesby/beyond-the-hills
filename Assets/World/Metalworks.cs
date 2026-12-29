using UnityEngine;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal static Vector3 MetalFlue(Kind kind) =>
            kind==Kind.Kiln ? new Vector3(-.57f,2.08f,.24f) : new Vector3(.664f,2.107f,.87f);

        void CharcoalKiln()
        {
            var top=MetalFlue(Kind.Kiln);
            Color masonry=Dye(0x754435);
            for(int i=0;i<13;i++)
                Block(top.x,top.y-.225f-i*.145f,top.z,.38f,.143f,.39f,Weather(masonry));
            Block(top.x,top.y-.145f,top.z,.44f,.083f,.45f,Iron);
            ChimneyCap(top,.49f,.5f,masonry);
            for(int band=1;band<=2;band++)
                Block(top.x,top.y-band*.32f,top.z,.404f,.039f,.415f,Iron);
            // Corbelled brick kiln with iron hoops and a small draught door.
            for(int i=0;i<10;i++)
            {
                float y=.11f+i*.108f, radius=.534f-Mathf.Max(0,i-5)*.064f;
                var centre=new Vector3(top.x,y,top.z);
                Log(centre,centre+Vector3.up*.106f,radius,Weather(masonry),masonry);
                if(i==2 || i==5) Log(centre,centre+Vector3.up*.045f,radius+.018f,Iron,Iron);
            }
            Block(top.x,.4f,-.292f,.49f,.55f,.08f,Iron);
            Block(top.x,.38f,-.34f,.35f,.38f,.03f,Tar);
            Block(top.x+.11f,.41f,-.38f,.14f,.04f,.05f,Gold);
        }

        internal static readonly Vector3 ApronHinge=new Vector3(0,.548f,.117f);

        void SmithApron(bool skirt)
        {
            Color hide=Dye(0x75391f), edge=Dye(0xb8753b);
            // Join the panels across curved rows, with room for the coat hem.
            void Row(float lower,float upper,float halfBase,float halfTop,float bottom,float top,Color tone)
            {
                Vector3 Point(float x,float y,float width,float depth) =>
                    new Vector3(x*width,y,depth-.038f*x*x);
                for(int i=-5;i<5;i++)
                {
                    float l=i*.2f,r=(i+1)*.2f;
                    var a=Point(l,lower,halfBase,bottom);
                    var b=Point(r,lower,halfBase,bottom);
                    var c=Point(r,upper,halfTop,top);
                    var d=Point(l,upper,halfTop,top);
                    int n=vertices.Count;
                    vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
                    for(int j=0;j<4;j++) colours.Add(tone);
                    triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
                    triangles.Add(n); triangles.Add(n+2); triangles.Add(n+3);
                }
            }
            if(skirt)
            {
                Row(.302f,.318f,.131f,.13f,.129f,.128f,edge);
                Row(.318f,.422f,.13f,.125f,.128f,.148f,hide);
                Row(.422f,.548f,.125f,.116f,.148f,.117f,hide);
                Board(new Vector3(.052f,.453f,.145f),new Vector3(.086f,.083f,.012f),Bark,Quaternion.Euler(0,14,0));
                Board(new Vector3(.052f,.49f,.141f),new Vector3(.087f,.011f,.01f),edge,Quaternion.Euler(0,14,0));
                // The lower panel swings from the belt with the raised knee.
                for(int i=0;i<vertices.Count;i++) vertices[i]-=ApronHinge;
                return;
            }
            Row(.548f,.704f,.116f,.091f,.117f,.128f,hide);
            Row(.704f,.737f,.091f,.087f,.128f,.123f,hide);
            Row(.535f,.565f,.119f,.118f,.123f,.124f,edge);
            for(int s=-1;s<=1;s+=2)
            {
                Beam(new Vector3(s*.062f,.717f,.106f),new Vector3(s*.074f,.79f,.013f),.021f,edge);
                var back=new Vector3(s*.071f,.745f,-.068f);
                Beam(new Vector3(s*.074f,.79f,.013f),back,.021f,hide);
                Beam(back,new Vector3(-s*.089f,.55f,-.077f),.021f,hide);
                Beam(new Vector3(s*.115f,.55f,.088f),new Vector3(s*.108f,.55f,-.073f),.024f,edge);
                Block(s*.062f,.718f,.116f,.015f,.015f,.011f,Gold);
            }
            Block(0,.55f,-.075f,.232f,.027f,.018f,edge);
            Block(0,.55f,.129f,.05f,.034f,.015f,Gold);
            Block(0,.55f,.138f,.031f,.019f,.005f,Bark);
        }

        internal Mesh ForgeBundle(MetalLoad load)
        {
            Block(0,-.045f,0,.44f,.14f,.28f,Bark);
            for(int side=-1;side<=1;side+=2)
                Block(0,0,side*.14f,.46f,.06f,.03f,Heart);
            for(int i=-1;i<=1;i++)
            {
                if(load==MetalLoad.Iron) Block(0,.067f,i*.085f,.35f,.085f,.074f,Stone);
                else for(int j=-1;j<=1;j+=2)
                    Block(i*.125f,.05f,j*.06f,.115f,i==0?.16f:.1f,.11f,
                        load==MetalLoad.Charge && i!=0 ? Ochre : Tar);
            }
            return Join(load.ToString());
        }
    }
}
