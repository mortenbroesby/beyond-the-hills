using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Only presentation history. The worker and shelf remain the sole
        // owners of the item on either side of each handoff.
        sealed class FoodTrip
        {
            public MeshRenderer Frame;
            public bool Empty;
            public Good Loaded;
            public float Lift,Distance,Transfer;
            public Vector3 Board,Stand,Along,Previous;
            public float Dock;
            public Quaternion PickupRotation;
        }

        Mesh foodCartFrame;
        const float LiftTime=.4f;
        static readonly Vector3 CartBed=new(0,.244f,.54f);

        // Park parallel to the rack so the porter can reach across the
        // near wheel without pushing the axle through the building.
        void DockAtShelf(FoodTrip trip,Worker w)
        {
            foreach(var shelf in shelves)
            {
                var site=shelf.Site;
                if(trip.Empty)
                {
                    if(shelf.Input || shelf.Count==0 || site.X!=w.PickupX || site.Z!=w.PickupZ) continue;
                }
                else if(w.Task==Work.Back)
                {
                    if(site.Kind!=Kind.Hall || shelf.Input!=(town.Available(Good.Bread)<2)) continue;
                }
                else if(!shelf.Input || site!=town.Sites[w.SiteIndex]) continue;
                var board=shelf.Board;
                bool side=site.Kind==Kind.Bakery && shelf.Input;
                var outward=side ? board.forward : -board.forward;
                trip.Along=(side || (shelf.Input && site.Kind!=Kind.Hall) ? -1 : 1)*board.right;
                if(trip.Empty)
                {
                    var item=shelf.Pieces[shelf.Count-1].transform;
                    trip.Board=item.position;
                    trip.PickupRotation=item.rotation;
                }
                else
                    trip.Board=board.TransformPoint(Vector3.up*.352f)-Vector3.up*SolidLoad(w.Cargo).bounds.min.y;
                var feet=trip.Board+outward*.41f-trip.Along*.45f;
                trip.Stand=Ground(feet.x,-feet.z);
                return;
            }
            trip.Dock=0;
        }

        void UpdateFoodCart(Walker actor,bool active,bool reduced,ref float bend,ref Vector3 hands)
        {
            var w=actor.Resident;
            var trip=actor.Food;
            if(!active)
            {
                if(trip.Frame.enabled && trip.Loaded!=Good.None && w.Cargo==Good.None && workDelta>0)
                    CartSound(actor,false);
                trip.Frame.enabled=false;
                trip.Dock=MoveTowards(trip.Dock,0,workDelta*2);
                actor.Root.position=Vector3.Lerp(actor.Root.position,trip.Stand,SmoothStep(0,1,trip.Dock));
                trip.Empty=false;
                trip.Loaded=Good.None;
                trip.Distance=trip.Lift=trip.Transfer=0;
                return;
            }
            if(trip==null)
            {
                if(!foodCartFrame) foodCartFrame=Keep(new BuildingModel().Handcart(false));
                actor.Food=trip=new FoodTrip { Frame=Draw("Food handcart",foodCartFrame,figureWood,actor.Root) };
            }
            bool rolling=trip.Frame.enabled;
            trip.Frame.enabled=true;
            if(trip.Empty && w.Cargo!=Good.None && trip.Dock>0 && workDelta>0 && workDelta<LiftTime)
                trip.Lift=LiftTime;
            trip.Empty=w.Task==Work.FetchFood;
            trip.Loaded=w.Cargo;
            float previousTransfer=trip.Transfer;
            trip.Transfer=0;
            if(reduced) trip.Lift=0;
            if(trip.Lift>0)
            {
                trip.Lift=Max(0,trip.Lift-workDelta);
                trip.Transfer=trip.Lift/LiftTime;
                if(trip.Lift==0) CartSound(actor,false);
            }
            else
            {
                int remaining=w.Path.Count-w.Cursor;
                if(remaining is >0 and <=3 && town.ApproachingFoodGate(w))
                {
                    float ticks=(remaining-1)*9+(w.Steps==0 ? 9 : w.Steps)-(float)town.Fraction;
                    trip.Dock=InverseLerp(20,7,ticks);
                    if(trip.Dock>0) DockAtShelf(trip,w);
                    if(!reduced && !trip.Empty && trip.Dock==1)
                        trip.Transfer=Clamp01(1-ticks/7);
                }
                else
                {
                    // Pull a refused load back onto the bed before leaving
                    // the old bench. A paused refresh keeps both in place.
                    if(!reduced) trip.Transfer=MoveTowards(previousTransfer,0,workDelta/LiftTime);
                    if(trip.Transfer==0) trip.Dock=MoveTowards(trip.Dock,0,workDelta*2);
                }
            }
            float dock=SmoothStep(0,1,trip.Dock);
            actor.Root.position=Vector3.Lerp(actor.Root.position,trip.Stand,dock);
            if(trip.Transfer>0)
            {
                bend=Clamp01(trip.Transfer*5);
                var rotation=Quaternion.LookRotation(trip.Along);
                hands=Quaternion.Inverse(rotation)*(CartLoad(actor,SolidLoad(w.Cargo),rotation)-actor.Root.position);
            }
            float distance=Vector3.Distance(trip.Previous,actor.Root.position);
            trip.Previous=actor.Root.position;
            if(rolling && workDelta>0 && distance<1)
            {
                actor.WheelAngle=Repeat(actor.WheelAngle+distance*Rad2Deg/.18f,360);
                trip.Distance+=distance;
                if(trip.Distance>=1.13f)
                {
                    trip.Distance-=1.13f;
                    CartSound(actor,true);
                }
            }
        }

        Vector3 CartLoad(Walker actor,Mesh load,Quaternion facing)
        {
            var trip=actor.Food;
            var bed=actor.Root.position+facing*(CartBed-Vector3.up*load.bounds.min.y*(load==loaf ? .68f : 1));
            float progress=SmoothStep(0,1,trip.Transfer);
            return Vector3.Lerp(bed,trip.Board,progress)+Vector3.up*(.15f*Sin(PI*progress));
        }

        void PlaceFoodCart(Walker actor,Mesh load,Quaternion facing)
        {
            var trip=actor.Food;
            trip.Frame.transform.localRotation=facing;
            if(!load) return;
            var cargo=actor.Solid.transform;
            float scale=load==loaf ? .68f : 1;
            cargo.localRotation=facing;
            if(load==sheaf && trip.Lift>0)
            {
                float lift=SmoothStep(0,1,trip.Transfer);
                cargo.rotation=Quaternion.Slerp(cargo.rotation,trip.PickupRotation,lift);
                scale=Lerp(1,LandingScale,lift);
            }
            cargo.localScale=Vector3.one*scale;
            cargo.position=CartLoad(actor,load,facing);
        }

        AudioSource workSounds;
        AudioClip wheel,contact;
        bool audible;

        public void SetWorkSounds(bool enabled)
        {
            audible=enabled;
            if(!enabled && workSounds && workSounds.isPlaying) workSounds.Stop();
        }

        float WorkVolume(Vector2 position,Site site) =>
            layout!=null ? (layout.House==site ? 1 : 0) :
            Clamp01(1-Vector2.Distance(position,Centre)/Clamp(Size*1.6f,4,10));

        float WorkGain(Walker actor)
        {
            if(!audible || workDelta<=0 || workDelta>LiftTime) return 0;
            float gain=WorkVolume(actor.Previous,null);
            if(gain<=0) return 0;
            WorkSource();
            return gain;
        }

        AudioSource WorkSource()
        {
            if(!workSounds)
            {
                var source=Root("Work sounds",0,0);
                workSounds=source.gameObject.AddComponent<AudioSource>();
                workSounds.playOnAwake=false;
            }
            return workSounds;
        }

        void CartSound(Walker actor,bool rolling)
        {
            float gain=WorkGain(actor);
            if(gain<=0) return;
            if(rolling && !wheel) wheel=Keep(WoodContact(true));
            if(!rolling && !contact) contact=Keep(WoodContact(false));
#if VALLEY_PROOF
            if(!rolling) contactCount++;
#endif
            workSounds.PlayOneShot(rolling ? wheel : contact,gain*(rolling ? .16f : .45f));
        }

