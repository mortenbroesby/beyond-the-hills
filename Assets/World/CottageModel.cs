using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh RoomFloor()
        {
            // Three 1.5-unit bays. Stagger the joints so only furnishing mode reads as a grid.
            Block(0,-.17f,0,4.7f,.28f,4.7f,Bark);
            for(int i=0;i<18;i++)
            {
                float z=-2.125f+i*.25f, joint=-1.42f+i*1.17f%2.85f;
                void Plank(float a,float b)
                {
                    Block((a+b)/2,-.038f,z,b-a-.012f,.076f,.24f,Weather(Dye(0xc98950)));
                    for(int j=0;j<2;j++) Block(j==0 ? a+.054f : b-.054f,.001f,z,.021f,.005f,.021f,Heart);
                }
                Plank(-2.25f,joint);
                Plank(joint,2.25f);
            }
            for(int side=-1;side<=1;side+=2)
            {
                Block(side*2.33f,-.065f,0,.16f,.16f,4.82f,Tar);
                Block(0,-.065f,side*2.33f,4.5f,.16f,.16f,Tar);
                for(int i=-3;i<=3;i++)
                {
                    Block(i*.68f,-.31f,side*2.29f,.667f,.26f,.2f,Weather(Slate));
                    Block(side*2.29f,-.31f,i*.68f,.2f,.26f,.667f,Weather(Slate));
                }
            }
            // Woven threshold runner, always at the same end of the house.
            Block(0,.01f,-1.96f,1.18f,.022f,.56f,Red);
            for(int i=-1;i<=1;i+=2)
            {
                Block(.51f*i,.026f,-1.96f,.041f,.014f,.56f,Heart);
                Block(0,.025f,-1.96f+i*.20f,1.18f,.012f,.03f,Heart);
            }
            for(int i=-2;i<=2;i++)
                Board(new Vector3(i*.18f,.027f,-1.96f),new Vector3(.105f,.014f,.105f),Trim,Quaternion.Euler(0,45,0));
            return Join("Pine floor");
        }

        internal Mesh RoomWall(bool doorway,bool curtains)
        {
            // Local -Z faces the room. All four walls share the same frame.
            Block(0,1.06f,.08f,4.63f,2.16f,.12f,Tar);
            for(int i=0;i<12;i++)
                Block(0,.09f+i*.18f,0,4.52f,.171f,.085f,Weather(i<4 ? Spruce : Dye(0xb8784b)));
            Block(0,.1f,-.065f,4.52f,.17f,.11f,Bark);
            Block(0,.72f,-.065f,4.52f,.07f,.09f,Heart);
            Block(0,2.14f,0,4.78f,.15f,.23f,Tar);
            Block(0,2.21f,0,4.76f,.05f,.24f,Red);
            for(int i=-1;i<=1;i+=2)
            {
                Block(i*2.24f,1.07f,0,.2f,2.18f,.21f,Bark);
                Beam(new Vector3(i*2.2f,1.6f,-.08f),new Vector3(i*1.72f,2.07f,-.08f),.11f,Bark);
            }
            if(doorway)
            {
                Block(0,.92f,-.11f,1.37f,1.84f,.14f,Tar);
                for(int i=-3;i<=3;i++) Block(i*.16f,.86f,-.2f,.151f,1.72f,.06f,Weather(Red));
                Block(.41f,.84f,-.27f,.10f,.12f,.1f,Gold);
                for(int i=-1;i<=1;i+=2) Block(-.4f,.91f+i*.6f,-.24f,.32f,.06f,.05f,Iron);
            }
            else
            {
                Block(0,1.32f,-.092f,1.56f,1.16f,.11f,Trim);
                Block(0,1.32f,-.154f,1.39f,1.01f,.03f,Dye(0xb4e3df));
                Block(0,1.32f,-.19f,1.42f,.054f,.06f,Trim);
                for(int i=-1;i<=1;i+=2) Block(i*.227f,1.32f,-.19f,.048f,1.04f,.06f,Trim);
                Block(0,.765f,-.19f,1.8f,.08f,.36f,Heart);
                if(curtains)
                {
                    Block(0,1.95f,-.23f,2.12f,.055f,.065f,Tar);
                    for(int i=-1;i<=1;i+=2)
                    {
                        for(int j=0;j<4;j++) Block(i*(.66f+.09f*j),1.37f,-.25f-.04f*(j%2),.106f,1.13f,.069f,Weather(Red));
                        Block(.79f*i,1.22f,-.32f,.4f,.062f,.064f,Gold);
                    }
                }
                // Little pot and sprigs on the sill.
                Block(-.43f,.896f,-.265f,.21f,.19f,.18f,Red);
                Block(-.43f,.974f,-.265f,.25f,.055f,.21f,Ochre);
                for(int i=-2;i<=2;i++)
                    Beam(new Vector3(-.43f,.99f,-.265f),new Vector3(-.43f+i*.08f,1.25f-Abs(i)*.07f,-.28f-.04f*(i%2)),.07f,Weather(Spruce));
            }
            // Brass wall light with a projecting hook.
            Block(1.43f,1.41f,-.1f,.14f,.38f,.12f,Tar);
            Block(1.43f,1.6f,-.22f,.054f,.06f,.31f,Iron);
            Block(1.43f,1.38f,-.33f,.2f,.31f,.2f,Dye(0xffe491));
            for(int i=-1;i<=1;i+=2) Block(1.43f,1.38f+i*.15f,-.33f,.27f,.061f,.27f,Iron);
            return Join("Cottage wall");
        }

        internal Mesh RoomBed()
        {
            // Pine frame with turned knobs, a linen pillow and striped wool cover.
            foreach(int side in new[]{-1,1})
            {
                Block(.446f*side,.265f,0,.068f,.18f,1.31f,Bark);
                for(int end=-1;end<=1;end+=2)
                {
                    float top=end>0 ? .78f : .52f;
                    Block(.445f*side,top/2,.61f*end,.091f,top,.09f,Pine);
                    Block(.445f*side,top,.61f*end,.113f,.069f,.116f,Ochre);
                }
            }
            Block(0,.46f,.61f,.84f,.38f,.072f,Red);
            Block(0,.66f,.61f,.89f,.064f,.101f,Heart);
            Block(0,.346f,0,.84f,.19f,1.16f,Trim);
            Block(0,.483f,.377f,.62f,.109f,.285f,Dye(0xffedcd));
            Block(0,.446f,-.176f,.89f,.124f,.816f,Dye(0x507987));
            for(int i=0;i<3;i++)
                Block(0,.513f,-.49f+.061f*i,.884f,.012f,.026f,i==1 ? Ochre : Trim);
            Block(0,.502f,.177f,.91f,.079f,.135f,Trim);
            Block(0,.33f,-.61f,.84f,.19f,.069f,Red);
            return Join("Pine bed");
        }
    }
}
