using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        internal static class WalkingRig
        {
            internal static Vector2 Foot(float phase)
            {
                const float support=.56f;
                if(phase<=support) return new Vector2(Lerp(.158f,-.158f,phase/support),0);
                float t=(phase-support)/(1-support);
                return new Vector2(SmoothStep(-.158f,.158f,t),.074f*Sin(PI*t)*(1.3f-.6f*t));
            }
        }
    }
}
