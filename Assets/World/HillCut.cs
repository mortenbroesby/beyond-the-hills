using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // The natural face and the opened seam share a crest. The front layer
        // is removed while digging, then the house closes the exposed face.
        internal Mesh CabinBank(bool cut)
        {
            var moss=Dye(0x768637);
            for(int i=0;i<17;i++)
            {
                float x=(i-8)*.271f, h=2.08f-.18f*Abs(x)+.17f*Sin(2*x);
                bool notch=cut && x>=-1.42f && x<.45f;
                float lip=notch ? 1.77f : 1.48f+Roll()*.24f;
                var angle=Quaternion.Euler(6+Roll()*9,Roll()*26-13,Roll()*15-8);
                var granite=Color.Lerp(Slate,Dye(0x918984),Roll());
                for(int j=0;j<3;j++)
                {
                    float y=.29f+j*(h-.52f)/3;
                    Nodule(new(x,y,lip+.52f+j*.14f),new(.39f+.18f*Roll(),.55f,.64f),
                        Weather(notch ? Dye(0x815438) : granite),angle,true);
                }
                float crown=notch ? 1.72f-.32f*Abs(x+.5f) : h;
                Nodule(new(x,crown-.31f,2.52f),new(.51f,.46f,1.03f),Weather(moss),angle,true);
                Nodule(new(x,1.26f,3.04f),new(.47f,.54f,.6f),Weather(granite),angle,true);
                if(notch) continue;
                for(int j=0;j<12;j++)
                {
                    var p=new Vector3(x+.23f*Roll(),crown+.05f,2.05f+.48f*Roll());
                    var end=p+new Vector3(Roll()*.12f-.06f,.1f+.24f*Roll(),-.09f);
                    Beam(p,end,.023f,Weather(moss));
                    if(j%3==0) Nodule(end,Vector3.one*.04f,Weather(j==3 ? Trim : Dye(0xc58ac1)),true);
                }
            }
            return Join(cut ? "Open seam" : "Heather bank");
        }

        internal Mesh HillCut(int stage)
        {
            // Centre the floor on the same two cells as Runa's cottage.
            var earth=Dye(0x94613a);
            var grass=Dye(0x889940);
            void StoneCourse(float x,float z,int count,int rows,bool across)
            {
                for(int row=0;row<rows;row++)
                for(int i=0;i<count;i++)
                {
                    float d=i*.255f+(row%2)*.08f;
                    var size=new Vector3(.248f,.135f,.208f+Roll()*.044f);
                    Board(new Vector3(x+(across ? d : 0),.067f+.14f*row,z+(across ? 0 : d)),size,
                        Weather(Color.Lerp(Slate,Stone,Roll())),Quaternion.Euler(0,(across ? 0 : 90)+Roll()*5,0));
                }
            }
            // A rough granite seam and capped soil face behind the timber frame.
            for(int i=0;i<15;i++)
            {
                float x=-1.42f+i*.133f;
                float h=.94f+.13f*Roll()+.28f*Sin(i*PI/14);
                Block(x,h/2,1.31f,.14f,h,.32f,Weather(earth));
                Block(x,h,1.31f,.14f,.09f,.34f,Weather(grass));
                if(stage<2)
                {
                    float depth=.39f+Roll()*.33f;
                    Block(x,depth/2,1.13f,.138f,depth,.26f,Weather(Stone));
                }
            }
            for(int i=0;i<14;i++)
            for(int j=0;j<12;j++)
            {
                float x=-1.39f+i*.14f,z=-.38f+j*.14f;
                float h=stage==0 ? .035f+j*.05f*Roll() : .019f;
                Block(x,h/2,z,.145f,h,.145f,Weather(earth));
            }
            if(stage==0)
            {
                for(int i=0;i<4;i++) Block((i%2)*1.78f-1.39f,.21f,(i/2)*1.54f-.36f,.044f,.45f,.044f,Pine);
                Beam(new Vector3(-1.39f,.39f,-.36f),new Vector3(.39f,.39f,-.36f),.015f,Trim);
            }
            if(stage>=1)
            {
                StoneCourse(-1.32f,1.01f,7,5,true);
                foreach(int side in new[]{-1,1})
                {
                    float x=-.5f+.875f*side;
                    StoneCourse(x,-.29f,6,2,false);
                    StoneCourse(x,.22f,4,2,false);
                    for(int i=0;i<4;i++)
                        Block(x,.32f+.14f*i,.51f+.12f*i,.215f,.126f,1.06f-i*.24f,Weather(Stone));
                }
            }
            if(stage==2)
            {
                int frameStart=vertices.Count;
                Sill(.79f,.74f);
                Frame(.79f,.74f,1.27f,.36f,Pine);
                // Sill and frame use a centreline at x=0.
                for(int i=frameStart;i<vertices.Count;i++) vertices[i]+=Vector3.left*.5f;
            }
            if(stage==3)
            {
                // Return the sod over the joint and bank earth against the gable sides.
                for(int i=-7;i<=7;i++)
                {
                    float x=i*.124f;
                    Nodule(new(x-.5f,1.62f-Abs(x)*.45f,1.57f),new(.19f,.17f,.56f),Weather(grass),true);
                }
                foreach(int side in new[]{-1,1})
                for(int i=0;i<6;i++)
                {
                    float x=-.5f+.83f*side,z=.26f+i*.21f;
                    float h=.34f+i*.18f;
                    Nodule(new(x,h*.48f,z),new(.17f,h*.65f,.34f),Weather(Slate),true);
                    Nodule(new(x,h,z),new(.17f,.11f,.27f),Weather(grass),true);
                }
            }
            return Join("Hill cottage · cut "+stage);
        }
    }

    public sealed partial class ValleyWorld
    {
        readonly Transform[] hillCuts=new Transform[4];
        readonly Transform[] bankFaces=new Transform[2];
        int visibleCut=-2;

        void ShowHillCut()
        {
            if(!town.OpenMeadow || !town.Known(Town.HillX,Town.HillZ)) return;
            int stage=town.DiggingHill ? (town.StopProgress<.4f ? 0 : town.StopProgress<.72f ? 1 : 2) :
                town.Sites.Exists(s=>s.Hillside) ? 3 : -1;
            if(visibleCut==stage) return;
            if(visibleCut>=0 && hillCuts[visibleCut]) hillCuts[visibleCut].gameObject.SetActive(false);
            int face=stage>0 ? 1 : 0;
            if(!bankFaces[face])
            {
                var bank=Root("Heather bank",Town.HillX,Town.HillZ);
                Draw("Low ridge",Keep(new BuildingModel().CabinBank(face==1)),solidSurface,bank);
                bankFaces[face]=bank;
            }
            if(bankFaces[1-face]) bankFaces[1-face].gameObject.SetActive(false);
            bankFaces[face].gameObject.SetActive(true);
            visibleCut=stage;
            if(stage<0) return;
            if(!hillCuts[stage])
            {
                var root=Root("Hillside excavation",Town.HillX,Town.HillZ);
                Draw("Cut granite",Keep(new BuildingModel().HillCut(stage)),solidSurface,root);
                hillCuts[stage]=root;
            }
            hillCuts[stage].gameObject.SetActive(true);
        }
    }
}
