#if VALLEY_PROOF
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Pole nearPost,farPost;
        int initialBoards;

        ProofAction CheckPowerView(int step)
        {
            if(step<=1) return CheckUtilityYards(step);
            void Preview(int number)
            {
                var grid=town.PowerGrid();
                for(int r=1;r<20;r++)
                for(int x=-r;x<=r;x++)
                for(int z=-r;z<=r;z++)
                {
                    if(Math.Max(Math.Abs(x),Math.Abs(z))!=r || grid.GroupAt(x,z)!=number ||
                        !town.MachineGround(Machine.Battery,x,z)) continue;
                    FrameWorkshop(x,z,9);
                    PickMachine(new Vector2Int(x,z));
                    RefreshScreen();
                    if(artLayer.Q<ReachGuide>()==null || world.VisibleMachines!=town.Machines.Count+1)
                        throw new Exception("Missing power preview");
                    return;
                }
                throw new Exception("No test yard on grid "+number);
            }
            switch(step)
            {
                case 2:
                    Map();
                    for(int i=5;i<=10 && town.Poles.Count==1;i++)
                        for(int j=-5;j<=5 && town.Poles.Count==1;j++) town.ChangePole(i,j,false);
                    if(town.PowerGrid().Groups!=2) throw new Exception("Two grids required");
                    var post=town.Poles[1];
                    for(int x=post.X-5;x<=post.X+5 && town.Machines.Count==0;x++)
                        for(int z=post.Z-5;z<=post.Z+5 && town.Machines.Count==0;z++)
                            if(town.PowerGrid().GroupAt(x,z)==1) town.ChangeMachine(Machine.Workshop,x,z,false);
                    if(town.Machines.Count!=1) throw new Exception("Need a workshop");
                    var shop=town.Machines[0];
                    if(!town.OrderMachine(shop,HandBatch.Gear)) throw new Exception("Missing workshop order");
                    UntilYard(Machine.Workshop,town.NeedsPower);
                    var flow=town.PowerAt(post.X,post.Z);
                    if(flow.Generation!=0 || flow.Demand-flow.Used!=10 ||
                        !GridReading(town.PowerGrid(),post).Contains("Unmet 10") ||
                        town.PowerAt(-4,0).Generation==0) throw new Exception("Isolate load and supply");
                    initialBoards=town.SparePlanks;
                    StartMachine(Machine.Battery);
                    Preview(0);
                    Shot("Supply");
                    break;
                case 3: Preview(1); Shot("Shortage"); break;
                case 4: Preview(-1); Shot("OffGrid"); break;
                case 5:
                    PressPower("Cancel");
                    RefreshScreen();
                    if(artLayer.Q<ReachGuide>()!=null || town.Machines.Count!=1 || town.Poles.Count!=2 ||
                        town.SparePlanks!=initialBoards || tool!=Tool.Inspect) throw new Exception("End power preview");
                    Shot("Clear");
                    break;
                case 6:
                    Open(Panel.Ledger);
                    PressPower("Power");
                    if(panel!=Panel.Power || page!=2 || gridIndex!=0) throw new Exception("Ledger network");
                    Shot("FirstNetwork");
                    break;
                case 7:
                    PressPower("Next network");
                    if(gridIndex!=1) throw new Exception("Disconnected network");
                    Shot("SecondNetwork");
                    break;
                case 8:
                    PressPower("Next network");
                    if(gridIndex!=0) throw new Exception("Network wrap");
                    PressPower("Machines");
                    if(page!=1) throw new Exception("Machine choices");
                    Shot("GridMachines");
                    break;
                case 9:
                    PressPower("Ledger");
                    if(panel!=Panel.Ledger) throw new Exception("Return from network");
                    Back();
                    OpenPower();
                    PressPower("Manage grid");
                    PressPower("×");
                    if(panel!=Panel.Construct) throw new Exception("Return to building");
                    break;
            }
            return ProofAction.Hold;
        }

        ProofAction CheckPowerPoles(int step)
        {
            if(step<=5) return CheckVillageCopper(step);
            void Press(string title)
            {
                RefreshScreen();
                SubmitButton(hitLayer.Q<ScreenAction>(title) ?? throw new Exception("Unavailable: "+title));
                RefreshScreen();
            }
            void Select(Pole p,float height=0)
            {
                Pick(world.PoleScreen(p.X,p.Z,height));
                RefreshScreen();
                if(target!=new Vector2Int(p.X,p.Z)) throw new Exception("Missed pole "+p.X+","+p.Z+" got "+target);
            }
            void Check(int count,int links)
            {
                var grid=town.PowerGrid();
                if(town.Poles.Count!=count || town.Wire!=4-count || town.SparePlanks!=initialBoards-count ||
                    grid.Spans.Count+grid.Leads.Count!=links || world.VisiblePoleSpans!=links)
                    throw new Exception($"Network {town.Poles.Count} posts {town.Wire} wire {town.SparePlanks} boards {world.VisiblePoleSpans} shown");
            }
            switch(step)
            {
                case 6:
                    PressOrder(MapCommand.DoneOrders);
                    for(int i=0;i<5000 && town.SparePlanks<2;i++) Advance(.05f);
                    initialBoards=town.SparePlanks;
                    if(initialBoards<2 || !town.Sites[2].Complete) throw new Exception("Need renewable boards and sawmill");
                    ChoosePolePair(town.Sites[2]);
                    ExecuteMap(MapCommand.Build,0);
                    Shot("BuildPoles");
                    break;
                case 7:
                    Press("Power");
                    ChoosePlan(1);
                    if(tool!=Tool.Poles) throw new Exception("Pole tool");
                    var mill=town.Sites[2];
                    FrameWorkshop((mill.X+farPost.X)*.5f,(mill.Z+farPost.Z)*.5f,narrow ? 5.2f : 4.7f);
                    Select(nearPost);
                    if(world.VisiblePoleSpans!=1 || town.Wire!=4) throw new Exception("Mill preview");
                    Press("Cancel");
                    Check(0,0);
                    Select(nearPost);
                    Press("Place pole");
                    Check(1,1);
                    Select(farPost);
                    if(world.VisiblePoleSpans!=2 || town.Wire!=3) throw new Exception("Span preview");
                    Shot("SpanPreview");
                    break;
                case 8:
                    Press("Place pole");
                    Check(2,2);
                    Press("Done");
                    if(!Save()) throw new Exception("Save poles");
                    var checkpoint=ValleySave.Load();
                    if(checkpoint==null) throw new Exception("Lost poles");
                    checkpoint.Town.Poles.Add(nearPost);
                    if(ValleySave.Parse(JsonUtility.ToJson(checkpoint))!=null) throw new Exception("Duplicate pole");
                    Shot("SawmillGrid");
                    break;
                case 9:
                    StartValley(saved);
                    Check(2,2);
                    toast="";
                    PoleMode();
                    Select(nearPost,1.5f);
                    if(world.VisiblePoleSpans!=0 || town.Wire!=2) throw new Exception("Removal preview");
                    Shot("RecoverPole");
                    break;
                case 10:
                    Press("Remove pole");
                    Check(1,0);
                    Select(nearPost);
                    Press("Place pole");
                    Check(2,2);
                    Press("Done");
                    break;
                case 11:
                case 12:
                case 13:
                case 14:
                    world.Turn(1,true);
                    FrameWorkshop(nearPost.X,nearPost.Z,4.4f);
                    Check(2,2);
                    Shot("PoleView"+(step-10));
                    break;
                case 15:
                    return ProofAction.Finish;
            }
            return ProofAction.Hold;
        }

        void ChoosePolePair(Site mill)
        {
            int best=int.MaxValue;
            for(int z=-3;z<=3;z++)
            for(int x=-3;x<=3;x++)
            {
                int px=mill.X+x,pz=mill.Z+z;
                if(!town.PoleGround(px,pz)) continue;
                for(int dz=-4;dz<=4;dz++)
                for(int dx=-4;dx<=4;dx++)
                {
                    if((x+dx)*(x+dx)+(z+dz)*(z+dz)<=36 || !town.PoleGround(px+dx,pz+dz)) continue;
                    int score=(px+dx)*(px+dx)+(pz+dz)*(pz+dz)+dx*dx+dz*dz;
                    if(score>=best) continue;
                    best=score;
                    nearPost=new Pole(px,pz);
                    farPost=new Pole(px+dx,pz+dz);
                }
            }
            if(best==int.MaxValue) throw new Exception("No clear mill leads");
        }
    }
}
#endif
