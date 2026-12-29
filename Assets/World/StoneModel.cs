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
