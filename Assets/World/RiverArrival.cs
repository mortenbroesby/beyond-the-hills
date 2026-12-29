using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh RiverSkiff()
        {
            // Clinker strakes follow the same narrowing stations as the floorboards.
            const int count=22;
            float Breadth(float t)=>.45f*(1-.96f*t*t);
            Vector3 Rim(float t,int side,int row)=>new Vector3(side*Breadth(t)*(.68f+.08f*row),
                .015f+row*.069f+.14f*t*t,t*1.17f);
            for(int i=0;i<count;i++)
            {
                float a=2f*i/count-1,b=2f*(i+1)/count-1,t=(a+b)*.5f;
                Block(0,.026f+.14f*t*t,t*1.17f,1.35f*Breadth(t),.056f,.108f,Weather(Heart));
                for(int s=-1;s<=1;s+=2)
                    for(int row=0;row<5;row++)
                        Beam(Rim(a,s,row),Rim(b,s,row),row==4 ? .057f : .087f,
                            row==4 ? Trim : row==3 ? Red : row%2==0 ? Bark : Heart);
            }
            for(int s=-1;s<=1;s+=2)
            {
                Block(0,.238f,s*.51f,.70f,.052f,.17f,Pine);
                Beam(new Vector3(s*.23f,.27f,-.79f),new Vector3(s*.29f,.30f,.74f),.025f,Ochre);
                Board(new Vector3(s*.238f,.28f,-.65f),new Vector3(.087f,.024f,.32f),Heart,Quaternion.identity);
            }
            Block(0,.27f,0,.74f,.052f,.21f,Pine);
            return Join("Painted river skiff");
        }

        internal Mesh SealedNote()
        {
            Block(0,0,0,.26f,.022f,.16f,Trim);
            for(int s=-1;s<=1;s+=2)
                Beam(new Vector3(s*.125f,.013f,.073f),new Vector3(0,.013f,-.015f),.007f,Ochre);
            Nodule(new Vector3(0,.015f,-.014f),new Vector3(.031f,.008f,.031f),Red);
            return Join("Signe’s wax seal");
        }

    }

    public sealed partial class ValleyWorld
    {
        Transform skiff,signe,note;
        ResidentRig hostRig;
        readonly Transform[] ripples=new Transform[4];
        public void StageRiver(float seconds,Vector2 boat,Vector2 edge,Vector2 facing)
        {
            if(!skiff)
            {
                skiff=Draw("River crossing",Keep(new BuildingModel().RiverSkiff()),solidSurface).transform;
                signe=Root("Signe at the landing",0,0);
                hostRig=DrawWalker(3,"Signe",signe,out _);
                Shadow(signe,.23f);
                note=Draw("Letter",Keep(new BuildingModel().SealedNote()),solidSurface).transform;
                var ring=Keep(new BuildingModel().FishingWake());
                for(int i=0;i<ripples.Length;i++)
                    ripples[i]=Draw("Wake",ring,solidSurface).transform;
            }
            bool crossing=seconds<17.9f;
            skiff.gameObject.SetActive(crossing);
            signe.gameObject.SetActive(crossing);
            note.gameObject.SetActive(crossing);
            for(int i=0;i<ripples.Length;i++)
            {
                float age=Repeat(seconds*.81f+i*.25f,1);
                var ring=ripples[i];
                float strength=Clamp01(8.7f-seconds);
                ring.gameObject.SetActive(strength>0);
                if(strength<=0) continue;
                var trail=boat-facing.normalized*(.6f+age*1.2f);
                ring.position=new Vector3(trail.x,.024f,-trail.y);
                ring.rotation=Quaternion.LookRotation(new Vector3(facing.x,0,-facing.y));
                ring.localScale=new Vector3(.38f+.5f*age,.55f,.52f+age)*strength*Clamp01((1-age)*5);
            }
            if(crossing)
            {
                float turn=SmoothStep(0,1,InverseLerp(7.58f,8.35f,seconds));
                float leave=SmoothStep(0,1,InverseLerp(8.35f,10.45f,seconds));
                // Tip toward the loaded side, then ease back as her foot reaches land.
                float load=Sin(PI*InverseLerp(0,.52f,leave));
                float push=SmoothStep(0,1,InverseLerp(.25f,.73f,leave));
                var course=Quaternion.LookRotation(new Vector3(facing.x,0,-facing.y));
                skiff.position=new Vector3(boat.x+.09f*push,.018f+.013f*Sin(seconds*2.7f)-.025f*load,-boat.y);
                skiff.rotation=course*Quaternion.Euler(1.5f*Sin(seconds*2.7f),0,2*Sin(2*seconds)-6*load+3*Sin(push*PI));
                var passenger=walkers[town.Player];
                float sit=1-SmoothStep(0,1,InverseLerp(6.7f,7.95f,seconds));
                float fold=83*sit*Deg2Rad;
                // Stand in the footwell just ahead of the bench. Cross the near rail once.
                var deck=skiff.TransformPoint(0,.06f-.22f*(1-Cos(fold)),Lerp(.24f,-.04f,sit));
                var shore=Ground(edge.x-.94f,edge.y);
                float stride=Clamp01(Min(leave,1-leave)*7);
                var foot=Vector3.Lerp(deck,shore,leave);
                foot.y+=.27f*Sin(PI*InverseLerp(.04f,.59f,leave));
                passenger.Root.position=foot;
                passenger.Body.transform.localRotation=Quaternion.Slerp(course,Quaternion.LookRotation(Vector3.left),turn);
                // The two stand opposite each other. Move the paper between their palms.
                signe.position=Ground(edge.x-1.64f,edge.y);
                signe.rotation=Quaternion.LookRotation(Vector3.right);
                float offer=SmoothStep(0,1,InverseLerp(12.8f,14.4f,seconds));
                float take=SmoothStep(0,1,InverseLerp(14.5f,15.6f,seconds));
                float reach=SmoothStep(0,1,InverseLerp(13.45f,14.4f,seconds));
                var from=new Vector3(0,.60f+.052f*offer,.19f+.16f*offer);
                var to=new Vector3(0,.652f+.036f*take,.35f-.15f*take);
                hostRig.Pose(0,0,Good.None,0,hold:ResidentRig.Hold.Feed,
                    feed:Vector3.Lerp(from,new Vector3(0,.41f,.15f),take));
                note.position=Vector3.Lerp(signe.TransformPoint(from),foot+Vector3.up*to.y+Vector3.left*to.z,reach);
                note.rotation=Quaternion.Euler(-14+28*take,90,0);
                if(seconds>=13.45f)
                {
                    passenger.Model.Pose(0,0,Good.None,0,hold:ResidentRig.Hold.Feed,
                        feed:Vector3.Lerp(new Vector3(0,.43f,.15f),to,reach),smile:take);
                    return;
                }
                if(sit>0)
                {
                    passenger.Model.Pose(0,0,Good.None,0,hold:ResidentRig.Hold.Seated,feed:Vector3.up*sit);
                    return;
                }
                passenger.Model.Pose(Repeat(leave*2,1),stride,Good.None,0,idle:(seconds,1-stride));
                return;
            }
        }

#if VALLEY_PROOF
        internal void CheckSideLanding(int step)
        {
            var runa=walkers[town.Player];
            var aboard=skiff.InverseTransformPoint(runa.Root.position);
            var toward=signe.position-runa.Root.position;
            if(step==61 && Abs(Vector3.Dot(skiff.forward,toward.normalized))>.45f)
                throw new System.Exception("Bow points at Signe");
            if(step==81 && (Abs(aboard.z)>.44f || Abs(aboard.x)<.31f ||
                Vector3.Dot(runa.Body.transform.forward,toward.normalized)<.85f))
                throw new System.Exception("Expected a sideways crossing beside the bench");
            if(step==120 && (town.Rivers.At(runa.Root.position.x,-runa.Root.position.z,true).Bank<=0 ||
                Abs(toward.magnitude-.7f)>.05f))
                throw new System.Exception("Missing the dry handoff");
        }
#endif

        public void EndRiver()
        {
            if(skiff) skiff.gameObject.SetActive(false);
            if(signe) signe.gameObject.SetActive(false);
            if(note) note.gameObject.SetActive(false);
            foreach(var ring in ripples) if(ring) ring.gameObject.SetActive(false);
            Refresh(0,true);
        }
    }
}
