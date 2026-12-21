using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        int cloakStart,cloakEnd;

        void TravellingGear(Color hair)
        {
            const int coat=(int)Bone.Coat;
            Color wine=Tint(0x922738), scarlet=Tint(0xcb4538), gold=Tint(0xf3bd59);
            Color saddle=Tint(0x97502b), hide=Tint(0xc87a3d);

            // Two faces of the same sweep. Fan the wool behind the heels and
            // turn its leading edges away from the swing of each arm.
            cloakStart=rest.Count;
            const int spans=24;
            void Row(float y,float width,float edge,float depth,Color dye)
            {
                int start=rest.Count;
                for(int i=0;i<2*(spans+1);i++)
                {
                    bool lining=i>spans;
                    float t=(lining ? 2*spans+1-i : i)/(float)spans;
                    float a=PI*t, fold=Cos(12*a), fall=InverseLerp(.86f,.29f,y);
                    float z=edge-depth*Sin(a)+(.003f+fall*.011f)*fold+(lining ? .008f : 0);
                    rest.Add(new Vector3(width*Cos(a),y+fall*fall*(.068f*Abs(Cos(a))+.012f*fold),z));
                    bones.Add(coat);
                    colours.Add((lining ? wine*.67f : dye)*(.91f+.09f*fold));
                }
                if(start>cloakStart) JoinRing(start,2*(spans+1));
            }
            Row(.275f,.218f,-.175f,.112f,wine);
            Row(.287f,.218f,-.174f,.112f,gold);
            Row(.302f,.217f,-.171f,.111f,gold);
            Row(.31f,.216f,-.17f,.11f,wine);
            Row(.355f,.211f,-.16f,.108f,scarlet);
            Row(.53f,.181f,-.11f,.062f,wine);
            Row(.69f,.151f,-.074f,.033f,wine);
            Row(.8f,.155f,-.022f,.075f,scarlet);
            Row(.838f,.148f,.034f,.126f,scarlet);
            Row(.874f,.086f,.045f,.118f,wine);
            cloakEnd=rest.Count;

            // Folded hood, wide mantle and hammered sun clasp.
            Oval(coat,0,.812f,-.089f,.108f,.088f,.063f,wine);
            Form(coat,Vector3.zero,(.797f,.085f,.069f,wine),(.815f,.148f,.091f,scarlet),
                (.828f,.159f,.092f,gold),(.835f,.157f,.093f,scarlet),(.866f,.132f,.084f,scarlet),
                (.892f,.089f,.073f,wine),(.909f,.075f,.066f,scarlet),(.911f,.056f,.044f,wine));
            Cord(coat,saddle,.016f,new(-.094f,.856f,.062f),new(-.039f,.81f,.094f),
                new(.022f,.722f,.078f),new(.084f,.646f,.052f),new(.105f,.586f,.028f));
            Oval(coat,-.039f,.832f,.098f,.028f,.029f,.011f,gold);
            Oval(coat,-.039f,.832f,.108f,.014f,.015f,.005f,Tint(0x28645c));

            // Leather hip bag with a contrasting flap and a rolled blanket.
            Form(coat,new Vector3(.097f,.56f,.049f),(-.082f,.043f,.025f,Boot),
                (-.073f,.062f,.042f,saddle),(.046f,.06f,.045f,saddle),
                (.049f,.061f,.047f,hide),(.072f,.053f,.036f,hide));
            Oval(coat,.102f,.585f,.089f,.052f,.036f,.013f,hide);
            Oval(coat,.103f,.564f,.102f,.009f,.01f,.005f,gold);
            Cord(coat,Ivory,.045f,new(-.146f,.711f,-.15f),new(-.138f,.711f,-.15f),
                new(.138f,.711f,-.15f),new(.146f,.711f,-.15f));
            for(int side=-1;side<=1;side+=2)
            {
                float x=.08f*side;
                Cord(coat,Boot,.05f,new(x-.014f,.711f,-.15f),new(x-.012f,.711f,-.15f),
                    new(x+.012f,.711f,-.15f),new(x+.014f,.711f,-.15f));
                Oval(coat,x,.711f,-.197f,.011f,.009f,.004f,gold);
                Oval(coat,.145f*side,.711f,-.15f,.006f,.03f,.03f,HeartThread);
            }

            // Plait from the nape over the shoulder, tapering to a brass tie.
            for(int j=0;j<3;j++)
            {
                var strand=new Vector3[40];
                for(int i=0;i<strand.Length;i++)
                {
                    float t=i/39f, a=10*PI*t+2*PI*j/3;
                    strand[i]=new Vector3(.053f+.035f*Sin(PI*t)+.012f*Sin(a),
                        .97f-.287f*t,-.041f+.143f*SmoothStep(0,1,Min(1,t*2.7f))+.008f*Cos(a));
                }
                Cord(coat,Color.Lerp(hair,hide,.18f*j),.011f,strand);
            }
            Oval(coat,.053f,.68f,.102f,.022f,.012f,.019f,gold);
            Oval(coat,.053f,.655f,.102f,.015f,.024f,.013f,hair);

            // Fit the mantle under the new jaw, keeping the hem and bag at hip level.
            for(int i=cloakStart;i<rest.Count;i++)
            {
                var point=rest[i];
                float upper=SmoothStep(0,1,InverseLerp(.50f,.80f,point.y));
                rest[i]=new Vector3(point.x*.93f,point.y-.092f*upper,point.z);
            }
        }
    }
}
