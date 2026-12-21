using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        bool atKeeper;
        void MeetKeeper()
        {
            SelectSite(0,false);
            atKeeper=true;
            FrameWork(Town.KeeperX,Town.KeeperZ);
        }

        void FrameWork(int x,int z)
        {
            world.Focus(x,z);
            world.Size=zoom=narrow ? 5 : 4;
            world.Pan(narrow ? Vector2.up*(Screen.height*.15f) : Vector2.right*(Screen.width*.12f));
        }

        void FieldReport(Site farm,float x,float y)
        {
            string Crop(int n) => n==0 ? "Empty" : n==Site.Ripe ? "Ripe" : n==Site.NeedsCare ? "Needs care" :
                n<Site.NeedsCare ? $"Shoots · {SimulationClock.NormalSeconds(Site.NeedsCare-n)}s" : $"Tended · {SimulationClock.NormalSeconds(Site.Ripe-n)}s";
            Label(x,y+91,316,24,$"1  {Crop(farm.Beds[0])}     2  {Crop(farm.Beds[1])}",16,true,Gold);
            Label(x,y+115,316,27,$"Hall   ·   {town.GrainSeeds} seeds   ·   {town.Available(Good.Grain)} grain",16);
        }

        void KeeperPanel(float x,float y)
        {
            int bread=town.Available(Good.Bread);
            bool waiting=town.OfferingUnderway, asleep=town.OfferingDay==town.Day;
            string reason=waiting ? "A villager is bringing the loaf." : asleep ? (town.Sunlit ? "Sunlight ripens tended grain until dawn." : "The keeper sleeps until dawn.") :
                bread==0 ? "Bake a loaf to make an offering." : !town.Workers.Exists(w=>w.Task==Work.Idle) ?
                "Waiting for a free carrier." : "";
            Label(x,y+5,261,40,"The hill keeper",23,true,Gold);
            Label(x,y+46,316,38,$"Hall · {bread} bread    Supper · {town.SupperCost}",17,true);
            Label(x,y+84,316,56,reason!="" ? reason : "Sunlight ripens tended grain until dawn. Far sight lifts mist in the hills.",16);
            bool ready=reason=="";
            if(Button(x,y+150,316,town.CanBless ? "Sunlight  ·  1 bread" : "Sunlight needs a sown bed",false,ready && town.CanBless))
                SendLoaf(true);
            if(Button(x,y+200,316,town.CanScout ? "Far sight  ·  1 bread" : "Hills revealed",true,ready && town.CanScout))
                SendLoaf(false);
        }

        void SendLoaf(bool sun)
        {
            if(!town.OfferBread(sun)) return;
            Deselect();
            // Frame the hills and the land the carrier is about to reveal.
            // Set the view once, so dragging away still works during the trip.
            if(!sun)
            {
                world.Focus(Town.KeeperX,Town.KeeperZ-6);
                zoom=narrow ? 16 : 9;
            }
            else zoom=8;
            Notice("A loaf is on its way to the keeper.");
        }
    }
}
