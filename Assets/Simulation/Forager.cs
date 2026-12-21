using System;
using System.Collections.Generic;

namespace Hills
{
    [Serializable]
    public sealed class BerryPatch
    {
        public const int Ripen=2400;
        public int X,Z,Age;
        public bool Ripe => Age>=Ripen;
    }

    public partial class Town
    {
        public int Berries;
        public const int PatchLimit=3;

        // Faces survive a departure that changes the worker list indices.
        public Worker Forager(Site hut) => hut.ForagerFace<0 ? null : Workers.Find(w=>w.Face==hut.ForagerFace);

        public bool IsForager(Worker w)
        {
            foreach(var s in Sites)
                if(s.Kind==Kind.Forager && s.ForagerFace==w.Face) return true;
            return false;
        }

        public bool CanForage(int i) => i>=0 && i<Workers.Count && i!=Controlled &&
            !Workers[i].Adventurer && Workers[i].Task!=Work.Studying && !Travelling(Workers[i]) &&
            !IsForager(Workers[i]);

        public bool AssignForager(int site,int i)
        {
            if(site<=0 || site>=Sites.Count || !CanForage(i)) return false;
            Site hut=Sites[site];
            if(hut.Kind!=Kind.Forager || !hut.Complete || hut.Suspended) return false;
            Worker prior=Forager(hut);
            if(prior!=null && prior.Task==Work.Forage) prior.GoHome();
            hut.ForagerFace=Workers[i].Face;
            return true;
        }

        void ReleaseHut(Worker w)
        {
            foreach(var hut in Sites)
                if(hut.ForagerFace==w.Face) hut.ForagerFace=-1;
        }

        public int WaitingBaskets(Site hut)
        {
            int count=hut.Baskets;
            foreach(var w in Workers)
                if(w.Task==Work.Recover && w.Product==Good.None && w.PickupX==hut.X && w.PickupZ==hut.Z+1)
                    count++;
            return count;
        }

        void CollectBaskets()
        {
            int post=PostIndex;
            foreach(var hut in Sites)
            {
                if(hut.Baskets==0) continue;
                bool staffed=post>=0 && Sites[post].Complete && !Sites[post].Suspended &&
                    Workers.Exists(w=>IsHauler(w) && !IsForager(w) && w.Task!=Work.Studying);
                foreach(var carrier in Workers)
                {
                    if(carrier.Task!=Work.Idle || IsForager(carrier) || (staffed && !IsHauler(carrier))) continue;
                    // Transfer custody to a standard pickup. No material product means a berry basket.
                    carrier.Task=Work.Recover;
                    carrier.Product=Good.None;
                    carrier.PickupX=hut.X;
                    carrier.PickupZ=hut.Z+1;
                    carrier.Revision=-1;
                    carrier.Status="Collecting berries";
                    hut.Baskets--;
                    break;
                }
            }
        }

        void StaffForagers()
        {
            for(int i=1;i<Sites.Count;i++)
            {
                var hut=Sites[i];
                if(hut.Kind!=Kind.Forager || !hut.Complete || hut.Suspended) continue;
                if(DayTick>=NightTick) { hut.Status="Resting until dawn"; continue; }
                Worker w=Forager(hut);
                if(w==null)
                {
                    for(int j=0;j<Workers.Count;j++)
                        if(Workers[j].Task==Work.Idle && CanForage(j) && !IsHauler(Workers[j]))
                        {
                            hut.ForagerFace=Workers[j].Face;
                            w=Workers[j];
                            break;
                        }
                }
                if(w==null) { hut.Status="Waiting for a villager"; continue; }
                if(Controlled>=0 && Workers[Controlled]==w)
                {
                    hut.Status=w.Task==Work.Forage ? "Returning to hut" : "Under your control";
                    continue;
                }
                if(w.Task==Work.Idle)
                {
                    w.Task=Work.Forage;
                    w.SiteIndex=i;
                    ToPatch(w,hut.X,hut.Z+1,"Walking to hut");
                }
                hut.Status=w.Basket ? "Returning to hut" : w.Task==Work.Forage ? w.Status : "Finishing another job";
            }
        }

        bool BerryGround(int x,int z) => Known(x,z) && GardenGround(x,z) &&
            !PlotIn(StepArea(x,z));

        bool HasBush(int x,int z)
        {
            foreach(var s in Sites)
                if(s.Kind==Kind.Forager)
                    foreach(var p in s.Patches)
                        if(p.X==x && p.Z==z) return true;
            return false;
        }

        void GrowBerries()
        {
            foreach(var hut in Sites)
            {
                if(hut.Kind!=Kind.Forager) continue;
                for(int i=hut.Patches.Count-1;i>=0;i--)
                {
                    var p=hut.Patches[i];
                    // Cultivated land and deliberate construction take precedence.
                    if(!BerryGround(p.X,p.Z)) hut.Patches.RemoveAt(i);
                    else if(!p.Ripe) p.Age++;
                }
            }
        }

