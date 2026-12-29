using System;
using System.Collections.Generic;

namespace Hills
{
    public struct SalvagePile
    {
        public int X,Z,Count,Planks;
    }

    public partial class Town
    {
        public int SpareFurniture;

        // A public stack travels intact. Workshop loads use the ordinary one-piece carrier.
        void StageSalvage(Site s)
        {
            void Leave(Good good,PackSlot freight=default,bool set=false)
            {
                Recoveries.Add(new Recovery {X=s.GateX,Z=s.GateZ,Good=good,Freight=freight,
                    Furniture=set,Salvage=true,Wait=s.Complete?80:0});
            }
            if(s.ForgeOre>0) Leave(Good.None,new PackSlot {IsOre=true,Count=s.ForgeOre});
            if(s.ForgeOutput) Leave(Good.None,new PackSlot {IsBar=true,Count=1});
            foreach(var chest in s.Chests)
            {
                if(chest.Built) Leave(Good.Plank);
                if(s.Floor[chest.Cell]!=Furnishing.Store) continue;
                foreach(var stack in chest.Slots) if(!stack.Empty) Leave(stack.Good,stack);
            }
            if(s.Furnished) Leave(Good.None,set:true);
            for(int i=0;i<s.Baskets;i++) Leave(Good.None);
            if(s.Kind==Kind.Farm && s.Ready==Good.Grain) GrainSeeds++;
            if(s.Kind==Kind.Farm)
                for(int i=0;i<s.Beds.Length;i++)
                {
                    if(s.Beds[i]==0) continue;
                    if(s.Field[i].Crop.Grain()) GrainSeeds++;
                    else MixedSeeds++;
                }
            for(int i=0;i<s.Planks;i++) Leave(Good.Plank);
            for(int i=0;i<s.Stones;i++) Leave(Good.Stone);
            for(int g=1;g<s.Stores.Length;g++)
                for(int i=0;i<s.Stores[g];i++) Leave((Good)g);
            for(int i=0;i<s.ReadyCount;i++) Leave(s.Ready);
        }

        bool ToolSpace(PackSlot item,bool deposit)
        {
            foreach(var chest in Supply.Chests)
                if(deposit ? SlotInventory.AddStack(chest.Slots,item) : SlotInventory.Space(chest.Slots,item)>0)
                    return true;
            return false;
        }

        void DispatchRecovery()
        {
            if(Recoveries.Count==0) return;
            foreach(var r in Recoveries)
                if(r.Wait>0 && DismantlingGate(r.X,r.Z)==null) r.Wait--;
            int i=0;
            foreach(var w in Workers)
            {
                if(w.Task!=Work.Idle) continue;
                while(i<Recoveries.Count)
                {
                    var r=Recoveries[i];
                    if(r.Wait>0 || (r.Salvage && DismantlingGate(r.X,r.Z)!=null) ||
                        (r.Freight.Tool!=Gear.None && !ToolSpace(r.Freight,false))) { i++; continue; }
                    Recoveries.RemoveAt(i);
                    w.Task=Work.Recover;
                    w.Status=r.Salvage ? "Collecting salvage" : r.Good==Good.None ? "Collecting berries" : "Recovering "+r.Good;
                    w.Product=r.Good;
                    w.PickupX=r.X;
                    w.PickupZ=r.Z;
                    w.Freight=r.Freight;
                    w.Salvaging=r.Salvage;
                    w.SalvagedSet=r.Furniture;
                    w.Revision=-1;
                    break;
                }
                if(i==Recoveries.Count) break;
            }
        }

        void UnloadSalvage(Worker w)
        {
            if(w.SalvagedSet) SpareFurniture++;
            if(w.Freight.IsOre) Supply.Deposit(Good.None,w.Freight.Count);
            else if(w.Freight.IsBar) Iron+=w.Freight.Count;
            // Storage can disappear on the return trip. Leave tools intact at the hall.
            if(w.Freight.Tool!=Gear.None && !ToolSpace(w.Freight,true))
                Recoveries.Add(new Recovery {X=HomeX,Z=HomeZ,Salvage=true,Freight=w.Freight});
            w.Freight=default;
            w.Salvaging=w.SalvagedSet=false;
        }

        [NonSerialized] List<SalvagePile> piles;
        public List<SalvagePile> SalvagePiles
        {
            get
            {
                piles??=new List<SalvagePile>();
                piles.Clear();
                foreach(var r in Recoveries)
                    if(r.Salvage && DismantlingGate(r.X,r.Z)==null) Add(r.X,r.Z,r.Good,r.Units);
                foreach(var w in Workers)
                    if(w.Salvaging && w.Task==Work.Recover)
                        Add(w.PickupX,w.PickupZ,w.Product,Math.Max(1,w.Freight.Count));
                return piles;
            }
        }

        void Add(int x,int z,Good good,int count)
        {
            int i=0;
            while(i<piles.Count && (piles[i].X!=x || piles[i].Z!=z)) i++;
            if(i==piles.Count) piles.Add(new SalvagePile {X=x,Z=z});
            var pile=piles[i];
            pile.Count+=count;
            if(good==Good.Plank) pile.Planks+=count;
            piles[i]=pile;
        }

        public bool AtSalvage(int x,int z) => CanArrangePack &&
            Parent(Fine(Workers[Controlled].X))==x && Parent(Fine(Workers[Controlled].Z))==z;

        public Recovery PickableSalvage(int x,int z)
        {
            if(DismantlingGate(x,z)!=null) return null;
            return Recoveries.Find(r=>r.X==x && r.Z==z && r.Salvage && (r.Good!=Good.None || !r.Freight.Empty));
        }

        public bool PackSalvage(Recovery r)
        {
            if(r==null || !AtSalvage(r.X,r.Z) || PickableSalvage(r.X,r.Z)!=r) return false;
            var stack=r.Freight.Empty ? new PackSlot{Good=r.Good,Count=1} : r.Freight;
            if(!SlotInventory.AddStack(Workers[Controlled].Slots,stack)) return false;
            Recoveries.Remove(r);
            return true;
        }

        public bool ValidSalvage()
        {
            if(SpareFurniture<0) return false;
            foreach(var r in Recoveries)
                if(r==null || !Inside(r.X,r.Z) || (uint)r.Good>(uint)Good.Gold ||
                    r.Wait<0 || r.Wait>240 || !r.Freight.Valid() || r.Freight.Fresh!=0 ||
                    (!r.Freight.Empty && (!r.Salvage || r.Freight.Good!=r.Good)) ||
                    (r.Furniture && (!r.Salvage || !r.Freight.Empty || r.Good!=Good.None))) return false;
            foreach(var w in Workers)
            {
                if(!w.Freight.Valid() || w.Freight.Fresh!=0) return false;
                if(w.SalvagedSet && !w.Salvaging && w.Task!=Work.Back && w.Task!=Work.DeliverFurniture) return false;
                if(!w.Freight.Empty && (!w.Salvaging || w.SalvagedSet ||
                    w.Freight.Good!=(w.Task==Work.Recover?w.Product:w.Cargo))) return false;
                if(w.Salvaging && (w.Task!=Work.Back && w.Task!=Work.Recover)) return false;
            }
            return true;
        }
    }
}
