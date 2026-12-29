#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckToday(int step)
        {
            switch(step)
            {
                case 1:
                    saved=null;
                    GuestAction("Play");
                    GuestAction("River Meadow");
                    GuestAction("Start as Runa");
                    // No manual save, suspension or simulation tick can mask a missing first checkpoint.
                    var first=ValleySave.Load();
                    if(!Personal || first==null || !first.Town.SoloJourney || first.Town.LayoutSeed!=town.LayoutSeed ||
                        first.Overview || first.ChoosingMayor) throw new Exception("Fresh Runa was not saved on entry");
                    StartValley(first);
                    toast="";
                    break;
                case 2:
                    GuestAction("Journal");
                    if(innPage!=InnPage.Journal || town.UnreadLetters!=2 || town.HasTarget || town.SupperPromised)
                        throw new Exception("Today must be optional");
                    Shot("TodaySolo");
                    break;
                case 3:
                    GuestAction("Show on map");
                    if(panel!=Panel.Map || town.HasTarget || town.UnreadLetters!=2 || town.SupperPromised ||
                        world.Centre!=new Vector2(town.PostX,Town.PostZ)) throw new Exception("Map focus must only inspect");
                    break;
                case 4:
                    GuestAction("Journal");
                    GuestAction("Preview fire");
                    if(!target.HasValue || town.BuildingStop || town.HasStop || town.Timber!=1 || town.HasTarget)
                        throw new Exception("Fire preview spent or moved");
                    Map();
                    break;
                case 5:
                    GuestAction("Journal");
                    GuestAction("Signe · A place at supper");
                    if(town.UnreadLetters!=1 || town.SupperPromised || town.HasTarget) throw new Exception("Reading changed supper");
                    GuestAction("Back");
                    GuestAction("Edda · Tonight at the Lantern");
                    if(town.UnreadLetters!=0 || town.InvitedDay!=0 || town.HasTarget) throw new Exception("Reading accepted supper");
                    GuestAction("Close journal");
                    break;
                case 6:
                    StartMeadow(true);
                    var pending=ValleySave.Load();
                    if(pending==null || !pending.ChoosingMayor) throw new Exception("Planner choice lost");
                    StartValley(pending);
                    GuestAction("Explore as Runa");
                    var appointed=ValleySave.Load();
                    if(appointed==null || appointed.ChoosingMayor || !appointed.Town.Planning)
                        throw new Exception("Appointment was not saved");
                    StartValley(appointed);
                    if(!Personal || !town.GuidingHero || town.UnreadLetters!=0 || town.Steward!=0)
                        throw new Exception("Restore exploration from the village");
                    Shot("VillageExplorer");
                    break;
                case 7:
                    GuestAction("Journal");
                    if(hitLayer.Q<ScreenAction>("Browse fish")==null || hitLayer.Q<ScreenAction>("Archive")!=null)
                        throw new Exception("No exploration lead");
                    GuestAction("River lamp");
                    if(hitLayer.Q<ScreenAction>(SupperLabel)!=null) throw new Exception("Unavailable supper request");
                    GuestAction("Browse fish");
                    if(innPage!=InnPage.Angling) throw new Exception("No fish log");
                    GuestAction("Today");
                    Shot("TodayExplorer");
                    break;
                case 8:
                    GuestAction("Village view");
                    if(Personal || !town.Planning || town.UnreadLetters!=0) throw new Exception("View switch changed plans");
                    GuestAction("Journal");
                    Shot("TodayVillage");
                    break;
                case 9:
                    GuestAction("Show on map");
                    if(panel!=Panel.Map || !town.Planning) throw new Exception("Site inspection changed authority");
                    town.Day=4;
                    GuestAction("Journal");
                    if(town.Request!=Favour.Roof) throw new Exception("Missing day four request");
                    Shot("TodayRequest");
                    break;
                case 10:
                    GuestAction("See request");
                    if(panel!=Panel.Requests || town.Reply!=Answer.Waiting) throw new Exception("Unasked reply");
                    Back();
                    if(panel!=Panel.Lantern || innPage!=InnPage.Journal) throw new Exception("Request lost its journal origin");
                    break;
                case 11:
                    GuestAction("See request");
                    GuestAction("Decline");
                    Back();
                    RefreshScreen();
                    if(town.Reply!=Answer.Declined || hitLayer.Q<ScreenAction>("See request")!=null)
                        throw new Exception("Declined request returned");
                    break;
                case 12:
                    town.Day=10;
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("See request")==null) throw new Exception("Last day hidden");
                    town.Day++;
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("See request")!=null) throw new Exception("Expired request offered");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