        static void ToPatch(Worker w,int x,int z,string action)
        {
            w.PickupX=x;
            w.PickupZ=z;
            w.Revision=-1;
            w.Timer=20;
            w.Status=action;
        }

        void Forage(Worker w)
        {
            var hut=Sites[w.SiteIndex];
            if(DayTick>=NightTick && !w.Basket) { w.GoHome(); return; }
            int x=w.PickupX,z=w.PickupZ;
            if(!Walk(w,x,z))
            {
                if(w.Steps==0 && w.Path.Count==0 && w.Revision==MapRevision) w.GoHome();
                return;
            }
            if(--w.Timer>0) return;
            if(x!=hut.X || z!=hut.Z+1)
            {
                var patch=hut.Patches.Find(p=>p.X==x && p.Z==z);
                if(patch!=null && patch.Ripe && BerryGround(x,z))
                {
                    patch.Age=0;
                    w.Basket=true;
                    ToPatch(w,hut.X,hut.Z+1,"Bringing fruit to hut");
                    return;
                }
                if(hut.Patches.Count<PatchLimit && BerryGround(x,z) && !HasBush(x,z) && !Claimed(x,z))
                    hut.Patches.Add(new BerryPatch { X=x,Z=z });
                ToPatch(w,hut.X,hut.Z+1,"Returning to hut");
                return;
            }

            if(w.Basket) { hut.Baskets++; w.Basket=false; }
            if(Controlled>=0 && Workers[Controlled]==w)
            {
                w.GoHome();
                BeginManual(w);
                return;
            }
            if(DayTick>=NightTick) { w.GoHome(); return; }
            w.Timer=40;
            if(Berries>=Villagers || WaitingBaskets(hut)>=PatchLimit) { w.Status="Berry baskets full"; return; }
            foreach(var p in hut.Patches)
                if(p.Ripe && TravelTime(x,z,p.X,p.Z)>=0)
                {
                    ToPatch(w,p.X,p.Z,"Picking berries");
                    return;
                }
            if(hut.Patches.Count<PatchLimit)
            {
                // A coprime stride scatters bushes instead of lining them up in rows.
                for(int n=0;n<81;n++)
                {
                    int k=(n*31+Math.Abs(hut.X*13+hut.Z*7))%81;
                    int dx=k%9-4,dz=k/9-4,px=hut.X+dx,pz=hut.Z+dz;
                    if(dx*dx+dz*dz>16 || !BerryGround(px,pz) || HasBush(px,pz) ||
                        Claimed(px,pz) || TravelTime(x,z,px,pz)<0) continue;
                    ToPatch(w,px,pz,"Planting berries");
                    return;
                }
                w.Status="Need clear ground";
            }
            else w.Status="Berries growing";
        }

        public bool ValidForaging()
        {
            if(Berries<0) return false;
            var faces=new HashSet<int>();
            var used=new HashSet<(int,int)>();
            foreach(var hut in Sites)
            {
                if(hut.Baskets<0 || (hut.Kind==Kind.Forager && WaitingBaskets(hut)>PatchLimit) || hut.Patches==null || hut.Patches.Count>PatchLimit || hut.ForagerFace< -1) return false;
                if(hut.Kind!=Kind.Forager || !hut.Complete)
                {
                    if(hut.Baskets!=0 || hut.ForagerFace!=-1 || hut.Patches.Count!=0) return false;
                    continue;
                }
                if(hut.ForagerFace>=0)
                {
                    var w=Forager(hut);
                    if(w==null || w.Adventurer || !hut.Complete || hut.Suspended || !faces.Add(w.Face)) return false;
                }
                foreach(var p in hut.Patches)
                {
                    if(p==null || !Known(p.X,p.Z) || p.Age<0 || p.Age>BerryPatch.Ripen || !used.Add((p.X,p.Z))) return false;
                    int dx=p.X-hut.X,dz=p.Z-hut.Z;
                    if(dx*dx+dz*dz>16 || InParcel(p.X,p.Z,hut.X,hut.Z)) return false;
                }
            }
            foreach(var w in Workers)
            {
                if(w.Basket && ((w.Task!=Work.Back && w.Task!=Work.Forage) || w.Cargo!=Good.None || w.Catch || w.Metal!=MetalLoad.None)) return false;
                if(w.Task!=Work.Forage) continue;
                if(Controlled>=0 && Workers[Controlled]==w && !w.Basket) return false;
                if(w.SiteIndex<=0 || w.SiteIndex>=Sites.Count || Forager(Sites[w.SiteIndex])!=w ||
                    w.Cargo!=Good.None || w.Timer<1 || w.Timer>40 || !Known(w.PickupX,w.PickupZ)) return false;
                var s=Sites[w.SiteIndex];
                if(w.Basket && (w.PickupX!=s.X || w.PickupZ!=s.Z+1)) return false;
                int x=w.PickupX-s.X,z=w.PickupZ-s.Z;
                if(x*x+z*z>16) return false;
            }
            return true;
        }
    }
}
