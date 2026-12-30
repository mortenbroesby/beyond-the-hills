using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        const int OvenTicks=30;
        enum BatchStep { Waiting, Grinding, Kneading, Baking }

        Mesh dough,meal,pin,stone;
        AudioClip grind,press,oven;

        // Shared by the map and room. Only the simulation owns the input,
        // output and remaining work. No elapsed time is accumulated here.
        sealed class BreadWork
        {
            public Worker Person;
            public BatchStep Step;
            public int Last;
            public float Stroke,Turn;
            public MeshRenderer Drive,Input;
            public Transform Sails;
            public AudioSource Sound;
            public bool Rolling => Step==BatchStep.Kneading;
            public bool Milling => Step==BatchStep.Grinding;
        }

        Shelf Workbench(Site site)
        {
            foreach(var s in shelves)
                if(s.Site==site && s.Work!=null) return s;
            return null;
        }

        int OvenCount(Site site) => ProductionCatalog.Batch(Good.Bread).Yield+
            (site.NextBreadBonus && town.Learned(Study.BatchBaking) ? 1 : 0);

        void PrepareMillstone()
        {
            meal??=Keep(GrainModel.WorkingBatch(true));
            stone??=Keep(new BuildingModel().MovingPart(Kind.Windmill));
        }

        void PrepareBench(Shelf shelf)
        {
            bool mill=shelf.Site.Kind==Kind.Windmill;
            var board=shelf.Board;
            if(mill) PrepareMillstone();
            else
            {
                dough??=Keep(GrainModel.WorkingBatch(false));
                pin??=Keep(new BuildingModel().MovingPart(Kind.Bakery));
            }
            shelf.Work=new BreadWork {
                Drive=Draw(mill ? "Runner stone" : "Rolling pin",mill ? stone : pin,solidSurface,board),
                Input=Draw(mill ? "Ground grain" : "Dough",mill ? meal : dough,solidSurface,board),
                Sails=mill ? board.parent.Find("Sails") : null
            };
        }

        void WorkAtBench(Shelf shelf,bool reduced)
        {
            var work=shelf.Work;
            var site=shelf.Site;
            bool mill=site.Kind==Kind.Windmill;
            var input=mill ? Good.Grain : Good.Flour;
            var person=site.Stores[(int)input]>0 ? town.InsideAtWork(site) : null;
            if(person==null || person.Task!=Work.Processing ||
                person.Product!=(mill ? Good.Flour : Good.Bread)) person=null;
            int ticks=person?.Timer ?? 0;
            var phase=person==null ? BatchStep.Waiting : mill ? BatchStep.Grinding :
                ticks>OvenTicks ? BatchStep.Kneading : BatchStep.Baking;
            bool making=phase is BatchStep.Grinding or BatchStep.Kneading;
            work.Drive.enabled=work.Input.enabled=making;
            if(work.Sound && work.Sound.isPlaying && (work.Person!=person || !audible ||
                WorkVolume(new Vector2(site.GateX,site.GateZ),site)<=0 || phase!=work.Step))
                work.Sound.Stop();
            if(person!=null && work.Person==person && ticks<work.Last)
                BatchSound(new Vector2(site.GateX,site.GateZ),site,work,phase,ticks);
            work.Last=ticks;
            work.Person=person;
            work.Step=phase;
            if(!making) return;
            if(!reduced)
            {
                float remaining=ticks-(float)town.Fraction;
                work.Turn=-remaining*4.75f;
                work.Stroke=Cos(remaining*PI/8);
            }
            var tool=work.Drive.transform;
            var batch=work.Input.transform;
            if(mill)
            {
                work.Sails.localRotation=Quaternion.Euler(0,0,27-work.Turn*.4f);
                tool.localRotation=Quaternion.Euler(0,work.Turn,0);
                tool.localPosition=Vector3.up*.353f;
                tool.localScale=new Vector3(.69f,1,.69f);
                batch.localPosition=Vector3.up*.473f;
                batch.localScale=Vector3.one*.81f;
            }
            else
            {
                float stroke=work.Stroke;
                tool.localScale=Vector3.one*.69f;
                tool.localPosition=new Vector3(0,.477f,.058f*stroke);
                tool.localRotation=Quaternion.Euler(67*stroke,0,0);
                batch.localPosition=Vector3.up*.352f;
                batch.localScale=new Vector3(1,.93f+.07f*Abs(stroke),.91f+.08f*stroke);
            }
        }

        void BatchSound(Vector2 point,Site site,BreadWork work,BatchStep next,int ticks)
        {
            bool loading=next==BatchStep.Baking && work.Rolling;
            if(!loading && (next==BatchStep.Baking || ticks/16==work.Last/16)) return;
            if(!audible || workDelta<=0 || workDelta>.4f) return;
            float gain=WorkVolume(point,site);
            if(gain<=0) return;
            if(!grind)
            {
                grind=Keep(BatchContact(BatchStep.Grinding));
                press=Keep(BatchContact(BatchStep.Kneading));
                oven=Keep(BatchContact(BatchStep.Baking));
            }
            if(!work.Sound)
            {
                work.Sound=work.Drive.gameObject.AddComponent<AudioSource>();
                work.Sound.playOnAwake=false;
            }
            work.Sound.clip=loading ? oven : work.Milling ? grind : press;
            work.Sound.volume=gain*.37f;
            work.Sound.Play();
#if VALLEY_PROOF
            if(site==null) MillSounds++;
            else BatchContacts++;
#endif
        }

        static AudioClip BatchContact(BatchStep phase)
        {
            const int rate=22050;
            var samples=new float[phase==BatchStep.Grinding ? rate*4/5 : rate/4];
            var noise=new System.Random(87);
            float low=0;
            for(int i=0;i<samples.Length;i++)
            {
                float t=i/(float)rate;
                float n=(float)noise.NextDouble()*2-1;
                low=Lerp(low,n,.12f);
                samples[i]=phase switch {
                    BatchStep.Grinding => (.12f*n+.72f*low)*Sin(PI*t/.8f)*(.71f+.28f*Cos(25*t)),
                    BatchStep.Kneading => (.58f*Sin(590*t)+low)*Exp(-29*t),
                    _ => (n*.29f+low)*Sin(PI*t*4)
                };
            }
            var clip=AudioClip.Create(phase.ToString(),samples.Length,1,rate,false);
            clip.SetData(samples,0);
            return clip;
        }

