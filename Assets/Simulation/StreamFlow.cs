using System;

namespace Hills
{
    // One finite volume per row. Positive discharge travels toward decreasing Z.
    // Width is in tiles, volume in cubic tiles and time in seconds.
    public sealed class StreamFlow
    {
        public const float Interval=.1f, RestDepth=.42f, Bed=.70f;
        readonly float[] width,volume,rate;
        public double Stored { get; private set; }
        public int Start { get; }
        public int End => Start+width.Length-1;

        public StreamFlow(Town town)
        {
            Start=-town.MapRadius;
            width=new float[2*town.MapRadius];
            rate=new float[width.Length];
            volume=new float[width.Length];
            for(int i=0;i<width.Length;i++)
            {
                width[i]=2*town.HalfWidth(Start+i)+1;
                volume[i]=RestDepth*width[i];
                Stored+=volume[i];
                rate[i]=.34f;
            }
        }

        int Row(int z) => Math.Clamp(z-Start,0,width.Length-1);
        public float Depth(int z) => volume[Row(z)]/width[Row(z)];
        public float Speed(int z)
        {
            int i=Row(z);
            return volume[i]>0 ? rate[i]/volume[i] : 0;
        }

        // A broad-crested outlet per section. Compute fluxes from the old
        // state so a pulse cannot cross two rows in a single step.
        public (float supplied,float drained) Step(float spring,float seepage=0)
        {
            if(!(spring>=0 && spring<=.55f)) throw new ArgumentOutOfRangeException(nameof(spring));
            if(!(seepage>=0 && seepage<=.55f-spring)) throw new ArgumentOutOfRangeException(nameof(seepage));
            Stored=0;
            for(int i=0;i<width.Length;i++)
            {
                float head=volume[i]/(width[i]*RestDepth);
                rate[i]=Math.Min(volume[i]/Interval,.34f*head*MathF.Sqrt(head));
            }
            for(int i=0;i<width.Length;i++)
            {
                float input=i+1==width.Length ? spring : rate[i+1];
                // Groundwater enters along the gravel bar above the village.
                if(Start+i==12) input+=seepage;
                volume[i]+=(input-rate[i])*Interval;
                Stored+=volume[i];
            }
            return ((spring+seepage)*Interval,rate[0]*Interval);
        }
    }
}
