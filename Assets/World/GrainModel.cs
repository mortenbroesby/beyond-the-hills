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

        internal static Mesh Crop(int stage,bool raised=false,bool barley=false)
        {
            var m=new GrainModel();
            var up=Vector3.up;
            bool young=stage==0,ripe=stage==2;
            Color green=barley ? new Color32(115,167,42,255) : new Color32(92,151,35,255);
            Color ear=barley ? new Color32(219,192,109,255) : Honey;
            // Keep each crown rooted in the same place from emergence to the sickle.
            for(int i=0;i<13;i++)
            {
                var outward=Radial(i*2.4f);
                var root=outward*(.157f*Sqrt(i/12f));
                float h=(young ? .165f : ripe ? .508f : .394f)*(.93f+.13f*Sin(i*13.7f));
                var lean=outward*.026f+Vector3.right*(.022f*Sin(i*3.84f));
                var top=root+up*h+lean;
                var mid=root+up*(h*.54f)+lean*.28f;
                Color stalk=ripe ? Color.Lerp(Straw,ear,(i%5)*.16f) : green;
                var foot=raised ? root-up*.18f : root;
                m.Stem(4,(foot,.013f,stalk*.51f),(mid,.011f,stalk),(top,young ? .001f : .008f,ripe ? ear : Lime));
                for(int side=-1;side<=1;side+=2)
                {
                    var start=Vector3.Lerp(root,top,young ? .12f : .37f+side*.135f);
                    var reach=Radial(i*2.4f+side*1.6f)*(young ? .093f : .123f);
                    m.Stem(3,(start,.008f,stalk*.65f),(start+reach*.28f+up*.095f,.023f,stalk),
                        (start+reach*.63f+up*.139f,.017f,ripe ? ear : green*1.23f),
                        (start+reach+up*(young ? .167f : .105f),.001f,ripe ? Silk : Lime));
                }
                if(young) continue;
                var tip=top+up*(barley ? .105f : .159f)+outward*(barley ? .085f : .043f);
                if(!ripe)
                {
                    m.Stem(4,(top,.01f,green),(Vector3.Lerp(top,tip,.45f),.028f,green*1.18f),(tip,.001f,Lime));
                    if(barley)
                        m.Stem(3,(top,.011f,green),(tip+up*.092f+outward*.041f,.001f,Lime));
                    continue;
                }
                m.Ear(top,tip,i%5==0 ? Silk : ear);
                if(barley)
                    for(int j=-1;j<=1;j++)
                        m.Stem(3,(Vector3.Lerp(top,tip,.58f),.006f,ear),
                            (tip+up*.081f+outward*.061f+Radial(i+j)*.045f,.001f,Silk));
            }
            return m.Planted((barley ? "Barley " : "Wheat ")+stage);
        }

        internal static Mesh Stubble()
        {
            var m=new GrainModel();
            for(int i=0;i<21;i++)
            {
                var root=Radial(i*2.4f)*(.16f*Sqrt(i/20f));
                var tip=root+Vector3.up*(.05f+.031f*Sin(i*5.7f))+Radial(i)*.019f;
                m.Stem(4,(root-Vector3.up*.103f,.012f,Straw*.53f),
                    (tip,.011f,Honey),(tip+Vector3.up*.004f,.001f,Silk));
            }
            return m.Finish("Cut grain");
        }

        // A curved leaf with folded sides and a light midrib. Give it a back for the rotating camera.
        void Blade(Vector3 start,Vector3 tip,float width,Color green)
        {
            var side=Vector3.Cross(tip-start,Vector3.up).normalized*width;
            for(int i=0;i<=4;i++)
            {
                float t=i*.25f,arch=Sin(t*PI);
                var centre=Vector3.Lerp(start,tip,t)+Vector3.up*(arch*width*.85f);
                var edge=side*(.025f+arch*(.77f+.4f*t));
                int n=points.Count;
                points.Add(centre-edge);
                points.Add(centre+Vector3.up*(width*arch*.32f));
                points.Add(centre+edge);
                var tone=green*(.75f+t*.47f);
                colours.Add(tone); colours.Add(tone*1.25f); colours.Add(tone*.92f);
                if(i==0) continue;
                for(int j=n;j<n+2;j++)
                {
                    triangles.Add(j-3); triangles.Add(j); triangles.Add(j+1);
                    triangles.Add(j-3); triangles.Add(j+1); triangles.Add(j-2);
                }
            }
        }

        static Mesh RootPlant(Hills.Crop crop,int stage)
        {
            var m=new GrainModel();
            var up=Vector3.up;
            bool carrot=crop==Hills.Crop.Carrot, turnip=crop==Hills.Crop.Turnip;
            Color green=carrot ? new Color32(151,192,51,255) : turnip ? new Color32(128,184,55,255) : new Color32(93,158,56,255);
            Color ivory=new Color32(253,230,179,255),orange=new Color32(255,113,18,255),purple=new Color32(180,61,123,255);
            float scale=stage==0 ? .43f : stage==1 ? .81f : 1;
            var root=Vector3.zero;
            if(stage==2 && (turnip || carrot))
            {
                float r=carrot ? .072f : .133f;
                Color top=carrot ? orange : purple;
                m.Stem(12,(-up*.06f,.018f,carrot ? orange : ivory),(up*.014f,r*.84f,carrot ? orange*.84f : ivory),
                    (up*.063f,r,carrot ? orange : ivory),(up*.097f,r*.98f,top),
                    (up*.135f,r*.74f,top*1.16f),(up*.15f,r*.29f,top),(up*.151f,.001f,green));
                root=up*.137f;
            }
            int leaves=stage==0 ? 4 : carrot ? 8 : 9;
            for(int i=0;i<leaves;i++)
            {
                var outwards=Radial(i*2.4f);
                float rise=.073f+.138f*i/leaves+.035f*Sin(4*i);
                var stem=root+(outwards*.044f+up*rise)*scale;
                var tip=stem+(outwards*(.192f-.056f*i/leaves)+up*(carrot ? .14f : .08f))*scale;
                var tone=green*(.86f+.06f*(i%5));
                m.Stem(4,(root-up*.032f,.012f,green*.5f),(stem,.008f,tone));
                m.Blade(stem,tip,(carrot ? .032f : .087f)*scale,tone);
                if(carrot && stage>0)
                {
                    var side=Vector3.Cross(outwards,up);
                    for(int j=0;j<2;j++)
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var at=Vector3.Lerp(stem,tip,.21f+j*.32f);
                        m.Blade(at,at+(side*sign*(.087f-.012f*j)+up*.063f+outwards*.044f)*scale,.027f,tone);
                    }
                }
                if(!carrot && !turnip && stage==2 && i%3==2)
                {
                    var centre=stem+up*.086f;
                    m.Stem(4,(stem,.007f,green),(centre,.005f,green));
                    for(int j=0;j<5;j++)
                        m.Blade(centre,centre+Radial(j*2*PI/5)*.05f+up*.012f,.026f,Color.white);
                    m.Stem(6,(centre,.019f,Honey),(centre+up*.031f,.012f,Silk));
                }
            }
            return m.Planted(crop+" "+stage);
        }

        internal static Mesh GardenPlant(Hills.Crop crop,int stage)
        {
            var m=new GrainModel();
            if(crop is Hills.Crop.Carrot or Hills.Crop.Potato or Hills.Crop.Turnip)
                return RootPlant(crop,stage);
            bool flax=crop==Hills.Crop.Flax;
            Color tip=crop switch {
                Hills.Crop.Flax=>new Color32(98,174,255,255),
                _=>new Color32(201,128,245,255)
            };
            var up=Vector3.up;
            for(int i=0;i<7;i++)
            {
                var outwards=Radial(i*2.4f);
                var basePoint=outwards*(.12f*Sqrt(i/6f));
                float h=(flax ? .47f : .32f)*(stage==0 ? .45f : 1);
                var top=basePoint+up*h+outwards*.042f;
                m.Stem(4,(basePoint,.015f,Leaf*.55f),(top,.01f,Leaf));
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var mid=Vector3.Lerp(basePoint,top,.48f);
                    var end=mid+Radial(i*2.4f+sign*1.25f)*.096f+up*.078f;
                    m.Stem(4,(mid,.009f,Leaf*.65f),((mid+end)/2,.027f,Leaf),(end,.002f,Lime));
                }
                if(stage!=2) continue;
                m.Stem(6,(top,.016f,tip),(top+up*.036f,.052f,tip),(top+up*(flax ? .049f : .105f),.01f,Silk));
            }
            return m.Planted(crop+" "+stage);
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

        Mesh Planted(string name)
        {
            var mesh=Finish(name);
            var bounds=mesh.bounds;
            bounds.Expand(new Vector3(.26f,.04f,.13f));
            mesh.bounds=bounds;
            return mesh;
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
