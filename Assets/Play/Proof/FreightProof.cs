#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        string freightStart;
        int freightMill,cutX,cutZ,harvestTicks,packTicks,boatTicks,receiptTicks,seedStock,firstCut;
        int freightTicks,freightWait,freightStartTick;

        ProofAction CheckFreight(int step)
        {
            if(step<=9) return CheckHarbour(step,false);
            const int low=Town.LowerWharf,high=Town.UpperWharf;
            bool boat=step>=19;
            string route=boat ? "Skiff" : "Walk";
            void Check(bool ok,string detail)
            {
                if(!ok) throw new Exception($"Freight {step} {route}: {detail}");
            }
            Worker Runa() => town.Workers[town.Player];
            Site Saw() => town.Sites[freightMill];
            void Frame(int x,int z,float size=3.6f)
            {
                world.RotateMap(-world.Yaw);
                world.Size=zoom=narrow ? size*1.6f : size;
                world.Focus(x,z);
                world.Refresh(0,false);
                toast="";
            }
            void Orders()
            {
                GuestAction("Actions");
                GuestAction("Harbour");
            }
            void Travel(Func<bool> pending,bool carrying)
            {
                for(int i=0;i<1800 && pending();i++)
                {
                    if(carrying)
                    {
                        int pack=Runa().Count(Good.Log),aboard=town.SkiffLoad.Count;
                        Check(pack+aboard==1 && Saw().Logs==0,"single custody");
                        packTicks+=pack;
                        boatTicks+=aboard;
                        if(aboard==1 && !town.HasTarget) freightWait++;
                    }
                    if(step==10) town.Tick(.05f,busy:true);
                    else Advance(.05f);
                    freightTicks++;
                }
                Check(!pending(),"journey stalled");
                world.Refresh(0,false);
            }
            if(step==10)
            {
                Check(Runa().Add(Good.Log),"second repair timber");
                GuestAction("Repair with 1 pack log");
                var x=town.LandingX(low);
                freightMill=-1;
                for(int radius=0;radius<=12 && freightMill<0;radius++)
                for(int z=low-radius;z<=low+radius && freightMill<0;z++)
                for(int i=x-radius;i<=x;i++)
                {
                    if(Math.Max(x-i,Math.Abs(z-low))!=radius || !town.CanPlace(Kind.Sawmill,i,z)) continue;
                    freightMill=town.Sites.Count;
                    town.RegisterSite(new Site {Kind=Kind.Sawmill,X=i,Z=z,Complete=true});
                    break;
                }
                Check(freightMill>0,"empty mill site");
                GuestAction("Walk to Bend");
                Travel(()=>town.HasTarget,false);
                Check(town.AtLanding(high) && Runa().Count(Good.Log)==0,"start empty");
                // The village's original firs grow west of the hall. Raise one by the upper landing.
                int count=town.Trees.Count;
                for(int dx=1;dx<=5 && !town.HasTarget;dx++)
                for(int dz=-2;dz<=2;dz++)
                {
                    cutX=Town.Fine(town.LandingX(high)-dx);
                    cutZ=Town.Fine(high+dz);
                    if(town.Tend(cutX,cutZ,PlotKind.Sapling)=="") break;
                }
                Check(town.HasTarget,"plant by Bend");
                Travel(()=>town.HasTarget,false);
                Check(town.Trees.Count==count+1,"one sapling");
                Check(town.MoveTo(town.LandingX(high),high)=="","back to Bend");
                Travel(()=>town.HasTarget || !town.Trees[count].Ripe,false);
                Check(town.PreviewTree(town.Trees[count]).Ready && Save(),"source and checkpoint");
                freightStart=JsonUtility.ToJson(saved);
                return ProofAction.Hold;
            }
            switch((step-11)%8)
            {
                case 0:
                    var restored=ValleySave.Parse(freightStart);
                    Check(restored!=null,"same-build reload");
                    StartValley(restored);
                    freightTicks=packTicks=boatTicks=freightWait=0;
                    reduced=false;
                    seedStock=town.FirSeeds;
                    freightStartTick=town.DayTick;
                    Check(town.AtLanding(high) && town.SkiffFrom==high && town.SkiffLoad.Empty &&
                        Runa().Count(Good.Log)==0 && Saw().Logs==0 && Saw().MadeToday==0,"matched start");
                    int tx=Town.Parent(cutX),tz=Town.Parent(cutZ);
                    Frame(tx,tz);
                    Pick(world.View.WorldToScreenPoint(world.Ground(tx,tz)));
                    Check(selectedTree!=null && selectedTree.GX==cutX && selectedTree.GZ==cutZ,"same fir");
                    Shot(route+"Fir");
                    break;
                case 1:
                    GuestAction("Cut fir");
                    Check(town.HasTarget && town.PackHarvest,"explicit cut");
                    Travel(()=>town.HasTarget,false);
                    harvestTicks=freightTicks;
                    Check(Runa().Count(Good.Log)==1 && Array.Exists(Runa().Slots,s=>s.Good==Good.Log && s.Fresh==1),"one fresh log");
                    if(!boat) firstCut=harvestTicks;
                    else Check(firstCut==harvestTicks,"same harvest time");
                    Orders();
                    GuestAction("Walk to Bend");
                    Travel(()=>town.HasTarget,true);
                    Check(town.AtLanding(high),"return to boat");
                    Frame(town.LandingX(high)+1,high);
                    Orders();
                    if(boat) GuestAction("Load 1 pack log");
                    Shot(route+"Load");
                    break;
                case 2:
                    if(boat)
                    {
                        GuestAction("Send log to Willows");
                        Orders();
                    }
                    GuestAction("Walk to Willows");
                    Travel(()=>town.HasTarget || town.SailingTicks>0,true);
                    Check(town.AtLanding(low) && (!boat || town.SkiffFrom==low),"meet on bank");
                    Frame(town.LandingX(low)+1,low);
                    Shot(route+"Bank");
                    break;
                case 3:
                    if(boat)
                    {
                        Orders();
                        GuestAction("Take log into pack");
                        GuestAction("Back to shore");
                    }
                    Check(town.MoveTo(Saw().GateX,Saw().GateZ)=="","last mile");
                    Travel(()=>town.HasTarget,true);
                    Check(town.CanDeliverLog(Saw()) && town.SkiffLoad.Empty,"gate");
                    SelectSite(freightMill,true);
                    Shot(route+"Gate");
                    break;
                case 4:
                    Check(Town.StopAt(Saw())==WorkshopStop.Blocked,"empty rack stop");
                    PressOrder(MapCommand.DeliverLog,"Deliver log");
                    Check(Town.StopAt(Saw())==WorkshopStop.None,"timber stop cleared");
                    world.Refresh(0,false);
                    receiptTicks=freightTicks;
                    Check(Saw().Logs==1 && Runa().Count(Good.Log)==0 && town.FirSeeds==seedStock+1 &&
                        !town.CanDeliverLog(Saw()) && receiptTicks-harvestTicks==packTicks+boatTicks,"receipt or timing");
                    Check(Saw().Status=="Log received" && Saw().Shift.Last==SiteActivity.Logs,"immediate mill feedback");
                    Shot(route+"Receipt");
                    break;
                case 5:
                    Deselect();
                    Travel(()=>!town.Workers.Exists(w=>w.SiteIndex==freightMill && w.Task==Work.Processing),false);
                    Frame(Saw().X,Saw().Z,2.4f);
                    world.Turn(2);
                    var sawyer=town.Workers.Find(w=>w.SiteIndex==freightMill && w.Task==Work.Processing);
                    int halfway=sawyer.Timer/2;
                    Travel(()=>sawyer.Timer>halfway,false);
                    var lever=world.transform.Find("Sawmill/Feed lever");
                    Check(sawyer.Product==Good.Plank && lever &&
                        Vector3.Distance(world.transform.Find(sawyer.Name).position,lever.position)<.6f,"operator at lever");
                    Shot(route+"Saw");
                    break;
                case 6:
                    Travel(()=>Saw().MadeToday==0,false);
                    Check(Saw().MadeToday==2 && Saw().Logs==0 && town.FirSeeds==seedStock+1,"two planks");
                    Check(town.DayTick-freightStartTick==freightTicks,"measured fixed steps");
                    Debug.Log($"FREIGHT {route} fir={cutX},{cutZ} mill={Saw().X},{Saw().Z} harvest={harvestTicks} receipt={receiptTicks} output={freightTicks} pack={packTicks} boat={boatTicks} wait={freightWait} planks={Saw().MadeToday}");
                    Shot(route+"Planks");
                    break;
                case 7:
                    Check(Save(),"output checkpoint");
                    break;
            }
            return ProofAction.Hold;
        }
    }
}
#endif
