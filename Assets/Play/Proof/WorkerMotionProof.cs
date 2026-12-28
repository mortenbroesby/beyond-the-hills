#if VALLEY_PROOF
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class ResidentRig
    {
        // Only the worker journeys opt in. Each comparison starts a new player.
        internal static bool Rehearse,CorrectHands,LookAtTask;
        float workPhase;
        internal void Stroke(float phase)
        {
            if(workPhase==phase) return;
            workPhase=phase;
            previous=null;
        }

        // Weight moves before the hand. The guide and peg remain fixed in foot space.
        Matrix4x4 WorkTorso(bool saw,float lift)
        {
            float lead=Repeat(workPhase+.055f,1);
            float push=.5f-.5f*Cos(2*PI*lead);
            float drive=1-SmoothStep(0,1,lead/.52f)+SmoothStep(0,1,(lead-.52f)/.22f);
            float weight=saw ? push : drive;
            var hips=new Vector3(Lerp(-.021f,.017f,weight),-.045f-.033f*weight,
                .015f+(saw ? .062f : .039f)*weight);
            var tilt=saw ? new Vector3(24+10*push,14-23*push,-4)
                : new Vector3(15+21*drive,21-29*drive,-7+10*drive);
            var pivot=Vector3.up*.51f;
            return Matrix4x4.TRS(pivot+hips*lift,Quaternion.Euler(tilt*lift),Vector3.one)
                *Matrix4x4.Translate(-pivot);
        }

        sealed partial class Fitted
        {
            internal bool Bracing,Supporting;
            internal Quaternion Board;
            internal Vector3 Watch;
            internal float Attention;

            void Aim()
            {
                if(Attention<=0) return;
                Vector3 neck=World[3].GetColumn(3);
                var direction=World[3].rotation*Vector3.forward;
                var aim=Quaternion.RotateTowards(Quaternion.identity,
                    Quaternion.FromToRotation(direction,Watch-neck),18*Attention);
                var pivot=Matrix4x4.TRS(neck,aim,Vector3.one)*Matrix4x4.Translate(-neck);
                // The fitted neck owns the head, hair and braid, never the shoulders.
                for(int i=3;i<9;i++) World[i]=pivot*World[i];
            }
        }
    }
}
#endif
