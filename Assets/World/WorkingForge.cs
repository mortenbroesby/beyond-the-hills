using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        readonly Dictionary<ForgePart,Mesh> forgeMeshes=new();
        readonly Dictionary<Transform,ForgeRig> forges=new();

        MeshRenderer ForgeDraw(ForgePart part,Transform parent)
        {
            if(!forgeMeshes.TryGetValue(part,out var mesh))
            {
                mesh=Keep(new BuildingModel().ForgePiece(part));
                forgeMeshes.Add(part,mesh);
            }
            return Draw(part.ToString(),mesh,part is ForgePart.Stores or ForgePart.Lid or ForgePart.Bar or ForgePart.OrePair ? figureWood : solidSurface,parent);
        }

        MeshRenderer FitApron(Transform body,Vector3 scale)
        {
            var apron=ForgeDraw(ForgePart.Apron,body);
            apron.transform.localScale=scale;
            var panel=ForgeDraw(ForgePart.Skirt,apron.transform);
            panel.transform.localPosition=BuildingModel.ApronHinge;
            return apron;
        }

        static void PoseApron(Transform apron,ForgeRig forge)
        {
            float angle=forge.Manual ? Lerp(29,50,InverseLerp(.05f,.12f,forge.Foot)) : 5;
            apron.GetChild(0).localRotation=Quaternion.Euler(-angle,0,0);
        }

        sealed class ForgeRig
        {
            internal readonly Transform[] OrePairs=new Transform[3];
            internal Transform Lid,Bar,Beam,Pedal,Wheel,Crank,Gear,Pulley,Motor,Pin,Sleeve,Tongs,Fire;
            internal readonly Transform[] Sparks=new Transform[7];
            internal float Time,Stroke,Foot;
            internal Worker Operator;
            internal bool Manual,Initialized;
        }

        static readonly Vector3 Fulcrum=BuildingModel.ForgePoint(-1.36f,1.64f,.46f);
        static readonly Vector3 SmithStand=new Vector3(.866f,.055f,.147f);
        static readonly Vector3 Billet=new Vector3(BuildingModel.AnvilX*.42f,.577f,.147f);

        static Vector3 TongGrip(ForgeRig forge) =>
            Quaternion.Inverse(Quaternion.LookRotation(Vector3.left))*
            (forge.Tongs.localPosition+new Vector3(.569f,.01f,0)-SmithStand);

        ForgeRig InstallForge(Transform house,Site site)
        {
            var f=new ForgeRig();
            Transform Fit(ForgePart part,Vector3 position)
            {
                var t=ForgeDraw(part,house).transform;
                t.localPosition=position;
                return t;
            }
            Fit(ForgePart.Stores,Vector3.zero);
            f.Lid=Fit(ForgePart.Lid,new Vector3(.84f,.356f,-.655f));
            for(int i=0;i<f.OrePairs.Length;i++)
                f.OrePairs[i]=Fit(ForgePart.OrePair,new Vector3(-1.014f+i*.174f,.25f,-.86f));
            f.Bar=Fit(ForgePart.Bar,new Vector3(.84f,.302f,-.86f));
            f.Beam=Fit(ForgePart.Beam,Fulcrum);
            f.Tongs=Fit(ForgePart.Tongs,Billet);
            f.Fire=Fit(ForgePart.Fire,Vector3.zero);
            f.Pin=Fit(ForgePart.Pin,Vector3.zero);
            f.Sleeve=Fit(ForgePart.Sleeve,Vector3.zero);
            for(int i=0;i<f.Sparks.Length;i++) f.Sparks[i]=Fit(ForgePart.Spark,Billet);
            bool water=town.ForgeWheel(site);
            if(!water) f.Pedal=Fit(ForgePart.Pedal,new Vector3(-1.008f,.101f,.519f));
            if(water || site.Motor || site.Adapter)
            {
                f.Crank=Fit(ForgePart.Crank,new Vector3(-1.008f,.437f,.147f));
                Fit(ForgePart.Bearings,Vector3.zero);
                if(water)
                {
                    f.Wheel=Fit(ForgePart.Wheel,new Vector3(-1.823f,.793f,.147f));
                    f.Gear=Fit(ForgePart.Gear,f.Crank.localPosition);
                }
                if(site.Motor)
                {
                    // Mount the belt outboard of the river gear on a shared shaft.
                    var offset=water ? Vector3.left*.092f : Vector3.zero;
                    Fit(ForgePart.Belt,Vector3.zero);
                    Fit(ForgePart.Straps,offset);
                    f.Motor=Fit(ForgePart.Motor,new Vector3(-1.162f,.376f,.68f)+offset);
                    f.Pulley=Fit(ForgePart.Pulley,f.Crank.localPosition+offset);
                }
            }
            forges.Add(house,f);
            return f;
        }

