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

        static readonly Color Hide=Dye(0x718362),Mane=Dye(0x3e4335),Ivory=Dye(0xffe6aa);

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
            var dusk=Dye(0x493552);
            var ink=Dye(0x241e38);
            var copper=Dye(0xe37452);
            var amber=Dye(0xffbf42);
            void Oval(float x,float y,float z,float w,float h,float d,Color colour)
                => Nodule(new Vector3(x,y,z),new Vector3(w,h,d),colour);
            // Join two rings along a limb. Joint caps hide the open ends.
            void Taper(Vector3 a,Vector3 b,float from,float to,Color colour)
            {
                var axis=(b-a).normalized;
                var u=Vector3.Cross(axis,Vector3.up).normalized;
                var v=Vector3.Cross(axis,u);
                const int sides=8;
                int start=vertices.Count;
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides;
                    var normal=u*Cos(angle)+v*Sin(angle);
                    vertices.Add(a+from*normal);
                    vertices.Add(b+to*normal);
                    colours.Add(colour);
                    colours.Add(colour);
                    int p=start+2*i,q=start+2*((i+1)%sides);
                    triangles.Add(p); triangles.Add(q); triangles.Add(p+1);
                    if(to==0) continue;
                    triangles.Add(q); triangles.Add(q+1); triangles.Add(p+1);
                }
            }

            Oval(0,.57f,-.38f,.46f,.37f,.61f,plum);
            Oval(0,.49f,.31f,.4f,.32f,.45f,dusk);
            Oval(0,.78f,.29f,.07f,.04f,.23f,plum);
            for(int side=-1;side<=1;side+=2)
            {
                // All four legs fan out from the front body, leaving the abdomen free.
                void Leg(float rootZ,Vector3 knee,Vector3 foot)
                {
                    var root=new Vector3(.26f*side,.44f,rootZ);
                    knee.x*=side;
                    foot.x*=side;
                    var ankle=Vector3.Lerp(knee,foot,.58f)+new Vector3(.09f*side,0,0);
                    var band=Vector3.Lerp(knee,ankle,.22f);
                    Taper(root,knee,.079f,.092f,dusk);
                    Nodule(knee,Vector3.one*.098f,plum);
                    Taper(knee,band,.093f,.083f,copper);
                    Taper(band,ankle,.083f,.06f,dusk);
                    Nodule(ankle,Vector3.one*.063f,ink);
                    Taper(ankle,foot,.061f,0,ink);
                }
                Leg(.06f,new Vector3(.69f,.71f,-.52f),new Vector3(.94f,0,-1.07f));
                Leg(.22f,new Vector3(.86f,.76f,-.17f),new Vector3(1.24f,0,-.45f));
                Leg(.38f,new Vector3(.91f,.74f,.31f),new Vector3(1.29f,0,.4f));
                Leg(.51f,new Vector3(.72f,.66f,.74f),new Vector3(.93f,0,1.15f));

                // Paired stripes follow the curve of the abdomen.
                for(int i=0;i<3;i++)
                {
                    float z=-.27f-.2f*i;
                    var stripe=Quaternion.Euler(0,-29*side,-16*side);
                    Nodule(new Vector3(.126f*side,.914f-.02f*i*i,z),
                        new Vector3(.17f,.033f,.058f),copper,stripe);
                }

                // Two large forward eyes, two higher side eyes and four small ones below.
                Oval(.115f*side,.61f,.694f,.102f,.096f,.069f,ink);
                Oval(.115f*side,.62f,.724f,.067f,.066f,.047f,amber);
                Oval(.106f*side,.639f,.755f,.022f,.021f,.02f,Ivory);
                Oval(.242f*side,.668f,.56f,.049f,.047f,.045f,amber);
                for(int i=0;i<2;i++)
                    Oval((.046f+.09f*i)*side,.51f,.752f-.024f*i,.026f,.024f,.024f,copper);
                Oval(.117f*side,.41f,.723f,.094f,.105f,.088f,ink);
                Taper(new Vector3(.13f*side,.39f,.767f),new Vector3(.061f*side,.257f,.853f),.053f,0,Ivory);
            }
            return Join("Giant spider");
        }

        // Horizontal sections from sole to crown. Offset each centre to carry weight forward.
        void Contour(Color tone,params (float y,float x,float z,float width,float depth)[] rings)
        {
            const int sides=14;
            for(int j=0;j<rings.Length;j++)
            {
                var r=rings[j];
                int start=vertices.Count;
                for(int i=0;i<sides;i++)
                {
                    float angle=2*PI*i/sides;
                    vertices.Add(new Vector3(r.x+r.width*Cos(angle),r.y,r.z+r.depth*Sin(angle)));
                    colours.Add(Color.Lerp(tone*.74f,tone*1.07f,j/(rings.Length-1f)));
                    if(j==0) continue;
                    int a=start+i,b=start+(i+1)%sides;
                    triangles.Add(a-sides); triangles.Add(a); triangles.Add(b);
                    triangles.Add(a-sides); triangles.Add(b); triangles.Add(b-sides);
                }
            }
        }

        internal Mesh TrollTorso()
        {
            void Shape(float x,float y,float z,float w,float h,float d,Color c,float roll=0) =>
                Nodule(new Vector3(x,y,z),new Vector3(w,h,d),c,false,roll);
            var ridge=Dye(0x384837);
            var lip=Dye(0x675046);
            Contour(Hide,(.46f,0,0,.32f,.26f),(.76f,0,0,.38f,.31f),
                (.97f,0,-.02f,.43f,.35f),(1.29f,0,-.04f,.61f,.41f),
                (1.45f,0,-.07f,.54f,.39f),(1.64f,0,-.04f,.29f,.26f),(1.7f,0,0,0,0));
            Contour(Bark,(.43f,0,0,0,0),(.48f,0,0,.46f,.34f),(.71f,0,0,.415f,.33f));
            Shape(0,.71f,0,.435f,.108f,.35f,Tar);
            Block(0,.71f,.352f,.17f,.12f,.035f,Ochre);
            Block(0,.71f,.372f,.105f,.068f,.02f,Iron);

            // The jaw projects beyond the chest, with the brow tucked under the horn roots.
            Contour(Hide,(1.17f,0,.48f,0,0),(1.21f,0,.48f,.205f,.2f),
                (1.32f,0,.43f,.27f,.274f),(1.53f,0,.34f,.335f,.31f),
                (1.73f,0,.265f,.323f,.292f),(1.87f,0,.22f,.231f,.229f),(1.94f,0,.18f,0,0));
            Shape(0,1.35f,.655f,.208f,.041f,.067f,Tar);
            Shape(0,1.307f,.644f,.195f,.049f,.073f,lip);
            Shape(0,1.55f,.633f,.083f,.155f,.083f,Hide);
            Shape(0,1.465f,.706f,.138f,.088f,.1f,lip);
            for(int s=-1;s<=1;s+=2)
            {
                Contour(Hide,(.08f,s*.307f,-.04f,.113f,.1f),(.23f,s*.31f,-.046f,.134f,.144f),
                    (.36f,s*.326f,.075f,.144f,.165f),(.55f,s*.234f,0,.208f,.212f),(.66f,s*.21f,0,.15f,.14f));
                Shape(s*.32f,.365f,.17f,.112f,.118f,.09f,ridge);
                Shape(s*.307f,.101f,.07f,.174f,.112f,.25f,Hide);
                for(int i=0;i<3;i++)
                {
                    float x=s*(.21f+i*.096f),z=.284f-.029f*i;
                    Shape(x,.068f,z,.062f,.066f,.108f,Hide);
                    Shape(x,.064f,z+.086f,.041f,.031f,.05f,lip);
                }
                Shape(s*.22f,1.275f,.28f,.27f,.175f,.122f,Hide,s*12);
                Shape(s*.258f,1.331f,-.298f,.226f,.313f,.143f,Hide,-s*37);
                Shape(s*.204f,1.492f,-.205f,.154f,.32f,.187f,Hide,s*52);
                Shape(s*.39f,1.583f,.23f,.18f,.077f,.073f,Hide,s*29);
                Shape(s*.4f,1.594f,.28f,.116f,.039f,.028f,lip,s*29);
                Shape(s*.213f,1.46f,.524f,.113f,.094f,.109f,Hide,s*32);
                Shape(s*.144f,1.571f,.605f,.086f,.056f,.048f,Mane);
                Shape(s*.144f,1.566f,.644f,.063f,.038f,.032f,Dye(0xff8024));
                Shape(s*.14f,1.566f,.676f,.014f,.027f,.011f,Iron);
                Shape(s*.149f,1.64f,.578f,.167f,.066f,.083f,ridge,s*19);
                Shape(s*.073f,1.443f,.786f,.031f,.019f,.019f,Mane);
                Contour(Ivory,(1.287f,s*.142f,.657f,.022f,.021f),(1.33f,s*.158f,.702f,.058f,.056f),
                    (1.445f,s*.203f,.73f,.033f,.032f),(1.53f,s*.18f,.697f,0,0));
                // Overlapping dark hackles rise towards the neck on both shoulders.
                for(int i=0;i<4;i++)
                {
                    float x=s*(.22f+.116f*i),y=1.56f-.052f*i;
                    Contour(i%2==0 ? ridge : Mane,(y-.39f,x,-.32f,0,0),
                        (y-.12f,x,-.26f,.139f,.21f),(y,x,-.21f,.113f,.16f),
                        (y+.188f,x+s*.096f,-.345f,0,0));
                }
                Contour(Ivory,(1.688f,s*.217f,.165f,.114f,.127f),(1.825f,s*.311f,.154f,.098f,.105f),
                    (1.936f,s*.386f,.132f,.069f,.073f),(2.035f,s*.402f,.149f,.039f,.04f),
                    (2.21f,s*.34f,.273f,0,0));
            }
            // Broken moss crest runs down the spine between the shoulder blades.
            for(int i=0;i<7;i++)
                Shape(.02f*Sin(4*i),1.9f-.052f*i-.009f*i*i,.22f-.164f*i+.009f*i*i,
                    .098f-.009f*i,.083f,.131f,ridge);
            return Join("Moss troll");
        }

        internal Mesh TrollArm(bool club)
        {
            int side=club ? 1 : -1;
            Contour(Hide,(-.84f,0,.16f,.105f,.094f),(-.63f,0,.13f,.123f,.127f),
                (-.46f,.045f*side,.06f,.178f,.177f),(-.344f,.054f*side,-.037f,.14f,.155f),
                (-.19f,.032f*side,0,.175f,.192f),(0,0,0,.222f,.224f),
                (.129f,-.039f*side,0,.18f,.183f),(.202f,-.062f*side,0,0,0));
            Nodule(new Vector3(0,-.61f,.127f),new Vector3(.157f,.097f,.158f),Tar);
            Nodule(new Vector3(0,-.595f,.127f),new Vector3(.161f,.033f,.159f),Ochre);
            Nodule(new Vector3(.047f*side,-.763f,.165f),new Vector3(.125f,.14f,.166f),Hide);
            for(int i=0;i<4;i++)
                Nodule(new Vector3(-.03f*side,-.818f,.05f+.076f*i),new Vector3(.109f,.088f,.047f),Hide,false,-side*24);
            Nodule(new Vector3(-.088f*side,-.715f,.22f),new Vector3(.079f,.072f,.121f),Hide);
            if(club)
            {
                Log(new Vector3(0,-.76f,-.16f),new Vector3(0,-.76f,.89f),.064f,Pine,Heart);
                Log(new Vector3(0,-.76f,.51f),new Vector3(0,-.76f,1.02f),.163f,Bark,Heart);
                for(int i=0;i<6;i++)
                {
                    float a=i*PI/3;
                    var edge=new Vector3(Cos(a),Sin(a),0);
                    var centre=new Vector3(0,-.76f,.76f);
                    Nodule(centre+edge*.18f,new Vector3(.055f,.055f,.116f),Iron,
                        Quaternion.FromToRotation(Vector3.forward,edge),true);
                }
                for(int i=0;i<2;i++)
                    Log(new Vector3(0,-.76f,.555f+.334f*i),new Vector3(0,-.76f,.626f+.334f*i),.179f,Iron,Iron);
            }
            return Join("Troll arm");
        }

        internal Mesh AshSpear(int tier=0)
        {
            Log(Vector3.back*.39f,Vector3.forward*.96f,.011f,Pine,Heart);
            Log(Vector3.forward*.78f,Vector3.forward*.94f,.016f,Tar,Ochre);
            Log(Vector3.forward*.82f,Vector3.forward*.9f,.018f,Red,Red);
            if(tier==2)
            {
                Log(Vector3.forward*.90f,Vector3.forward*.97f,.029f,Ochre,Heart);
                for(int side=-1;side<=1;side+=2)
                    Beam(new(0,0,1.04f),new(.085f*side,0,.95f),.026f,Iron);
            }
            ToolHead(tier==0 ? Heart : Dye(0xcad3db),(.93f,0,0,0),(.95f,0,.017f,.017f),(1.04f,0,.022f+.018f*tier,.012f),(1.21f,0,0,0));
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
