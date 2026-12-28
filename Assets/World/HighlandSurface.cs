using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        bool classic,lastClassic;
        int landRevision;
        public bool Sculpted => town.Hillside && !classic;
        const int Reach=21;

        public void ToggleRelief()
        {
            if(!town.Hillside) return;
            classic=!classic;
            StreamLandscape();
            Focus(Centre.x,Centre.y);
        }

        bool InUplands(float x,float z) =>
            Abs(x-town.HighlandX)<Reach && Abs(z-town.HighlandZ)<Reach;

        // A monotone cubic rounds a crest without overshooting either end.
        // Leave the outer row linear so the fine and coarse patches meet.
        static float Ridge(float a,float b,float c,float d,float t)
        {
            static float Tangent(float l,float r) => l*r<=0 ? 0 : 2*l*r/(l+r);
            // The steepest span has an upper lip and a narrow foot. Keep
            // quarter steps on either side grassy and expose the central face.
            float drop=Abs(c-b);
            if(drop>1)
            {
                float shoulder=t<.5f ? t*.13f : 1-(1-t)*.13f;
                t=Lerp(t,t==.5f ? .5f : shoulder,Clamp01(drop-1));
            }
            float s=1-t;
            return b+(c-b)*t*t*(3-2*t)+s*t*(s*Tangent(b-a,c-b)-t*Tangent(c-b,d-c));
        }

        float SurfaceNode(int i,int j)
        {
            float x=i/(float)DetailSteps,z=j/(float)DetailSteps;
            int a=FloorToInt(x),b=FloorToInt(z);
            float u=x-a,v=z-b;
            if(u==0 && v==0) return .4f*town.Rise(a,b);
            if(!InUplands(x,z))
                return .4f*Lerp(Lerp(town.Rise(a,b),town.Rise(a+1,b),u),
                    Lerp(town.Rise(a,b+1),town.Rise(a+1,b+1),u),v);
            float Row(int k) => Ridge(town.Rise(a-1,k),town.Rise(a,k),town.Rise(a+1,k),town.Rise(a+2,k),u);
            return .4f*Ridge(Row(b-1),Row(b),Row(b+1),Row(b+2),v);
        }

        // Match the triangles that the camera actually sees, even between samples.
        float HighlandHeight(float x,float z)
        {
            x*=DetailSteps;
            z*=DetailSteps;
            int i=FloorToInt(x),j=FloorToInt(z);
            float u=x-i,v=z-j;
            if(u==0 && v==0) return SurfaceNode(i,j);
            float right=SurfaceNode(i+1,j),top=SurfaceNode(i,j+1);
            return u+v<=1 ? (1-u-v)*SurfaceNode(i,j)+u*right+v*top :
                (u+v-1)*SurfaceNode(i+1,j+1)+(1-u)*top+(1-v)*right;
        }

        void RebuildHighlands()
        {
            landRevision=town.LandRevision;
            originX=int.MinValue;
            if(preview) Destroy(preview.gameObject);
            preview=null;
            foreach(var grove in groves) Settle(grove.root);
            foreach(var grove in parked.Values) Settle(grove.root);
            for(int i=0;i<stages.Count;i++)
                if(lastClassic!=classic || i<town.Sites.Count && town.Sites[i].Kind is Kind.Cottage or Kind.FamilyCottage)
                    stages[i]=(-1,null);
            if(lastClassic!=classic)
            {
                lastClassic=classic;
                InvalidateSlopePaths();
            }

            void Settle(Transform root)
            {
                var p=root.position;
                if(InUplands(p.x,-p.z) && BankDistance(p.x,-p.z)>1)
                    root.position=Ground(p.x,-p.z);
            }
        }
    }
}