#if VALLEY_PROOF
        internal void CheckForgePose(int site,bool active,bool impact)
        {
            var f=forges[houses[site]];
            if(f.Tongs.gameObject.activeSelf!=active || f.Sparks[0].gameObject.activeSelf!=impact)
                throw new System.Exception("Forge work or impact phase");
            int count=0;
            foreach(var actor in walkers)
            {
                if(!actor.Apron || !actor.Apron.gameObject.activeSelf) continue;
                count++;
                if(actor.Resident!=f.Operator || actor.Hammer.enabled) throw new System.Exception("Wrong smith");
                for(int i=0;i<2;i++)
                {
                    var grip=actor.Body.transform.TransformPoint(actor.Model.Palm(i));
                    var target=f.Tongs.TransformPoint(new Vector3(.569f,.01f,i==0 ? -.054f : .054f));
                    if(Vector3.Distance(grip,target)>.018f) throw new System.Exception("Lost tong grip");
                }
            }
            if(count!=(active ? 1 : 0)) throw new System.Exception("Forge apron count");
        }
#endif
        void RunForge(Transform house,Site site,bool reduced)
        {
            if(!forges.TryGetValue(house,out var f)) f=InstallForge(house,site);
            for(int i=0;i<f.OrePairs.Length;i++) f.OrePairs[i].gameObject.SetActive(site.ForgeOre>i*2);
            f.Lid.localRotation=Quaternion.Euler(site.ForgeOutput ? 83 : 0,0,0);
            f.Bar.gameObject.SetActive(site.ForgeOutput);
            var smith=town.FurnaceOperator(site);
            if(f.Initialized && smith==null && f.Operator==null) return;
            f.Initialized=true;
            bool working=smith!=null;
            bool electric=working && site.Motor && town.MotorRunning(site);
            bool powered=electric || working && site.Adapter && town.AdapterRunning(site);
            f.Manual=!powered && !f.Wheel;
            if(f.Operator!=smith)
            {
                f.Operator=smith;
                // Let the smith walk in from the gate before engaging the clutch.
                // A restored scene has no journey to interpolate.
                f.Time=working && workDelta>0 && !reduced ? -.44f : 0;
            }
            const float impact=1.525f;
            float previous=f.Time;
            if(reduced) f.Time=0;
            else if(working) f.Time=(f.Time+workDelta*(powered ? 1.5f : 1))%2;
            float t=!working ? 0 : reduced ? .84f : Max(0,f.Time);
            if(working && previous<impact && t>=impact)
                TradeContact(TradeSound.Anvil,new Vector2(site.X,site.Z),site);
            float lift=SmoothStep(0,1,InverseLerp(.09f,1.13f,t));
            float drop=InverseLerp(1.265f,impact,t);
            float rebound=InverseLerp(impact,1.655f,t);
            f.Stroke=lift-drop*drop+.076f*4*rebound*(1-rebound);
            f.Beam.localRotation=Quaternion.AngleAxis((f.Manual ? 13.2f : 21.2f)*f.Stroke,Vector3.forward);
            float turn=t*180;
            if(f.Crank) f.Crank.localRotation=Quaternion.Euler(f.Manual ? 0 : -turn,0,0);
            // The unused drive freewheels on the common shaft.
            if(f.Motor)
            {
                f.Pulley.localRotation=electric ? f.Crank.localRotation : Quaternion.identity;
                f.Motor.localRotation=Quaternion.Euler(electric ? -turn*3 : 0,0,0);
            }
            if(f.Gear) f.Gear.localRotation=powered ? Quaternion.identity : f.Crank.localRotation;
            if(f.Wheel) f.Wheel.localRotation=Quaternion.Euler((powered ? 0 : turn)-10,0,0);
            if(f.Pedal)
            {
                f.Pedal.localRotation=Quaternion.Euler(f.Manual ? 3.5f-7.5f*f.Stroke : 0,0,0);
                f.Foot=(f.Pedal.localPosition+f.Pedal.localRotation*new Vector3(1.786f,.046f,-.469f)).y-SmithStand.y;
            }
            var lower=f.Manual ? f.Pedal.localPosition+f.Pedal.localRotation*Vector3.back*.372f :
                f.Crank.localPosition+f.Crank.localRotation*Vector3.up*.095f;
            var upper=Fulcrum+f.Beam.localRotation*Vector3.left*.4368f;
            f.Pin.localPosition=upper;
            f.Sleeve.localPosition=lower;
            f.Sleeve.localRotation=f.Pin.localRotation=Quaternion.FromToRotation(Vector3.up,upper-lower);
            f.Sleeve.localScale=f.Pin.localScale=new Vector3(1,f.Manual ? 1.77f : 1.04f,1);
            f.Fire.gameObject.SetActive(working);
            f.Tongs.gameObject.SetActive(working && f.Time>=0);
            // Advance the iron under the head while it is clear of the anvil.
            f.Tongs.localPosition=Billet+Vector3.right*(.036f*f.Stroke);
            for(int i=0;i<f.Sparks.Length;i++)
            {
                var spark=f.Sparks[i];
                float age=t-impact-i*.003f, life=.142f+.019f*(i%4);
                bool flash=age>=0 && age<life;
                spark.gameObject.SetActive(flash);
                if(!flash) continue;
                float sign=i%2==0 ? 1 : -1;
                spark.localPosition=Billet+new Vector3(sign*(.102f+age*(1.04f+.21f*(i%3))),
                    .017f+age*(.91f+.28f*(i%4)-4.5f*age),-.053f-age*(.2f+i*.12f));
                spark.localRotation=Quaternion.Euler(0,0,-sign*(31+age*400));
                spark.localScale=Vector3.one*(1-age*age/(life*life));
            }
        }
    }
}
