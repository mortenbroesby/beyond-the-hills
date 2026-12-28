#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckPass(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void View(float x,float z,float size,string shot)
            {
                framingResident=false;
                world.Size=zoom=size;
                world.Focus(x,z);
                world.Refresh(.1f);
                RefreshScreen();
                Shot(shot);
            }
            void Arrive()
            {
                for(int i=0;i<1800 && town.HasTarget;i++) town.Tick(.05f,busy:true);
                if(!town.CanArrangePack) throw new Exception("Path to pass");
                world.Refresh(.1f);
                FocusResident(true);
                world.Refresh(.1f);
            }
            switch(step)
            {
                case 3: GuestAction("Map"); Shot("PassMap"); break;
                case 4: GuestAction("Hill pass"); Shot("Directions"); break;
                case 5: GuestAction("Walk to baker"); Arrive();
                    if(!town.AtBaker) throw new Exception("Reach the oven");
                    Shot("Arrival"); break;
                case 6: View(-16.8f,-18,narrow?3.5f:2.4f,"Oven"); break;
                case 7: case 8: case 9:
                    world.Turn(1,true);
                    View(-16.8f,-18,narrow?3.5f:2.4f,"Turn"+step); break;
                case 10: world.Turn(1,true); GuestAction("Talk to baker"); Shot("Trade"); break;
                case 11: GuestAction("1 log for 1 loaf");
                    if(town.BakerDay!=town.Day || !Save()) throw new Exception("Offer a log");
                    world.Refresh(.42f);
                    Shot("Traded"); break;
                case 12: GuestAction("Walk to the falls"); Arrive();
                    if(!town.AtHill) throw new Exception("Reach the shelf");
                    View(-11,-12,7,"Falls"); break;
                case 13: GuestAction("Cabin site"); Shot("Cost"); break;
                case 14: GuestAction("Back");
                    for(int i=0;i<3;i++)
                    {
                        GuestAction("Actions"); GuestAction("Gather"); GuestAction("Cut fir");
                        for(int tick=0;tick<1200 && town.Timber<=i;tick++) town.Tick(.05f,busy:true);
                        if(town.Timber!=i+1) throw new Exception("Felling on the hill");
                    }
                    if(town.MoveTo(Town.HillX,Town.HillZ+1)!="") throw new Exception("Return");
                    Arrive(); GuestAction("Cabin site"); Shot("Build"); break;
                case 15: GuestAction("Dig and build · 3 logs"); Advance(3); Shot("Earth"); break;
                case 16: GuestAction("Cancel work"); GuestAction("Cabin site"); GuestAction("Dig and build · 3 logs");
                    Advance(8); if(!Save()) throw new Exception("Save during dig"); Shot("Footings"); break;
                case 17: StartValley(saved); Advance(4); View(-13,-12,3.8f,"Frame"); break;
                case 18: Advance(5);
                    if(!town.SoloCabin || !town.Sites[0].Hillside || !Save()) throw new Exception("Hillside completion");
                    View(-13,-12,3.8f,"Turf"); break;
                case 19: GuestAction("Enter cabin"); Shot("Inside"); break;
                case 20: StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,true)); Shot("Village"); break;
                case 21: GuestAction("Map"); Shot("VillageMap"); break;
                case 22: GuestAction("Hill pass"); GuestAction("Walk to baker"); Arrive(); Shot("VillageVisit"); break;
                case 23: GuestAction("Talk to baker"); Shot("VillageOffer"); break;
                case 24:
                    GuestAction("1 log for 1 loaf");
                    world.Refresh(.82f);
                    GuestAction("Back");
                    View(-16.8f,-18,narrow?3.5f:2.4f,"AfterTrade"); break;
                case 25: View(-10,-10,13,"MorningPass"); break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
