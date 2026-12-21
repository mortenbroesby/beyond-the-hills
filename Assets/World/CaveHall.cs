using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh CaveHall(TrollCave cave)
        {
            int room=cave.Room, radius=cave.Wide ? 5 : 4;
            float limit=cave.Limit, span=2*limit+.8f;
            var granite=Dye(0x465167);
            var floor=Dye(room switch { TrollCave.Entrance=>0x7d817a, TrollCave.Passage=>0x75798b, TrollCave.Vault=>0x827377, TrollCave.Fork=>0x807d89, _=>0x668580 });
            var accent=Dye(room switch { TrollCave.Entrance=>0x51977b, TrollCave.Vault=>0xc89239, TrollCave.Spring=>0x47e9bc, _=>0x74cce2 });
            Block(0,-.343f,0,span,.59f,span,Dye(0x232733));
            for(int i=-radius;i<=radius;i++)
                for(int j=-radius;j<=radius;j++)
                {
                    float x=i*.75f,z=j*.75f;
                    Board(new Vector3(x,-.108f,z),new Vector3(.74f,.21f,.74f),
                        Weather(floor),Quaternion.Euler(1.3f*Roll(),Roll()*2-1,0));
                }

            // Keep the near walls low so the whole floor is visible.
            for(int wall=0;wall<4;wall++)
                for(int i=-radius-1;i<=radius+1;i++)
                {
                    if((wall==0 || (wall==1 && room==TrollCave.Fork)) && Abs(i)<=1) continue;
                    bool far=wall<2;
                    float a=i*.69f, b=far ? -limit-.84f : limit+.55f;
                    float x=wall%2==0?a:b,z=wall%2==0?b:a;
                    float h=far ? 1.15f+Roll()*.76f : .45f;
                    Nodule(new Vector3(x,far ? .61f : -.39f,z),
                        new Vector3(.56f,h,.57f),Weather(granite),true);
                    for(int j=0;j<3;j++)
                    {
                        var p=new Vector3(x+(Roll()-.5f)*.7f,0,z+(Roll()-.5f)*.7f)*.89f;
                        float size=.08f+.19f*Roll();
                        Nodule(p,Vector3.one*size,Weather(Slate),true);
                    }
                    if(!far || i%3!=0) continue;
                    for(int k=0;k<4;k++)
                    {
                        var p=new Vector3(x+(Roll()-.5f)*.5f,.32f,z+(Roll()-.5f)*.5f)*.86f;
                        Nodule(p,new Vector3(.1f,.26f+Roll()*.43f,.105f),accent,true,Roll()*50-25);
                    }
                }
            CaveArch(limit,false);
            if(room==TrollCave.Fork) CaveArch(limit,true);
            if(room==TrollCave.Spring) SpringBasin();

            if(room==TrollCave.Entrance)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    float z=1.55f*side;
                    Log(new Vector3(-3.2f,0,z),new Vector3(-3.2f,2.35f,z),.16f,Bark,Pine);
                    Beam(new Vector3(-3.2f,1.41f,z),new Vector3(-3.2f,2.3f,z-side*.84f),.16f,Pine);
                }
                Beam(new Vector3(-3.2f,2.3f,-1.84f),new Vector3(-3.2f,2.3f,1.84f),.257f,Heart);
            }
            if(room==TrollCave.Vault)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    float z=side*1.72f;
                    for(int j=0;j<8;j++)
                        Block(-limit-.39f,.154f+.32f*j,z,.48f,.31f,.51f,Weather(Stone));
                    Block(-limit-.12f,1.72f,z,.07f,1.38f,.46f,Red);
                    Block(-limit-.07f,1.76f,z,.04f,.6f,.078f,Gold);
                    for(int i=-1;i<=1;i+=2)
                        Beam(new Vector3(-limit-.07f,1.64f,z),new Vector3(-limit-.07f,1.88f,z+i*.15f),.045f,Gold);
                }
                Block(0,1,-limit-.55f,1.62f,2,.19f,Slate);
                for(int i=-5;i<=5;i++)
                    Block(.184f*i,.033f,cave.DoorZ-.23f,.176f,.06f,1.2f,Weather(Stone));
            }
            return Join("Hall under the hill");
        }

        void CaveArch(float limit,bool blue)
        {
            int first=vertices.Count;
            var gem=blue ? Dye(0x4ddcff) : Gold;
            Block(0,1.03f,-.66f,1.83f,2.1f,.12f,Dye(0x0c111d));
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.04f;
                for(int j=0;j<6;j++)
                    Block(x,.156f+j*.32f,-.43f,.48f,.31f,.55f,Weather(Stone));
                Block(x,1.93f,-.43f,.62f,.178f,.68f,Weather(Stone));
                Block(x,.75f,-.079f,.16f,.48f,.18f,Iron);
                Block(x,.98f,.03f,.289f,.153f,.34f,Tar);
                Nodule(new Vector3(x,1.18f,.03f),new Vector3(.117f,.22f,.13f),gem);
            }
            Block(0,2.17f,-.45f,2.55f,.34f,.65f,Stone);
            Block(0,2.17f,-.43f,.44f,.56f,.76f,Slate);
            Board(new Vector3(0,2.17f,0),Vector3.one*.18f,gem,Quaternion.Euler(0,0,45));
            for(int i=first;i<vertices.Count;i++)
            {
                var p=vertices[i]-Vector3.forward*limit;
                vertices[i]=blue ? new Vector3(p.z,p.y,-p.x) : p;
            }
        }

        void SpringBasin()
        {
            var jade=Dye(0x459786);
            var foam=Dye(0x96fff0);
            for(int i=0;i<24;i++)
            {
                float angle=2*PI*i/24;
                var p=new Vector3(-2.4f+.89f*Cos(angle),.04f,1.18f*Sin(angle));
                float h=p.x<-2.9f ? .3f+.35f*Roll() : .085f;
                Nodule(p,new Vector3(.19f,h,.18f),Weather(jade),true);
            }
            // A little waterfall emerging from the cut stone on the back wall.
            for(int i=-2;i<=2;i++)
            {
                float z=i*.11f;
                Log(new Vector3(-3.38f,.94f,z),new Vector3(-2.94f,0,z),.061f,Weather(foam),foam);
                Nodule(new Vector3(-2.85f,.08f,z),new Vector3(.14f,.09f,.12f),foam,true);
            }
        }
    }
}
