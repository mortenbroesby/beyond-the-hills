using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void FrameWork(int x,int z)
        {
            world.Focus(x,z);
            world.Size=zoom=narrow ? 5 : 4;
            world.Pan(narrow ? Vector2.up*(Screen.height*.15f) : Vector2.right*(Screen.width*.12f));
        }

        bool staffingFarm,staffHarvest;

        void FieldStaffing(Site farm,float x,float y)
        {
            void Role(float left,bool harvest)
            {
                string name=town.HutWorker(farm,harvest)?.Name ?? "Automatic";
                if(Button(left,y+94,155,(harvest?"Harvest":"Sow & tend")+"\n"+name,staffHarvest==harvest,size:15))
                {
                    staffHarvest=harvest;
                    hutCandidate=null;
                }
            }
            Role(x,false);
            Role(x+161,true);
            StaffPicker(x,y,staffHarvest ? "Choose harvester" : "Choose farmer",staffHarvest);
            if(Button(x,y+200,155,"Automatic",town.HutWorker(farm,staffHarvest)==null))
            {
                town.AutomaticField(site,staffHarvest);
                hutCandidate=null;
            }
            if(Button(x+161,y+200,155,"Done")) { staffingFarm=false; hutCandidate=null; }
        }

        void FieldReport(Site farm,float x,float y)
        {
            string Crop(int n) => n==0 ? "Empty" : n==Site.Ripe ? "Ripe" : n==Site.NeedsCare ? "Needs care" :
                n<Site.NeedsCare ? $"Shoots · {SimulationClock.NormalSeconds(Site.NeedsCare-n)}s" : $"Tended · {SimulationClock.NormalSeconds(Site.Ripe-n)}s";
            Label(x,y+91,316,24,$"1  {Crop(farm.Beds[0])}     2  {Crop(farm.Beds[1])}",16,true,Gold);
            Label(x,y+115,316,27,$"Hall   ·   {town.GrainSeeds} {(town.GrainSeeds==1?"seed":"seeds")}   ·   {town.Available(Good.Grain)} grain",16);
        }
    }
}
