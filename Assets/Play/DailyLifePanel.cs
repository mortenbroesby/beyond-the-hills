using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void DayReport(float x,float y,float width)
        {
            bool smoking=town.Learned(Study.Smoking);
            string food=town.PackedSupper ? $"Packed supper · {town.Fish} fish" : $"{town.Fish} fish · Bread {town.Available(Good.Bread)} / {town.SupperCost}";
            if(smoking) food=$"{town.Fish} fish · {town.SmokedFish} smoked · "+
                (town.PackedSupper ? "Packed" : $"Bread {town.Available(Good.Bread)}/{town.SupperCost}");
            if(town.Berries>0) food=$"{town.Berries} berries · {town.Fish+town.SmokedFish} fish · "+(town.PackedSupper?"Packed":$"Bread {town.Available(Good.Bread)}/{town.SupperCost}");
            Label(x,y,width,34,$"{food}   ·   Beds {town.Beds}/{town.Villagers}",town.Berries>0?14:smoking?15:17,true,Gold);
            int remaining=SimulationClock.NormalSeconds(Town.SupperTick-town.DayTick);
            string meal=town.DayTick<Town.SupperTick ? $"Supper in {remaining/60}:{remaining%60:00}" : "Supper served";
            if(town.Day>1 || town.DayTick>=Town.SupperTick) meal+=$"   ·   Last meal {town.LastSupper}/{town.LastDiners} fed";
            Label(x,y+32,width,32,meal,16);
            float col=(width-6)/2;
            for(int i=0;i<town.Villagers;i++)
            {
                Worker w=town.Workers[i];
                float left=x+(i%2)*(col+6), top=y+69+(i/2)*58;
                Inset(new Rect(left,top,col,54),Walnut);
                Portrait(i,left+2,top+6,42);
                Site home=town.HomeOf(w);
                string bed=home==null?"Floor":"#"+(town.Sites.IndexOf(home)+1);
                Label(left+43,top+2,col-44,23,w.Name+" · "+bed,15,true,Gold);
                string state=w.Warnings>0 ? $"! {w.Warnings}/{Town.WarningLimit}" : w.Task==Work.Sleeping ? "Asleep" : w.MissedMeals>0 ? "Hungry" : town.HasHut(w,Kind.Fishery) ? "Fisherman" : town.HasHut(w,Kind.Forager) ? "Forager" : town.Mood(w);
                Label(left+41,top+24,col-42,27,$"{town.Happiness(w)}% · {state}",14,true,w.Warnings>0 ? Gold : Cream);
            }
            string news=town.FarmNeedsSeed ? (town.Finds.Count>0 ? "No seed at the farm. Deliver grain or gather wild seeds." :
                "Out of seed. Return fresh grain or check for wild seeds at dawn.") :
                "A bed and supper make villagers happy. Village jobs take 15% less time.";
            if(town.DepartureDay==town.Day) news=town.LastDeparture+". Belongings returned.";
            else if(town.Workers.Exists(w=>w.Warnings>0)) news="Give them beds and supper. After 3 warnings, one may leave at dawn.";
            Label(x+4,y+302,width-8,56,news,15);
            if(Button(x,y+366,col,"Tutorials",size:16)) Open(Panel.Tutorials);
            if(Button(x+width-col,y+366,col,"Build cottage",true,true,15))
                RequestVillage(()=>PlaceMode(Kind.Cottage));
        }

        // Guide the player to a useful spot. The normal tools still confirm every order.
        void ShowPatch()
        {
            if(town.Finds.Count==0) return;
            var f=town.Finds.Find(p=>town.Known(p.X,p.Z) && !town.AcrossRiver(p.X,p.Z));
            if(f==null) { Choose(PlotKind.Walk); Notice("Walk into the mist to discover new patches."); return; }
            Choose(PlotKind.Gather);
            world.Focus(f.X,f.Z);
        }

        static readonly Vector2Int[] Neighbours={Vector2Int.right,Vector2Int.down,Vector2Int.left,Vector2Int.up};

        void SuggestPlot(PlotKind kind=PlotKind.Plant)
        {
            Choose(kind);
            var worker=town.Workers[town.Controlled];
            int x=Town.Fine(worker.X), z=Town.Fine(worker.Z);
            // Continue a nearby row only on an explicit sow preview.
            if(kind==PlotKind.Plant && town.GrainSeeds>0)
            {
                for(int n=town.Plots.Count-1;n>=0;n--)
                {
                    var p=town.Plots[n];
                    if(p.Kind!=PlotKind.Plant || Max(Abs(x-p.GX),Abs(z-p.GZ))>3) continue;
                    foreach(var offset in Neighbours)
                    {
                        var cell=new Vector2Int(p.GX,p.GZ)+offset;
                        if(town.SpotIssue(cell.x,cell.y,PlotKind.Plant)!=null) continue;
                        world.Focus(Town.FineCentre(cell.x),Town.FineCentre(cell.y));
                        SelectSpot(cell);
                        return;
                    }
                }
            }
            // Leave room to see the soil beside the villager's boots.
            for(int ring=2;ring<=6;ring++)
                for(int j=-ring;j<=ring;j++)
                    for(int i=-ring;i<=ring;i++)
                    {
                        if(Max(Abs(i),Abs(j))!=ring || town.SpotIssue(x+i,z+j,kind)!=null) continue;
                        world.Focus(Town.FineCentre(x+i),Town.FineCentre(z+j));
                        SelectSpot(new Vector2Int(x+i,z+j));
                        return;
                    }
            Notice("Walk to open ground to start a garden.");
        }

        void ValleyLesson()
        {
            if(town.HasTarget || town.Workers[town.Controlled].Task!=Work.Manual || gardenCell.HasValue) return;
            var w=town.Workers[town.Controlled];
            Plot ripe=town.Plots.Find(p=>p.Kind==PlotKind.Plant && p.Ripe);
            Plot growing=town.Plots.Find(p=>p.Kind==PlotKind.Plant);
            bool gathered=town.FoundSeeds || town.Finds.Count==0;
            bool needSeed=town.GrainSeeds==0 && town.Finds.Count>0;
            bool delivered=town.DeliveredGrain && !town.FarmNeedsSeed;
            if(gardenTool!=PlotKind.Walk && gardenTool!=PlotKind.Gather &&
                gardenTool!=PlotKind.Harvest && gardenTool!=PlotKind.Plant) return;

            bool Offer(string hint,string action)
            {
                float width=Min(W-24,narrow ? 510 : 368), left=narrow ? (W-width)/2 : 8;
                if(town.Tutorial==Lesson.Harvest)
                {
                    int stage=delivered ? 5 : w.FreshGrain>0 || ripe!=null ? 4 : growing!=null ? 3 :
                        gathered && !needSeed ? 2 : town.Walked || gardenTool==PlotKind.Gather ? 1 : 0;
                    Card(left,72,width,94);
                    int host=town.Steward>=0 ? town.Steward : town.Player;
                    Portrait(host,left+6,77,38);
                    Label(left+47,76,width-90,26,town.Workers[host].Name+"  ·  First harvest  "+stage+"/5",16,true,Gold);
                    float part=(width-96)/5;
                    for(int i=0;i<5;i++)
                        Box(new Rect(left+48+i*part,104,part-4,4),i<stage ? Gold : Walnut,2);
                    if(Dismiss(new Rect(left+width-45,73,44,44))) { town.SetLesson(Lesson.Off); return false; }
                    Label(left+7,111,width-127,50,hint,15,true);
                    return Button(left+width-114,114,106,action,true,true,15);
                }
                Card(left,72,width,58);
                Label(left+6,74,width-158,54,hint,15,true);
                if(Dismiss(new Rect(left+width-45,78,44,44))) { town.SetLesson(Lesson.Off); return false; }
                return Button(left+width-151,79,104,action,true,true,15);
            }

            if(town.Tutorial==Lesson.Iron)
            {
                if(gardenTool!=PlotKind.Walk) return;
                if(w.IronTool)
                {
                    if(Offer("Iron tool ready. See who can use it.","Skills"))
                    {
                        town.SetLesson(Lesson.Off);
                        neighbour=town.Controlled;
                        Open(Panel.Trades);
                    }
                    return;
                }
                if(w.Gear!=Gear.Pickaxe && System.Array.Exists(w.Slots,s=>s.Tool==Gear.Pickaxe) && w.Ore==0 && town.Iron==0 && town.Ore<2)
                {
                    if(Offer("Tap your pickaxe to equip it.","Pack")) Open(Panel.Pack);
                    return;
                }
                bool needsHall=w.Ore>0 || town.Ore>=2 || town.Iron>0 || w.Gear!=Gear.Pickaxe || w.OreRoom==0;
                if(needsHall && !town.AtHall)
                {
                    if(Offer("Bring your pack to the hall.","Go home")) Notice(town.MoveTo(0,1));
                }
                else if(w.Ore>0)
                {
                    if(Offer("Unload your ore at the hall.","Metalwork")) { Open(Panel.Forge); metalwork=true; }
                }
                else if(town.Iron>0 && w.Gear!=Gear.None && w.Gear!=Gear.Lantern)
                {
                    if(Offer("Spend one iron to upgrade your tool.","Metalwork")) { Open(Panel.Forge); metalwork=true; }
                }
                else if(town.Ore>=2 && town.Iron==0)
                {
                    if(town.Available(Good.Log)>0)
                    {
                        if(Offer("Smelt two ore with one hall log.","Metalwork")) { Open(Panel.Forge); metalwork=true; }
                    }
                    else if(w.Count(Good.Log)>0)
                    {
                        if(Offer("Give a log to the hall for fuel.","Pack")) FocusGood(Good.Log);
                    }
                    else if(Offer("Deliver a fir log to fuel the forge.","Fell fir")) Choose(PlotKind.Fell);
                }
                else if(w.Gear==Gear.None)
                {
                    string tip=town.Iron>0 ? "Craft a tool for your iron upgrade." :
                        town.CanEquip(Gear.Pickaxe) ? "Craft a pickaxe with a plank and stone." : "Check spare planks and stone at the hall.";
                    if(Offer(tip,"Craft")) { Open(Panel.Forge); ChooseRecipe(Gear.Pickaxe); }
                }
                else if(w.Gear!=Gear.Pickaxe)
                {
                    if(Offer("Craft a pickaxe to carry alongside your tool.","Craft")) { Open(Panel.Forge); ChooseRecipe(Gear.Pickaxe); }
                }
                else if(town.Entrance==null)
                {
                    if(Offer("Mining needs an open quarry. Check plans.","Council")) Open(Panel.Council);
                }
                else if(town.Veins[0]+town.Veins[1]+town.Veins[2]==0)
                {
                    if(Offer("Seams empty. Check stored ore and tools.","Pack")) Open(Panel.Pack);
                }
                else if(Offer(w.OreRoom==0?"Give supplies to the hall to make room." :
                    "Mine two ore. Pack logs to go deeper.","Pack")) Open(Panel.Pack);
                return;
            }

            if(w.FreshGrain>0)
            {
                if(town.AtHall)
                {
                    if(!Offer("Give grain to the hall to return its seed.","Pack")) return;
                    FocusGood(Good.Grain);
                }
                else if(Offer("Bring your grain home.","Go home"))
                {
                    Choose(PlotKind.Walk);
                    town.MoveTo(0,1);
                }
            }
            else if(delivered)
            {
                if(!Offer("First harvest delivered! See who you helped.","Village life")) return;
                town.SetLesson(Lesson.Off);
                Open(Panel.Daily);
            }
            else if(ripe!=null)
            {
                if(!Offer("Golden grain! Pick it for the hall or your pack.","Show crop")) return;
                PreviewCrop(ripe);
            }
            else if(needSeed || (!gathered && growing==null))
            {
                if(!town.Walked && gardenTool==PlotKind.Walk && !needSeed)
                {
                    string move=Input.touchSupported ? "Drag the stick or tap a path." : "Use WASD or click a path.";
                    if(Offer("Hi, "+w.Name+"! "+move,"Show patch")) ShowPatch();
                }
                else if(gardenTool==PlotKind.Gather)
                {
                    if(Offer("Tap Seeds in the meadow, then Gather.","Find again")) ShowPatch();
                }
                else if(Offer(needSeed ? "No seed left. Find a wild patch." : "Let's find wild grain for our first harvest.","Show patch")) ShowPatch();
            }
            else if(growing!=null)
            {
                int seconds=CeilToInt((1-growing.Growth)*30/SimulationClock.ClockRate);
                if(Offer($"Grain in {seconds}s. Check the growing ears.","View crop")) PreviewCrop(growing);
            }
            else if(town.GrainSeeds>0)
            {
                if(Offer($"You have {town.GrainSeeds} grain seeds. Sow one nearby.","Find soil")) SuggestPlot();
            }
            else if(Offer("No seeds. Return grain or explore at dawn.","Pack")) Open(Panel.Pack);
        }
    }
}
