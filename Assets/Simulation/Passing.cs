using System;
using WallClearance = Hills.GridFootprint.WallClearance;

namespace Hills
{
    public partial class Town
    {
        // Rebuild once per spacing pass, after construction and demolition.
        // Never reuse geometry from a prior tick, even when site counts match.
        [NonSerialized] WallClearance[] spacingWalls;

        partial void ObserveWorker(Worker w);

        // Logical travel drives steering. Keep the visual offsets out of the route delta.
        void StepWorkers(float steerX,float steerZ,ref TickChanges changes)
        {
            foreach (Worker w in Workers)
            {
                float x = w.X, z = w.Z;
                ObserveWorker(w);
                Step(w,steerX,steerZ,ref changes);
                w.DeltaX = w.X - x;
                w.DeltaZ = w.Z - z;
            }
        }

        // Foot positions may shift within a lane but never reserve a route node.
        void SpaceWorkers(bool opening)
        {
            int solids=SolidCount;
            if(spacingWalls==null || spacingWalls.Length<solids) spacingWalls=new WallClearance[solids*2];
            for(int n=0;n<solids;n++) spacingWalls[n]=new WallClearance(SolidArea(n));
            SetStandingPlaces(opening);
            foreach(var w in Workers) w.SqueezingPast=LeavingCrowd(w);
            SteerPastNeighbours(solids);
            ResolveCrowding(solids);
            FinishArrivals(solids);
        }

        void SetStandingPlaces(bool opening)
        {
            int homeX=HomeX, homeZ=HomeZ;
            for (int i = 0; i < Workers.Count; i++)
            {
                Worker w = Workers[i];
                if(!opening && w.Task is not (Work.Square or Work.Bonfire or Work.Recreation) && Planted(w)) continue;
                float gateX=w.X-homeX, gateZ=w.Z-homeZ;
                float gate = Sites.Count==0 ? 0 : Math.Max(0,1-MathF.Sqrt(gateX*gateX+gateZ*gateZ)/1.35f);
                gate = i == Controlled ? 0 : gate * gate * (3 - 2 * gate);
                // Face the camera in two staggered groups when gathering outside the hall.
                float across = (i % 4 - 1.5f) * 1.08f + (i / 4) * .43f - .71f;
                float down = .79f + (i / 4) * 1.68f + MathF.Sin(i * 3.4f) * .51f;
                // Ease into a standing place instead of snapping sideways at the gate.
                float ease = opening ? 1 : .12f;
                float targetX=(across-down)*.7071f*gate, targetZ=(across+down)*.7071f*gate;
                if(w.Task==Work.Recreation && w.X==w.PickupX && w.Z==w.PickupZ)
                {
                    targetX=.65f;
                    for(int j=0;j<i;j++) if(Workers[j].Task==Work.Recreation) targetX=-.65f;
                }
                if(w.Task==Work.Bonfire && w.X==BonfireX && w.Z==BonfireZ)
                {
                    targetX=.8f;
                    for(int j=0;j<i;j++) if(Workers[j].Task==Work.Bonfire) targetX=-.8f;
                }
                if(w.Task==Work.Square && w.X==SquareX && w.Z==SquareZ)
                {
                    targetX=.26f;
                    for(int j=0;j<i;j++) if(Workers[j].Task==Work.Square) targetX=-.68f;
                    targetZ=.42f;
                }
                // A crowd can leave a visitor behind a bend. Catch up along
                // the walked path instead of pulling straight through the hall.
                if(w.Task==Work.Visit && w.SiteIndex>0 && w.Cursor>0 &&
                    w.OffsetX*w.OffsetX+w.OffsetZ*w.OffsetZ>2 && Sites[w.SiteIndex]==HomeOf(w))
                {
                    ease=1; // LimitStep still caps movement toward the waypoint.
                    float best=float.MaxValue;
                    for(int j=w.Cursor-1;j>=0;j--)
                    {
                        int cell=w.Path[j];
                        float dx=CellX(cell)-w.FootX,dz=CellZ(cell)-w.FootZ;
                        float distance=dx*dx+dz*dz;
                        if(distance>=best) continue;
                        best=distance;
                        int next=w.Path[Math.Min(j+1,w.Cursor-1)];
                        targetX=CellX(next)-w.X;
                        targetZ=CellZ(next)-w.Z;
                    }
                }
                w.OffsetX += (targetX-w.OffsetX)*ease;
                w.OffsetZ += (targetZ-w.OffsetZ)*ease;
                if(w.BuildTicks>0)
                {
                    int slot=0;
                    for(int j=0;j<i;j++)
                        if(Workers[j].SiteIndex==w.SiteIndex && Workers[j].BuildTicks>0) slot++;
                    // Spread the crew along the gate edge, then lean in toward the wall.
                    var site=Sites[w.SiteIndex];
                    int dx=site.GateX-site.X, dz=site.GateZ-site.Z;
                    float lane=slot==0 ? 0 : slot==1 ? -.64f : .64f;
                    w.OffsetX+=(lane*dz-.31f*dx-w.OffsetX)*.32f;
                    w.OffsetZ+=(-lane*dx-.31f*dz-w.OffsetZ)*.32f;
                }
                // Pass from a reachable position when leaving a crowded gate.
                LimitStep(w);
            }
        }

