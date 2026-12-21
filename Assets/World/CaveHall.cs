using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Place paired lamps on the lip of the stone, never in the walkable aisle.
        internal static readonly Vector4[] Braziers={
            new(-5,14,0),new(5,12,0),new(-6,8,0),new(0,8,0),
            new(-5,6,0),new(5,4,0),new(2,-4,0),new(-6,-3,1),
            new(-14,-2,1),new(-4,-13,1),new(2,-13,0),new(5,-6,0),
            new(14,-5,0),new(7,-15,0),new(17,-15,0),
            new(11,18,0),new(18,12,0),new(24,8,0),new(16,3,0),new(24,-4,0),
            new(18,-10,0),new(23,-20,0),new(16,-22,0),new(12,-22,0),
            new(12,-27,0),new(16,-27,0),new(5,-35,0),new(17,-38,0)
        };

        void Brazier(Vector4 lamp)
        {
            float x=lamp.x,z=lamp.y;
            var metal=Dye(0xb98343);
            var flame=lamp.z>0 ? Dye(0x62f9ed) : Dye(0xffac36);
            Block(x,.32f,z,1.08f,.94f,1.08f,Slate);
            Block(x,.81f,z,1.14f,.13f,1.14f,Stone);
            for(int j=0;j<3;j++)
                Block(x,1.01f+j*.296f,z,.786f,.28f,.786f,Weather(Slate));
            Block(x,1.77f,z,.98f,.15f,.98f,Stone);
            Block(x,1.91f,z,.78f,.11f,.78f,metal);
            for(int side=-1;side<=1;side+=2)
            {
                Board(new Vector3(x+side*.4f,1.28f,z),new Vector3(.055f,.29f,.29f),metal,Quaternion.Euler(45,0,0));
                Board(new Vector3(x,1.28f,z+side*.4f),new Vector3(.29f,.29f,.055f),metal,Quaternion.Euler(0,0,45));
            }
            for(int i=-1;i<=1;i++)
                Nodule(new Vector3(x+i*.17f,2.1f,z),new Vector3(.155f,i==0 ? .43f : .223f,.16f),flame,true,i*21);
        }

        internal Mesh OreVein(bool gold)
        {
            Nodule(new Vector3(0,.35f,0),new Vector3(.74f,.64f,.7f),Slate,true,23);
            for(int i=0;i<9;i++)
            {
                float a=i*2.4f, r=.23f+.05f*i;
                Nodule(new Vector3(Cos(a)*r,1.02f-.06f*i,Sin(a)*r),new Vector3(.23f,.22f,.19f),
                    Dye(gold ? (i%2==0 ? 0xffe890 : 0xe7a526) : i%3==0 ? 0x4ea88e : i%2==0 ? 0xffb665 : 0xd86939),true,i*37);
            }
            return Join(gold ? "Gold seam" : "Copper seam");
        }

        internal Mesh CaveHall(int row)
        {
            for(int z=row;z<row+8;z++)
            for(int x=-CaveTrail.Radius;x<=CaveTrail.Radius;x++)
            {
                bool blue=x<-5;
                var accent=blue ? Dye(0x49dfdd) : Gold;
                if(CaveTrail.Floor(x,z))
                {
                    var stone=blue ? Dye(0x567475) : z<-7 ? Dye(0x80727d) : Dye(0x707182);
                    Block(x,-.155f,z,1,.3f,1,stone);
                    bool pass=(z==15 && x>=3 && x<=21) || (x==21 && z>=-18 && z<15) ||
                        (z==-18 && x>=12 && x<21) || (x==12 && z<=-15 && z>=-18) ||
                        (x==14 && z<-18 && z>=-37) || (x==13 && z==-37);
                    // Inlaid waystones mark the two branches. Keep fighting ground clear.
                    if(pass || (z==1 && x<=-3 && x>=-10) || (x==-12 && z<=0 && z>=-4) ||
                       (z==-1 && x>=2 && x<=6) || (x==8 && z<=-3 && z>=-6) ||
                       (x==12 && z<=-12 && z>=-14) || (x==-4 && z>=8 && z<=10))
                    {
                        Board(new Vector3(x,0,z),new Vector3(.38f,.016f,.38f),Slate,Quaternion.Euler(0,45,0));
                        Board(new Vector3(x,.012f,z),new Vector3(.2f,.016f,.2f),pass ? Dye(0xff4933) : x<=-3 && z<2 ? Dye(0x49dfdd) : Gold,Quaternion.Euler(0,45,0));
                    }
                    continue;
                }
                bool edge=CaveTrail.Floor(x+1,z) || CaveTrail.Floor(x-1,z) ||
                    CaveTrail.Floor(x,z+1) || CaveTrail.Floor(x,z-1);
                if(!edge) continue;
                bool pillar=false;
                foreach(var lamp in Braziers)
                    if(lamp.x==x && lamp.y==z) { pillar=true; break; }
                if(pillar) continue;
                float height=.47f+.58f*Roll();
                Nodule(new Vector3(x,-.08f,z),new Vector3(.68f,height,.68f),Weather(Dye(0x455168)),true);
                Nodule(new Vector3(x+.26f,0,z+.19f),new Vector3(.38f,height*.63f,.41f),Weather(Slate),true);
                if((x+z)%6!=0 || !blue) continue;
                for(int j=-1;j<=1;j++)
                    Nodule(new Vector3(x+j*.15f,height*.73f,z),new Vector3(.11f,.26f+Roll()*.32f,.11f),accent,true,j*24);
            }
            return Join("Gallery");
        }

        internal Mesh CaveLandmarks()
        {
            foreach(var lamp in Braziers) Brazier(lamp);
            CaveArch(18,0,false);
            CaveArch(CaveTrail.ChestZ-2,CaveTrail.ChestX,true);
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
