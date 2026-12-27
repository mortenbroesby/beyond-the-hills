using System;
using Hills;

static class CropChecks
{
    static void Check(bool ok,string message)
    {
        if(!ok) throw new Exception(message);
    }

    public static void Run()
    {
        var shore=Town.NewValley();
        var runa=shore.Workers[shore.Controlled];
        Check(shore.FishFromShore() && shore.Tend(6,6,PlotKind.Hoe,row:true)=="" &&
            runa.Task==Work.Manual && !runa.Catch && shore.Fish==0 && shore.HasTarget,"Hoe replaces a cast");
        Check(shore.FishFromShore(),"Cast replaces the hoe");
        for(int i=0;i<1000 && !runa.Catch;i++) shore.Tick(.05f);
        Check(runa.Catch && shore.Tend(6,6,PlotKind.Hoe,row:true)!="" && !shore.HasTarget &&
            runa.Task==Work.Back && shore.ValidCrops(),"Respect a loaded fishing trip");
        var t=new Town();
        t.TakeControl(0);
        Check(t.Tend(6,6,PlotKind.Hoe,row:true)=="","Hoe row");
        for(int i=0;i<200 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.Plots.Count==3 && t.GrainSeeds==4,"Free preparation");
        Check(t.Tend(6,6,PlotKind.Plant,crop:Crop.Turnip,row:true)=="" && t.MixedSeeds==3,"Preview cost");
        for(int i=0;i<200 && t.MixedSeeds==3;i++) t.Tick(.05f);
        Check(t.ValidCrops() && t.MixedSeeds==2 && t.RowLeft==1,"First arrival");
        t.Tick(.05f,1,0);
        Check(!t.HasTarget && t.Prepared(7,6) && t.MixedSeeds==2,"Stop short");
        t.MixedSeeds=1;
        Check(t.Tend(7,6,PlotKind.Plant,crop:Crop.Potato,row:true)=="","Last seed");
        for(int i=0;i<100 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.Prepared(8,6) && t.MixedSeeds==0 && t.Tend(8,6,PlotKind.Plant,crop:Crop.Herbs)!="","No free planting");
        Check(t.Tend(8,6,PlotKind.Plant,crop:Crop.Barley,row:true)=="","Barley uses grain stock");
        t.GrainSeeds=0;
        for(int i=0;i<200 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.Prepared(8,6),"No seed at arrival");
        t=new Town();
        t.TakeControl(0);
        Check(t.Tend(6,6,PlotKind.Hoe,row:true)=="","Prepare second row");
        for(int i=0;i<200 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.Tend(6,6,PlotKind.Plant,crop:Crop.Turnip,row:true)=="","Start second row");
        for(int i=0;i<200 && t.MixedSeeds==3;i++) t.Tick(.05f);
        t.Plots.RemoveAt(1); // Ground changes before the next arrival.
        for(int i=0;i<200 && t.HasTarget;i++) t.Tick(.05f);
        Check(!t.HasTarget && t.MixedSeeds==2 && t.Plots.Count==2 && t.Prepared(8,6),"Stop on missing soil");
        t=new Town();
        t.TakeControl(0);
        var patch=t.Finds[0];
        Check(t.Tend(Town.Fine(patch.X),Town.Fine(patch.Z),PlotKind.Gather)=="","Choose wild seed");
        for(int i=0;i<300 && t.HasTarget;i++) t.Tick(.05f);
        Check(t.MixedSeeds==5,"Gather mixed seed");
        t=new Town();
        t.Trees.Clear();
        t.Sites.Add(new Site {Kind=Kind.Farm,X=5,Complete=true});
        Check(t.MarkField(1,new CropSquare(4,4),new CropSquare(5,4)) && t.SpotIssue(Town.Fine(4),Town.Fine(4),PlotKind.Hoe)!=null,"Reserved farm");
        foreach(var crop in Enum.GetValues<Crop>())
        {
            if(crop==Crop.None) continue;
            var v=new Town();
            v.TakeControl(0);
            Check(crop.Seconds()==crop switch {
                Crop.Turnip=>15, Crop.Potato=>75, Crop.Wheat or Crop.Carrot=>30, Crop.Barley=>60,
                Crop.Herbs=>25, _=>45
            },"Trial duration");
            int seed=v.Seeds(crop), grain=v.Available(Good.Grain);
            Check(v.Tend(6,6,PlotKind.Plant,crop:crop)=="","Single "+crop);
            for(int i=0;i<200 && v.HasTarget;i++) v.Tick(.05f);
            var p=v.Plots[0];
            Check(v.Seeds(crop)==seed-1 && p.Crop==crop,"Matching seed");
            for(int i=0;i<2000 && p.Age<crop.Seconds()*20-1;i++) v.Tick(.05f);
            Check(!p.Ripe,"Early crop");
            v.Tick(.05f);
            Check(p.Ripe && v.Tend(6,6,PlotKind.Harvest)=="","Ready "+crop);
            for(int i=0;i<200 && v.HasTarget;i++) v.Tick(.05f);
            Check(v.ValidCrops() && v.Seeds(crop)==seed-1 && v.Plots.Count==0,"No credit on pickup");
            v.ReleaseControl();
            v.TakeControl(0);
            for(int i=0;i<200;i++) v.Tick(.05f);
            Check(v.ValidCrops() && v.Seeds(crop)==seed && v.Workers[0].Produce==Crop.None,"Delivery "+crop);
            Check(crop switch {
                Crop.Turnip=>v.Roots==1, Crop.Carrot=>v.Roots==2, Crop.Potato=>v.Roots==4, Crop.Flax=>v.Blankets==1,
                Crop.Herbs=>v.Remedies==1, _=>v.Available(Good.Grain)==grain+1
            },"Yield "+crop);
        }
        var food=new Town { Roots=4,DayTick=Town.SupperTick-1,PackedSupper=false };
        int loaves=food.Available(Good.Bread);
        food.Tick(.05f);
        Check(food.Roots==0 && food.LastSupper>=4 && food.Available(Good.Bread)>=loaves-2,"Root supper");
        food.Blankets=food.Remedies=1;
        food.Workers[2].MissedMeals=1;
        food.DayTick=Town.DaySeconds*20-1;
        food.Tick(.05f);
        Check(food.Blankets==0 && food.Remedies==0 && food.Workers[2].Warnings==0,"Dawn relief");
        food.Workers[2].Produce=Crop.Flax;
        food.Workers[2].Task=Work.Idle;
        Check(!food.ValidCrops(),"Impossible load");
        Console.WriteLine("Passed short rows, steering, seven crops, delivery, supper and dawn relief.");
    }
}
