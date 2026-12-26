#if UNITY_STANDALONE_OSX && !VALLEY_PROFILE
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        Pole nearPost,farPost;
        int initialBoards;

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
                    Press("Power grid");
                    Press("Power poles");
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
