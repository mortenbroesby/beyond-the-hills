#if VALLEY_PROOF
using System;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction FilmFrame(int step)
        {
            if(step==1) { reduced=false; StartValley(null,Town.RiverMeadow(9,Difficulty.Normal,false)); BeginRiver(); }
            if(InFilm) RunFilm(.05f);
            Shot($"Bend{step:000}");
            return ProofAction.Hold;
        }

        ProofAction CheckRiverOpening(int step)
        {
            void Require(bool ok,string reason)
            {
                if(!ok) throw new Exception("River opening "+step+" "+reason);
            }
            switch(step)
            {
                case 1:
                    reduced=false;
                    saved=null;
                    GuestAction("Play");
                    GuestAction("River Meadow");
                    GuestAction("Start as Runa");
                    Require(InFilm && saved!=null,"missing film or first save");
                    break;
                case 2: RunFilm(4); Shot("Bend"); break;
                case 3: RunFilm(5); Shot("Skiff"); break;
                case 4:
                    Require(filmTime>8 && Save() && saved.X==landing.x && saved.Size==zoom,"camera leaked into save");
                    RunFilm(7); Shot("Flight"); break;
                case 5: RunFilm(3); Shot("Bank"); break;
                case 6:
                    RunFilm(3);
                    Require(!InFilm && panel==Panel.Envelope && world.Centre==landing && world.Size==zoom &&
                        town.DayTick==saved.Town.DayTick,"handoff");
                    Shot("Envelope"); break;
                case 7:
                    GuestAction("Break the seal");
                    Require(!town.Unread(Letter.Signe) && !town.SupperPromised,"unintended reply");
                    Shot("Signe"); break;
                case 8:
                    GuestAction("Unfold the sketch");
                    Require(!town.HasTarget && !town.CabinSearched,"sketch started a walk");
                    Shot("Sketch"); break;
                case 9:
                    GuestAction("Back to letter"); GuestAction("Missions"); Shot("Missions"); break;
                case 10: GuestAction("Trail games"); Shot("Games"); break;
                case 11: GuestAction("Fell a fir"); Shot("Fir"); break;
                case 12:
                    for(int i=0;i<3;i++) GuestAction("Swing");
                    Require(roundStep==3 && town.Timber==1,"chop");
                    GuestAction("Games"); GuestAction("A first spark");
                    GuestAction("Strike"); GuestAction("Catch spark"); GuestAction("Blow");
                    Require(!town.HasStop && roundStep==3,"fire"); break;
                case 13:
                    GuestAction("Games"); GuestAction("Grill a trout");
                    GuestAction("Turn fish"); GuestAction("Lift fish");
                    Require(town.GrilledFish==0 && roundStep==2,"fish"); break;
                case 14:
                    GuestAction("Games"); GuestAction("Split a log"); Shot("Grain"); break;
                case 15:
                    for(int i=0;i<3;i++) GuestAction("Log "+((patch+i*2)%3+1));
                    Require(points==3,"grain");
                    GuestAction("Games"); GuestAction("Skip stones");
                    GuestAction("Set strength"); GuestAction("Release");
                    Require(roundStep==2,"stones"); break;
                case 16: GuestAction("Games"); GuestAction("Berry hunt"); Shot("Berries"); break;
                case 17:
                    for(int i=0;i<12;i++)
                        if((i+patch)%12 is 0 or 5 or 7) GuestAction("Cluster "+(i+1));
                    Require(points==3 && town.Timber==1,"berries");
                    GuestAction("Return to Runa"); break;
                case 18:
                    StartValley(saved);
                    Require(!InFilm && panel==Panel.Map,"resume");
                    BeginRiver(); GuestAction("Skip");
                    Require(!InFilm && panel==Panel.Map && !town.HasTarget,"skip"); break;
                case 19:
                    reduced=true;
                    BeginRiver();
                    Require(!InFilm,"reduced"); reduced=false; break;
                case 20:
                    BeginRiver(); RunFilm(22);
                    GuestAction("Later");
                    Require(town.Unread(Letter.Signe) && !town.SupperPromised,"later"); break;
                case 21:
                    StartMeadow(true);
                    Require(!InFilm && panel==Panel.Planner,"village"); break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