        void SteerPastNeighbours(int solids)
        {
            // Stable pair order breaks ties between walkers on exactly the same path.
            for (int i = 0; i < Workers.Count; i++)
            {
                var a=Workers[i];
                if(a.Task==Work.Sleeping) continue;
                for (int j = 0; j < i; j++)
                {
                    var b=Workers[j];
                    if(b.Task!=Work.Sleeping) Pass(a,b,solids);
                }
            }
        }

        // Two waiting neighbours can form a gap narrower than the ordinary
        // passing distance. Let a departing worker squeeze through that gap
        // once a full tile behind, without moving either neighbour.
        bool LeavingCrowd(Worker w)
        {
            if(w.Task!=Work.Harvest || w.Steps==0) return false;
            // The route can already be past the queue while the visible feet
            // are still between neighbours. Use the last resolved position.
            float feetX=w.HasPreviousFoot ? w.PreviousFootX : w.FootX;
            float feetZ=w.HasPreviousFoot ? w.PreviousFootZ : w.FootZ;
            float behind=-((feetX-w.X)*w.DeltaX+(feetZ-w.Z)*w.DeltaZ);
            if(behind<=0 || behind*behind<w.DeltaX*w.DeltaX+w.DeltaZ*w.DeltaZ) return false;
            float dx=feetX-HomeX,dz=feetZ-HomeZ;
            if(dx*dx+dz*dz>=4 || (w.X-HomeX)*w.DeltaX+(w.Z-HomeZ)*w.DeltaZ<=0) return false;
            int waiting=0;
            foreach(var other in Workers)
            {
                if(other==w || other.Task==Work.Sleeping || !Planted(other)) continue;
                float x=feetX-other.FootX,z=feetZ-other.FootZ;
                if(x*x+z*z<.64f*.64f && ++waiting==2) return true;
            }
            return false;
        }

        void ResolveCrowding(int solids)
        {
            // Resolve tight groups against solid walls. Each correction only
            // changes a moving foot, never a waiting neighbour's position.
            for(int iteration=0;iteration<8;iteration++)
            {
                bool corrected=false;
                foreach(Worker w in Workers)
                {
                    if(w.Task==Work.Sleeping || Planted(w)) continue;
                    LimitStep(w);
                    foreach(var other in Workers)
                    {
                        if(w==other || other.Task==Work.Sleeping) continue;
                        float dx=w.FootX-other.FootX, dz=w.FootZ-other.FootZ;
                        float d=dx*dx+dz*dz;
                        if(d>=.42f*.42f || d==0) continue;
                        float room=w.SqueezingPast && Planted(other) ? .34f : .42f;
                        if(d>=room*room) continue;
                        float scale=room/MathF.Sqrt(d)-1;
                        w.OffsetX+=dx*scale;
                        w.OffsetZ+=dz*scale;
                        corrected=true;
                    }
                    for(int n=0;n<solids;n++)
                    {
                        ref readonly var body=ref spacingWalls[n];
                        if (!body.CrowdsWall(w.FootX,w.FootZ)) continue;
                        float x = w.FootX-body.CentreX, z = w.FootZ-body.CentreZ;
                        float width = body.ClearX, depth = body.ClearZ;
                        if (width-Math.Abs(x)<depth-Math.Abs(z))
                        {
                            w.OffsetX += (x<0 ? -width-.01f : width+.01f)-x;
                            if(iteration==0 && w.HasPreviousFoot && Math.Abs(w.Z-body.CentreZ)>depth)
                                w.OffsetZ=w.PreviousFootZ+Math.Clamp(w.Z-w.PreviousFootZ,-.13f,.13f)-w.Z;
                        }
                        else
                        {
                            w.OffsetZ += (z<0 ? -depth-.01f : depth+.01f)-z;
                            if(iteration==0 && w.HasPreviousFoot && Math.Abs(w.X-body.CentreX)>width)
                                w.OffsetX=w.PreviousFootX+Math.Clamp(w.X-w.PreviousFootX,-.13f,.13f)-w.X;
                        }
                        corrected=true;
                    }
                }
                if(!corrected) break;
            }
        }

        void FinishArrivals(int solids)
        {
            // Only the arriving neighbour can take a final step into open space.
            foreach(var w in Workers)
            {
                if(w.ArrivalTicks==0) continue;
                if(w.Task!=Work.Idle || !ContinueArrival(w,solids)) w.ArrivalTicks=0;
                else w.ArrivalTicks--;
            }
        }

