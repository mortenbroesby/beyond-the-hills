using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    // Author all stalks upright, then lay the bound harvest across the hands.
    internal sealed class GrainModel
    {
        readonly List<Vector3> points=new List<Vector3>();
        readonly List<Color> colours=new List<Color>();
        readonly List<int> triangles=new List<int>();
        static readonly Color Straw=new Color32(237,164,50,255), Honey=new Color32(255,199,62,255),
            Silk=new Color32(255,241,147,255), Leaf=new Color32(120,176,49,255), Lime=new Color32(207,227,71,255);
        static Vector3 Radial(float a) => new Vector3(Sin(a),0,Cos(a));

        void Stem(int sides,params (Vector3 centre,float radius,Color colour)[] rings)
        {
            for(int j=0;j<rings.Length;j++)
            {
                var ring=rings[j];
                int start=points.Count;
                for(int i=0;i<sides;i++)
                {
                    points.Add(ring.centre+ring.radius*Radial(i*2*PI/sides));
                    colours.Add(ring.colour);
                    if(j==0) continue;
                    int a=start+i,b=start+(i+1)%sides;
                    triangles.Add(a-sides); triangles.Add(b-sides); triangles.Add(a);
                    triangles.Add(a); triangles.Add(b-sides); triangles.Add(b);
                }
            }
        }

        void Ear(Vector3 basePoint,Vector3 tip,Color gold)
        {
            var d=tip-basePoint;
            Stem(5,(basePoint,.009f,Straw), (basePoint+.22f*d,.034f,gold),
                (basePoint+.4f*d,.023f,Straw), (basePoint+.54f*d,.033f,gold),
                (basePoint+.8f*d,.021f,Silk), (tip,.001f,Silk));
        }

        internal static Mesh Crop(int stage,bool raised=false)
        {
            var m=new GrainModel();
            var up=Vector3.up;
            bool young=stage==0, ripe=stage==2;
            // Repeat the same small clumps at each stage so the roots stay put.
            for(int i=0;i<13;i++)
            {
                var outward=Radial(i*2.4f);
                var root=outward*(.157f*Sqrt(i/12f));
                float height=(young ? .19f : .45f)*(.91f+.1f*Sin(i*13.7f));
                var top=root+up*height+outward*.026f;
                var middle=Vector3.Lerp(root,top,.54f);
                Color stalk=ripe ? Straw : Leaf;
                // Outer stalks in a clump reach down the shoulder of a raised bed.
                var basePoint=raised ? root-up*.24f : root;
                m.Stem(4,(basePoint,.014f,stalk*.57f),(middle,.012f,stalk),(top,young ? .001f : .009f,ripe ? Honey : Lime));
                for(int side=-1;side<=1;side+=2)
                {
                    var start=Vector3.Lerp(root,top,young ? .13f : .38f+side*.14f);
                    var reach=Radial(i*2.4f+side*1.6f)*.092f;
                    var bend=start+reach*.46f+up*.097f;
                    m.Stem(3,(start,.008f,stalk*.7f),(bend,.023f,stalk),
                        (start+reach+up*(young ? .132f : .112f),.001f,ripe ? Silk : Lime));
                }
                if(ripe) m.Ear(top,top+up*.144f+outward*.036f,i%3==0 ? Silk : Honey);
            }
            return m.Finish(young ? "Wheat shoots" : ripe ? "Golden wheat" : "Wheat stems");
        }

        // A folded blade with a raised midrib, visible from all four bearings.
        void Blade(Vector3 start,Vector3 tip,float width,Color green)
        {
            var side=Vector3.Cross(tip-start,Vector3.up).normalized*width;
            var mid=Vector3.Lerp(start,tip,.56f);
            int k=points.Count;
            points.Add(start); points.Add(mid-side); points.Add(mid+Vector3.up*width*.58f);
            points.Add(mid+side); points.Add(tip);
            colours.Add(green*.55f); colours.Add(green*.8f); colours.Add(green*1.17f);
            colours.Add(green); colours.Add(green*1.09f);
            foreach(int n in new[]{0,2,1,1,2,4,0,3,2,2,3,4}) triangles.Add(k+n);
        }

        static Mesh RootPlant(bool carrot,int stage)
        {
            var m=new GrainModel();
            var up=Vector3.up;
            Color green=carrot ? new Color32(146,191,55,255) : new Color32(69,142,69,255);
            Color orange=new Color32(252,115,24,255);
            float scale=stage==0 ? .42f : stage==1 ? .84f : 1;
            for(int i=0;i<3;i++)
            {
                var root=Radial(i*2*PI/3)*.084f;
                if(stage==2 && carrot)
                    m.Stem(8,(root,.055f,orange*.68f),(root+up*.07f,.067f,orange),
                        (root+up*.096f,.041f,orange*1.22f),(root+up*.098f,.003f,Leaf));
                var top=root+up*((carrot ? .22f : .26f)*scale);
                m.Stem(4,(root,.014f,green*.6f),(top,.008f,green));
                for(int j=0;j<5;j++)
                {
                    var dir=Radial(i*2.9f+j*2.4f);
                    var start=Vector3.Lerp(root,top,.46f+j*.106f);
                    var end=start+(dir*(carrot ? .092f : .137f)+up*(carrot ? .115f : .045f))*scale;
                    m.Blade(start,end,(carrot ? .022f : .058f)*scale,j%2==0 ? green : green*.82f);
                    if(carrot && stage>0)
                        m.Blade(Vector3.Lerp(start,end,.38f),end-dir*.065f+up*.026f,.017f,green);
                }
                if(!carrot && stage==2)
                {
                    Color white=new Color32(255,243,216,255);
                    for(int j=0;j<5;j++)
                        m.Blade(top,top+Radial(j*2*PI/5)*.053f+up*.022f,.022f,white);
                    m.Stem(5,(top,.018f,Honey),(top+up*.028f,.012f,Silk));
                }
            }
            return m.Finish((carrot ? "Carrot " : "Potato ")+stage);
        }

        internal static Mesh GardenPlant(Hills.Crop crop,int stage)
        {
            var m=new GrainModel();
            if(crop is Hills.Crop.Carrot or Hills.Crop.Potato)
                return RootPlant(crop==Hills.Crop.Carrot,stage);
            bool roots=crop==Hills.Crop.Turnip;
            bool flax=crop==Hills.Crop.Flax;
            Color tip=crop switch {
                Hills.Crop.Turnip=>new Color32(210,90,144,255),
                Hills.Crop.Flax=>new Color32(98,174,255,255),
                _=>new Color32(201,128,245,255)
            };
            var up=Vector3.up;
            for(int i=0;i<7;i++)
            {
                var outwards=Radial(i*2.4f);
                var basePoint=outwards*(.12f*Sqrt(i/6f));
                float h=(roots ? .17f : flax ? .47f : .32f)*(stage==0 ? .45f : 1);
                var top=basePoint+up*h+outwards*.042f;
                m.Stem(4,(basePoint,.015f,Leaf*.55f),(top,.01f,Leaf));
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var mid=Vector3.Lerp(basePoint,top,.48f);
                    var end=mid+Radial(i*2.4f+sign*1.25f)*.096f+up*.078f;
                    m.Stem(4,(mid,.009f,Leaf*.65f),((mid+end)/2,roots ? .049f : .027f,Leaf),(end,.002f,Lime));
                }
                if(stage!=2) continue;
                if(roots)
                    m.Stem(7,(basePoint,.043f,Silk),(basePoint+up*.06f,.068f,tip),(basePoint+up*.099f,.024f,tip));
                else
                    m.Stem(6,(top,.016f,tip),(top+up*.036f,.052f,tip),(top+up*(flax ? .049f : .105f),.01f,Silk));
            }
            return m.Finish(crop+" "+stage);
        }

        internal static Mesh Sack()
        {
            var m=new GrainModel();
            Color linen=new Color32(255,244,204,255), flax=new Color32(188,151,108,255);
            Color stripe=new Color32(44,100,136,255);
            var y=Vector3.up;
            m.Stem(12,(-y*.137f,.001f,flax),(-y*.135f,.14f,flax),(-y*.09f,.179f,linen),
                (-y*.045f,.18f,linen),(-y*.043f,.181f,stripe),(-y*.01f,.181f,stripe),
                (-y*.008f,.18f,linen),(y*.09f,.167f,linen),(y*.166f,.054f,flax),
                (y*.17f,.061f,stripe),(y*.20f,.061f,stripe),(y*.205f,.045f,linen),
                (y*.262f,.093f,linen),(y*.26f,.001f,flax));
            return m.Finish("Blue striped flour sack");
        }

        internal static Mesh WorkingBatch(bool grain)
        {
            var m=new GrainModel();
            Color flour=new Color32(255,235,188,255),shade=new Color32(207,163,105,255);
            var y=Vector3.up;
            m.Stem(32,(Vector3.zero,.004f,shade),(y*.002f,.141f,shade),
                (y*.016f,.153f,flour),(y*.045f,.118f,flour),(y*.061f,.063f,flour),(y*.064f,.001f,Silk));
            if(grain)
                for(int i=1;i<=53;i++)
                {
                    float r=Sqrt(i/53f);
                    var p=Radial(i*2.4f)*(.135f*r)+y*(.062f-.039f*r*r);
                    m.Stem(8,(p,.011f,Straw),(p+y*.009f,.013f,Honey),(p+y*.018f,.002f,Silk));
                }
            else
                for(int i=0;i<m.points.Count;i++)
                    m.points[i]=Vector3.Scale(m.points[i],new Vector3(1.34f,1,1));
            return m.Finish(grain ? "Meal" : "Kneaded dough");
        }

        internal static Mesh Loaf()
        {
            var m=new GrainModel();
            var y=Vector3.up;
            Color crust=new Color32(205,91,28,255), baseColour=new Color32(112,46,16,255);
            m.Stem(16,(-y*.102f,.001f,baseColour),(-y*.10f,.13f,baseColour),
                (-y*.046f,.16f,crust),(y*.026f,.154f,crust),(y*.10f,.103f,Honey),(y*.124f,.001f,Straw));
            for(int i=0;i<m.points.Count;i++) m.points[i]=Vector3.Scale(m.points[i],new Vector3(1.63f,1,1));
            for(int j=-1;j<=1;j++)
            {
                // Curve a pale split over the crown of the loaf.
                int start=m.points.Count;
                m.Stem(6,(-y*.097f,.004f,Silk),(-y*.045f,.017f,Silk),
                    (Vector3.zero,.021f,Silk),(y*.045f,.017f,Silk),(y*.097f,.004f,Silk));
                for(int k=start;k<m.points.Count;k++)
                {
                    var p=m.points[k];
                    float x=.104f*j+p.y*.33f;
                    // Rotate each ring onto the crust without reversing its normals.
                    m.points[k]=new Vector3(x+p.x,.118f-.82f*x*x-3.2f*p.y*p.y-p.z,p.y);
                }
            }
            return m.Finish("Scored rye loaf");
        }

        internal static Mesh Sheaf(bool bound=true)
        {
            var m=new GrainModel();
            var up=Vector3.up;
            for(int i=0;i<18;i++)
            {
                var offset=Radial(i*2.4f)*Sqrt(i/17f);
                var cut=offset*.094f-up*(.324f+.016f*Sin(7*i));
                var head=offset*.103f+up*(.207f+.018f*Cos(13*i));
                Color tint=i%3==0 ? Honey : Straw;
                m.Stem(5,(cut,.001f,Silk),(cut+up*.006f,.022f,tint),
                    (offset*.061f,.019f,tint*.83f),(head,.021f,tint));
                m.Ear(head,head+up*.117f+offset*.025f,tint);
            }
            Color cord=new Color32(126,58,27,255);
            for(int i=-1;bound && i<=1;i++)
            {
                var at=up*(i*.025f);
                m.Stem(12,(at-up*.014f,.081f,cord),(at,.092f,cord*1.4f),(at+up*.014f,.081f,cord));
            }
            for(int i=0;i<m.points.Count;i++)
            {
                var p=m.points[i];
                m.points[i]=new Vector3(p.y,-p.x,p.z);
            }
            return m.Finish(bound ? "Bound sheaf" : "Cut stalks");
        }

        Mesh Finish(string name)
        {
            var mesh=new Mesh {name=name};
            mesh.SetVertices(points);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles,0);
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}