#if VALLEY_PROOF
        internal (float angle,float transfer,Vector3 position) InspectCart(Worker w,bool expect)
        {
            var a=walkers.Find(actor=>actor.Resident==w);
            if((a.Food!=null && a.Food.Frame.enabled)!=expect || (a.Wheels && a.Wheels.enabled)!=expect ||
                a.Solid.enabled!=(w.Cargo!=Good.None)) throw new System.Exception("Cart, wheels or cargo visibility");
            if(expect && w.Cargo!=Good.None && a.Food.Transfer==0 &&
                (a.Food.Frame.transform.InverseTransformPoint(a.Solid.transform.position)+
                Vector3.up*a.Filter.sharedMesh.bounds.min.y*a.Solid.transform.localScale.y-CartBed).sqrMagnitude>.0001f)
                throw new System.Exception("Load above or through the cart bed");
            return (a.WheelAngle,a.Food?.Transfer ?? 0,a.Solid.transform.position);
        }

        internal void CheckCartGrip(Worker w)
        {
            var a=walkers.Find(actor=>actor.Resident==w);
            if(!a.Food.Frame.enabled) return;
            var centre=a.Food.Frame.transform.InverseTransformPoint(a.Solid.transform.position);
            float reach=Clamp01(a.Food.Transfer*5);
            for(int i=0;i<2;i++)
            {
                float side=i==0 ? -1 : 1;
                var rail=new Vector3(side*.17f,.54f,.239f);
                var target=Vector3.Lerp(rail,centre+Vector3.right*(side*.126f),reach);
                if(Vector3.Distance(target,a.Model.Palm(i))>.01f)
                    throw new System.Exception("Cart grip "+a.Model.Palm(i)+" expected "+target);
            }
            if(reach>0 && (centre.y>.82f || centre.magnitude>1))
                throw new System.Exception("Cart load out of reach "+centre);
        }

        internal bool CartContactPlayed => contact && workSounds && workSounds.isPlaying && contactCount>0;
        internal int CartContacts => contactCount;
        int contactCount;
#endif

        // A short, damped wooden knock. The wheel has a softer double tap.
        static AudioClip WoodContact(bool rolling)
        {
            const int rate=22050;
            var data=new float[rate/6];
            var noise=new System.Random(41);
            for(int i=0;i<data.Length;i++)
            {
                float t=i/(float)rate;
                if(rolling && t>.056f) t-=.056f;
                float tap=(float)noise.NextDouble()*2-1;
                data[i]=(.38f*Sin(t*(rolling ? 1540 : 970))+.24f*Sin(t*2310)+tap*.35f)*Exp(-t*(rolling ? 68 : 40));
            }
            var clip=AudioClip.Create(rolling ? "Cart rim" : "Cart bed",data.Length,1,rate,false);
            clip.SetData(data,0);
            return clip;
        }
    }
}
