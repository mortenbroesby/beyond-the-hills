using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh CaveHall(int row)
        {
            for(int z=row;z<row+8;z++)
            for(int x=-CaveTrail.Radius;x<=CaveTrail.Radius;x++)
            {
                bool blue=x<-5;
                var accent=blue ? Dye(0x49dfdd) : Gold;
                if(CaveTrail.Floor(x,z))
                {
                    var stone=blue ? Dye(0x608182) : z<-7 ? Dye(0x857374) : Dye(0x74778a);
                    Block(x,-.155f,z,.998f,.3f,.998f,Weather(stone));
                    // Inlaid waystones mark the two branches. Keep fighting ground clear.
                    if((z==1 && x<=-3 && x>=-10) || (x==-12 && z<=0 && z>=-4) ||
                       (z==-1 && x>=2 && x<=6) || (x==8 && z<=-3 && z>=-6) ||
                       (x==12 && z<=-12 && z>=-14) || (x==-4 && z>=8 && z<=10))
                    {
                        Board(new Vector3(x,0,z),new Vector3(.38f,.016f,.38f),Slate,Quaternion.Euler(0,45,0));
                        Board(new Vector3(x,.012f,z),new Vector3(.2f,.016f,.2f),x<=-3 && z<2 ? Dye(0x49dfdd) : Gold,Quaternion.Euler(0,45,0));
                    }
                    continue;
                }
                bool edge=CaveTrail.Floor(x+1,z) || CaveTrail.Floor(x-1,z) ||
                    CaveTrail.Floor(x,z+1) || CaveTrail.Floor(x,z-1);
                if(!edge) continue;
                float height=.5f+.67f*Roll();
                Nodule(new Vector3(x,-.08f,z),new Vector3(.68f,height,.68f),Weather(Dye(0x455168)),true);
                Nodule(new Vector3(x+.26f,0,z+.19f),new Vector3(.38f,height*.63f,.41f),Weather(Slate),true);
                if((x+z)%4!=0) continue;
                for(int j=-1;j<=1;j++)
                    Nodule(new Vector3(x+j*.15f,height*.73f,z),new Vector3(.11f,.26f+Roll()*.32f,.11f),accent,true,j*24);
            }
            return Join("Gallery");
        }

        internal Mesh CaveLandmarks()
        {
            CaveArch(18,0,false);
            CaveArch(-17,12,true);
            int start=vertices.Count;
            SpringBasin();
            for(int i=start;i<vertices.Count;i++) vertices[i]+=new Vector3(CaveTrail.SpringX+2.4f,0,CaveTrail.SpringZ);
            return Join("Galleries under the hill");
        }

        void CaveArch(float z,float centre,bool vault)
        {
            int first=vertices.Count;
            var gem=vault ? Gold : Dye(0x4ddcff);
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
                var p=vertices[i];
                vertices[i]=new Vector3(centre+(vault ? p.x : -p.x),p.y,z+(vault ? p.z : -p.z));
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
