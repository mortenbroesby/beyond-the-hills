using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh Boulder()
        {
            // A split granite crown with a pale quartz seam and small foot stones.
            Nodule(new Vector3(-.09f,.16f,.02f),new Vector3(.35f,.34f,.35f),Dye(0x78838D),true);
            Nodule(new Vector3(.20f,.105f,-.08f),new Vector3(.25f,.245f,.29f),Dye(0x586776),true);
            Beam(new Vector3(-.32f,.33f,.03f),new Vector3(-.09f,.49f,-.04f),.038f,Dye(0xE2D6B6));
            Beam(new Vector3(-.09f,.49f,-.04f),new Vector3(.12f,.33f,-.12f),.038f,Dye(0xE2D6B6));
            Nodule(new Vector3(.22f,.054f,.21f),new Vector3(.16f,.14f,.15f),Dye(0xA39E8D),true);
            Nodule(new Vector3(-.24f,.024f,-.29f),new Vector3(.14f,.10f,.12f),Slate,true);
            return Join("Veined granite");
        }

        internal Mesh GrainBag()
        {
            Nodule(new Vector3(0,.117f,0),new Vector3(.105f,.131f,.126f),Trim);
            Log(Vector3.up*.218f,Vector3.up*.257f,.038f,Bark,Heart);
            return Join("Grain ration");
        }

        internal Mesh ShelterPoles()
        {
            foreach(int end in new[]{-1,1})
            {
                float z=end*.578f;
                for(int side=-1;side<=1;side+=2)
                {
                    Beam(new Vector3(.677f*side,.052f,z),new Vector3(0,1.115f,z),.052f,Pine);
                    Block(.68f*side,.07f,z,.084f,.14f,.086f,Bark);
                }
            }
            Log(new Vector3(0,1.133f,-.72f),new Vector3(0,1.133f,.72f),.044f,Bark,Heart);
            return Join("Raised tent frame");
        }

        internal Mesh JourneyTent()
        {
            // The entrance faces the free walking row. The back is sewn shut.
            var linen=Dye(0xefd7a0);
            Block(0,.03f,0,1.24f,.05f,1.04f,Tar);
            for(int side=-1;side<=1;side+=2)
            {
                var rotation=Quaternion.Euler(0,0,-side*56);
                Board(new Vector3(.36f*side,.584f,0),new Vector3(1.316f,.038f,1.237f),linen,rotation);
                for(int j=-1;j<=1;j++)
                {
                    float z=j*.574f;
                    Board(new Vector3(.381f*side,.603f,z),new Vector3(1.33f,.027f,j==0 ? .032f : .092f),Red,rotation);
                    if(j==0) continue;
                    Beam(new Vector3(.05f*side,1.13f,z),new Vector3(.874f*side,.065f,z),.015f,Heart);
                    Block(.874f*side,.093f,z,.036f,.186f,.043f,Bark);
                }
                Beam(new Vector3(.677f*side,.052f,-.591f),new Vector3(0,1.115f,-.591f),.047f,Pine);
                Beam(new Vector3(.578f*side,.043f,-.563f),new Vector3(0,1.112f,-.563f),.144f,Weather(Ochre));
            }
            for(int i=0;i<12;i++)
                Block(0,.055f+i*.091f,.531f,1.315f-.107f*i,.095f,.028f,linen);
            Log(new Vector3(0,1.133f,-.72f),new Vector3(0,1.133f,.72f),.044f,Bark,Heart);
            Block(0,.104f,0,.52f,.132f,.941f,Spruce);
            Block(0,.203f,.28f,.47f,.122f,.28f,Trim);
            Block(-.342f,.576f,-.648f,.139f,.195f,.124f,Glass);
            for(int i=-1;i<=1;i+=2) Block(-.342f,.576f+i*.105f,-.648f,.171f,.035f,.156f,Iron);
            return Join("Ochre travelling tent");
        }

        internal Mesh FireCircle(bool communal=false,int[] ends=null)
        {
            if(communal)
            {
                // Three split-log benches leave the approach from the village open.
                for(int seat=0;seat<3;seat++)
                {
                    var turn=Quaternion.Euler(0,seat==0 ? 0 : seat==1 ? 90 : -90,0);
                    for(int end=-1;end<=1;end+=2)
                    {
                        var foot=turn*new Vector3(end*.43f,0,1.14f);
                        Log(foot,foot+Vector3.up*.23f,.096f,Bark,Heart);
                        Board(foot+Vector3.up*.37f,new Vector3(.075f,.35f,.078f),Bark,turn);
                    }
                    Board(turn*new Vector3(0,.255f,1.045f),new Vector3(1.19f,.095f,.27f),Pine,turn);
                    Board(turn*new Vector3(0,.49f,1.16f),new Vector3(1.13f,.13f,.062f),Red,turn);
                }
                for(int i=0;i<24;i++)
                {
                    float angle=i*PI/12;
                    var turn=Quaternion.Euler(0,i*15,0);
                    Board(new Vector3(.76f*Sin(angle),.018f,.76f*Cos(angle)),
                        new Vector3(.16f,.053f,.29f),Weather(Stone),turn);
                }
                for(int i=0;i<5;i++)
                {
                    float a=i*2*PI/5;
                    var p=new Vector3(.19f*Sin(a),0,.19f*Cos(a));
                    Log(p+Vector3.up*.13f,-p*.4f+Vector3.up*.51f,.057f,Bark,Heart);
                }
            }
            for(int i=0;i<11;i++)
            {
                float a=i*2*PI/11;
                Nodule(new Vector3(.29f*Sin(a),.062f,.29f*Cos(a)),new Vector3(.098f,.078f,.09f),Stone,true);
                if(ends!=null) ends[i]=triangles.Count;
            }
            for(int j=-1;j<=1;j++)
            {
                float z=.084f*j;
                Log(new Vector3(-.195f,.083f,z),new Vector3(.195f,.083f,z),.047f,Bark,Heart);
                if(ends!=null) ends[12+j]=triangles.Count;
            }
            // Charcoal caught between the logs. The fire circle material heats it only when lit.
            for(int side=-1;side<=1;side+=2)
            for(int i=-3;i<=3;i++)
            {
                var point=new Vector3(i*.046f+.012f*Roll(),.121f,side*(.033f+.028f*Roll()));
                Nodule(point,new Vector3(.018f+.013f*Roll(),.017f+.014f*Roll(),.028f),Dye(0x342321),true);
            }
            if(ends!=null) ends[14]=triangles.Count;
            return Join("Hearth stones and kindling");
        }
    }
}
