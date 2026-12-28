using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Colour alpha marks polished crystal faces for the mine shader only.
        void Crystal(Vector3 foot,float width,float height,Color dye,float lean)
        {
            var turn=Quaternion.Euler(0,Roll()*360,lean);
            Vector3 Point(float radius,float h,int side) =>
                foot+turn*Radial(width*radius,height*h,side*PI/3);
            var peak=Point(0,1,0);
            for(int i=0;i<6;i++)
            {
                var a=Point(1,.69f,i);
                var b=Point(1,.69f,i+1);
                var tint=Color.Lerp(dye*.72f,dye*1.25f,Roll());
                tint.a=.25f;
                Facet(Point(.86f,0,i),a,b,Point(.86f,0,i+1),tint);
                var tip=Color.Lerp(dye,Color.white,i%3==0 ? .8f : .28f);
                tip.a=.1f;
                Facet(a,peak,peak,b,tip);
            }
        }

        internal Mesh MineSeam(int gem,Good ore)
        {
            Nodule(new(0,.18f,0),new(.70f,.47f,.63f),Slate,true);
            for(int i=0;i<8;i++)
            {
                float a=i*PI/4;
                Nodule(Radial(.59f,.075f,a),new(.19f,.11f+Roll()*.18f,.24f),Weather(Stone),true);
            }
            if(gem>=0)
            {
                var hue=ValleyWorld.GemColor(gem);
                Crystal(new(0,.52f,0),.21f,.9f,hue,12);
                for(int i=0;i<6;i++)
                    Crystal(Radial(.32f,.42f,i*PI/3),.12f,.28f+Roll()*.42f,hue,Roll()*44-22);
                return Join(GemMine.GemNames[gem]);
            }
            for(int i=0;i<9;i++)
            {
                var tint=ore==Good.Gold ? (i%2==0 ? Dye(0xffe890) : Dye(0xe7a526)) :
                    (i%3==0 ? Patina : i%2==0 ? Burnished : Copper);
                Nodule(Radial(.07f+.06f*i,.71f-.034f*i,i*2.4f),new(.21f,.19f,.18f),tint,true);
            }
            return Join(ore+" seam");
        }

        internal Mesh ShaftCover()
        {
            Block(0,-.08f,0,1.3f,.18f,1.3f,Slate);
            Nodule(Vector3.zero,new(1.09f,.94f,1.05f),Weather(Stone),true);
            for(int i=0;i<8;i++)
                Nodule(Radial(.71f,.04f,i*PI/4),new(.26f,.23f,.27f),Weather(Slate),true);
            return Join("Loose rock");
        }

        internal const int MineChunk=6;
        internal Mesh MineRock(CaveTrail floor,int x0,int z0)
        {
            for(int z=z0;z<z0+MineChunk;z++)
            for(int x=x0;x<x0+MineChunk;x++)
            {
                bool blue=x<-5;
                var accent=blue ? Dye(0x49dfdd) : Gold;
                if(floor.Floor(x,z))
                {
                    if(floor.HasDown && x==floor.DownX && z==floor.DownZ) continue;
                    var stone=blue ? Dye(0x608182) : z<-7 ? Dye(0x857374) : Dye(0x74778a);
                    Block(x,-.155f,z,.998f,.3f,.998f,Weather(stone));
                    continue;
                }
                if(z==floor.UpZ+5 && Abs(x-floor.UpX)<=1) continue;
                if(!floor.Floor(x+1,z) && !floor.Floor(x-1,z) &&
                   !floor.Floor(x,z+1) && !floor.Floor(x,z-1)) continue;
                float height=.5f+.67f*Roll();
                Nodule(new Vector3(x,-.08f,z),new Vector3(.68f,height,.68f),Weather(Dye(0x455168)),true);
                Nodule(new Vector3(x+.26f,0,z+.19f),new Vector3(.38f,height*.63f,.41f),Weather(Slate),true);
                if((x+z)%4!=0) continue;
                for(int j=-1;j<=1;j++)
                    Nodule(new Vector3(x+j*.15f,height*.73f,z),new Vector3(.11f,.26f+Roll()*.32f,.11f),accent,true,j*24);
            }
            return vertices.Count==0 ? null : Join("Gallery");
        }

        void GalleryArch(float z,float centre)
        {
            int first=vertices.Count;
            var gem=Dye(0x4ddcff);
            Block(0,1.03f,-.66f,1.83f,2.1f,.12f,Dye(0x0c111d));
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.04f;
                for(int j=0;j<6;j++)
                    Block(x,.156f+j*.32f,-.43f,.48f,.31f,.55f,Weather(Stone));
                Block(x,1.93f,-.43f,.62f,.178f,.68f,Weather(Stone));
                Block(x,.75f,-.079f,.16f,.48f,.18f,Iron);
                Block(x,.98f,.03f,.289f,.153f,.34f,Tar);
                Nodule(new Vector3(x,1.18f,.03f),new Vector3(.117f,.22f,.13f),gem);
            }
            Block(0,2.17f,-.45f,2.55f,.34f,.65f,Stone);
            Block(0,2.17f,-.43f,.44f,.56f,.76f,Slate);
            Board(new Vector3(0,2.17f,0),Vector3.one*.18f,gem,Quaternion.Euler(0,0,45));
            for(int i=first;i<vertices.Count;i++)
            {
                var p=vertices[i];
                vertices[i]=new Vector3(centre-p.x,p.y,z-p.z);
            }
        }

        void ShaftTimber(Vector3 a,Vector3 b,float width,float depth,Color timber)
        {
            var axis=(b-a).normalized;
            var across=Vector3.Cross(axis,Abs(axis.y)>.9f ? Vector3.forward : Vector3.up).normalized;
            var up=Vector3.Cross(axis,across);
            float channel=Abs(axis.y)>.9f ? .34f : Abs(axis.x)>.9f ? .36f : .38f;
            Vector3 Rim(int i)
            {
                float t=PI*.25f*(i+.5f);
                return (across*(width*Clamp(Cos(t)*1.76f,-1,1))+
                    up*(depth*Clamp(Sin(t)*1.76f,-1,1)))*.5f;
            }
            for(int i=0;i<8;i++)
            {
                var left=Rim(i);
                var right=Rim(i+1);
                var colour=Weather(timber);
                colour.a=channel;
                Facet(a+left,a+right,b+right,b+left,colour);
                Facet(a,a+right,a+left,a,colour);
                Facet(b,b+left,b+right,b,colour);
            }
        }

        internal Mesh Shaft()
        {
            var p=Vector3.zero;
            Block(p.x,-1.7f,p.z,1.7f,.06f,1.7f,Dye(0x090806));
            for(int s=-1;s<=1;s+=2)
            {
                // Darker boards with depth. Seat both sets beneath the rim.
                for(int i=0;i<8;i++)
                {
                    var lining=Color.Lerp(Bark,Dye(0x0e0b0a),.32f+i*.095f);
                    Block(p.x+.635f*s,-.106f-i*.21f,p.z,.11f,.204f,1.37f,lining);
                    Block(p.x,-.106f-i*.21f,p.z+.635f*s,1.17f,.204f,.11f,lining);
                }
                ShaftTimber(new(.698f*s,.048f,-.81f),new(.698f*s,.048f,.81f),.227f,.2f,Bark);
                ShaftTimber(new(-.59f,.048f,.698f*s),new(.59f,.048f,.698f*s),.227f,.2f,Heart);
                for(int end=-1;end<=1;end+=2)
                {
                    float x=p.x+.692f*s,z=p.z+.692f*end;
                    Block(x,.156f,z,.25f,.035f,.25f,Iron);
                    Block(x,.19f,z,.079f,.045f,.079f,Burnished);
                    Block(x,.049f,z+.113f*end,.16f,.19f,.032f,Iron);
                    Block(x+.113f*s,.049f,z,.032f,.19f,.16f,Iron);
                }
                // Recess the tops into the frame, with an iron strap across each mortise.
                float xRail=s*.355f;
                ShaftTimber(new(xRail,-1.69f,.12f),new(xRail,.265f,.445f),.117f,.124f,Pine);
                Block(xRail,.206f,.439f,.128f,.069f,.14f,Iron);
                Block(xRail,.067f,.527f,.133f,.115f,.183f,Iron);
                Log(new(xRail,.204f,.34f),new(xRail,.204f,.38f),.025f,Iron,Burnished);
            }
            for(int i=0;i<7;i++)
            {
                float y=.024f-i*.257f,z=.405f+(y-.025f)*.166f;
                ShaftTimber(new(-.395f,y,z),new(.395f,y,z),.097f,.074f,Color.Lerp(Heart,Tar,i*.11f));
                for(int side=-1;side<=1;side+=2)
                    Log(new(.352f*side,y,z-.072f),new(.352f*side,y,z-.047f),.018f,Tar,Iron);
            }
            return Join("Timber shaft");
        }

        internal Mesh GalleryLights(CaveTrail floor,Vector4[] lights)
        {
            // Place the portal in the last wall row, leaving the arrival floor free.
            GalleryArch(floor.UpZ+4.6f,floor.UpX);
            lights[0]=new(floor.UpX,1.18f,floor.UpZ+4.5f);
            for(int i=1;i<floor.RoutePoints.Length;i++)
            {
                var joint=floor.RoutePoints[i];
                lights[i]=new(joint.x,1.4f,joint.z);
            }
            for(int i=0;i<floor.Deposits.Length;i++)
            {
                var seam=floor.Deposits[i];
                var joint=floor.RoutePoints[i==0 ? 1 : i==1 ? 3 : 2];
                lights[5+i]=new(seam.x,1.2f,seam.z);
                if(seam.gem<0) continue;
                Vector3 start=new(joint.x,0,joint.z);
                Vector3 end=new(seam.x,0,seam.z);
                var direction=(end-start).normalized;
                for(float step=1;step<Vector3.Distance(start,end)-1;step+=1.35f)
                {
                    var p=start+direction*step;
                    Board(p,new(.38f,.016f,.38f),Slate,Quaternion.Euler(0,45,0));
                    Board(p+Vector3.up*.012f,new(.2f,.016f,.2f),seam.x<0 ? Dye(0x49dfdd) : Gold,Quaternion.Euler(0,45,0));
                }
            }
            if(floor.Deposits.Length<3) lights[^1]=new(0,-100,0);
            return Join("Gallery arch and waystones");
        }
    }
}
