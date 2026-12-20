using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void DayReport(float x,float y,float width)
        {
            string food=town.PackedSupper ? "Packed supper" : $"Bread {town.Available(Good.Bread)} / {town.SupperCost} needed";
            Label(x,y,width,34,$"{food}   ·   Beds {town.Beds} / {town.Workers.Count}",17,true,Gold);
            int remaining=(Town.SupperTick-town.DayTick+19)/20;
            string meal=town.DayTick<Town.SupperTick ? $"Supper in {remaining/60}:{remaining%60:00}" : "Supper served";
            if(town.Day>1 || town.DayTick>=Town.SupperTick) meal+=$"   ·   Last meal {town.LastSupper}/{town.LastDiners} fed";
            Label(x,y+32,width,32,meal,16);
            float col=(width-6)/2;
            for(int i=0;i<town.Workers.Count;i++)
            {
                Worker w=town.Workers[i];
                float left=x+(i%2)*(col+6), top=y+69+(i/2)*58;
                Inset(new Rect(left,top,col,54),Walnut);
                Portrait(i,left+2,top+6,42);
                Site home=town.HomeOf(w);
                string bed=home==null?"Floor":"#"+(town.Sites.IndexOf(home)+1);
                Label(left+43,top+2,col-44,23,w.Name+" · "+bed,15,true,Gold);
                string state=w.Warnings>0 ? $"! {w.Warnings}/{Town.WarningLimit}" : w.Task==Work.Sleeping ? "Asleep" : w.MissedMeals>0 ? "Hungry" : town.Mood(w);
                Label(left+41,top+24,col-42,27,$"{town.Happiness(w)}% · {state}",14,true,w.Warnings>0 ? Gold : Cream);
            }
            string news=town.FarmNeedsSeed ? (town.Finds.Count>0 ? "No seed at the farm. Deliver grain or gather wild seeds." :
                "Out of seed. Return fresh grain or check for wild seeds at dawn.") :
                "A bed and supper make villagers happy. Village jobs take 15% less time.";
            if(town.DepartureDay==town.Day) news=town.LastDeparture+". Belongings returned.";
            else if(town.Workers.Exists(w=>w.Warnings>0)) news="Give them beds and supper. After 3 warnings, one may leave at dawn.";
            Label(x+4,y+302,width-8,56,news,15);
            float slot=Personal ? (width-12)/3 : col;
            if(Button(x,y+366,slot,town.Guidance?"Hide tips":"Show tips",size:15))
            {
                town.Guidance=!town.Guidance;
                Map();
                return;
            }
            if(Personal && Button(x+slot+6,y+366,slot,town.ForgeGuide?"Crop tips":"Iron tips",size:15))
            {
                StartLesson(!town.ForgeGuide);
                return;
            }
            if(Button(x+width-slot,y+366,slot,"Build cottage",true,true,15))
                RequestVillage(()=>PlaceMode(Kind.Cottage));
        }

        void StartLesson(bool iron)
        {
            town.ForgeGuide=iron;
            town.Guidance=true;
            Map();
            Choose(PlotKind.Walk);
            paused=false;
        }

        // Guide the player to a useful spot. The normal tools still confirm every order.
        void ShowPatch()
        {
            if(town.Finds.Count==0) return;
            var f=town.Finds.Find(p=>town.Known(p.X,p.Z));
            if(f==null) { Choose(PlotKind.Walk); Notice("Walk into the mist to discover new patches."); return; }
            Choose(PlotKind.Gather);
            world.Focus(f.X,f.Z);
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
                float width=Min(W-24,510), left=(W-width)/2;
                Card(left,8,width,58);
                Label(left+6,10,width-158,54,hint,15,true);
                if(Dismiss(new Rect(left+width-45,14,44,44))) { town.Guidance=false; return false; }
                return Button(left+width-151,15,104,action,true,true,15);
            }

            if(town.ForgeGuide)
            {
                if(gardenTool!=PlotKind.Walk) return;
                if(w.IronTool)
                {
                    if(Offer("Iron tool ready. See who can use it.","Skills"))
                    {
                        town.Guidance=false;
                        neighbour=town.Controlled;
                        Open(Panel.Trades);
                    }
                    return;
                }
                bool needsHall=w.Ore>0 || town.Ore>=2 || town.Iron>0 || w.Gear!=Gear.Pickaxe || w.Packed==Town.PackSize;
                if(needsHall && !town.AtHall)
                {
                    if(Offer("Bring your pack to the hall.","Go home")) Notice(town.MoveTo(0,1));
                }
                else if(w.Ore>0)
                {
                    if(Offer("Unload your ore at the hall.","Forge")) Open(Panel.Forge);
                }
                else if(town.Iron>0 && w.Gear!=Gear.None)
                {
                    if(Offer("Spend one iron to upgrade your tool.","Forge")) Open(Panel.Forge);
                }
                else if(town.Ore>=2 && town.Iron==0)
                {
                    if(town.Available(Good.Log)>0)
                    {
                        if(Offer("Smelt two ore with one hall log.","Forge")) Open(Panel.Forge);
                    }
                    else if(w.Pack[(int)Good.Log]>0)
                    {
                        if(Offer("Give a log to the hall for fuel.","Pack")) { selectedGood=Good.Log; Open(Panel.Pack); }
                    }
                    else if(Offer("Deliver a fir log to fuel the forge.","Fell fir")) Choose(PlotKind.Fell);
                }
                else if(w.Gear==Gear.None)
                {
                    string tip=town.Iron>0 ? "Craft a tool for your iron upgrade." :
                        town.CanEquip(Gear.Pickaxe) ? "Craft a pickaxe with a plank and stone." : "Check spare planks and stone at the hall.";
                    if(Offer(tip,"Forge")) Open(Panel.Forge);
                }
                else if(w.Gear!=Gear.Pickaxe)
                {
                    if(Offer("Give your tool away to equip a pickaxe.","Skills"))
                    { neighbour=town.Controlled; Open(Panel.Trades); }
                }
                else if(town.Entrance==null)
                {
                    if(Offer("Mining needs an open quarry. Check plans.","Council")) Open(Panel.Council);
                }
                else if(town.Veins[0]+town.Veins[1]+town.Veins[2]==0)
                {
                    if(Offer("Seams empty. Check stored ore and tools.","Pack")) Open(Panel.Pack);
                }
                else if(Offer(w.Packed==Town.PackSize?"Give supplies to the hall to make room." :
                    "Mine two ore. Pack logs to go deeper.","Pack")) Open(Panel.Pack);
                return;
            }

            if(w.FreshGrain>0)
            {
                if(town.AtHall)
                {
                    if(!Offer("Give grain to the hall to return its seed.","Pack")) return;
                    selectedGood=Good.Grain;
                    Open(Panel.Pack);
                }
                else if(Offer("Bring your grain home.","Go home"))
                {
                    Choose(PlotKind.Walk);
                    town.MoveTo(0,1);
                }
            }
            else if(delivered)
            {
                if(!Offer("Grain delivered. See who needs food or a home.","Village life")) return;
                town.Guidance=false;
                Open(Panel.Daily);
            }
            else if(ripe!=null)
            {
                if(!Offer("Pick golden grain and choose To hall.","Show crop")) return;
                Choose(PlotKind.Harvest);
                world.Focus(Town.FineCentre(ripe.GX),Town.FineCentre(ripe.GZ));
            }
            else if(needSeed || (!gathered && growing==null))
            {
                string hint=gardenTool==PlotKind.Gather?"Tap Seeds, then confirm with Gather." :
                    needSeed?"Out of seed? Gather a wild patch.":"Grow your first grain. Start with wild seeds.";
                if(Offer(hint,gardenTool==PlotKind.Gather?"Find again":"Show patch")) ShowPatch();
            }
            else if(growing!=null)
            {
                if(Offer("Grain grows in 30 seconds. Explore while you wait.","Village life")) Open(Panel.Daily);
            }
            else if(town.GrainSeeds>0)
            {
                if(Offer("Pick open ground and confirm with Plant.","Plant")) Choose(PlotKind.Plant);
            }
            else if(Offer("No seeds. Return grain or explore at dawn.","Pack")) Open(Panel.Pack);
        }
    }
}
