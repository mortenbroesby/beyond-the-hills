using System;

namespace Hills
{
    public enum RiverRun { None, Net, Market, Catch, Boards }

    public partial class Town
    {
        public const int LowerWharf=16, UpperWharf=31, SkiffTicks=200;
        public bool LowerRepaired, UpperRepaired;
        public int SkiffFrom, SailingTicks;
        public PackSlot SkiffLoad;
        public RiverRun Voyage;
        public int SkiffSaleDay;
        public bool HarbourOpen => LowerRepaired && UpperRepaired;
        bool HarbourStarted => LowerRepaired || UpperRepaired;
        public int LandingX(int z) => RiverX(z)-HalfWidth(z)-1;
        public bool LandingRepaired(int z) => z==LowerWharf ? LowerRepaired : z==UpperWharf && UpperRepaired;

        // Follow the surveyed trunk between its banks, easing into the west side at both ends.
        float ChannelX(int z) => RiverX(z)+(Land.Symmetric(z) ? 0 : .5f);
        float BerthLine(int z)
        {
            float centre=(ChannelX(z-1)+2*ChannelX(z)+ChannelX(z+1))*.25f;
            int distance=Math.Min(z-LowerWharf,UpperWharf-z);
            return distance>=3 ? centre : centre+(LandingX(z)+1.8f-centre)*(3-distance)/3;
        }

        public (float x,float z) SkiffPoint(int tick)
        {
            float offset=(UpperWharf-LowerWharf)*Math.Clamp(tick,0,SkiffTicks)/(float)SkiffTicks;
            float z=SkiffFrom==UpperWharf ? UpperWharf-offset : LowerWharf+offset;
            int row=Math.Min((int)z,UpperWharf-1);
            float x=BerthLine(row);
            return (x+(BerthLine(row+1)-x)*(z-row),z);
        }

        bool LandingIn(GridFootprint area) =>
            area.Overlaps(StepArea(LandingX(LowerWharf),LowerWharf)) ||
            area.Overlaps(StepArea(LandingX(UpperWharf),UpperWharf));

        bool CutsChannel(int row) => row>=LowerWharf && row<=UpperWharf || LandingIn(BridgeApproach(row));

        public bool LandingVisible(int z) => OpenMeadow && (z==LowerWharf || z==UpperWharf) &&
            FishingSpot(LandingX(z),z) && !NearBridge(StepArea(LandingX(z),z));

        public bool ClearHarbour()
        {
            if(!LandingVisible(LowerWharf) || !LandingVisible(UpperWharf)) return false;
            foreach(int row in Bridges) if(CutsChannel(row)) return false;
            if(BridgeBuilder is Worker builder && CutsChannel(builder.PickupZ)) return false;
            for(int z=LowerWharf;z<=UpperWharf;z++)
                if(Rivers.At(BerthLine(z),z,true).Bank>-.6f) return false;
            return true;
        }

        public bool AtLanding(int z) => (z==LowerWharf || z==UpperWharf) && OnFoot &&
            Parent(Fine(Workers[Controlled].X))==LandingX(z) && Parent(Fine(Workers[Controlled].Z))==z;

        public bool RepairLanding(int z)
        {
            if(!AtLanding(z) || LandingRepaired(z) || !ClearHarbour() || Workers[Controlled].Spend(Good.Log,1)!=0)
                return false;
            if(!HarbourStarted) SkiffFrom=z;
            if(z==LowerWharf) LowerRepaired=true;
            else UpperRepaired=true;
            return true;
        }

        bool AtBerth => HarbourOpen && SailingTicks==0 && AtLanding(SkiffFrom);

        bool BesideSkiff => AtBerth && Voyage==RiverRun.None;

        public bool LoadSkiff()
        {
            if(!BesideSkiff || !SkiffLoad.Empty) return false;
            var slots=Workers[Controlled].Slots;
            int slot=Array.FindIndex(slots,s=>s.Good==Good.Log);
            if(slot<0) return false;
            SkiffLoad=slots[slot].Remove(1);
            return true;
        }

        public bool UnloadSkiff()
        {
            if(!BesideSkiff || SkiffLoad.Empty || !SlotInventory.AddStack(Workers[Controlled].Slots,SkiffLoad)) return false;
            SkiffLoad=default;
            return true;
        }

        public bool LaunchSkiff()
        {
            if(!BesideSkiff) return false;
            SailingTicks=SkiffTicks;
            return true;
        }

        public bool NetRun()
        {
            if(!BesideSkiff || !SkiffLoad.Empty) return false;
            Voyage=RiverRun.Net;
            SailingTicks=SkiffTicks;
            return true;
        }

        public int BoardLot()
        {
            if(MarketOpen)
                for(int row=0;row<3;row++) if(Offer(row)==Lot.Boards) return row;
            return -1;
        }

        public bool TradeRun()
        {
            int row=BoardLot();
            if(!BesideSkiff || SkiffLoad.Empty || row<0 || Sold(row)) return false;
            SellLot(row);
            SkiffSaleDay=Day;
            Voyage=RiverRun.Market;
            SailingTicks=SkiffTicks;
            return true;
        }

        public bool CollectRun()
        {
            if(!AtBerth) return false;
            var w=Workers[Controlled];
            if(Voyage==RiverRun.Boards)
            {
                if(!w.Add(Good.Plank,2)) return false;
                SkiffSaleDay=0;
            }
            else if(Voyage==RiverRun.Catch)
            {
                if(SoloJourney) PersonalFish++;
                else
                {
                    w.Catch=true;
                    w.GoHome();
                }
            }
            else return false;
            Voyage=RiverRun.None;
            return true;
        }

        void AdvanceSkiff()
        {
            if(SailingTicks==0 || --SailingTicks>0) return;
            SkiffFrom=SkiffFrom==LowerWharf ? UpperWharf : LowerWharf;
            if(Voyage==RiverRun.Market)
            {
                SkiffLoad=default;
                Voyage=RiverRun.Boards;
            }
            else if(Voyage==RiverRun.Net) Voyage=RiverRun.Catch;
            else return;
            SailingTicks=SkiffTicks;
        }

        bool ValidSkiffSale()
        {
            if(Voyage!=RiverRun.Market && Voyage!=RiverRun.Boards) return SkiffSaleDay==0;
            if(SkiffSaleDay<3 || SkiffSaleDay%3!=0 || SkiffSaleDay>MarketDay) return false;
            // Another market can replace the cart record while the boards wait aboard.
            for(int row=0;row<3;row++)
                if(OfferOn(SkiffSaleDay,row)==Lot.Boards)
                    return MarketDay>SkiffSaleDay || (MarketSold & 1<<row)!=0;
            return false;
        }

        public bool ValidHarbour()
        {
            if((uint)Voyage>(uint)RiverRun.Boards || !ValidSkiffSale()) return false;
            if(Voyage!=RiverRun.None && (!HarbourOpen || (Voyage==RiverRun.Market)==SkiffLoad.Empty)) return false;
            if(Voyage is RiverRun.Net or RiverRun.Market && SailingTicks==0) return false;
            if(!SkiffLoad.Valid() || !SkiffLoad.Empty && (SkiffLoad.Good!=Good.Log || SkiffLoad.Count!=1)) return false;
            if(!HarbourOpen && (SailingTicks!=0 || !SkiffLoad.Empty)) return false;
            if(!HarbourStarted) return SkiffFrom==0;
            return LandingRepaired(SkiffFrom) && (uint)SailingTicks<=SkiffTicks && ClearHarbour();
        }
    }
}
