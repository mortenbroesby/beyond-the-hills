using System;

namespace Hills
{
    public partial class Town
    {
        // Keep the 20 Hz route clock authoritative. Foot positions can shift within
        // a lane but never reserve a node or obstruct the arrival of another load.
        void SpaceWorkers(bool opening)
        {
            for (int i = 0; i < Workers.Count; i++)
            {
                Worker w = Workers[i];
                float gate = Math.Max(0, 1 - MathF.Sqrt(w.X * w.X + (w.Z - 1) * (w.Z - 1)) / 1.35f);
                gate = i == Controlled ? 0 : gate * gate * (3 - 2 * gate);
                // Face the camera in two staggered groups when gathering outside the hall.
                float across = (i % 4 - 1.5f) * 1.08f + (i / 4) * .43f - .71f;
                float down = .79f + (i / 4) * 1.68f + MathF.Sin(i * 3.4f) * .51f;
                float ease = opening ? 1 : .28f;
                w.OffsetX += ((across - down) * .7071f * gate - w.OffsetX) * ease;
                w.OffsetZ += ((across + down) * .7071f * gate - w.OffsetZ) * ease;
            }

            // Stable pair order breaks ties between walkers on exactly the same path.
            for (int i = 0; i < Workers.Count; i++)
                for (int j = 0; j < i; j++)
                    Pass(Workers[i], Workers[j]);
        }

        static void Pass(Worker a, Worker b)
        {
            const float spacing = .64f;
            float dx = a.FootX - b.FootX, dz = a.FootZ - b.FootZ;
            if (Math.Abs(dx) > 2 || Math.Abs(dz) > 2) return;

            // Steer before contact. Closest approach over the next 150 ms gives
            // a perpendicular nudge, so opposing villagers can pass without slowing.
            float vx = a.DeltaX - b.DeltaX, vz = a.DeltaZ - b.DeltaZ;
            float speed2 = vx * vx + vz * vz;
            float ahead = speed2 > 0 ? Math.Clamp(-(dx * vx + dz * vz) / speed2, 0, 3) : 0;
            dx += vx * ahead;
            dz += vz * ahead;
            float gap = MathF.Sqrt(dx * dx + dz * dz);
            if (gap >= spacing) return;
            if (gap < .001f)
            {
                // Pick the same side of each person's direction in a head-on tie.
                float x = speed2 > 0 ? vx : a.DeltaX;
                float z = speed2 > 0 ? vz : a.DeltaZ;
                dx = Math.Sign(-z);
                dz = Math.Sign(x);
                if (dx == 0 && dz == 0) dz = 1;
            }
            else
            {
                dx /= gap;
                dz /= gap;
            }
            float shift = Math.Min(.14f, (spacing - gap) * .5f);
            a.OffsetX += dx * shift;
            a.OffsetZ += dz * shift;
            b.OffsetX -= dx * shift;
            b.OffsetZ -= dz * shift;
        }
    }
}