        bool ContinueArrival(Worker w,int solids)
        {
            bool Free(float x,float z,float room)
            {
                foreach(var other in Workers)
                {
                    if(other==w || other.Task==Work.Sleeping) continue;
                    float dx=x-other.FootX,dz=z-other.FootZ;
                    if(dx*dx+dz*dz<room*room) return false;
                }
                for(int n=0;n<solids;n++) if(spacingWalls[n].CrowdsWall(x,z)) return false;
                return true;
            }
            if(Free(w.FootX,w.FootZ,.48f)) return false;
            // Probe nearby rings, then take just one step. Recheck next tick
            // because the opening can change as a group comes home together.
            for(int step=1;step<=14;step++)
                for(int direction=0;direction<24;direction++)
                {
                    float angle=direction*MathF.PI/12;
                    float dx=.12f*MathF.Cos(angle), dz=.12f*MathF.Sin(angle);
                    if(!Free(w.PreviousFootX+dx*step,w.PreviousFootZ+dz*step,.50f)) continue;
                    float x=w.PreviousFootX+dx,z=w.PreviousFootZ+dz;
                    bool wall=false;
                    for(int n=0;n<solids;n++) if(spacingWalls[n].CrowdsWall(x,z)) wall=true;
                    if(wall) continue;
                    w.OffsetX=x-w.X;
                    w.OffsetZ=z-w.Z;
                    return step>1;
                }
            return false;
        }

        // Waiting residents keep their standing place. Arrivals can still
        // finish the last few steps to a work station or a building slot.
        static bool Planted(Worker w) =>
            w.HasPreviousFoot && w.DeltaX==0 && w.DeltaZ==0 && w.BuildTicks==0 &&
            (w.Task==Work.Manual || w.Task==Work.Idle || w.Task==Work.Standby ||
             w.OffsetX*w.OffsetX+w.OffsetZ*w.OffsetZ<.01f);

        void LimitStep(Worker w)
        {
            if (!w.HasPreviousFoot) return;
            float dx=w.FootX-w.PreviousFootX, dz=w.FootZ-w.PreviousFootZ;
            float distance=MathF.Sqrt(dx*dx+dz*dz);
            // A rounded run step can cover one tile in four ticks.
            float limit=RunningPace(w) ? Math.Max(.25f,MathF.Sqrt(w.DeltaX*w.DeltaX+w.DeltaZ*w.DeltaZ)) : .15f;
            if (distance>limit)
            {
                w.OffsetX-=dx*(1-limit/distance);
                w.OffsetZ-=dz*(1-limit/distance);
            }
        }

        void Pass(Worker a, Worker b,int solids)
        {
            const float spacing = .64f;
            float dx = a.FootX - b.FootX, dz = a.FootZ - b.FootZ;
            if (Math.Abs(dx) > 2 || Math.Abs(dz) > 2) return;

            bool waitingA=Planted(a), waitingB=Planted(b);
            if(waitingA || waitingB)
            {
                if(waitingA && waitingB) return;
                PassStanding(waitingA ? b : a,waitingA ? a : b,solids);
                return;
            }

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
            float shift=Math.Min(.14f,(spacing-gap)*.5f);
            a.OffsetX += dx * shift;
            a.OffsetZ += dz * shift;
            b.OffsetX -= dx * shift;
            b.OffsetZ -= dz * shift;
        }

        void PassStanding(Worker w,Worker anchor,int solids)
        {
            float x=w.FootX-anchor.FootX, z=w.FootZ-anchor.FootZ;
            if(w.SqueezingPast) return;
            // Leave room to pass between the waiting villager and open ground.
            if(Math.Abs(w.DeltaX)>Math.Abs(w.DeltaZ) && Math.Abs(x)<.8f && Math.Abs(z)<.64f)
            {
                for(int n=0;n<solids;n++)
                {
                    ref readonly var body=ref spacingWalls[n];
                    float ax=anchor.FootX-body.CentreX, az=anchor.FootZ-body.CentreZ;
                    if(Math.Abs(ax)>=body.ClearX || Math.Abs(az)>=body.ClearZ+.64f) continue;
                    w.OffsetZ+=Math.Clamp(Math.Sign(az)*.64f-z,-.24f,.24f);
                    return;
                }
            }
            float dx=w.FootX-w.PreviousFootX, dz=w.FootZ-w.PreviousFootZ;
            float speed=MathF.Sqrt(dx*dx+dz*dz);
            if(speed<.001f) return;
            float forward=(x*dx+z*dz)/speed;
            if(forward < -.78f || forward > .3f) return;
            float nx=-dz/speed, nz=dx/speed;
            float lateral=x*nx+z*nz;
            if(Math.Abs(lateral)>.64f) return;
            float side=lateral<0 ? -.64f : .64f;
            for(int n=0;n<solids;n++)
                if(spacingWalls[n].CrowdsWall(anchor.FootX+nx*side,anchor.FootZ+nz*side))
                {
                    side=-side;
                    break;
                }
            float shift=Math.Clamp(side-lateral,-.15f,.15f);
            w.OffsetX+=nx*shift;
            w.OffsetZ+=nz*shift;
        }
    }
}
