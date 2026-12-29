using UnityEngine;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        // VillageMotion rebuilds these world matrices from the clip each frame.
        // Rotate whole chains about their joints so fingers and hair follow.
        void Converse(float hand,float nod)
        {
            void Bend(int first,int last,Quaternion rotation)
            {
                var world=fitted.World;
                Vector3 pivot=world[first].GetColumn(3);
                var turn=Matrix4x4.TRS(pivot,rotation,Vector3.one)*Matrix4x4.Translate(-pivot);
                for(int i=first;i<=last;i++) world[i]=turn*world[i];
            }

            if(hand>0)
            {
                Bend(10,22,Quaternion.Euler(-24*hand,0,12*hand)); // Right shoulder through thumb.
                Bend(11,22,Quaternion.Euler(-55*hand,-16*hand,0));
                Bend(12,22,Quaternion.Euler(0,0,48*hand));
            }
            if(nod>0) Bend(3,8,Quaternion.Euler(15*nod,0,0)); // Throat through plait.
        }
    }
}
