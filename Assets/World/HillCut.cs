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
            // The unbroken bank covers the raised ground directly behind
            // the yard. Opening the centre exposes the returned lower grade.
            if(!cut)
                Scarp(true,(-2.19f,1.66f,3.54f,.27f,-.21f),(-1.77f,1.48f,3.63f,1.48f,-.19f),
                    (-.99f,1.28f,3.68f,1.98f,-.22f),(.42f,1.34f,3.74f,1.81f,-.19f),
                    (1.45f,1.52f,3.48f,1.66f,-.19f),(2.32f,1.67f,3.36f,.31f,-.27f));
            else
                Scarp(true,(-2.19f,1.66f,3.54f,.27f,-.21f),(-1.77f,1.48f,3.63f,1.48f,-.19f),
                    (-1.42f,1.64f,3.68f,1.48f,-.22f),(-.49f,1.76f,3.74f,1.67f,-.19f),
                    (.47f,1.6f,3.53f,1.21f,-.21f),(.76f,1.49f,3.5f,1.81f,-.2f),
                    (1.45f,1.52f,3.48f,1.66f,-.19f),(2.32f,1.67f,3.36f,.31f,-.27f));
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
                    var sod=new Vector3(x-.5f,1.73f-Abs(x)*.45f,1.63f);
                    Slab(sod,.24f,.62f,.5f,-5+Roll()*10,true);
                    Tuft(sod,.16f,i%4==0);
                }
                foreach(int side in new[]{-1,1})
                for(int i=0;i<6;i++)
                {
                    float x=-.5f+.83f*side,z=.26f+i*.21f;
                    float h=.34f+i*.18f;
                    Slab(new(x,h,z),.23f,.33f,h+.19f,side*7,true);
                    Tuft(new(x,h,z),.13f,i%2==0);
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
                CragSurface(Draw("Low ridge",FitLedge(new BuildingModel().CabinBank(face==1),bank),solidSurface,bank));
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
