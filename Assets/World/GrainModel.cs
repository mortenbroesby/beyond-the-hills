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

        internal static Mesh Crop(int stage)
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
                m.Stem(4,(root,.014f,stalk*.57f),(middle,.012f,stalk),(top,young ? .001f : .009f,ripe ? Honey : Lime));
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

        internal static Mesh GardenPlant(Hills.Crop crop,int stage)
        {
            var m=new GrainModel();
            bool roots=crop is Hills.Crop.Turnip or Hills.Crop.Potato;
            bool flax=crop==Hills.Crop.Flax;
            Color tip=crop switch {
                Hills.Crop.Turnip=>new Color32(210,90,144,255),
                Hills.Crop.Potato=>new Color32(232,165,73,255),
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

        internal static Mesh Sheaf()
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
            for(int i=-1;i<=1;i++)
            {
                var at=up*(i*.025f);
                m.Stem(12,(at-up*.014f,.081f,cord),(at,.092f,cord*1.4f),(at+up*.014f,.081f,cord));
            }
            for(int i=0;i<m.points.Count;i++)
            {
                var p=m.points[i];
                m.points[i]=new Vector3(p.y,-p.x,p.z);
            }
            return m.Finish("Bound sheaf");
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
