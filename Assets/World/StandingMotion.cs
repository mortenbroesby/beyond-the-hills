using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        // A slow change of support runs independently of the cast's breathing
        // clip. Linger over one leg before shifting back. Both boots stay put.
        void Settle(float seconds,float amount)
        {
            var world=fitted.World;
            float phase=seconds*.74f+.58f*Sin(seconds*.39f);
            float support=SmoothStep(-1,1,.5f+.5f*Sin(phase))*amount;
            float shift=.024f*support;
            var lean=Quaternion.Euler(1.7f*amount*Sin(seconds*1.41f),3.2f*support,2.1f*support);
            Vector3 hips=world[0].GetColumn(3);
            var torso=Matrix4x4.TRS(hips+Vector3.right*shift,lean,Vector3.one)*Matrix4x4.Translate(-hips);
            for(int i=0;i<world.Length;i++)
            {
                if(i==24 || i==42)
                {
                    Vector3 ankle=world[i+2].GetColumn(3);
                    Vector3 thigh=world[i].GetColumn(3);
                    var tilt=Quaternion.FromToRotation(thigh-ankle,torso.MultiplyPoint3x4(thigh)-ankle);
                    var leg=Matrix4x4.TRS(ankle,tilt,Vector3.one)*Matrix4x4.Translate(-ankle);
                    world[i]=leg*world[i];
                    world[i+1]=leg*world[i+1];
                    i+=2; // The ankle keeps its original position and orientation.
                }
                else world[i]=torso*world[i];
            }
        }
    }
}
