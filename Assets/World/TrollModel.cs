using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Rings follow an ellipsoid. Split the facets for rock and share the skin vertices.
        void Nodule(Vector3 centre,Vector3 radius,Color colour,bool rock=false,float lean=0)
            => Nodule(centre,radius,colour,Quaternion.Euler(0,rock?360*Roll():0,lean),rock);

        void Nodule(Vector3 centre,Vector3 radius,Color colour,Quaternion rotation,bool rock=false)
        {
            int sides=rock?7:12, bands=rock?4:8;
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

        internal Mesh CaveSpider()
        {
            var plum=Dye(0x714676);
            var dusk=Dye(0x403253);
            var ink=Dye(0x241e38);
            var berry=Dye(0xed5546);
            var amber=Dye(0xffbf42);
            void Oval(float x,float y,float z,float w,float h,float d,Color colour,float tilt=0)
                => Nodule(new Vector3(x,y,z),new Vector3(w,h,d),colour,false,tilt);
            void Segment(Vector3 a,Vector3 b,float width,Color colour)
                => Nodule((a+b)*.5f,new Vector3(width,width,(b-a).magnitude*.5f+.045f),
                    colour,Quaternion.FromToRotation(Vector3.forward,b-a));

            Oval(0,.64f,-.29f,.55f,.49f,.59f,plum);
            Oval(0,.54f,.31f,.49f,.405f,.425f,dusk);
            Oval(0,1.09f,-.31f,.14f,.065f,.21f,berry);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<4;i++)
                {
                    float row=i-1.5f;
                    float reach=1-.12f*Abs(row);
                    var root=new Vector3(.29f*side,.44f,row*.26f);
                    var knee=new Vector3(reach*.91f*side,.68f-.07f*Abs(row),row*.42f);
                    var foot=new Vector3(reach*1.14f*side,.049f,row*.59f);
                    Segment(root,knee,.108f,dusk);
                    Segment(knee,foot,.101f,ink);
                    Nodule(knee,Vector3.one*.119f,plum);
                }
                // Scarlet spots on the back, two wide eyes and stubby milk teeth.
                Oval(.31f*side,.98f,-.41f,.112f,.073f,.158f,berry,-40*side);
                Oval(.19f*side,.655f,.65f,.153f,.16f,.091f,ink);
                Oval(.19f*side,.66f,.689f,.118f,.127f,.079f,amber);
                Oval(.16f*side,.665f,.75f,.058f,.088f,.037f,ink);
                Oval(.16f*side-.018f,.69f,.782f,.024f,.026f,.016f,Ivory);
                Oval(.19f*side,.762f,.705f,.184f,.043f,.068f,ink,23*side);
                Oval(.13f*side,.407f,.695f,.061f,.099f,.061f,Ivory,-14*side);
            }
            return Join("Giant spider");
        }

        internal Mesh TrollTorso()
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
            return Join("Moss troll");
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
