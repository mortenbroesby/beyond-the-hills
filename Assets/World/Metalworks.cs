using UnityEngine;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal static Vector3 MetalFlue(Kind kind) =>
            new Vector3(-.57f,kind==Kind.Kiln ? 2.08f : 2.95f,.24f);

        void Metalworks(Kind kind)
        {
            bool kiln=kind==Kind.Kiln;
            var top=MetalFlue(kind);
            Color masonry=kiln ? Dye(0x754435) : Stone;
            for(int i=0;i<13;i++)
                Block(top.x,top.y-.225f-i*.145f,top.z,.38f,.143f,.39f,Weather(masonry));
            Block(top.x,top.y-.09f,top.z,.49f,.18f,.5f,masonry);
            Block(top.x,top.y,top.z,.31f,.012f,.32f,Tar);
            if(kiln)
            {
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
                for(int row=0;row<4;row++)
                for(int i=0;i<4-row;i++)
                {
                    var p=new Vector3(.2f+.21f*i+.105f*row,.29f+.19f*row,-.27f);
                    Log(p,p+Vector3.forward*.92f,.105f,Weather(Bark),Heart);
                }
            }
            else
            {
                for(int i=0;i<5;i++)
                    Block(top.x,.16f+i*.118f,.13f,.96f,.115f,.87f,Weather(Stone));
                Block(top.x,.71f,.13f,.98f,.07f,.88f,Iron);
                Block(top.x,.76f,.005f,.62f,.04f,.4f,Dye(0xb75629));
                for(int i=0;i<5;i++)
                    Block(top.x,1.31f+.104f*i,.18f,.97f-i*.14f,.105f,.9f-i*.12f,Weather(Iron));
                // Stump-mounted anvil and a resting hammer.
                var stump=new Vector3(.56f,.12f,-.18f);
                Log(stump,stump+Vector3.up*.46f,.228f,Bark,Heart);
                Log(stump+Vector3.up*.35f,stump+Vector3.up*.4f,.235f,Iron,Iron);
                Block(.56f,.61f,-.18f,.42f,.08f,.32f,Iron);
                Block(.56f,.72f,-.18f,.24f,.2f,.21f,Iron);
                Block(.56f,.84f,-.18f,.59f,.104f,.28f,Slate);
                for(int i=0;i<4;i++)
                    Block(.22f-.052f*i,.85f,-.18f,.06f,.085f-.014f*i,.2f-.043f*i,Iron);
                Block(.68f,.96f,-.18f,.13f,.14f,.22f,Iron);
                Beam(new Vector3(.68f,.96f,-.18f),new Vector3(.29f,.92f,-.29f),.044f,Heart);
            }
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
