using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Author in the proportions of the barrel study. The dry parcel ends
        // at -1.5. Only the steps, jetty and their posts cross into the river.
        static Vector3 SaunaPoint(Vector3 v) => new(.82f*v.x,.84f*v.y,.74f*v.z-.5f);
        internal static Vector3 JettySeat(int seat) => SaunaPoint(new(seat==0 ? .85f : 1.47f,.36f,-2.46f));
        internal static readonly Vector3 SteamVent=SaunaPoint(new(0,3.025f,1.77f));

        Mesh Sauna(int stage,string label)
        {
            if(stage==0)
            {
                Stakes(1.32f,.86f);
                return Join(label);
            }
            Mesh FinishDeck()
            {
                for(int i=0;i<vertices.Count;i++) vertices[i]=SaunaPoint(vertices[i]);
                if(installation!=null)
                    for(int i=0;i<installation.Count;i++) installation[i]*=.84f;
                return Join(label);
            }

            var cedar=Dye(0xe49c50);
            var brass=Dye(0xf8ba58);
            var band=Dye(0x443938);
            var teal=Dye(0x22544a);
            const float axis=1.28f, radius=1.05f;
            Vector3 CentreAt(float z)=>new(0,axis,z);
            Vector3 Rim(float angle,float r,float z)=>CentreAt(z)+new Vector3(Cos(angle),Sin(angle),0)*r;

            // Slatted landing, a side jetty and submerged lower treads.
            for(int i=0;i<22;i++)
                Block(0,.085f,2.52f-i*.18f,3.54f,.125f,.174f,Weather(Pine));
            for(int i=0;i<7;i++)
                Block(1.16f,.085f,-1.44f-i*.18f,1.22f,.125f,.174f,Weather(Pine));
            for(int i=0;i<4;i++)
                Block(-.34f,.015f-i*.1f,-1.47f-i*.235f,1.57f,.14f,.24f,Weather(Pine));
            foreach(float x in new[]{-1.64f,.65f,1.64f})
            {
                float end=x<0 ? -1.23f : -2.46f;
                Block(x,-.06f,(end+2.55f)/2,.15f,.18f,2.55f-end,Bark);
                foreach(float z in new[]{x<0 ? end : -1.89f,2.4f})
                {
                    Turn(new(x,-1,z),new(x,.43f,z),.104f,Bark,Heart);
                    for(int i=0;i<3;i++)
                        Turn(new(x,.29f+i*.03f,z),new(x,.315f+i*.03f,z),.111f,Heart,Pine);
                }
            }
            // Raised lip leaves the water-facing edge free for swinging legs.
            Block(1.16f,.24f,-2.39f,1.22f,.18f,.31f,Bark);
            Block(1.16f,.33f,-2.39f,1.23f,.06f,.34f,Heart);
            if(stage==1) return FinishDeck();

            void Pipe(Vector3 a,Vector3 b,float r,Color c)=>Turn(a,b,r,c,c);
            Pipe(new(.34f,.1f,-1.17f),new(.34f,.72f,-1.17f),.034f,brass);
            Pipe(new(.34f,.72f,-1.17f),new(.34f,.42f,-2.14f),.034f,brass);
            Pipe(new(.34f,.42f,-2.14f),new(.34f,-.35f,-2.14f),.034f,brass);

            // Radially fitted longitudinal staves with seams, three hoops and rivets.
            if(stage>=3) Turn(CentreAt(0),CentreAt(2.42f),radius-.024f,Bark,Pine,64);
            for(int i=0;i<56;i++)
            {
                if(stage==2 && i>0 && i<28) continue;
                float a=i*360f/56;
                Board(Rim(a*Deg2Rad,radius,1.21f),new(.055f,.116f,2.42f),Weather(cedar),Quaternion.Euler(0,0,a));
            }
            foreach(float z in new[]{.2f,1.21f,2.22f})
            {
                if(stage==2)
                {
                    for(int j=0;j<32;j++)
                        Beam(Rim(j*PI/16,1,z),Rim((j+1)*PI/16,1,z),.096f,Heart);
                    Block(0,.26f,z,1.56f,.22f,.23f,Bark);
                    continue;
                }
                Turn(CentreAt(z-.053f),CentreAt(z+.053f),1.096f,band,band,64);
                for(int i=0;i<24;i++)
                    Pipe(Rim(i*PI/12,1.09f,z),Rim(i*PI/12,1.107f,z),.017f,Ash);
                if(z!=1.21f) Block(0,.26f,z,1.56f,.22f,.23f,Bark);
            }
            if(stage==2) return FinishDeck();
            for(int i=-8;i<=8;i++)
            {
                float x=i*.116f,h=Sqrt(1-x*x);
                Block(x,axis,-.012f,.113f,2*h,.04f,Weather(cedar));
                Block(x,axis,2.43f,.113f,2*h,.04f,Weather(Pine));
            }
            if(stage==3) return FinishDeck();
            // Fanlight over the glazed teal door.
            for(int i=0;i<48;i++)
            {
                float a=i*PI/24,b=a+PI/24;
                Beam(Rim(a,1,-.05f),Rim(b,1,-.05f),.116f,Heart);
                if(i<24)
                {
                    Board(Rim((a+b)/2,.787f,-.056f),new(.31f,.122f,.042f),Glass,Quaternion.Euler(0,0,(a+b)*Rad2Deg));
                    Beam(Rim(a,.62f,-.09f),Rim(b,.62f,-.09f),.056f,Bark);
                    if(i%3==0) Beam(Rim(a,.62f,-.09f),Rim(a,.96f,-.09f),.036f,Bark);
                }
            }
            Block(0,.902f,-.082f,.91f,1.51f,.11f,Bark);
            for(int i=-3;i<=3;i++) Block(i*.11f,.90f,-.15f,.106f,1.45f,.05f,Weather(teal));
            Block(0,1.07f,-.182f,.58f,.78f,.028f,Glass);
            Block(0,1.07f,-.204f,.033f,.8f,.035f,teal);
            Block(0,1.07f,-.204f,.6f,.035f,.035f,teal);
            Pipe(new(.34f,.76f,-.17f),new(.34f,.76f,-.266f),.047f,brass);
            Pipe(new(0,2.29f,1.77f),new(0,2.95f,1.77f),.083f,Iron);
            Pipe(new(0,2.36f,1.77f),new(0,2.43f,1.77f),.16f,band);
            Pipe(new(0,2.90f,1.77f),new(0,2.93f,1.77f),.099f,brass);
            Pipe(new(0,2.98f,1.77f),new(0,3.025f,1.77f),.15f,Iron);
            for(int i=-1;i<=1;i+=2)
                Pipe(new(i*.07f,2.93f,1.77f),new(i*.07f,3,1.77f),.011f,Iron);

            // A birch whisk tied to a peg opposite the lantern.
            Pipe(new(-.69f,1.31f,-.04f),new(-.69f,1.31f,-.21f),.034f,Bark);
            Pipe(new(-.69f,1.32f,-.18f),new(-.69f,1.11f,-.18f),.028f,Heart);
            for(int i=-2;i<=2;i++)
            {
                var tip=new Vector3(-.69f+i*.054f,.79f+.027f*Abs(i),-.18f);
                Beam(new(-.69f,1.14f,-.18f),tip,.014f,Bark);
                for(int j=0;j<4;j++)
                    Board(tip+new Vector3(-i*.009f*j,j*.056f,-.024f),new(.054f,.115f,.028f),
                        Weather(Dye(0x779533)),Quaternion.Euler(0,0,i*12+(j%2==0 ? 14 : -14)));
            }
            // Porch lantern, stave bucket, ladle and a bench along the bank.
            Beam(new(.72f,1.24f,0),new(.72f,1.24f,-.34f),.046f,Iron);
            Pipe(new(.72f,1.16f,-.32f),new(.72f,1.26f,-.32f),.019f,Iron);
            Pipe(new(.72f,.91f,-.32f),new(.72f,1.16f,-.32f),.091f,Glass);
            foreach(float y in new[]{.89f,1.14f}) Pipe(new(.72f,y,-.32f),new(.72f,y+.043f,-.32f),.12f,band);
            Turn(new(.8f,.15f,-.46f),new(.8f,.43f,-.46f),.165f,Heart,Bark);
            foreach(float y in new[]{.18f,.37f}) Pipe(new(.8f,y,-.46f),new(.8f,y+.026f,-.46f),.17f,band);
            Pipe(new(.8f,.42f,-.46f),new(1,.68f,-.46f),.024f,Pine);
            for(int i=0;i<3;i++) Block(-1.11f,.49f,-.32f-i*.14f,1.13f,.073f,.134f,Weather(Heart));
            foreach(float x in new[]{-1.54f,-.68f}) Block(x,.31f,-.46f,.1f,.32f,.36f,Bark);
            return FinishDeck();
        }
    }
}
