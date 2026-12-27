#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckHints(int step)
        {
            if(step<=16) return CheckMeadow(step);
            void Toggle(bool expected)
            {
                SubmitButton(dialogRoot.Q<Button>("Village hints"));
                if(hints!=expected || PlayerPrefs.GetInt(HintsKey,-1)!=(expected?1:0) || town.Tutorial!=Lesson.Off)
                    throw new Exception("Independent hints preference");
            }
            void CheckDockHint(bool visible)
            {
                RefreshScreen();
                if((hitLayer.Q<ScreenAction>(HintCaption)!=null)!=visible)
                    throw new Exception($"Expected hint {visible} on {panel} · {HintCaption}");
            }
            switch(step)
            {
                case 17:
                    Village(); Map(); Deselect();
                    if(hints || town.Villagers!=2) throw new Exception("Quiet founding");
                    CheckDockHint(false);
                    Settings();
                    break;
                case 18: Shot("Default"); break;
                case 19:
                    Toggle(true);
                    Back();
                    CheckDockHint(true);
                    Shot("Dock");
                    break;
                case 20:
                    Settings(); RefreshScreen();
                    Toggle(false); Back();
                    CheckDockHint(false);
                    Settings(); RefreshScreen();
                    Toggle(true); Back();
                    GuestAction(HintCaption);
                    if(panel!=Panel.Hints || town.SquareOpen) throw new Exception("Read only");
                    Shot("Guide");
                    break;
                case 21:
                    GuestAction("Build · Village");
                    if(panel!=Panel.Construct || SquareCard!=0 || town.SquareOpen) throw new Exception("Preview only");
                    Map(); Deselect();
                    if(!TrySquareProof()) throw new Exception("Start square");
                    town.SetStock(Good.Plank,8);
                    GuestAction(HintCaption);
                    GuestAction("Build · Homes");
                    if(panel!=Panel.Construct || !System.Array.Exists(DisplayedProjects,k=>k==Kind.FamilyCottage))
                        throw new Exception("Show homes");
                    Map();
                    bool placed=false;
                    for(int z=-6;z<=6 && !placed;z++)
                        for(int x=-10;x<=6 && !placed;x++) placed=town.Place(Kind.FamilyCottage,x,z);
                    if(!placed || InvitationStep().action!="View projects") throw new Exception("Wait for beds");
                    town.Sites[town.Sites.Count-1].BuildPriority=2;
                    for(int i=0;i<60 && town.Beds<3;i++) Advance(10);
                    if(town.Beds<3) throw new Exception($"Finish home {town.Sites[town.Sites.Count-1].Status} {town.Available(Good.Plank)}p {town.Available(Good.Stone)}s {town.Day}");
                    break;
                case 22:
                    town.SetStock(Good.Bread,0);
                    if(town.VisitorLoafGap<=0 || InvitationStep().build!=Kind.Fishery)
                        throw new Exception("Public food shortage");
                    town.SetStock(Good.Bread,12);
                    if(InvitationStep().action!="Review supplies") throw new Exception("Wait for dawn");
                    town.DayTick=Town.DaySeconds*20-1;
                    Advance(.1f);
                    toast="";
                    if(!town.VisitorWaiting || town.WelcomedNeighbour) throw new Exception("Dawn");
                    GuestAction(HintCaption);
                    Shot("Visitor");
                    break;
                case 23:
                    GuestAction("Review guest");
                    if(panel!=Panel.Square || town.Villagers!=2) throw new Exception("Review only");
                    GuestAction("Welcome "+town.VisitorName);
                    if(!town.WelcomedNeighbour || town.Villagers!=3 || !Save()) throw new Exception("Welcome");
                    StartValley(saved);
                    Village(); Map(); Deselect();
                    if(!town.WelcomedNeighbour || !hints) throw new Exception("Restore");
                    CheckDockHint(false);
                    Shot("Welcomed");
                    break;
                case 24: return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
