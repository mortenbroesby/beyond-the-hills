using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        const int BindTicks=12, KnotTicks=6;
        Mesh looseStalks;
        AudioClip cutStraw,tieStraw;

        bool Reaping(Worker w) => w.Task==Work.Harvest && w.Steps==0 &&
            town.Sites[w.SiteIndex].Field[w.Field].Crop.Grain() &&
            town.Sites[w.SiteIndex].BedAt(w.Field)==(w.X,w.Z);

        // Only the simulation can award the sheaf. Until then this is the
        // standing crop in a different pose, including after a restore.
        void GatherStalks(Walker actor,bool reduced,out Vector3 feed,out float bend)
        {
            var w=actor.Resident;
            bool tied=w.Timer<=KnotTicks;
            float left=w.Timer-(float)town.Fraction;
            float close=reduced ? (tied ? 1 : .35f) : SmoothStep(0,1,InverseLerp(BindTicks,KnotTicks,left));
            float raise=reduced ? (tied ? .7f : 0) : SmoothStep(0,1,InverseLerp(KnotTicks,0,left));
            bend=Lerp(.85f,0,raise);
            // Half the distance between the palms, height and forward reach.
            feed=Vector3.Lerp(new Vector3(Lerp(.22f,.055f,close),.31f,.355f),
                new Vector3(.17f,.626f,.245f)*actor.Model.Stature,raise);
            if(!looseStalks) looseStalks=Keep(GrainModel.Sheaf(false));
            actor.Filter.sharedMesh=tied ? sheaf : looseStalks;
            actor.Solid.transform.localScale=new Vector3(1,1,Lerp(2.35f,1,close));
        }

        void HarvestSound(Walker actor)
        {
            int before=actor.HarvestTimer,now=actor.Resident.Timer;
            bool knot=before>KnotTicks && now<=KnotTicks;
            if(!knot && !(before>BindTicks && now<=BindTicks)) return;
            float gain=WorkGain(actor);
            if(gain<=0) return;
            if(!cutStraw)
            {
                cutStraw=Keep(Straw(false));
                tieStraw=Keep(Straw(true));
            }
            workSounds.PlayOneShot(knot ? tieStraw : cutStraw,gain*.42f);
#if VALLEY_PROOF
            HarvestContacts++;
#endif
        }

        // Dry, irregular friction. The short second pull tightens the cord.
        static AudioClip Straw(bool knot)
        {
            const int rate=22050;
            var samples=new float[rate/5];
            var random=new System.Random(knot ? 12 : 29);
            float last=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)samples.Length;
                float noise=(float)random.NextDouble()-.5f;
                float envelope=knot ? Exp(-18*t)+(t>.32f ? .75f*Exp(-14*(t-.32f)) : 0) : Sin(PI*t)*(1-t);
                samples[i]=(noise-.8f*last)*envelope*(.75f+.25f*Sin(103*t));
                last=noise;
            }
            var clip=AudioClip.Create(knot ? "Twine" : "Cut straw",samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

#if VALLEY_PROOF
        internal int HarvestContacts { get; private set; }

        internal void CheckCarrot(Worker w,bool picked)
        {
            var a=walkers.Find(actor=>actor.Resident==w);
            if(a.ShowingGrain || HarvestContacts!=0 || a.Solid.enabled!=picked ||
                (picked ? a.Filter.sharedMesh!=carrots || w.Produce!=Crop.Carrot :
                !a.Hammer.enabled || a.ToolFilter.sharedMesh!=hoe || fields[1].Rows[0].stage!=10))
                throw new System.Exception("Carrots need a hoe and a basket");
        }

        internal Vector3 CheckHarvest(Worker w,int phase)
        {
            var a=walkers.Find(actor=>actor.Resident==w);
            var row=fields[1].Rows[0];
            bool gathering=phase==1 || phase==2;
            if(row.lastRow!=(phase==0) || (row.stage==0)!=gathering || (row.stage==CutGrain)!=(phase==3) || a.Hammer.enabled!=(phase==0) ||
                a.Solid.enabled!=(gathering || phase==3) || a.Bundle.enabled ||
                (phase==0 && a.ToolFilter.sharedMesh!=sickle) ||
                (gathering && a.Filter.sharedMesh!=(phase==1 ? looseStalks : sheaf)) ||
                (phase==3 && (w.Cargo!=Good.Grain || !w.CarriesSeed || a.Filter.sharedMesh!=sheaf)) ||
                (phase!=3 && w.Cargo!=Good.None))
                throw new System.Exception($"Harvest visual {phase} stage {row.stage} task {w.Task} timer {w.Timer}");
            if(!gathering) return default;
            var centre=a.Body.transform.InverseTransformPoint(a.Solid.transform.position);
            if(Vector3.Distance(centre,(a.Model.Palm(0)+a.Model.Palm(1))*.5f)>.061f)
                throw new System.Exception("Stalks outside hands");
            if(a.Body.transform.forward!=Vector3.back) throw new System.Exception("Lost harvest bearing");
            return centre;
        }
#endif
    }
}
