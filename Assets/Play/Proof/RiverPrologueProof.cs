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
                RunFilm(InkTime+.1f);
            }
            else if(step==2) RunFilm(.9f);
            else if(step==3) RunFilm(.8f);
            world.CheckMooredArrival();
            if(InFilm!=(step<=2) || world.Centre!=landing || world.Size!=zoom)
                throw new Exception("Unexpected movement at the bank");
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
                Require(InFilm && artLayer.Query<UnityEngine.UIElements.Label>().ToList().Exists(l=>l.text.Contains(words) && l.style.color.value.a==1),name);
                int beat=RiverBeatAt(filmTime);
                var sheet=memories[beat/3];
                Require(sheet && sheet.width==(upright ? 1536 : 1024) && sheet.height==(upright ? 1024 : 1536),"wrong sheet "+name);
                foreach(float aspect in new[]{.46f,.75f,1f,1.78f,2.17f})
                {
                    bool tall=aspect<1;
                    float w=tall ? 512 : 1024, h=tall ? 1024 : 512;
                    var first=RiverCrop(beat,0,aspect,w,h);
                    var last=RiverCrop(beat,1,aspect,w,h);
                    Require(Math.Abs(first.width-last.width)>first.width*.065f,"missing camera travel "+name);
                    if(name=="Farewell")
                    {
                        Require(last.width<first.width*.8f,"push towards the goodbye");
                        if(aspect==.46f || aspect==1.78f || aspect==2.17f)
                            Require(first.yMax>=h*.91f && first.yMin<=h*.15f,"full farewell");
                    }
                    if(name=="Journey") Require(last.width>first.width,"journey must open out");
                    for(int i=0;i<=10;i++)
                    {
                        var crop=RiverCrop(beat,i/10f,aspect,w,h);
                        Require(crop.xMin>=8 && crop.yMin>=8 && crop.xMax<=w-8 && crop.yMax<=h-8 &&
                            Math.Abs(crop.width/crop.height-aspect)<.001f,"unsafe crop "+name);
                    }
                }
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
                    // Sample the added full-opacity reading time near the end of each caption.
                    RunFilm(5.7f);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")==null,"Skip before interaction");
                    CheckPainting("Childhood","summers"); break;
                case 3:
                    RunFilm(12.5f-filmTime);
                    var corner=new UnityEngine.Vector2(W-48,26);
                    TrackFilmInput(corner,true,false,true);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")==null,"hidden press armed Skip");
                    TrackFilmInput(corner,false,true,false);
                    RefreshScreen();
                    Require(InFilm && hitLayer.Q<ScreenAction>("Skip")!=null,"tap reveal");
                    CheckPainting("Farewell","first snow"); break;
                case 4:
                    RunFilm(19.25f-filmTime);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")==null,"Skip timeout");
                    CheckPainting("Flood","Eleven winters"); break;
                case 5: RunFilm(25.5f-filmTime); CheckPainting("Letter","left too"); break;
                case 6: RunFilm(30.75f-filmTime); CheckPainting("Drawing","She hadn’t"); break;
                case 7: RunFilm(35.5f-filmTime); CheckPainting("Journey","came home"); break;
                case 8: RunFilm(1.6f); Shot("Bend"); break;
                case 9:
                    RunFilm(InkTime+.1f-filmTime);
                    TrackFilmInput(filmPointer+UnityEngine.Vector2.right*12,false,false,false);
                    RefreshScreen();
                    Require(hitLayer.Q<ScreenAction>("Skip")!=null,"mouse reveal");
                    Require(!memories[0] && !memories[1],"paintings retained over bank");
                    Shot("Skiff"); break;
                case 10:
                    Require(filmTime>5 && Save() && saved.X==landing.x && saved.Size==zoom,"camera leaked into save");
                    RunFilm(.4f); world.CheckMooredArrival(); Shot("Bank"); break;
                case 11: RunFilm(.17f); Shot("Reveal"); break;
                case 12:
                    RunFilm(7);
                    Require(!InFilm && panel==Panel.Map && Personal && !town.HasTarget && world.Centre==landing && world.Size==zoom &&
                        town.DayTick==saved.Town.DayTick,"handoff");
                    world.CheckMooredArrival();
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
                    BeginRiver(); RunFilm(InkTime+.4f);
                    Require(InFilm && !world.View.targetTexture,"redirected camera");
                    world.CheckMooredArrival();
                    SkipOpening();
                    Require(!InFilm && panel==Panel.Map && world.Centre==landing,"skip dissolve");
                    break;
                case 18:
                    reduced=true;
                    BeginRiver();
                    Require(!InFilm,"reduced"); reduced=false; break;
                case 19:
                    BeginRiver(); RunFilm(39.24f);
                    Require(InFilm,"early handoff");
                    RunFilm(.02f);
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
