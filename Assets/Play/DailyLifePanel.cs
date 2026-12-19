using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        void DayReport(float x,float y,float width)
        {
            Label(x,y,width,34,$"Bread {town.Available(Good.Bread)} / {town.SupperCost} needed   ·   Beds {town.Beds} / {town.Workers.Count}",17,true,Gold);
            int remaining=(Town.SupperTick-town.DayTick+19)/20;
            string meal=town.DayTick<Town.SupperTick ? $"Supper in {remaining/60}:{remaining%60:00}" : "Supper served";
            if(town.Day>1 || town.DayTick>=Town.SupperTick) meal+=$"   ·   Last meal {town.LastSupper}/{town.Workers.Count} fed";
            Label(x,y+32,width,32,meal,16);
            float col=(width-6)/2;
            for(int i=0;i<town.Workers.Count;i++)
            {
                Worker w=town.Workers[i];
                float left=x+(i%2)*(col+6), top=y+69+(i/2)*58;
                Inset(new Rect(left,top,col,54),Walnut);
                Portrait(i,left+2,top+6,42);
                Site home=town.HomeOf(w);
                string bed=home==null?"Hall":"#"+(town.Sites.IndexOf(home)+1);
                Label(left+43,top+2,col-44,23,w.Name+" · "+bed,15,true,Gold);
                Label(left+43,top+24,col-44,27,town.Mood(w),15);
            }
            string news=town.FarmNeedsSeed ? "No seed at the farm. Deliver grain or gather wild seeds." :
                town.Beds<town.Workers.Count ? "Each cottage sleeps two. Others stay at the hall." :
                "Everyone has a bed. One loaf feeds two at supper.";
            Label(x+4,y+302,width-8,56,news,16);
            if(Button(x,y+366,col,town.Guidance?"Hide tips":"Show tips",size:16))
            {
                town.Guidance=!town.Guidance;
                Map();
                return;
            }
            if(Button(x+col+6,y+366,col,"Build cottage",true,true,16))
            {
                if(Personal) Village();
                PlaceMode(Kind.Cottage);
            }
        }

        // Guide the player to a useful spot. The normal tools still confirm every order.
        void ShowPatch()
        {
            var f=town.Finds[0];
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
            else if(Offer("No seeds left. Look for grain in a villager’s pack.","Pack")) Open(Panel.Pack);
        }
    }
}
