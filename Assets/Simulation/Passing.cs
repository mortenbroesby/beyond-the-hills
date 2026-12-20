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
                if (!opening && Planted(w)) continue;
                float gate = Math.Max(0, 1 - MathF.Sqrt(w.X * w.X + (w.Z - 1) * (w.Z - 1)) / 1.35f);
                gate = i == Controlled ? 0 : gate * gate * (3 - 2 * gate);
                // Face the camera in two staggered groups when gathering outside the hall.
                float across = (i % 4 - 1.5f) * 1.08f + (i / 4) * .43f - .71f;
                float down = .79f + (i / 4) * 1.68f + MathF.Sin(i * 3.4f) * .51f;
                // Ease into a standing place instead of snapping sideways at the gate.
                float ease = opening ? 1 : .12f;
                w.OffsetX += ((across - down) * .7071f * gate - w.OffsetX) * ease;
                w.OffsetZ += ((across + down) * .7071f * gate - w.OffsetZ) * ease;
                if(w.BuildTicks>0)
                {
                    int slot=0;
                    for(int j=0;j<i;j++)
                        if(Workers[j].SiteIndex==w.SiteIndex && Workers[j].BuildTicks>0) slot++;
                    w.OffsetX+=((slot==0 ? 0 : slot==1 ? -.64f : .64f)-w.OffsetX)*.32f;
                    w.OffsetZ+=(-.31f-w.OffsetZ)*.32f;
                }
                // Pass from a reachable position when leaving a crowded gate.
                LimitStep(w);
            }

            // Stable pair order breaks ties between walkers on exactly the same path.
            for (int i = 0; i < Workers.Count; i++)
                for (int j = 0; j < i; j++)
                    if (Workers[i].Task!=Work.Sleeping && Workers[j].Task!=Work.Sleeping)
                        Pass(Workers[i], Workers[j]);

            foreach (Worker w in Workers)
            {
                if (w.Task==Work.Sleeping) continue;
                LimitStep(w);
                if (!Planted(w) && !opening)
                    foreach(var other in Workers)
                    {
                        if(w==other || other.Task==Work.Sleeping) continue;
                        float dx=w.FootX-other.FootX,dz=w.FootZ-other.FootZ;
                        float d=dx*dx+dz*dz;
                        if(d>=.4f*.4f || d==0) continue;
                        float scale=.4f/MathF.Sqrt(d)-1;
                        w.OffsetX+=dx*scale;
                        w.OffsetZ+=dz*scale;
                    }
                // A passing offset must not place the boots inside a building.
                foreach (Site s in Sites)
                {
                    var body = Body(s.X,s.Z);
                    if (!body.CrowdsWall(w.FootX,w.FootZ)) continue;
                    float x = w.FootX-body.CentreX, z = w.FootZ-body.CentreZ;
                    float width = body.ClearX, depth = body.ClearZ;
                    if (width-Math.Abs(x)<depth-Math.Abs(z))
                        w.OffsetX += (x<0 ? -width-.01f : width+.01f)-x;
                    else
                    {
                        w.OffsetZ += (z<0 ? -depth-.01f : depth+.01f)-z;
                        if(Math.Abs(w.X-body.CentreX)>width && Math.Abs(x)<width)
                            w.OffsetX=w.PreviousFootX+Math.Sign(w.X-body.CentreX)*.14f-w.X;
                    }
                }

            }
        }

        static bool Planted(Worker w) =>
            w.HasPreviousFoot && w.DeltaX==0 && w.DeltaZ==0 && w.BuildTicks==0;

        static void LimitStep(Worker w)
        {
            if (!w.HasPreviousFoot) return;
            float dx=w.FootX-w.PreviousFootX, dz=w.FootZ-w.PreviousFootZ;
            float distance=MathF.Sqrt(dx*dx+dz*dz);
            float limit=.15f;
            if (distance>limit)
            {
                w.OffsetX-=dx*(1-limit/distance);
                w.OffsetZ-=dz*(1-limit/distance);
            }
        }

        void Pass(Worker a, Worker b)
        {
            const float spacing = .64f;
            float dx = a.FootX - b.FootX, dz = a.FootZ - b.FootZ;
            if (Math.Abs(dx) > 2 || Math.Abs(dz) > 2) return;

            if(Planted(a) && Planted(b)) return;

            // Steer before contact. Closest approach over the next 150 ms gives
            // a perpendicular nudge, so opposing villagers can pass without slowing.
            float vx = a.DeltaX - b.DeltaX, vz = a.DeltaZ - b.DeltaZ;
            float speed2 = vx * vx + vz * vz;
            float ahead = speed2 > 0 ? Math.Clamp(-(dx * vx + dz * vz) / speed2, 0, 3) : 0;
            // Gate offsets can bring two people together even when their routes
            // diverge. Separate their actual feet first at close range.
            if (dx*dx+dz*dz < .44f*.44f) ahead=0;
            dx += vx * ahead;
            dz += vz * ahead;
            float gap = MathF.Sqrt(dx * dx + dz * dz);
            if (gap >= spacing) return;
            // At the lookahead limit steer sideways, never push a walker backwards.
            if (ahead == 3 && a.DeltaX*b.DeltaX+a.DeltaZ*b.DeltaZ < 0 && Math.Abs(dx*vz-dz*vx)<.001f) gap=0;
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
            if(Planted(a) || Planted(b))
            {
                Worker anchor=Planted(a) ? a : b;
                Worker walker=Planted(a) ? b : a;
                float sign=anchor==a ? -1 : 1;
                dx*=sign;
                dz*=sign;
                // When a bystander stands against a wall, pass on the open side.
                foreach(var site in Sites)
                {
                    var wall=Body(site.X,site.Z);
                    float x=anchor.FootX-wall.CentreX, z=anchor.FootZ-wall.CentreZ;
                    if(Math.Abs(x)<wall.ClearX && Math.Abs(z)<wall.ClearZ+spacing)
                    {
                        dx=0;
                        dz=Math.Sign(z);
                        break;
                    }
                    if(Math.Abs(z)<wall.ClearZ && Math.Abs(x)<wall.ClearX+spacing)
                    {
                        dx=Math.Sign(x);
                        dz=0;
                        break;
                    }
                }
                if(Math.Abs(walker.OffsetX)>1 || Math.Abs(walker.OffsetZ)>1)
                {
                    float distance=MathF.Sqrt(walker.OffsetX*walker.OffsetX+walker.OffsetZ*walker.OffsetZ);
                    dx=walker.OffsetZ/distance;
                    dz=-walker.OffsetX/distance;
                    if(dx*(walker.FootX-anchor.FootX)+dz*(walker.FootZ-anchor.FootZ)<0) { dx=-dx; dz=-dz; }
                }
                float shift=Math.Clamp(spacing-(walker.FootX-anchor.FootX)*dx-(walker.FootZ-anchor.FootZ)*dz,0,.24f);
                walker.OffsetX+=dx*shift;
                walker.OffsetZ+=dz*shift;
                return;
            }
            float split=Math.Min(.14f,(spacing-gap)*.5f);
            a.OffsetX += dx * split;
            a.OffsetZ += dz * split;
            b.OffsetX -= dx * split;
            b.OffsetZ -= dz * split;
        }
    }
}
