using System;

namespace Hills
{
    // One finite volume per row. Positive discharge travels toward decreasing Z.
    // Width is in tiles, volume in cubic tiles and time in seconds.
    public sealed class StreamFlow
    {
        public const float Interval=.1f, RestDepth=.42f, Bed=.70f;
        readonly float[] width,volume,rate;
        readonly StreamFlow branch;
        readonly float discharge;
        public double Stored { get; private set; }
        public int Start { get; }
        public int End => Start+width.Length-1;

        public StreamFlow(Town town) : this(town,false) {}

        StreamFlow(Town town,bool feeder)
        {
            Start=feeder ? MeadowRiver.Join+1 : -town.MapRadius;
            width=new float[feeder ? MeadowRiver.Spring-MeadowRiver.Join : 2*town.MapRadius];
            discharge=feeder ? .12f : .34f;
            if(!feeder && town.OpenMeadow)
            {
                branch=new StreamFlow(town,true);
                Stored=branch.Stored;
            }
            rate=new float[width.Length];
            volume=new float[width.Length];
            for(int i=0;i<width.Length;i++)
            {
                int z=Start+i;
                width[i]=2*town.HalfWidth(z)+1;
                if(feeder || (town.OpenMeadow && z>=MeadowRiver.First && z<=MeadowRiver.Last))
                {
                    var reach=feeder ? MeadowRiver.Tributary(z) : MeadowRiver.Course(z);
                    width[i]=reach.Right-reach.Left;
                    if(feeder && z<=MeadowRiver.Last)
                        width[i]-=Math.Max(0,MeadowRiver.Course(z).Right-reach.Left);
                }
                volume[i]=RestDepth*width[i];
                Stored+=volume[i];
                rate[i]=discharge;
            }
        }

        int Row(int z) => Math.Clamp(z-Start,0,width.Length-1);
        public float Depth(int z) => volume[Row(z)]/width[Row(z)];
        public float Speed(int z)
        {
            int i=Row(z);
            return volume[i]>0 ? rate[i]/volume[i] : 0;
        }

        public float BranchDepth(int z) => branch?.Depth(z) ?? Depth(z);
        public float BranchSpeed(int z) => branch?.Speed(z) ?? Speed(z);

        // A broad-crested outlet per section. Compute fluxes from the old
        // state so a pulse cannot cross two rows in a single step.
        public (float supplied,float drained) Step(float spring,float seepage=0)
        {
            if(!(spring>=0 && spring<=.55f)) throw new ArgumentOutOfRangeException(nameof(spring));
            // The smaller outlet has a lower bank-full discharge.
            if(!(seepage>=0 && seepage<=.55f-spring) || (branch!=null && seepage>.16f))
                throw new ArgumentOutOfRangeException(nameof(seepage));
            // A tributary stores its own inflow. Only its outlet, never the
            // source itself, supplies the receiving reach on this tick.
            float inflow=branch==null ? seepage : branch.Step(seepage).drained/Interval;
            Stored=branch?.Stored ?? 0;
            for(int i=0;i<width.Length;i++)
            {
                float head=volume[i]/(width[i]*RestDepth);
                rate[i]=Math.Min(volume[i]/Interval,discharge*head*MathF.Sqrt(head));
            }
            for(int i=0;i<width.Length;i++)
            {
                float input=i+1==width.Length ? spring : rate[i+1];
                if(Start+i==(branch==null ? 12 : MeadowRiver.Join)) input+=inflow;
                volume[i]+=(input-rate[i])*Interval;
                Stored+=volume[i];
            }
            return ((spring+seepage)*Interval,rate[0]*Interval);
        }
    }
}
