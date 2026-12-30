using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Service
        {
            public Worker Person;
            public Transform Plane;
            public MeshRenderer Steam,Barrel;
            public bool Lit;
            public float Approach;
            public int Remaining;
            public bool Cutting;
        }

        readonly Dictionary<Transform,Service> services=new();

        void ShowService(int index,Site site,bool reduced)
        {
            if(!site.Complete || site.Kind is not (Kind.Carpenter or Kind.School or Kind.Tavern or Kind.Sauna)) return;
            var house=houses[index];
            bool known=services.TryGetValue(house,out var service);
            if(!known)
            {
                services.Add(house,service=new Service());
                if(site.Kind==Kind.Carpenter)
                {
                    if(!benchPlane) benchPlane=Keep(new BuildingModel().BenchPlane());
                    service.Plane=Draw("Joiner's plane",benchPlane,figureWood,house).transform;
                }
            }
            if(site.Kind==Kind.Sauna)
            {
                ShowSauna(site,house,service,reduced,known);
                return;
            }
            var person=town.InsideAtWork(site);
            var point=new Vector2(site.GateX,site.GateZ);
            if(site.Kind==Kind.Carpenter)
            {
                // Thirty ticks to push, lift and return. A powered bench uses the same work timer.
                int remaining=person?.Timer ?? 0;
                if(service.Person!=person) service.Approach=0;
                if(person!=null)
                    service.Approach=!known || reduced ? 1 : MoveTowards(service.Approach,1,workDelta*4);
                int tick=(30-remaining%30)%30;
                bool cutting=tick>=5 && tick<17;
                float phase=person==null || reduced || service.Approach<1 ? 0 : (tick+(float)town.Fraction)/30;
                float back=InverseLerp(.58f,.95f,phase);
                float stroke=SmoothStep(0,1,phase/.51f)-SmoothStep(0,1,back);
                service.Plane.localPosition=new Vector3(.13f-.26f*stroke,.826f+.018f*Sin(PI*back),BuildingModel.JoineryDepth);
                if(!reduced && service.Approach>=1 && cutting && !service.Cutting &&
                    service.Person==person && remaining<service.Remaining)
                    TradeContact(TradeSound.Plane,point,site);
                service.Remaining=remaining;
                service.Cutting=cutting;
            }
            else if(known && service.Person==null && person!=null)
                TradeContact(site.Kind==Kind.School ? TradeSound.Page : TradeSound.Table,point,site);
            service.Person=person;
        }

#if VALLEY_PROOF
        internal void CheckStudy(bool active)
        {
            if(!schoolLamp || schoolLamp.activeInHierarchy!=active) throw new System.Exception("Study lamp");
        }

        internal void CheckPlane(int index,bool active)
        {
            var service=services[houses[index]];
            if((service.Person!=null)!=active) throw new System.Exception("Joiner presence");
            if(!active) return;
            var actor=walkers.Find(a=>a.Resident==service.Person);
            if(Abs(houses[index].InverseTransformPoint(actor.Root.position).y-.2465f)>.005f)
                throw new System.Exception("Feet off the work floor");
            if(actor.Solid.enabled || actor.Bundle.enabled) throw new System.Exception("Duplicate plank");
            for(int i=0;i<2;i++)
            {
                var hand=actor.Body.transform.TransformPoint(actor.Model.Palm(i));
                var grip=service.Plane.TransformPoint(new Vector3(i==0 ? -.064f : .064f,.069f,0));
                if(Vector3.Distance(hand,grip)>.02f) throw new System.Exception("Plane hand "+i+" "+Vector3.Distance(hand,grip));
            }
        }
#endif
    }
}
