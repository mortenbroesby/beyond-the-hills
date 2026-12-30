using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal static bool VillageHall(RoomVisit room) =>
            room.House.Kind==Kind.Hall && !room.Merchant && room.Ruin==null;

        void HallSill(float x,float z)
        {
            // Exposed joinery and the same split stone footings as the street facade.
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=-6;i<=6;i++)
                    SplitStone(i*.5f,-.265f,side*(z+.09f),.49f,.31f,.22f,Weather(Stone));
                for(int i=-5;i<=5;i++)
                    SplitStone(side*(x+.094f),-.265f,i*.5f,.22f,.31f,.493f,Weather(Stone));
                Block(side*(x+.08f),.016f,0,.18f,.052f,z*2+.32f,Oak);
                Block(0,.016f,side*(z+.08f),x*2,.052f,.18f,Oak);
                for(int corner=-1;corner<=1;corner+=2)
                {
                    float a=side*(x+.06f),b=corner*(z+.06f);
                    Post(a,.125f,b,.27f,.32f,.27f,Bark);
                    Block(a,.21f,b,.285f,.06f,.285f,Iron);
                    Block(a,.297f,b,.251f,.036f,.251f,CutOak);
                }
            }
            for(int step=0;step<2;step++)
                for(int i=-1;i<=1;i++)
                    SplitStone(i*.52f,-.132f-.165f*step,-z-.31f-.253f*step,.51f,.195f,.28f,Weather(Ash));
        }

        void HallJoinery(int side,float half)
        {
            Block(0,2.025f,-.117f,half*2,.175f,.161f,Bark);
            Block(0,1.951f,-.21f,half*2,.036f,.033f,CutOak);
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=(half-.59f)*sign;
                Post(x,1.05f,-.112f,.22f,2.11f,.22f,Oak);
                Beam(new(x,1.41f,-.148f),new(x-sign*.628f,2.02f,-.148f),.128f,Bark);
                for(int j=0;j<3;j++)
                {
                    float y=j==0 ? .19f : j==1 ? .75f : 1.83f;
                    Block(x,y,-.12f,.248f,.083f,.239f,Iron);
                    Nodule(new(x,y,-.243f),new(.028f,.028f,.016f),Gold);
                }
                // Riveted cage around the existing lantern and a matching mate.
                if(sign<0)
                {
                    Block(-1.43f,1.6f,-.22f,.054f,.06f,.31f,Iron);
                    Block(-1.43f,1.38f,-.33f,.2f,.31f,.2f,Dye(0xffdf8b));
                    for(int i=-1;i<=1;i+=2) Block(-1.43f,1.38f+i*.15f,-.33f,.27f,.061f,.27f,Iron);
                }
                for(int i=-1;i<=1;i+=2)
                    for(int j=-1;j<=1;j+=2)
                        Block(sign*1.43f+i*.105f,1.38f,-.33f+j*.105f,.024f,.31f,.024f,Iron);
                Nodule(new(sign*1.43f,1.175f,-.33f),new(.046f,.06f,.046f),Ochre);
            }
            if(side!=1) return;
            Block(0,.43f,-.12f,1.25f,.85f,.12f,Iron);
            for(int row=0;row<5;row++)
                for(int sign=-1;sign<=1;sign+=2)
                    SplitStone(sign*.567f,.104f+row*.178f,-.282f,.22f,.174f,.373f,Weather(Ash));
            Block(0,.909f,-.293f,1.42f,.139f,.425f,Slate);
            Block(0,1.011f,-.307f,1.56f,.085f,.48f,Oak);
            for(int i=-2;i<=2;i++)
            {
                SplitStone(i*.269f,.065f,-.33f,.266f,.12f,.54f,Weather(Slate));
                Log(new(i*.154f,.192f,-.197f),new(i*.154f,.192f,-.461f),.066f,Tar,Ochre);
            }
        }

        void CouncilDesk()
        {
            // Keep the sample shelf clear. The seal, inkwell and quill sit at the front corner.
            Nodule(new(.48f,.78f,-.261f),new(.098f,.094f,.09f),Iron);
            Log(new(.48f,.824f,-.261f),new(.48f,.876f,-.261f),.071f,Ochre,Tar);
            Beam(new(.48f,.865f,-.261f),new(.624f,1.204f,-.313f),.016f,Heart);
            Nodule(new(.59f,1.124f,-.30f),new(.043f,.14f,.023f),Trim,lean:-23);
            Nodule(new(-.39f,.724f,-.216f),new(.063f,.019f,.062f),Red);
            for(int s=-1;s<=1;s+=2)
            {
                Block(.61f*s,.38f,-.417f,.053f,.502f,.051f,Ochre);
                Block(.61f*s,.148f,-.417f,.09f,.059f,.077f,Iron);
            }
        }
    }
}
