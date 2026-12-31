using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        static Color YardPaint(int palette)=>palette switch { 1=>Dye(0x356475), 2=>Dye(0xba7432), _=>Spruce };

        internal Mesh YardFittings(bool family,int palette,bool banked)
        {
            Color paint=YardPaint(palette);
            if(family) WashLine();
            if(banked) return Join("Banked wash line");
            // Both brackets run back into the stone sill.
            float side=family ? 1 : -1;
            float x=side*1.40f,z=family ? .22f : .45f;
            foreach(float end in new[]{z-.391f,z+.391f})
            {
                Block(x-side*.049f,.103f,end,.248f,.055f,.054f,Bark);
                Post(x,.24f,end,.113f,.282f,.044f,Weather(Pine));
                Block(x+side*.057f,.235f,end,.012f,.114f,.041f,Iron);
                foreach(float y in new[]{.202f,.268f})
                    Log(new(x+side*.06f,y,end),new(x+side*.071f,y,end),.012f,Ash,Gold);
            }
            Block(x,.15f,z,.155f,.041f,.83f,Heart);
            Board(new(x,.374f,z),new(.187f,.032f,.898f),Weather(Bark),Quaternion.Euler(0,0,-8*side));
            Block(x+side*.087f,.355f,z,.013f,.04f,.904f,paint);
            for(int row=0;row<2;row++)
                for(int i=0;i<8-row;i++)
                {
                    float y=.214f+row*.079f,v=z+(i-3.5f+.5f*row)*.091f;
                    var tip=new Vector3(x+side*(.064f+.017f*Roll()),y,v);
                    Log(new(x-side*.071f,y,v),tip,.045f,Weather(Bark),Weather(Heart),.96f);
                    // Exposed sapwood, darker central ring and a drying check.
                    var heart=tip+new Vector3(side*.003f,.005f,-.004f);
                    Log(heart-Vector3.right*(side*.004f),heart,.026f,Ochre,Weather(Pine));
                    Beam(heart,tip+new Vector3(side*.004f,-.03f,Roll()*.04f-.02f),.005f,Bark);
                }
            if(family)
            {
                // A short paling tied into the opposite sill below the flower box.
                foreach(float y in new[]{.147f,.31f})
                    Block(-1.407f,y,.14f,.041f,.057f,.921f,Bark);
                foreach(float end in new[]{-.29f,.57f})
                {
                    Block(-1.342f,.152f,end,.224f,.066f,.071f,Heart);
                    Post(-1.447f,.237f,end,.08f,.361f,.074f,Weather(Pine));
                    Block(-1.447f,.42f,end,.092f,.029f,.085f,paint);
                }
                for(int i=0;i<7;i++)
                {
                    float v=-.187f+i*.108f,h=.326f+.032f*Roll();
                    Post(-1.45f,.061f+h/2,v,.047f,h,.081f,Weather(i%3==0 ? paint : Heart));
                    foreach(float y in new[]{.147f,.31f})
                        Block(-1.475f,y,v,.012f,.017f,.017f,Iron);
                }
            }
            return Join("Sill fittings");
        }

        static Vector3 Clothesline(float u)=>new(-1.433f,1.123f-.052f*Sin(PI*u),.581f+u*.635f);

        void WashLine()
        {
            foreach(float end in new[]{0f,1f})
            {
                var point=Clothesline(end);
                Log(point+Vector3.right*.19f,point-Vector3.right*.032f,.022f,Bark,Heart);
                Log(point-Vector3.up*.034f,point+Vector3.up*.034f,.015f,Iron,Gold);
            }
            for(int i=0;i<16;i++) Beam(Clothesline(i/16f),Clothesline((i+1)/16f),.011f,Heart);
        }

        internal Mesh Washing(int palette,bool shared,int layout)
        {
            Color paint=YardPaint(palette);
            void Towel(float start,float width,float drop,Color cloth,Color stripe)
            {
                Vector3 Fold(int i,int j)
                {
                    float u=i/12f,v=j/10f;
                    return Clothesline(start+width*u)+new Vector3(.021f*Sin(5*PI*u+v)*v-.013f*v,
                        -drop*v+.018f*v*Sin(PI*3*u),.014f*v*v);
                }
                for(int i=0;i<12;i++)
                    for(int j=0;j<10;j++)
                    {
                        var a=Fold(i,j); var b=Fold(i+1,j); var c=Fold(i+1,j+1); var d=Fold(i,j+1);
                        var dye=Weather(j is 7 or 9 ? stripe : cloth);
                        Facet(a,b,c,d,dye);
                        Facet(d,c,b,a,dye);
                        if(j==9) Beam(c,d,.009f,stripe);
                    }
                foreach(float u in new[]{start+.035f,start+width-.035f})
                {
                    var p=Clothesline(u);
                    foreach(float edge in new[]{-.011f,.011f})
                        Board(p+Vector3.right*edge,new(.015f,.088f,.024f),Heart,Quaternion.Euler(0,0,-edge*530));
                    Block(p.x,p.y+.006f,p.z,.042f,.012f,.027f,Iron);
                }
            }
            if(layout==0)
            {
                Towel(.065f,.453f,.458f,Trim,paint);
                if(shared) Towel(.576f,.359f,.337f,paint,Trim);
            }
            else if(layout==1)
            {
                Towel(.418f,.494f,.402f,paint,Trim);
                if(shared) Towel(.068f,.274f,.26f,Trim,paint);
            }
            else
            {
                Towel(.092f,.348f,.308f,paint,Trim);
                if(shared) Towel(.545f,.351f,.446f,Trim,paint);
            }
            return Join("Pegged towels");
        }

        internal Mesh ChipTray()
        {
            // Fixed under the infeed guide, away from the ratchet and roller tops.
            Block(-.424f,.292f,-.299f,.608f,.038f,.239f,Bark);
            foreach(float x in new[]{-.704f,-.144f})
            {
                Block(x,.352f,-.299f,.039f,.12f,.238f,Heart);
                Log(new(x,.367f,-.42f),new(x,.367f,-.441f),.014f,Iron,Gold);
            }
            // The straps pass through the gaps between consecutive rollers.
            foreach(float x in new[]{-.6065f,-.2285f})
            {
                Block(x,.398f,-.197f,.033f,.249f,.028f,Iron);
                Block(x,.519f,-.174f,.033f,.04f,.072f,Iron);
            }
            Block(-.424f,.34f,-.418f,.608f,.064f,.028f,Pine);
            for(int i=0;i<48;i++)
                Board(new(-.643f+.435f*Roll(),.335f+.048f*Roll(),-.362f+.113f*Roll()),
                    new(.079f,.024f,.043f),Weather(i%4==0 ? Bark : Heart),
                    Quaternion.Euler(Roll()*42,Roll()*180,Roll()*60));
            return Join("Caught cuttings");
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly Dictionary<(Kind,int,bool),Mesh> homeYards=new();
        readonly Dictionary<(int,bool,int),Mesh> washing=new();
        bool dryDay;

        // The fitted structure supplies both the hillside offset and the window lighting.
        void DressYard(Transform frame,Site site,(int colour,bool shared) style)
        {
            bool family=site.Kind==Kind.FamilyCottage;
            if(!family && site.Kind!=Kind.Cottage) return;
            bool banked=false;
            for(int i=0;i<=12 && !banked;i++)
                for(int side=-1;side<=1;side+=2)
                {
                    if(!family && side>0) continue;
                    var point=frame.TransformPoint(side*1.45f,.13f,i*.1f-.3f);
                    banked|=Height(point.x,-point.z)>point.y;
                }
            if(banked && !family) return;
            var key=(site.Kind,style.colour,banked);
            if(!homeYards.TryGetValue(key,out var yard))
            {
                yard=Keep(new BuildingModel().YardFittings(family,style.colour-1,banked));
                homeYards.Add(key,yard);
            }
            Draw("Yard",yard,solidSurface,frame).SetPropertyBlock(props);
            if(!family) return;

            // Changing the weather hides the cloth without rebuilding the home.
            int layout=((site.X-site.Z)%3+3)%3;
            var line=(style.colour,style.shared,layout);
            if(!washing.TryGetValue(line,out var cloth))
            {
                cloth=Keep(new BuildingModel().Washing(style.colour-1,style.shared,layout));
                washing.Add(line,cloth);
            }
            var towels=Draw("Washing",cloth,solidSurface,frame);
            towels.SetPropertyBlock(props);
            towels.gameObject.SetActive(dryDay);
        }
    }
}
