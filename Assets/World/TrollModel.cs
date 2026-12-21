using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Rings follow an ellipsoid. Split the facets for rock and share the skin vertices.
        void Nodule(Vector3 centre,Vector3 radius,Color colour,bool rock=false,float lean=0)
        {
            int sides=rock?7:12, bands=rock?4:8;
            var rotation=Quaternion.Euler(0,rock?360*Roll():0,lean);
            int start=vertices.Count;
            for(int j=0;j<=bands;j++)
            {
                float v=PI*(j/(float)bands-.5f);
                for(int i=0;i<sides;i++)
                {
                    float u=2*PI*(i+(rock ? .36f*j : 0))/sides;
                    var point=new Vector3(Cos(v)*Cos(u),Sin(v),Cos(v)*Sin(u));
                    float size=rock && j>0 && j<bands ? .86f+.27f*Roll() : 1;
                    vertices.Add(centre+rotation*Vector3.Scale(point,radius)*size);
                    colours.Add(Color.Lerp(colour*.66f,colour*1.08f,.5f+Sin(v)*.5f));
                }
            }
            int end=vertices.Count;
            void Tri(int a,int b,int c)
            {
                if(rock)
                {
                    var n=vertices.Count;
                    vertices.Add(vertices[a]); vertices.Add(vertices[b]); vertices.Add(vertices[c]);
                    var tone=Weather(colours[b]);
                    colours.Add(tone); colours.Add(tone); colours.Add(tone);
                    a=n; b=n+1; c=n+2;
                }
                triangles.Add(a); triangles.Add(b); triangles.Add(c);
            }
            for(int j=0;j<bands;j++)
                for(int i=0;i<sides;i++)
                {
                    int a=start+j*sides+i,b=start+j*sides+(i+1)%sides;
                    if(j!=0) Tri(a,a+sides,b);
                    if(j!=bands-1) Tri(b,a+sides,b+sides);
                }
            if(rock)
            {
                // Compact the temporary ring vertices before starting the next stone.
                vertices.RemoveRange(start,end-start);
                colours.RemoveRange(start,end-start);
                for(int i=triangles.Count-1;i>=0 && triangles[i]>=end;i--) triangles[i]-=end-start;
            }
        }

        static readonly Color Hide=Dye(0x89986c),Mane=Dye(0x3e4335),Ivory=Dye(0xffe6aa);

        internal Mesh Venom()
        {
            Nodule(Vector3.zero,Vector3.one*.124f,Dye(0xc8ff65));
            Nodule(Vector3.back*.21f,Vector3.one*.071f,Dye(0x87ed6d));
            Nodule(Vector3.back*.35f,Vector3.one*.039f,Dye(0x63c971));
            return Join("Venom");
        }

        internal Mesh VaultSpider()
        {
            var shell=Dye(0x50335a);
            var rune=Dye(0x84f5b5);
            Nodule(new Vector3(0,.49f,-.27f),new Vector3(.42f,.38f,.51f),shell);
            Nodule(new Vector3(0,.39f,.21f),new Vector3(.325f,.27f,.32f),Dye(0x322535));
            for(int side=-1;side<=1;side+=2)
            {
                for(int leg=0;leg<4;leg++)
                {
                    float z=(leg-1.5f)*.38f;
                    var knee=new Vector3(side*(.76f-Abs(z)*.34f),.59f,z);
                    Beam(new Vector3(side*.16f,.34f,z*.45f),knee,.099f,shell);
                    Beam(knee,new Vector3(knee.x*1.35f,.04f,z*1.47f),.074f,Iron);
                    Nodule(knee,Vector3.one*.079f,Gold,true);
                }
                for(int eye=0;eye<2;eye++)
                    Nodule(new Vector3(side*(.075f+.116f*eye),.47f,.51f-.044f*eye),Vector3.one*.057f,rune);
                Beam(new Vector3(side*.115f,.31f,.43f),new Vector3(side*.079f,.16f,.57f),.064f,Ivory);
                Beam(new Vector3(0,.867f,-.24f),new Vector3(side*.23f,.807f,-.4f),.055f,rune);
            }
            return Join("Jade widow");
        }

        internal Mesh TrollTorso(bool warden=false)
        {
            void Shape(float x,float y,float z,float w,float h,float d,Color c,float roll=0) =>
                Nodule(new Vector3(x,y,z),new Vector3(w,h,d),c,false,roll);
            Shape(0,.84f,0,.49f,.65f,.4f,Hide);
            Shape(0,1.22f,-.1f,.68f,.53f,.45f,Mane);
            Shape(0,.56f,0,.49f,.23f,.405f,Bark);
            Shape(0,.68f,0,.51f,.11f,.41f,Tar);
            Block(0,.68f,.416f,.19f,.135f,.04f,Ochre);
            Block(0,.68f,.44f,.11f,.075f,.02f,Iron);
            Shape(0,1.51f,.214f,.425f,.47f,.38f,Hide);
            Shape(0,1.27f,.47f,.336f,.206f,.248f,Hide);
            Shape(0,1.33f,.585f,.25f,.052f,.14f,Tar);
            Shape(0,1.51f,.62f,.146f,.117f,.146f,Dye(0xb37f58));
            for(int s=-1;s<=1;s+=2)
            {
                Shape(.26f*s,.34f,0,.165f,.32f,.187f,Hide);
                Shape(.28f*s,.113f,.08f,.203f,.121f,.268f,Hide);
                for(int i=-1;i<=1;i++) Shape(.28f*s+i*.105f,.084f,.303f,.05f,.046f,.067f,Ivory);
                Shape(.463f*s,1.63f,.19f,.21f,.087f,.08f,Hide,s*31);
                Shape(.17f*s,1.594f,.552f,.095f,.078f,.052f,Tar);
                Shape(.17f*s,1.585f,.59f,.059f,.05f,.033f,Gold);
                Shape(.17f*s,1.585f,.616f,.023f,.037f,.014f,Iron);
                Shape(.192f*s,1.672f,.537f,.192f,.065f,.076f,Mane,s*21);
                Shape(.188f*s,1.349f,.674f,.037f,.104f,.039f,Ivory,s*10);
                for(int i=0;i<5;i++)
                    Shape(s*(.29f+i*.073f),1.33f,.21f-i*.04f,.092f,.243f,.09f,Mane,s*(8+i*5));
                Shape(s*.327f,1.887f,.09f,.106f,.213f,.106f,Ivory,-s*35);
                Shape(s*.421f,2.035f,.09f,.054f,.124f,.06f,Ivory,s*7);
            }
            for(int i=-3;i<=3;i++)
                Shape(.084f*i,1.88f-.013f*i*i,.28f,.09f,.147f,.22f,Mane,i*-13);
            if(warden)
            {
                for(int i=0;i<10;i++)
                {
                    float a=2*PI*i/10;
                    var point=new Vector3(.386f*Cos(a),1.92f,.37f*Sin(a)+.21f);
                    Board(point,new Vector3(.092f,.208f,.26f),Gold,Quaternion.Euler(0,-a*Rad2Deg,0));
                    Beam(point,point+Vector3.up*(i%2==0 ? .43f : .23f),.083f,Gold);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    Shape(side*.56f,1.34f,0,.32f,.25f,.42f,Slate);
                    Shape(side*.56f,1.29f,0,.34f,.13f,.44f,Gold);
                    Beam(new Vector3(0,.97f,.49f),new Vector3(side*.51f,1.35f,.32f),.105f,Gold);
                }
                Board(new Vector3(0,.97f,.54f),Vector3.one*.187f,Red,Quaternion.Euler(0,0,45));
            }
            return Join(warden ? "Vault warden" : "Moss troll");
        }

        internal Mesh TrollArm(bool club)
        {
            Nodule(new Vector3(0,-.17f,0),new Vector3(.21f,.35f,.2f),Hide);
            Nodule(new Vector3(0,-.502f,.087f),new Vector3(.163f,.311f,.174f),Hide);
            Nodule(new Vector3(0,-.61f,.13f),new Vector3(.18f,.095f,.174f),Tar);
            Nodule(new Vector3(0,-.76f,.165f),new Vector3(.177f,.193f,.182f),Hide);
            if(club)
            {
                Log(new Vector3(0,-.76f,-.16f),new Vector3(0,-.76f,.89f),.064f,Pine,Heart);
                Log(new Vector3(0,-.76f,.51f),new Vector3(0,-.76f,1.02f),.184f,Bark,Heart);
                for(int i=0;i<2;i++)
                    Log(new Vector3(0,-.76f,.58f+.29f*i),new Vector3(0,-.76f,.65f+.29f*i),.2f,Iron,Iron);
            }
            return Join("Troll arm");
        }

        internal Mesh AshSpear()
        {
            Log(Vector3.back*.39f,Vector3.forward*.96f,.03f,Pine,Heart);
            Log(Vector3.forward*.78f,Vector3.forward*.94f,.044f,Tar,Ochre);
            Log(Vector3.forward*.82f,Vector3.forward*.9f,.047f,Red,Red);
            Nodule(Vector3.forward*1.039f,new Vector3(.061f,.039f,.176f),Heart);
            return Join("Sharpened ash spear");
        }

        internal Mesh CaveOre()
        {
            for(int i=0;i<4;i++)
                Nodule(new Vector3(Sin(i*2)*.14f,.104f+i*.04f,Cos(i*2)*.12f),
                    new Vector3(.19f,.18f,.163f),i==3 ? Dye(0xffab5d) : Dye(0xa6c8e5),true);
            return Join("Iron ore");
        }
    }
}
