using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public static class FisherHutModel
    {
        public static Mesh Build() => Build(4);
        public static Mesh Build(int stage) => new BuildingModel().FisherHut(stage);
    }

    internal sealed partial class BuildingModel
    {
        internal Mesh FisherHut(int stage)
        {
            const float w=.78f,d=.62f,eave=1.48f,rise=.76f;
            if(stage<0 || stage>4) throw new System.ArgumentOutOfRangeException(nameof(stage));
            if(stage==0)
            {
                for(int side=-1;side<=1;side+=2)
                for(int end=-1;end<=1;end+=2)
                {
                    Block(side*w,.16f,Centre+end*d,.06f,.34f,.06f,Pine);
                    Block(side*w,.29f,Centre+end*d,.065f,.05f,.065f,Red);
                }
            }
            else Sill(w,d);
            if(stage>=2) Frame(w,d,eave,rise,stage==2 ? Pine : Trim);
            if(stage>=3) Cladding(w,d,eave,rise,Red,false);
            if(stage==4)
            {
                Shingles(w,d,eave,rise,Dye(0x485961),Trim);
                RearElevation(Kind.Fishery,w,Centre+d);
                // Project the net loft's weather boards over the gable window.
                for(int side=-1;side<=1;side+=2)
                {
                    float z=Centre+side*(d+.109f);
                    Block(0,eave+.49f,z,.54f,.044f,.164f,Bark);
                    for(int end=-1;end<=1;end+=2)
                        Beam(new Vector3(end*.19f,eave+.38f,z-side*.056f),
                            new Vector3(end*.19f,eave+.49f,z+side*.052f),.036f,Heart);
                }
                // Silver herring on the lintel sign, clear of the loft window.
                Block(0,1.31f,-.422f,.79f,.224f,.054f,Spruce);
                Block(0,1.31f,-.454f,.39f,.112f,.055f,Trim);
                for(int side=-1;side<=1;side+=2)
                    Beam(new Vector3(.16f,1.31f,-.454f),new Vector3(.31f,1.31f+side*.073f,-.454f),.055f,Trim);
                Block(-.135f,1.33f,-.487f,.033f,.033f,.014f,Iron);
            }
            // Set the hut west of centre to leave a strip for drying gear.
            for(int i=0;i<vertices.Count;i++) vertices[i]+=Vector3.left*.37f;
            if(stage==4) DryingRack();
            return Join("Fisher hut "+stage);
        }

        void DryingRack()
        {
            for(int end=-1;end<=1;end+=2)
            {
                float z=Centre+end*.68f;
                for(int side=-1;side<=1;side+=2)
                    Log(new Vector3(.94f+side*.38f,0,z),new Vector3(.94f-side*.045f,1.3f,z),.043f,Bark,Heart);
                Block(.94f,.39f,z,.61f,.058f,.07f,Pine);
            }
            Log(new Vector3(.94f,1.19f,-.32f),new Vector3(.94f,1.19f,1.32f),.046f,Pine,Heart);
            // Silver catch hung by the tail beneath the crossbar.
            for(int i=0;i<7;i++)
            {
                float z=.015f+i*.159f;
                float y=.87f-.08f*Roll();
                Beam(new Vector3(.94f,1.23f,z),new Vector3(.94f,y,z),.017f,Heart);
                Log(new Vector3(.94f,y-.17f,z),new Vector3(.94f,y+.08f,z),.057f,Weather(Dye(0xadc2bb)),Slate);
                for(int side=-1;side<=1;side+=2)
                    Beam(new Vector3(.94f,y+.06f,z),new Vector3(.94f,y+.17f,z+.046f*side),.032f,Slate);
            }
            // Diamond mesh stretched over the outward legs, with cork floats.
            Vector3 Knot(int col,int row)=>new(1.015f+.049f*row,1.085f-.115f*row,-.18f+.085f*col);
            for(int row=0;row<7;row++)
            for(int col=row%2;col<=16;col+=2)
            {
                if(row==0) Block(1.015f,1.085f,Knot(col,0).z,.067f,.077f,.09f,col%4==0 ? Ochre : Trim);
                if(col>0) Beam(Knot(col,row),Knot(col-1,row+1),.012f,Tar);
                if(col<16) Beam(Knot(col,row),Knot(col+1,row+1),.012f,Tar);
            }
        }
    }
}
