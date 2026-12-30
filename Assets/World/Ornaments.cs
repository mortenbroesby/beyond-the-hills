using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh Ornament(PlotKind kind,int joins,bool preview)
        {
            switch(kind)
            {
                case PlotKind.Scarecrow: FieldGuard(); break;
                case PlotKind.Haystack: Hay(new(-.055f,0,0),1); Hay(new(.114f,0,-.076f),.65f); break;
                case PlotKind.Lantern: GardenLamp(); break;
                case PlotKind.FlowerTub: OakTub(); break;
                case PlotKind.Hedge:
                case PlotKind.StoneWall: Border(kind==PlotKind.Hedge,joins,preview); break;
                default: throw new System.ArgumentOutOfRangeException(nameof(kind));
            }
            return Join(kind.ToString());
        }

        void Hay(Vector3 basePoint,float size)
        {
            var gold=Dye(0xe4ac42);
            Vector3 P(float h)=>basePoint+Vector3.up*(h*size);
            Log(P(0),P(.297f),.125f*size,gold,gold,.34f);
            Log(P(.29f),P(.438f),.04f*size,gold,gold,1.52f);
            for(int i=0;i<32;i++)
            {
                var outwards=Quaternion.Euler(0,i*137.5f,0)*Vector3.right*size;
                var waist=P(.292f)+outwards*.042f;
                var straw=Weather(i%3==0 ? Dye(0xffdb73) : gold);
                Log(P(.021f*Roll())+outwards*(.117f+.024f*Roll()),waist,.014f*size,straw,straw,.52f);
                Log(waist,P(.415f+.065f*Roll())+outwards*(.052f+.026f*Roll()),.008f*size,straw,straw,.64f);
            }
            for(int i=0;i<3;i++) Log(P(.271f+.016f*i),P(.287f+.016f*i),.063f*size,Weather(Oak),Oak,.99f);
        }

        void FieldGuard()
        {
            Color blue=Dye(0x375983),red=Dye(0xb33823), straw=Dye(0xe7b64f),rope=Dye(0xc58b39);
            var up=Vector3.up;
            Log(-up*.03f,up*.75f,.026f,Oak,Oak);
            Log(up*.226f,up*.413f,.139f,blue,blue,.59f);
            Log(up*.39f,up*.585f,.078f,blue,blue,1.55f);
            for(int i=0;i<22;i++)
            {
                var dir=Quaternion.Euler(0,i*360f/22,0)*Vector3.right;
                Log(up*.27f+dir*.118f,up*(.17f+Roll()*.05f)+dir*.145f,.014f,straw,straw,.44f);
                Log(up*.38f+dir*.08f,up*(.205f+Roll()*.043f)+dir*.135f,.015f,Weather(blue),blue,1.4f);
            }
            for(int i=0;i<2;i++) Log(up*(.386f+i*.014f),up*(.4f+i*.014f),.103f,rope,rope);
            foreach(int sign in new[]{-1,1})
            {
                var arm=Vector3.right*sign;
                var cuff=up*.536f+arm*.2f;
                Log(up*.529f,cuff,.076f,blue,blue,.74f);
                Log(cuff-arm*.021f,cuff,.064f,Dye(0x53749e),blue);
                for(int i=0;i<11;i++)
                {
                    var dir=Quaternion.Euler(i*33,0,0)*up;
                    Log(cuff+dir*.022f,cuff+arm*(.048f+.033f*Roll())+dir*.043f,.009f,Weather(straw),straw,.53f);
                }
            }
            Nodule(up*.66f,new(.09f,.101f,.086f),straw);
            Log(up*.721f,up*.741f,.151f,rope,straw);
            Log(up*.738f,up*.812f,.095f,straw,straw,.7f);
            Log(up*.744f,up*.764f,.096f,Oak,Oak,.92f);
            Log(up*.57f,up*.611f,.109f,red,red,.87f);
            Board(new(.071f,.519f,-.104f),new(.048f,.176f,.023f),red,Quaternion.Euler(10,0,18));
            Board(new(-.046f,.277f,-.119f),new(.07f,.073f,.01f),rope,Quaternion.Euler(-14,18,14));
        }

        void Blossom(Vector3 centre,float size,Color dye)
        {
            for(int j=0;j<5;j++)
            {
                var turn=Quaternion.Euler(0,72*j,0);
                Nodule(centre+turn*Vector3.right*(.62f*size),new Vector3(.61f,.22f,.4f)*size,dye,turn);
            }
            Nodule(centre+Vector3.up*(size*.2f),Vector3.one*(size*.35f),Dye(0xffb431));
        }

        void OakTub()
        {
            var up=Vector3.up;
            var iron=Dye(0x454448);
            for(int i=0;i<16;i++)
            {
                var turn=Quaternion.Euler(0,i*22.5f,0);
                Board(up*.094f+turn*Vector3.forward*.148f,new(.06f,.19f,.021f),Weather(Oak),turn*Quaternion.Euler(9,0,0));
            }
            foreach(float h in new[]{.039f,.142f})
            {
                float radius=.173f+.15f*h;
                Log(up*h,up*(h+.024f),radius,iron,iron,1.02f);
            }
            Log(up*.159f,up*.183f,.151f,Bark,Bark);
            for(int i=0;i<19;i++)
            {
                var turn=Quaternion.Euler(0,i*137.5f,0);
                var p=up*(.237f+.082f*(1-i/19f))+turn*Vector3.forward*(.163f*Sqrt(i/18f));
                Nodule(p-up*.032f,new(.043f,.026f,.069f),Weather(Dye(0x679332)),turn*Quaternion.Euler(21,0,0));
                Blossom(p,.036f,Dye(i%3==0 ? 0xf6c02f : i%2==0 ? 0xfdf1d9 : 0xe34927));
            }
        }

        void Border(bool hedge,int joins,bool preview)
        {
            // Centre plus half-branches meet adjoining squares at the fine grid edge.
            // Include the neighbouring half in the preview only. Its placed
            // neighbour will own that geometry once the edit is confirmed.
            for(int branch=-1;branch<(preview ? 8 : 4);branch++)
            {
                int i=branch%4;
                if(i>=0 && (joins&(1<<i))==0) continue;
                var dir=i<0 ? Vector3.zero : i==0 ? Vector3.right : i==1 ? Vector3.left :
                    i==2 ? Vector3.back : Vector3.forward;
                var p=dir*(branch>=4 ? .326f : .174f);
                if(hedge)
                {
                    Log(p,p+Vector3.up*.193f,.026f,Oak,Oak);
                    Nodule(p+Vector3.up*.156f,new(.113f,.146f,.117f),Dye(0x436126),true);
                    for(int j=0;j<16;j++)
                    {
                        var spin=Quaternion.Euler(0,j*137.5f,0);
                        var leaf=p+spin*Vector3.right*(.099f-.065f*(j/16f))+Vector3.up*(.098f+.013f*j);
                        Nodule(leaf,new(.064f,.036f,.045f),Weather(Dye(j<8?0x51752a:0x84a339)),spin*Quaternion.Euler(0,0,-29));
                        if(j==8 || j==14) Blossom(leaf+Vector3.up*.041f,.022f,Dye(0xfff2d5));
                    }
                }
                else
                {
                    for(int j=0;j<3;j++)
                    {
                        float width=(i<0 ? .19f : .154f)-j*.002f;
                        float depth=.205f-j*.024f;
                        SplitStone(p.x,.036f+j*.073f,p.z,i>=2 ? depth : width,.071f,i>=2 ? width : depth,
                            Weather(Dye(j==2 ? 0xcaba9e : j==0 ? 0x706654 : 0x978c7a)));
                    }
                    if(i<0 || i%2==0) Nodule(p+new Vector3(.014f,.219f,-.027f),new(.064f,.015f,.041f),Dye(0x869037),true);
                }
            }
        }

        void GardenLamp()
        {
            var metal=Dye(0x423633);
            SplitStone(.103f,.072f,0,.172f,.15f,.174f,Stone);
            Post(.103f,.485f,0,.073f,.74f,.073f,Oak);
            Post(.103f,.861f,0,.087f,.028f,.087f,Bark);
            var prior=new Vector3(.103f,.735f,0);
            for(int i=0;i<=12;i++)
            {
                var next=new Vector3(-.042f+.115f*Cos(PI*i/12),.762f+.067f*Sin(PI*i/12),0);
                Log(prior,next,.012f,metal,metal);
                prior=next;
            }
            const float x=-.157f;
            Log(prior,new(x,.681f,0),.008f,metal,metal);
            Block(x,.564f,0,.113f,.144f,.113f,new Color(1,.74f,.23f,.2f));
            Block(x,.483f,0,.15f,.022f,.15f,metal);
            Log(new(x,.634f,0),new(x,.689f,0),.099f,metal,metal,.27f);
            for(int j=0;j<4;j++)
            {
                var turn=Quaternion.Euler(0,j*90,0);
                Vector3 Pane(float side,float y)=>new Vector3(x,y,0)+turn*new Vector3(side*.059f,0,.059f);
                Beam(Pane(1,.49f),Pane(1,.643f),.012f,metal);
                Beam(Pane(-1,.49f),Pane(1,.638f),.007f,metal);
                Beam(Pane(1,.49f),Pane(-1,.638f),.007f,metal);
            }
        }
    }
}
