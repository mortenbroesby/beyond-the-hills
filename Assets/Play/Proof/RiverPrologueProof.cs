#if VALLEY_PROOF
using System;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction LandingFrame(int step,bool hills)
        {
            if(step==1)
            {
                reduced=false;
                StartValley(null,Town.RiverMeadow(9,Difficulty.Normal,false,hills));
                BeginRiver();
                RunFilm(LiveOffset+5);
            }
            RunFilm(.05f);
            world.CheckShoreCut(filmTime-LiveOffset>=Docked,step==61);
            if(step==72 && !seatedFrame || step==84 && seatedFrame)
                throw new Exception("Unexpected dissolve lifetime");
            Shot($"Shore{step:000}");
            return ProofAction.Hold;
        }

        ProofAction FilmFrame(int step)
        {
            if(step==1) { reduced=false; StartValley(null,Town.RiverMeadow(9,Difficulty.Normal,false)); BeginRiver(); }
            if(InFilm) RunFilm(.05f);
            Shot($"Bend{step:000}");
            return ProofAction.Hold;
        }

        ProofAction CheckNight(int step)
        {
            switch(step)
            {
                case 1:
                    var t=Town.NewJourney(9);
                    if(!t.AcceptEvening() || t.MoveTo(t.InnX,t.InnZ+1)!="") throw new Exception("Invitation");
                    t.Tick(25);
                    if(!t.WaitForInn()) throw new Exception("Opening");
                    StartValley(null,t);
                    ShowInnPage(InnPage.Door); Shot("Door"); break;
                case 2:
                    {
                        var wash=artLayer.Query<Image>().ToList().Find(i=>i.image==innShade);
                        if(wash==null || wash.style.top.value.value+wash.style.height.value.value<fullScreen.yMax-.1f ||
                            replies.y+replyRow*replies.height>H)
                            throw new Exception("Inn wash must cover the inset below safe replies");
                    }
                    GuestAction("How does Lantern Night work?");
                    if(town.Visits!=0 || panel!=Panel.Lantern) throw new Exception("Explain before joining");
                    Shot("Invitation"); break;
                case 3: GuestAction("Let’s go out to the courtyard."); GuestAction("Call Signe"); calledAt-=2; Shot("Signe"); break;
                case 4:
                    GuestAction("Leave");
                    ShowInnPage(InnPage.Door); GuestAction("How does Lantern Night work?"); GuestAction("Let’s go out to the courtyard.");
                    if(town.Visits!=1 || callers!=0) throw new Exception("Double visit");
                    GuestAction("Call Signe"); calledAt-=2;
                    GuestAction("Call Nils"); calledAt-=2; Shot("Together"); break;
                case 5:
                    GuestAction(Wicks[Wick(1)]);
                    if(!missedLight || litCount!=0) throw new Exception("Miss");
                    Shot("Hint"); break;
                case 6: GuestAction(Wicks[Wick(0)]); Shot("First"); break;
                case 7: GuestAction(Wicks[Wick(1)]); Shot("Second"); break;
                case 8:
                    GuestAction(Wicks[Wick(2)]);
                    if(!town.CourtyardLit || !Save() || saved.X!=priorView.x) throw new Exception("Lighting");
                    Shot("Shine"); break;
                case 9:
                    GuestAction("Take a seat with Edda");
                    if(world.Centre!=priorView || world.Size!=priorSize) throw new Exception("Night camera");
                    if(!InPaintedInn || innPage!=InnPage.Table) throw new Exception("Return from the courtyard");
                    Shot("Seated");
                    break;
                case 10:
                    bool mat=hitLayer.Q<ScreenAction>("Stones on the mat")!=null;
                    if((W>=940 || H>=800 && W<=410) && !mat) throw new Exception("Playing mat hidden");
                    GuestAction(mat ? "Stones on the mat" : "Play Last Stone");
                    if(town.StonesLeft!=town.OpeningStones) throw new Exception("Fresh board");
                    Shot("Board");
                    break;
                case 11:
                    GuestAction("Stone 1"); GuestAction("Stone 2"); GuestAction("Stone 1");
                    if(selectedStones!=2 || town.StoneMoves!=0) throw new Exception("Preview only");
                    GuestAction("Clear"); GuestAction("Stone 1"); GuestAction("Stone 2");
                    GuestAction("Take 2");
                    if(!reduced && hitLayer.Q<ScreenAction>("Stone 1")!=null) throw new Exception("Wait for Edda");
                    replyUntil=UnityEngine.Time.unscaledTime;
                    if(town.StonesLeft!=5) throw new Exception("Edda’s reply");
                    Shot("Reply");
                    break;
                case 12:
                    GuestAction("Pick 1"); GuestAction("Take 1"); replyUntil=UnityEngine.Time.unscaledTime;
                    GuestAction("Pick 3"); GuestAction("Take 3"); replyUntil=UnityEngine.Time.unscaledTime;
                    if(town.StonesLeft!=0 || town.Wins!=1) throw new Exception("Resolve only once");
                    Shot("Won");
                    break;
                case 13:
                    GuestAction("Back");
                    GuestAction("Talk to Edda");
                    if(innPage!=InnPage.Edda) throw new Exception("Painted host");
                    Shot("Host");
                    break;
                case 14:
                    GuestAction("Back");
                    GuestAction("Back");
                    GuestAction("Lantern Inn");
                    GuestAction("Stairs");
                    Shot("Bed");
                    break;
                case 15:
                    GuestAction("Back");
                    GuestAction("Hearth");
                    Shot("Supper");
                    break;
                case 16:
                    GuestAction("Back");
                    GuestAction("Leave inn");
                    if(!WalkingMode || panel!=Panel.Map || !town.AtInn) throw new Exception("Leave on foot");
                    Shot("Outside");
                    break;
                case 17:
                case 18:
                    steering=step==17;
                    if(steering) SteerStick(UnityEngine.Vector2.right*60,1f/60);
                    else stickInput=UnityEngine.Vector2.zero;
                    RefreshScreen();
                    if(ShowProofStick && (StickCentre!=new UnityEngine.Vector2(70,H-70) || steering && thumb.x!=36))
                        throw new Exception("Keep the boot anchored after leaving");
                    Shot(steering ? "Drag" : "Release");
                    break;
                case 19:
                    StartValley(saved);
                    if(!town.CourtyardLit || town.Visits!=1) throw new Exception("Lost night");
                    Shot("Return"); break;
                case 20:
                    ShowInnPage(InnPage.Door);
                    GuestAction("Explore");
                    Shot("Explore"); break;
                case 21:
                    GuestAction("Edda"); GuestAction("What’s that tapping under the stairs?");
                    Shot("Gift"); break;
                case 22:
                    GuestAction("A bowl of your porridge.");
                    GuestAction("Do you have a spare bed?");
                    GuestAction($"Sleep until {town.WakeHour:00}:00");
                    StartValley(saved);
                    ShowInnPage(InnPage.Door);
                    GuestAction("What did you find under the stairs?");
                    if(town.LoftKeyDay!=town.Day) throw new Exception("Missing key");
                    Shot("Key"); break;
                case 23:
                    GuestAction("Do you have a spare bed?");
                    GuestAction($"Sleep until {town.WakeHour:00}:00");
                    ShowInnPage(InnPage.Door); GuestAction("Did the little key fit anything?");
                    if(!town.MusicBoxOpen) throw new Exception("Missing box");
                    Shot("Box"); break;
                case 24:
                    var game=Town.NewJourney(9);
                    game.AcceptEvening(); game.MoveTo(game.InnX,game.InnZ+1); game.Tick(25); game.WaitForInn();
                    StartValley(null,game); ShowInnPage(InnPage.Door);
                    GuestAction("Join the table"); GuestAction("Play Last Stone");
                    GuestAction("Stone 1"); GuestAction("Back"); GuestAction("Play Last Stone");
                    if(selectedStones!=0 || town.StoneMoves!=0) throw new Exception("Abandoned turn");
                    GuestAction("Stone 2"); Shot("Selected"); break;
                case 25:
                    reduced=true;
                    GuestAction("Take 1");
                    GuestAction("Pick 3"); GuestAction("Take 3");
                    if(town.Games!=1 || town.Wins!=0) throw new Exception("Edda wins");
                    Shot("Lost"); break;
            }
            return ProofAction.Hold;
        }

        void SkipOpening()
        {
            TrackFilmInput(filmPointer,false,true,false);
            GuestAction("Skip");
        }

        ProofAction CheckRiverOpening(int step)
        {
            void Require(bool ok,string reason)
            {
                if(!ok) throw new Exception("River opening "+step+" "+reason);
            }
            void CheckPainting(string name,string words)
            {
                RefreshScreen();
                Require(InFilm && artLayer.Query<UnityEngine.UIElements.Label>().ToList().Exists(l=>l.text.Contains(words)),name);
                var sheet=memories[filmTime<3*BeatTime ? 0 : 1];
                Require(sheet && sheet.width==(upright ? 1536 : 1024) && sheet.height==(upright ? 1024 : 1536),"wrong sheet "+name);
                Shot(name);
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
                case 2:
                    RunFilm(2);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")==null,"Skip before interaction");
                    CheckPainting("Childhood","Meet me"); break;
                case 3:
                    RunFilm(5);
                    var corner=new UnityEngine.Vector2(W-48,26);
                    TrackFilmInput(corner,true,false,true);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")==null,"hidden press armed Skip");
                    TrackFilmInput(corner,false,true,false);
                    RefreshScreen();
                    Require(InFilm && hitLayer.Q<ScreenAction>("Skip")!=null,"tap reveal");
                    CheckPainting("Flood","first snow"); break;
                case 4:
                    RunFilm(5);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")==null,"Skip timeout");
                    CheckPainting("Letter","Eleven winters"); break;
                case 5: RunFilm(4.5f); CheckPainting("Knot","boat"); break;
                case 6: RunFilm(4.5f); CheckPainting("Path","mill"); break;
                case 7: RunFilm(4.5f); CheckPainting("Journey","came home"); break;
                case 8: RunFilm(3); Shot("Bend"); break;
                case 9:
                    RunFilm(LiveOffset+6-filmTime);
                    TrackFilmInput(filmPointer+UnityEngine.Vector2.right*12,false,false,false);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")!=null,"mouse reveal");
                    Require(!memories[0] && !memories[1],"paintings retained over live skiff");
                    Shot("Skiff"); break;
                case 10:
                    Require(filmTime>5 && Save() && saved.X==landing.x && saved.Size==zoom,"camera leaked into save");
                    RunFilm(3.35f); world.CheckShoreCut(true,true); Shot("Bank"); break;
                case 11: RunFilm(1.05f); Shot("Pullback"); break;
                case 12:
                    RunFilm(7);
                    Require(!InFilm && panel==Panel.Map && Personal && !town.HasTarget && world.Centre==landing && world.Size==zoom &&
                        town.DayTick==saved.Town.DayTick,"handoff");
                    world.CheckShoreCut(true,true);
                    RefreshScreen();
                    Require(town.Unread(Letter.Signe) && !town.SupperPromised && hitLayer.Q<ScreenAction>("Later")==null,"quiet journal");
                    Shot("Playable"); break;
                case 13:
                    GuestAction("Journal");
                    GuestAction("Unread · 2");
                    GuestAction("Signe · A place at supper");
                    Require(!town.Unread(Letter.Signe) && !town.SupperPromised,"unintended reply");
                    Shot("Signe"); break;
                case 14:
                    GuestAction("Unfold the sketch");
                    Require(!town.HasTarget && !town.CabinSearched,"sketch started a walk");
                    Shot("Sketch"); break;
                case 15:
                    GuestAction("Back to letter"); GuestAction("Missions"); Shot("Missions"); break;
                case 16:
                    GuestAction("Go fishing");
                    for(int i=0;i<800 && !town.ReelReady;i++) Advance(.05f);
                    Require(town.ReelReady,"arrive at water");
                    GuestAction("Reel");
                    Require(town.ReelAttempt==1,"reel");
                    Advance(10);
                    Require(town.PersonalFish==1,"catch");
                    break;
                case 17:
                    StartValley(saved);
                    Require(!InFilm && panel==Panel.Map,"resume");
                    BeginRiver(); RunFilm(16); RefreshScreen(); SkipOpening();
                    Require(!InFilm && panel==Panel.Map && !town.HasTarget && !memories[0] && !memories[1],"skip");
                    BeginRiver(); RunFilm(LiveOffset+8.6f);
                    Require(seatedFrame && !world.View.targetTexture,"missing dissolve or redirected camera");
                    SkipOpening();
                    Require(!InFilm && !seatedFrame && panel==Panel.Map && world.Centre==landing,"skip dissolve");
                    break;
                case 18:
                    reduced=true;
                    BeginRiver();
                    Require(!InFilm,"reduced"); reduced=false; break;
                case 19:
                    BeginRiver(); RunFilm(38);
                    Require(!InFilm && panel==Panel.Map && town.Unread(Letter.Signe) && !town.SupperPromised,"optional mail");
                    float before=town.Workers[town.Player].X;
                    town.Tick(.25f,-1,0);
                    Require(town.Workers[town.Player].X<before,"walk inland"); break;
                case 20:
                    StartMeadow(true);
                    Require(!InFilm && panel==Panel.Planner,"village"); break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
