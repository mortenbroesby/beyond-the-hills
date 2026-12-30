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

    }

    public sealed partial class ValleyWorld
    {
        Transform skiff;
        Vector3 berth;
        Quaternion moored;
        readonly Transform[] ripples=new Transform[4];

        public void MoorSkiff(Vector2 boat,Vector2 facing)
        {
            skiff=Draw("River crossing",Keep(new BuildingModel().RiverSkiff()),solidSurface).transform;
            berth=new Vector3(boat.x,.018f,-boat.y);
            moored=Quaternion.LookRotation(new Vector3(facing.x,0,-facing.y));
            skiff.SetPositionAndRotation(berth,moored);
            ShowSkiff();
        }

        void ShowSkiff()
        {
            if(!skiff) return;
            bool clear=town.SoloJourney && !town.Bridges.Contains(0) && !town.Bridges.Contains(1) && !town.Bridges.Contains(2);
            if(skiff.gameObject.activeSelf!=clear) skiff.gameObject.SetActive(clear);
        }

        public void StageRiver(float seconds,Vector2 boat,Vector2 facing)
        {
            if(!ripples[0])
            {
                var ring=Keep(new BuildingModel().FishingWake());
                for(int i=0;i<ripples.Length;i++)
                    ripples[i]=Draw("Wake",ring,solidSurface).transform;
            }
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
            float motion=1-SmoothStep(0,1,InverseLerp(7,8,seconds));
            var course=Quaternion.LookRotation(new Vector3(facing.x,0,-facing.y));
            skiff.position=new Vector3(boat.x,.018f+.013f*Sin(seconds*2.7f)*motion,-boat.y);
            skiff.rotation=course*Quaternion.Euler(1.5f*Sin(seconds*2.7f)*motion,0,2*Sin(2*seconds)*motion);
            var passenger=walkers[town.Player];
            passenger.Root.position=skiff.TransformPoint(0,.06f-.22f*(1-Cos(83*Deg2Rad)),-.04f);
            passenger.Body.transform.localRotation=course;
            passenger.Model.Pose(0,0,Good.None,0,hold:ResidentRig.Hold.Seated,feed:Vector3.up);
        }

#if VALLEY_PROOF
        internal void CheckShoreCut(bool ashore,bool docked)
        {
            var runa=walkers[town.Player];
            var aboard=skiff.InverseTransformPoint(runa.Root.position);
            if(docked && Vector3.Distance(skiff.position,berth)>.02f)
                throw new System.Exception("Skiff missed the berth");
            if(!ashore)
            {
                if(aboard.y>=0 || Abs(aboard.x)>.01f || Abs(aboard.z)>.05f)
                    throw new System.Exception("Runa left the seated pose before the dissolve");
                return;
            }
            var resident=town.Workers[town.Player];
            if(!skiff.gameObject.activeSelf || town.Rivers.At(resident.X,resident.Z,true).Bank<=0 ||
                Vector3.Distance(runa.Root.position,Ground(resident.X,resident.Z))>.05f ||
                Abs(aboard.z)>.45f || Abs(aboard.x)>1.65f)
                throw new System.Exception("Missing playable shore beside the skiff");
        }
#endif

        public void EndRiver()
        {
            if(skiff) skiff.SetPositionAndRotation(berth,moored);
            foreach(var ring in ripples) if(ring) ring.gameObject.SetActive(false);
            var runa=walkers[town.Player];
            runa.Body.transform.localRotation=Quaternion.LookRotation(runa.Heading);
            Refresh(0,true);
        }
    }
}
