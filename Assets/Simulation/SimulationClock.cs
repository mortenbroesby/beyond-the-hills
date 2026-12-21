using System;

namespace Hills
{
    // One batch of 20 Hz steps. Town saves only the unspent fraction.
    public readonly struct SimulationClock
    {
        public const float ClockRate = 5f/6f;
        public static int NormalSeconds(int ticks) => (ticks*6+99)/100;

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
