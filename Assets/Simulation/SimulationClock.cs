using System;

namespace Hills
{
    // One batch of 20 Hz steps. Town saves only the unspent fraction.
    public readonly struct SimulationClock
    {
        // At 1× each 20 Hz valley step takes 175 ms of wall time.
        const int TickMilliseconds = 175;
        public const float TickSeconds = TickMilliseconds/1000f;
        public const float ClockRate = 50f/TickMilliseconds;
        public static int NormalSeconds(int ticks) => (int)(((long)ticks*TickMilliseconds+999)/1000);

        public readonly int Steps;
        public readonly double Fraction;

        public SimulationClock(double fraction, float seconds)
        {
            if (float.IsNaN(seconds) || seconds > 86400 || seconds < 0)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            // Multiply at float precision before adding the saved double.
            double total = fraction + seconds * 20f;
            Steps = (int)total;
            Fraction = total - Steps;
        }
    }
}
