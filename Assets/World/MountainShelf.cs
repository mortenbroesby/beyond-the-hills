using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static readonly Color Gneiss=Dye(0x85858b), LedgeGrass=Dye(0x879a3b);

        void Facet(Vector3 a,Vector3 b,Vector3 c,Color tint)
        {
            int n=vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            colours.Add(tint); colours.Add(tint); colours.Add(tint);
            triangles.Add(n); triangles.Add(n+1); triangles.Add(n+2);
        }

        // Stems bend over the edge rather than sticking straight up like fence posts.
        void Tuft(Vector3 basePoint,float size,bool heather)
        {
            for(int i=0;i<8;i++)
            {
                float a=i*2.39f, h=size*(.46f+.66f*Roll());
                var across=new Vector3(Cos(a),0,Sin(a))*size;
                var w=new Vector3(-across.z,0,across.x)*.084f;
                var p=basePoint+across*.13f-Vector3.up*.034f;
                var tip=basePoint+across*(.18f+.36f*Roll())+Vector3.up*h;
                Facet(p-w,tip,p+w,Weather(Dye(0x9ca645)));
                if(!heather || i%2==0) continue;
                var low=Vector3.Lerp(p,tip,.65f);
                var petal=Weather(i==1 ? Trim : Dye(0xc48bad));
                Facet(low-w,tip+Vector3.up*size*.14f,low+w,petal);
                Facet(low+across*.14f,tip,low-across*.14f,petal);
            }
        }

        // Reuse a fractured slab at different rotations and pitches. Long, flat
        // bedding planes catch the sun above the joint beneath the next layer.
        void Slab(Vector3 centre,float width,float depth,float height,float yaw,bool moss)
        {
            var turn=Quaternion.Euler(0,yaw,0);
            Vector3 Rim(int i,float scale,float y)
            {
                float a=PI*(i%9)/4.5f;
                float r=scale*(.92f+.13f*Sin(3*a+.7f));
                var p=turn*new Vector3(width*r*Cos(a),0,depth*r*Sin(a));
                return centre+p+new Vector3(y*.24f,y+p.x*.18f+height*.09f*Sin(5*a),0);
            }
            var stone=Weather(Gneiss);
            for(int i=0;i<9;i++)
            {
                var a=Rim(i,1,-height);
                var b=Rim(i+1,1,-height);
                var c=Rim(i,.94f,-.21f*height);
                var d=Rim(i+1,.94f,-.21f*height);
                var e=Rim(i,.71f,0);
                var f=Rim(i+1,.71f,0);
                var side=stone*(.76f+Roll()*.19f);
                Facet(a,c,b,side); Facet(b,c,d,side);
                Facet(c,e,d,stone); Facet(d,e,f,stone);
                Facet(centre,f,e,moss ? LedgeGrass : stone);
            }
        }

        // Unit-height rock skirt. The crest lies just under the grassy
        // shoulder so a filled step never gains a second walking surface.
        internal Mesh ShelfStone(int variant)
        {
            float shift=(variant-1.5f)*.048f;
            Slab(new Vector3(shift,-.13f,.073f),.61f,.195f,.41f,variant*6-8,false);
            Slab(new Vector3(-shift,.17f,.033f),.56f,.214f,.37f,9-variant*5,false);
            Slab(new Vector3(shift,.43f,-.044f),.59f,.184f,.32f,variant*5-9,true);
            if(variant!=2) Tuft(new Vector3(shift*3,.448f,.041f),.14f,variant==0);
            return Join("Weathered shelf");
        }

        // Follow a sequence of surveyed cross-sections. All faces, including
        // the rear, share the same crest. The dark joints lean uphill and
        // continue through the lower ledge without gaps between modules.
        void Scarp(bool turf,params (float x,float toe,float back,float top,float floor)[] spine)
        {
            var prior=new Vector3[14];
            var next=new Vector3[prior.Length];
            float phase=Roll()*9;
            int column=0;
            for(int part=1;part<spine.Length;part++)
            {
                var a=spine[part-1];
                var b=spine[part];
                int steps=Max(2,CeilToInt((b.x-a.x)*4.4f));
                for(int k=part==1 ? 0 : 1;k<=steps;k++,column++)
                {
                    float t=k/(float)steps;
                    float x=Lerp(a.x,b.x,t);
                    float top=Lerp(a.top,b.top,t);
                    float floor=Lerp(a.floor,b.floor,t);
                    float toe=Lerp(a.toe,b.toe,t);
                    float back=Lerp(a.back,b.back,t);
                    float mask=Min(1,Min(x-spine[0].x,spine[spine.Length-1].x-x)*2);
                    float joint=column%5==1 || column%7==3 ? 1 : 0;
                    float rake=Sin(x*3+phase);
                    float rib=(.18f*joint+.09f*rake+.06f*Roll())*mask;
                    float bedding=.46f+.076f*Sin(x*1.52f+phase);
                    top+=mask*(.061f*rake-.051f*joint+.029f*Roll());
                    float drift=Min(.32f,.11f*(top-floor))*mask;
                    Vector3 Slice(float at,float inset,float fracture=1)
                    {
                        float z=Lerp(toe,back,inset)+rib*fracture;
                        return new Vector3(x+(at-.5f)*drift,Lerp(floor,top,at),z);
                    }
                    // Deep skirt, talus, fresh split, recess, weathered shoulder
                    // and a second seam below the grass.
                    next[0]=Slice(-.26f,0);
                    next[1]=Slice(.06f,.004f);
                    next[2]=Slice(.32f,.081f);
                    next[3]=Slice(bedding-.031f,.118f);
                    next[4]=Slice(bedding,.178f);
                    next[5]=Slice(bedding+.043f,.131f);
                    next[6]=Slice(.75f+.046f*rake,.159f);
                    next[7]=Slice(.926f,.183f,.72f);
                    next[8]=Slice(.97f,.226f,.31f);
                    next[9]=Slice(1,.49f,0);
                    next[10]=Slice(.99f,.717f,0);
                    next[11]=Slice(.91f,.86f,-.46f);
                    next[12]=Slice(.52f,.937f,-.93f);
                    next[13]=Slice(-.28f,1,-.38f);
                    if(column>0)
                    {
                        var stone=Color.Lerp(Gneiss,Dye(0xa49a86),.25f+.17f*rake);
                        for(int j=0;j<next.Length-1;j++)
                        {
                            float light=j switch { 0=>.66f,1=>.81f,3=>1.14f,4=>.62f,5=>.9f,7=>1.08f,12=>.78f,_=>1 };
                            var coat=turf && (j<=2 || j>=6 || mask<.72f);
                            var dye=(coat ? LedgeGrass : stone)*light*(.98f+.075f*Roll()-.16f*joint);
                            Facet(prior[j],prior[j+1],next[j],dye);
                            Facet(next[j],prior[j+1],next[j+1],dye);
                        }
                    }
                    if(column==0 || part==spine.Length-1 && k==steps)
                    {
                        var middle=Slice(.42f,.5f,0);
                        for(int j=0;j<next.Length-1;j++)
                        {
                            if(column==0) Facet(middle,next[j],next[j+1],LedgeGrass);
                            else Facet(middle,next[j+1],next[j],LedgeGrass);
                        }
                    }
                    if(turf)
                    {
                        var p=Vector3.Lerp(next[8],next[9],Roll());
                        if(Roll()<.73f) Tuft(p,.12f+.21f*Roll(),column%3==0);
                        if(joint==0 && Roll()<.59f)
                        {
                            var q=Vector3.Lerp(next[9],next[10],Roll());
                            Tuft(q,.12f+.16f*Roll(),false);
                        }
                    }
                    if(column%5==0)
                    {
                        var toeStone=next[1]+Vector3.up*(.04f+.21f*Roll());
                        float radius=.28f+.24f*Roll();
                        Slab(toeStone,radius,.58f*radius,.9f,24+Roll()*35,column%4==0);
                        if(column%4==0) Tuft(toeStone,.19f,true);
                    }
                    if(column%9==0 && mask>.8f)
                    {
                        var shelf=next[3]+Vector3.up*.063f;
                        Slab(shelf,.39f,.27f,.32f,-19+24*Roll(),column%3==0);
                        if(column%3==0) Tuft(shelf,.22f,false);
                    }
                    var temp=prior;
                    prior=next;
                    next=temp;
                }
            }
        }
    }
}