#if VALLEY_PROOF
        internal int BatchContacts { get; private set; }
        internal (float stroke,float turn,Vector3 tool) CheckBatch(Site site,string expected)
        {
            var shelf=Workbench(site);
            var work=shelf.Work;
            bool waiting=expected=="Waiting",baking=expected=="Baking";
            bool driving=!waiting && !baking;
            var input=shelves.Find(s=>s.Site==site && s.Input);
            int stock=site.Stores[(int)(site.Kind==Kind.Bakery ? Good.Flour : Good.Grain)];
            if(waiting && work.Sound && work.Sound.isPlaying) throw new System.Exception("Sound after suspension");
            if(work.Step.ToString()!=expected || (work.Person==null)!=waiting ||
                work.Input.enabled!=driving || work.Drive.enabled!=driving ||
                input.Count+(waiting ? 0 : 1)!=stock)
                throw new System.Exception($"Expected {expected}, saw {work.Step} with {input.Count} of {stock}");
            if(baking && System.Array.FindAll(shelf.Batch,item=>item.enabled).Length!=OvenCount(site))
                throw new System.Exception("Wrong oven count");
            if(layout!=null)
            {
                if(layout.House!=site || operatorAtBench.Person!=work.Person || lastStock.step!=work.Step ||
                    (baking && System.Array.FindAll(roomLoaves,item=>item && item.enabled).Length!=OvenCount(site)))
                    throw new System.Exception("Room and yard disagree");
                if(work.Rolling)
                {
                    var grip=operatorAtBench.Body.InverseTransformPoint(drive.position);
                    var palms=(operatorAtBench.Rig.Palm(0)+operatorAtBench.Rig.Palm(1))*.5f;
                    if(Vector3.Distance(grip,palms)>.01f) throw new System.Exception("Room pin out of reach");
                }
                if(work.Milling && Quaternion.Angle(drive.localRotation,Quaternion.Euler(0,work.Turn,0))>.1f)
                    throw new System.Exception("Indoor millstone");
            }
            if(work.Milling && Quaternion.Angle(work.Sails.localRotation,Quaternion.Euler(0,0,27-work.Turn*.4f))>.1f)
                throw new System.Exception("Sail angle");
            if(work.Rolling)
            {
                var a=walkers.Find(actor=>actor.Resident==work.Person);
                var tool=a.Body.transform.InverseTransformPoint(work.Drive.transform.position);
                for(int i=0;i<2;i++)
                    if(Vector3.Distance(a.Model.Palm(i),tool+Vector3.right*(i==0 ? -.237f : .237f))>.01f)
                        throw new System.Exception("Outside pin out of reach "+tool+" palm "+a.Model.Palm(i));
            }
            return (work.Stroke,work.Turn,work.Drive.transform.position);
        }

#endif
    }
}
