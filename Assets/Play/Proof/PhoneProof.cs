#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckPhone(int step)
        {
            if(step<=2) return CheckMeadow(step);
            void Settle()
            {
                RefreshScreen();
                focusSince=Time.unscaledTime-1;
                RefreshScreen();
                CheckDock();
            }
            switch(step)
            {
                case 3:
                    var clearing=Town.NewJourney(9);
                    var runa=clearing.Workers[clearing.Player];
                    runa.X=-2; runa.Z=3;
                    clearing.Trees.RemoveAll(p=>Town.Parent(p.GX)!=-3 || Town.Parent(p.GZ)!=3);
                    StartValley(null,clearing);
                    toast="";
                    world.Focus(-3,3);
                    Settle();
                    if(hitLayer.Q<ScreenAction>("Cut fir")==null) throw new Exception("Offer a single fir");
                    Shot("ReadyFir");
                    break;
                case 4:
                    var cut=hitLayer.Q<ScreenAction>("Cut fir");
                    SubmitButton(cut);
                    town.Trees.Add(new Plot {GX=Town.Fine(-4),GZ=Town.Fine(3),Kind=PlotKind.Sapling,Ripe=true,Growth=1});
                    world.Refresh(.1f);
                    RefreshScreen();
                    if(town.HasTarget) throw new Exception("Stale press cut a tree");
                    GuestAction("Choose");
                    Shot("TwoFirs");
                    break;
                case 5:
                    GuestAction("1   Cut fir");
                    if(town.HasTarget || selectedTree!=town.Trees[0]) throw new Exception("Choose before cutting");
                    GuestAction("Cancel");
                    town.Trees.RemoveAt(1);
                    Settle();
                    GuestAction("Cut fir");
                    if(!town.HasTarget || town.Tool!=PlotKind.Fell) throw new Exception("Single press cut");
                    break;
                case 6:
                    for(int i=0;i<200 && town.HasTarget;i++) Advance(.05f);
                    if(town.Timber!=2) throw new Exception("One more log");
                    Shot("FirstLog");
                    break;
                case 7:
                    var angler=town.Workers[town.Player];
                    for(int z=-12;z<=12;z++)
                    for(int x=-12;x<=12;x++)
                    {
                        if(!town.FishingSpot(x,z) || !town.PreviewBank(x,z).Ready) continue;
                        angler.X=x; angler.Z=z;
                        angler.SetPreviousFoot(x,z,false);
                        toast="";
                        world.Refresh(.1f);
                        world.Focus(x,z);
                        Settle();
                        if(hitLayer.Q<ScreenAction>("Fish")!=null) throw new Exception("Fishing offered on proximity");
                        if(hitLayer.Q<ScreenAction>("Gather")==null || !InWorkView(x,z)) continue;
                        if(!OfferResource(new Vector2Int(x,z))) continue;
                        Settle();
                        if(hitLayer.Q<ScreenAction>("Fish")==null || town.PersonalCast || markedWork.HasValue)
                            throw new Exception("Expected unmarked shore preview");
                        Shot("ReadyBank");
                        return ProofAction.Hold;
                    }
                    throw new Exception("No clear bank");
                case 8:
                    var bank=resourceCell.Value;
                    GuestAction("Fish");
                    var w=town.Workers[town.Player];
                    if(w.Task!=Work.Fishing || w.PickupX!=bank.x || w.PickupZ!=bank.y) throw new Exception("Wrong bank");
                    Shot("FirstCast");
                    break;
                case 9:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal));
                    RefreshScreen();
                    Shot("VillagePlan");
                    break;
                case 10:
                    int before=town.Sites.Count;
                    GuestAction("Plan woodcutter");
                    if(tool!=Tool.Place || blueprint!=Kind.Woodcutter || town.Sites.Count!=before)
                        throw new Exception("Only preview the project");
                    GuestAction("Cancel");
                    if(town.Sites.Count!=before) throw new Exception("Cancel without spending");
                    break;
                case 11:
                    StartValley(null,Town.InhabitedVillage(9,Difficulty.Normal,appointMayor:true));
                    RefreshScreen();
                    if(hitLayer.Q<ScreenAction>("Plan woodcutter")!=null) throw new Exception("Respect appointed planner");
                    GuestAction("See site");
                    if(site<0) throw new Exception("Inspect the frame");
                    Shot("MayorSite");
                    break;
                case 12:
                    var garden=Town.InhabitedVillage(9,Difficulty.Normal);
                    var root=garden.Plots.Find(p=>p.Ripe && p.Crop==Crop.Turnip);
                    garden.Plots.RemoveAll(p=>p!=root);
                    garden.Trees.Clear();
                    garden.Finds.Clear();
                    StartValley(null,garden);
                    ExecuteMap(MapCommand.Role,0);
                    var grower=town.Workers[town.Player];
                    grower.X=Town.Parent(root.GX); grower.Z=Town.Parent(root.GZ);
                    grower.SetPreviousFoot(grower.X,grower.Z,false);
                    world.Focus(grower.X,grower.Z);
                    world.Refresh(.1f);
                    Settle();
                    if(town.HasTarget || suggestion?.CropPlot!=root) throw new Exception("Offer the ready turnip");
                    Shot("ReadyCrop");
                    break;
                case 13:
                    var crop=suggestion.Value.CropPlot;
                    GuestAction("Harvest");
                    if(!town.HasTarget || town.Tool!=PlotKind.Harvest || town.TargetGX!=crop.GX ||
                        town.TargetGZ!=crop.GZ || town.PackHarvest) throw new Exception("Keep the full crop address and hall destination");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
