using System;

namespace Hills
{
    public enum Crop { None, Wheat, Barley, Turnip, Potato, Flax, Herbs, Carrot }

    public static class Crops
    {
        public static bool Grain(this Crop crop) => crop is Crop.Wheat or Crop.Barley;
        public static bool FieldRoot(this Crop crop) => crop is Crop.Carrot or Crop.Potato or Crop.Turnip;
        public static int Seconds(this Crop crop) => crop switch {
            Crop.Wheat or Crop.Carrot=>30, Crop.Turnip=>15, Crop.Potato=>75, Crop.Barley=>60,
            Crop.Flax=>45, Crop.Herbs=>25, _=>0
        };
        public static int Yield(this Crop crop) => crop==Crop.Potato ? 4 : crop==Crop.Carrot ? 2 : 1;
        public static string Use(this Crop crop) => crop switch {
            Crop.Turnip=>"1 serving", Crop.Carrot=>"2 servings", Crop.Potato=>"4 servings", Crop.Flax=>"1 blanket",
            Crop.Herbs=>"1 remedy", _=>"1 grain"
        };
    }

    public partial class Worker
    {
        public Crop Produce;
    }

    public partial class Town
    {
        public bool FarmTurnips;
        int HerbYield => HerbLesson==HerbChoice.Study ? 2 : 1;
        public string CropUse(Crop crop) => crop==Crop.Herbs && HerbYield==2 ? "2 remedies" : crop.Use();
        public int MixedSeeds=3, Roots, Blankets, Remedies;
        public Crop Sowing=Crop.Wheat;
        public int RowLeft, RowStart;
        [NonSerialized] public int GroundActions;
        public bool PreparedOrder;
        public int Seeds(Crop crop) => crop.Grain() ? GrainSeeds : MixedSeeds;
        public bool Prepared(int gx,int gz) => PlotAt(gx,gz)?.Kind==PlotKind.Hoe;

        public int RowLength(int gx,int gz,PlotKind tool,Crop crop)
        {
            if(tool is not (PlotKind.Hoe or PlotKind.Plant)) return 0;
            int n=0;
            while(n<3 && (tool==PlotKind.Hoe || (Prepared(gx+n,gz) && Seeds(crop)>n)) &&
                SpotIssue(gx+n,gz,tool,crop)==null) n++;
            return n;
        }

        void WorkRow(Worker w,Plot soil)
        {
            GroundActions++;
            var bed=soil ?? new Plot { GX=TargetGX,GZ=TargetGZ };
            if(soil==null) Plots.Add(bed);
            bed.Kind=Tool;
            if(Tool==PlotKind.Plant)
            {
                bed.Crop=Sowing;
                if(RootStart(Sowing))
                {
                    bed.Age=Sowing.Seconds()*5;
                    bed.Growth=.25f;
                    if(OpenMeadow && Sowing==Crop.Turnip) FarmTurnips=true;
                }
                bed.Tended=Independent && Sowing.Grain();
                if(Sowing.Grain())
                {
                    GrainSeeds--;
                    if(Independent && GardenSeeds>0) GardenSeeds--;
                    GardenSeeds=Math.Min(GardenSeeds,GrainSeeds);
                }
                else MixedSeeds--;
                w.Status=Sowing+" planted";
            }
            else w.Status="Soil prepared";
            if(RowLeft==0) return;
            RowLeft--;
            TargetGX++;
            HasTarget=true;
            w.Revision=-1;
        }

        void StoreProduce(Worker w)
        {
            switch(w.Produce)
            {
                case Crop.Carrot: case Crop.Potato: case Crop.Turnip:
                    Roots+=w.Produce.Yield();
                    Today.Fresh.Made+=w.Produce.Yield();
                    break;
                case Crop.Flax: Blankets++; break;
                case Crop.Herbs: Remedies+=HerbYield; break;
                default: return;
            }
            MixedSeeds++;
            w.Produce=Crop.None;
        }

        public bool ValidCrops()
        {
            if(FarmTurnips && (!OpenMeadow || Adventurer<0 || Cave==null || !Cave.Learned(0))) return false;
            if(MixedSeeds<0 || Roots<0 || Blankets<0 || Remedies<0 || Sowing<Crop.Wheat || Sowing>Crop.Carrot ||
                RowLeft<0 || RowLeft>2 || (RowLeft>0 && (!HasTarget || Controlled<0 || Tool is not (PlotKind.Hoe or PlotKind.Plant)))) return false;
            if(HasTarget && Tool is PlotKind.Hoe or PlotKind.Plant)
            {
                if(Controlled<0 || Workers[Controlled].Task!=Work.Manual || TargetGX<RowStart ||
                    (long)TargetGX-RowStart+RowLeft>2 || (Tool==PlotKind.Plant && RowLeft>0 && !PreparedOrder)) return false;
            }
            foreach(var p in Plots)
            {
                if(p==null || p.Crop<Crop.Wheat || p.Crop>Crop.Carrot) return false;
                if(p.Communal && (p.Kind!=PlotKind.Plant || !p.Crop.FieldRoot())) return false;
                int duration=p.Crop.Seconds()*20;
                if(p.Kind==PlotKind.Plant && (p.Age<0 || p.Age>duration || p.Ripe!=(p.Age==duration) ||
                    float.IsNaN(p.Growth) || Math.Abs(p.Growth-p.Age/(float)duration)>.0001f ||
                    (p.Tended && !p.Crop.Grain()))) return false;
                if(p.Kind==PlotKind.Hoe && (p.Age!=0 || p.Ripe || p.Tended)) return false;
            }
            foreach(var w in Workers)
                if(w.Produce!=Crop.None && (w.Produce<Crop.Turnip || w.Produce>Crop.Carrot ||
                    (w.Task!=Work.Back && !(w.Task==Work.CarrySheaf && w.Produce.FieldRoot())) ||
                    w.Cargo!=Good.None || w.Catch || w.Basket || w.CarriesSeed)) return false;
            return true;
        }
    }
}
