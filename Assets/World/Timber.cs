using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh SawnTimber()
        {
            // Two fresh faces, either side of the vertical kerf.
            for(int side=-1;side<=1;side+=2)
            {
                Block(0,-.005f,side*.052f,ValleyWorld.CutLength,.19f,.096f,Heart);
                Block(0,.095f,side*.052f,ValleyWorld.CutLength,.01f,.09f,Pine);
            }
            return Join("Sawn timber");
        }
    }

    public sealed partial class ValleyWorld
    {
        Mesh log, plank, sawnTimber, chipTray;

        internal const float CutLength=.66f;
        const float MillDeck=BuildingModel.SawDeckX, RollerTop=BuildingModel.RollerTop, BladeZ=.04f;
        const float Approach=MillDeck-CutLength/2;

        // Travel quickly to the blade, then feed slowly through the teeth.
        static float Travel(float stroke) => stroke<.25f
            ? Approach*SmoothStep(0,1,stroke*4)
            : Approach+CutLength*InverseLerp(.25f,1,stroke);

        static Vector3 Outfeed(int slot) => new(MillDeck,RollerTop+.05f+.10f*(slot/2),BuildingModel.SawDeckZ+.266f*(slot%2-.5f));

        // Reach uses the last part of the actual trip. The short follow-through
        // belongs to the walker and is never part of a checkpoint.
        struct TimberReach
        {
            public Site Site;
            public Work Trip;
            public Vector3 Seat;
            public float Bend,Turn,Pickup;
            public bool TakingBoard => Trip==Work.Processing && Bend>0;
            public int Stock;
            public bool Rejoining;
            public bool AtRack => Site!=null && Site.Complete && Site.Kind==Kind.Woodcutter;
            // Keep the boots outside the deck even when reaching the back row.
            public float Depth => AtRack ? .69f : Trip==Work.HaulLog ? Seat.z-Infeed(1).z+.32f :
                TakingBoard ? .37f : .32f;
        }

        static Vector3 Infeed(int slot) =>
            new(-MillDeck,RollerTop+.103f+.206f*(slot/2),BuildingModel.SawDeckZ-.21f*(slot%2-.5f));

        static readonly Quaternion StoredDirection=Quaternion.Euler(0,-90,0);

        void ApproachTimber(Walker actor,Vector2 target,ref Vector2 pos,float delta,bool reduced)
        {
            var w=actor.Resident;
            ref var reach=ref actor.Reach;
            if(reduced || delta>.25f || !actor.Positioned || w.CartLog || w.HammerPickup>0 || w.Cargo is not (Good.None or Good.Log or Good.Plank))
            {
                actor.Cut=null;
                reach=default;
                return;
            }
            if(actor.Cut!=null)
            {
                float t=actor.Cut.Motion;
                if(t<1.1f && w.Task==Work.Out && w.Cargo==Good.Log)
                {
                    pos=actor.Previous;
                    actor.Velocity=Vector2.zero;
                    reach.Bend=SmoothStep(0,1,InverseLerp(.28f,.72f,t))*SmoothStep(1,0,InverseLerp(.78f,1.1f,t));
                    return;
                }
                actor.Cut=null;
            }

            // A staffed mill gives the first plank directly to the operator.
            // Let that load clear the blade before taking it away from the bar.
            if(reach.Trip==Work.Processing && w.Task==Work.Back && w.Cargo==Good.Plank &&
                !reach.Site.Suspended && town.Sites.Contains(reach.Site))
            {
                reach.Pickup+=delta;
                reach.Bend=1-SmoothStep(0,1,InverseLerp(.2f,.42f,reach.Pickup));
                if(reach.Bend>0)
                {
                    pos=actor.Previous;
                    actor.Velocity=Vector2.zero;
                    return;
                }
                pos=Vector2.MoveTowards(actor.Previous,target,delta*3.4f);
                if(pos!=target)
                {
                    reach.Rejoining=true;
                    reach.Turn=0;
                    return;
                }
            }

            // Hold the feet at the sill while lifting or withdrawing empty palms.
            var site=reach.Site;
            bool lifting=reach.Trip==Work.FetchLog && w.Task==Work.HaulLog && w.Cargo==Good.Log;
            bool delivered=site!=null && reach.Trip is Work.Out or Work.HaulLog && w.Cargo==Good.None &&
                (site.Complete ? site.Logs>reach.Stock : site.Planks>reach.Stock);
            if(site!=null && (reach.Bend>0 || reach.Rejoining) && (lifting || delivered) && !site.Suspended &&
                town.Sites.Contains(site) && w.Task is Work.HaulLog or Work.Processing or Work.Idle or Work.Back)
            {
                reach.Bend=MoveTowards(reach.Bend,0,delta/(lifting ? .28f : .19f));
                if(reach.Bend>0)
                {
                    pos=actor.Previous;
                    actor.Velocity=Vector2.zero;
                    return;
                }
                // The gate and tool stand can be a full stride away from the stack.
                if(delivered && (target-actor.Previous).sqrMagnitude<9)
                {
                    pos=Vector2.MoveTowards(actor.Previous,target,delta*3.4f);
                    if(pos!=target)
                    {
                        reach.Turn=0;
                        reach.Rejoining=true;
                        return;
                    }
                }
            }

            bool paused=delta==0 && site!=null;
            reach=default;
            Rack source=null;
            Vector3 seat;
            if(w.Task==Work.FetchLog)
            {
                foreach(var rack in racks)
                    if(rack.Site.Kind==Kind.Woodcutter && rack.Site.X==w.PickupX && rack.Site.Z==w.PickupZ)
                    { source=rack; break; }
                if(source==null || source.Count<=0 || source.Claimed ||
                    town.CanCartToMill(source.Site,w.SiteIndex)) return;
                site=source.Site;
                seat=RackSlot(source.Count-1);
            }
            else if(w.Task==Work.HaulLog && w.Cargo==Good.Log)
            {
                site=town.Sites[w.SiteIndex];
                seat=Infeed(site.Logs==0 ? 1 : site.Logs-1);
            }
            else if(w.Task==Work.Out && w.Cargo==Good.Log && w.CarriesSeed && w.SiteIndex>=0 && town.Sites[w.SiteIndex].Kind==Kind.Woodcutter)
            {
                site=town.Sites[w.SiteIndex];
                seat=RackSlot(site.Logs);
            }
            else if(w.Task==Work.Out && w.Cargo==Good.Plank && w.SiteIndex>=0 && !town.Sites[w.SiteIndex].Complete)
            {
                site=town.Sites[w.SiteIndex];
                seat=StackPoint(site,site.Planks);
            }
            else return;
            // Picking up the cut length spends part of the simulated return
            // walk. Recover that distance over several steps, including the
            // final approach, instead of snapping back to the moving target.
            bool returning=w.Task==Work.Out && w.Cargo==Good.Log;
            float step=workDelta*3.8f;
            if(returning)
            {
                pos=Vector2.MoveTowards(actor.Previous,target,step);
                actor.Velocity=Vector2.zero;
            }
            // Do not pull a passer-by through the building on an earlier leg.
            if(w.Cursor+2<w.Path.Count) return;
            float distance=Vector2.Distance(new Vector2(w.X,w.Z),new Vector2(site.GateX,site.GateZ));
            if(distance>=2 || site.Suspended) return;
            reach.Site=site;
            reach.Trip=w.Task;
            reach.Seat=seat;
            var stand=FacingRotation(site.Facing)*(seat-Vector3.forward*reach.Depth);
            float approach=SmoothStep(0,1,InverseLerp(2,.38f,distance));
            var dock=new Vector2(site.X+stand.x,site.Z-stand.z);
            if(returning)
            {
                var point=Vector2.Lerp(target,dock,approach);
                pos=Vector2.MoveTowards(actor.Previous,point,step);
            }
            else pos=paused ? actor.Previous : Vector2.Lerp(pos,dock,approach);
            reach.Stock=site.Complete ? site.Logs : site.Planks;
            reach.Turn=SmoothStep(0,1,reach.AtRack ? InverseLerp(1.48f,.84f,distance) : InverseLerp(1.1f,.42f,distance));
            reach.Bend=SmoothStep(0,1,reach.AtRack ? InverseLerp(1.14f,.34f,distance) : InverseLerp(.82f,.16f,distance));
            if(source!=null && reach.Bend>0) source.Claimed=true;
        }

        void CutTimber(Rack rack,float delta,bool reduced)
        {
            var mill=rack.Site;
            if(rack.Arrival<1)
            {
                rack.Arrival=reduced ? 1 : Min(1,rack.Arrival+delta/.64f);
                float run=SmoothStep(0,1,rack.Arrival/.58f);
                float slide=SmoothStep(0,1,InverseLerp(.58f,1,rack.Arrival));
                for(int slot=0;slot<mill.ReadyCount;slot++)
                {
                    var board=rack.Pieces[rack.Inputs+slot];
                    var onBed=new Vector3(Lerp(CutLength/2,MillDeck,run),RollerTop+.05f+.10f*slot,BladeZ);
                    board.localPosition=Vector3.Lerp(onBed,Outfeed(slot),slide);
                }
            }
            float cut=0;
            if(rack.Feeder!=null) cut=PoseFeeder(rack,reduced);
            else
            {
                Worker sawyer=null;
                if(rack.Inputs>0 && !mill.Suspended)
                    foreach(var worker in town.Workers)
                        if(worker.Task==Work.Processing && worker.Product==Good.Plank &&
                            town.Sites[worker.SiteIndex]==mill) { sawyer=worker; break; }
                if(sawyer!=null)
                {
                    if(sawyer!=rack.Sawyer || sawyer.Timer>rack.Remaining)
                    {
                        int ticks=town.SawTicks(mill.X,mill.Z,mill.Facing);
                        rack.Stroke=Max(sawyer.Timer,ticks-ticks*town.WorkSaving(sawyer)/100);
                    }
                    rack.Remaining=sawyer.Timer;
                    cut=1-Clamp01((sawyer.Timer-(float)town.Fraction)/rack.Stroke);
                }
                rack.Sawyer=sawyer;
            }
            // The first quarter is approach. After that each third of
            // the log produces a short rasp, including on an automatic feed.
            float progress=rack.Feeder==null ? cut : InverseLerp(.10f,1,(float)mill.FeedTicks/Town.FeedDuration);
            int section=FloorToInt(progress*4);
            if(section>rack.LastCut && section<4 && rack.LastCut>=0 && rack.Inputs>0)
                TradeContact(TradeSound.Saw,new Vector2(mill.X,mill.Z),mill);
            rack.LastCut=section;
            // Keep the working wood out of the finished stock count. The
            // trailing end of the log and leading boards share the blade plane.
            float distance=reduced ? 0 : Travel(cut);
            float split=Clamp01((distance-Approach)/CutLength);
            bool moving=rack.Inputs>0 && split>0;
            bool catching=moving && rack.Sawyer!=null && rack.Sawyer.Timer>0;
            if(catching && !rack.Chips)
            {
                if(!chipTray) chipTray=Keep(new BuildingModel().ChipTray());
                var frame=rack.House.Find("Structure");
                rack.Chips=Draw("Yard",chipTray,solidSurface,frame).transform;
            }
            if(rack.Chips && rack.Chips.gameObject.activeSelf!=catching) rack.Chips.gameObject.SetActive(catching);
            if(rack.Cut && rack.Cut.gameObject.activeSelf!=moving) rack.Cut.gameObject.SetActive(moving);
            if(rack.Inputs>0)
            {
                var raw=rack.Pieces[0];
                raw.localScale=new Vector3(1-split,1,1);
                float centre=-MillDeck+distance-split*CutLength/2;
                raw.localPosition=new Vector3(centre,RollerTop+.103f,BladeZ);
                if(rack.Roll<1)
                {
                    rack.Roll=reduced || moving || mill.FeedTicks>0 ? 1 : Min(1,rack.Roll+delta/.48f);
                    float roll=SmoothStep(0,1,InverseLerp(.25f,1,rack.Roll));
                    var from=Infeed(rack.RollFrom);
                    raw.localPosition=Vector3.Lerp(from,raw.localPosition,roll);
                    raw.localRotation=Quaternion.Euler(Rad2Deg*(BladeZ-from.z)*roll/.103f,0,0);
                }
            }
            if(!moving) return;
            if(!rack.Cut)
            {
                if(!sawnTimber) sawnTimber=Keep(new BuildingModel().SawnTimber());
                rack.Cut=Draw("Sawn timber",sawnTimber,solidSurface,rack.House).transform;
            }
            rack.Cut.localPosition=new Vector3(CutLength*split/2,RollerTop+.10f,BladeZ);
            rack.Cut.localScale=new Vector3(split,1,1);
        }

        const float FootingShare=.2f;

        static int StonesLeft(Site site) => site.Stage switch
        {
            0 => site.Stones,
            1 => CeilToInt(site.Stones*Clamp01(1-3*site.Progress/FootingShare)),
            _ => 0
        };

        static int BoardsLeft(Site site) => site.Stage switch
        {
            0 or 1 => site.Planks,
            2 => CeilToInt(site.Planks*Clamp01(2-3*site.Progress)),
            _ => 0
        };

        // Keep the low boards in front of the warehouse loading platform
        // and out of the centre builder's bench, even as the walls arrive.
        static Vector3 StackPoint(Site site,int i)
        {
            float y=.055f+.106f*i;
            return site.Kind==Kind.Warehouse ? new Vector3(-1.32f,y,-1.02f) : new Vector3(-.86f,y,-.48f);
        }

        static void TrimStack(List<Transform> pieces,int count)
        {
            while(pieces.Count>count)
            {
                var used=pieces[pieces.Count-1];
                used.gameObject.SetActive(false);
                Destroy(used.gameObject);
                pieces.RemoveAt(pieces.Count-1);
            }
        }

        // A board is still site stock while the joiner fits it. Its transform,
        // the grip and the wall sweep all follow the same fraction of labour.
        static float FitProgress(Site site,int left) =>
            Clamp01(left-site.Planks*(2-3*site.Progress));

        static float CladdingProgress(Site site)
        {
            int left=BoardsLeft(site);
            if(left==0) return 1;
            float sweep=SmoothStep(0,1,InverseLerp(.79f,1,FitProgress(site,left)));
            return (site.Planks-left+sweep)/site.Planks;
        }

        static Vector3 FrameSeat(Site site,int left)
        {
            // Centre each stud above the sill in its own bay, from left to right.
            float x=(site.Planks-left-(site.Planks-1)*.5f)*.45f;
            float z=site.Kind switch {
                Kind.FamilyCottage => -.48f, Kind.Farm => BuildingModel.GranaryOffset-.52f,
                Kind.Warehouse => -.33f, Kind.Forager => .06f, _ => -.22f
            };
            // Open workshops have no front wall. Face the corner post instead.
            if(BuildingModel.OpenBay(site.Kind)) x=site.Kind==Kind.Forager ? -.64f : -1.15f;
            if(site.Kind==Kind.Quarry)
                return new Vector3(.79f,.174f+CutLength/2,BuildingModel.PitZ-.259f);
            if(site.Kind==Kind.Sawmill)
            {
                x=left==2 ? -.42f : left==1 ? MillDeck : -MillDeck;
                z=left==2 ? BladeZ : BuildingModel.SawDeckZ;
            }
            if(site.Kind==Kind.Cottage) x=-.34f;
            if(site.Kind==Kind.LoftHouse) x-=.35f;
            float floor=site.Kind==Kind.Farm ? BuildingModel.GranaryFloor : .2465f;
            return new Vector3(x,floor+CutLength/2,z);
        }

        void StageBoards(Rack rack,bool reduced)
        {
            var site=rack.Site;
            int left=BoardsLeft(site);
            int stoneCount=StonesLeft(site);
            if(stoneCount>0 || rack.Stones!=null)
            {
                var stones=rack.Stones ??= new List<Transform>();
                TrimStack(stones,stoneCount);
                while(stones.Count<stoneCount)
                {
                    var stone=Draw("Delivered stone",quarryStone,solidSurface,rack.House).transform;
                    stone.localPosition=new Vector3(.88f,.1f+.22f*stones.Count,-.48f);
                    stones.Add(stone);
                }
            }
            TrimStack(rack.Pieces,left);
            while(rack.Pieces.Count<left)
            {
                var board=Draw("Delivered plank",plank,solidSurface,rack.House).transform;
                board.localPosition=StackPoint(site,rack.Pieces.Count);
                rack.Pieces.Add(board);
            }
            rack.Joiner=null;
            if(left==0 || site.Stage!=2) return;
            var top=rack.Pieces[left-1];
            var rest=StackPoint(site,left-1);
            float use=FitProgress(site,left);
            if(!site.Suspended && use>=.24f)
                foreach(var actor in walkers)
                {
                    var w=actor.Resident;
                    if(w.Task!=Work.Processing || town.Sites[w.SiteIndex]!=site || w.HammerPickup>0) continue;
                    // Only a lone builder leaves the bench to fit a plank.
                    if(CrewStation(w)>=0) use=0;
                    else if(!reduced) rack.Joiner=actor;
                    break;
                }
            // A seated stud stays in place. Otherwise return it to the stack
            // when the worker leaves or motion is reduced.
            if(rack.Joiner==null && use<.8f) use=0;
            float lift=SmoothStep(0,1,InverseLerp(.46f,.58f,use));
            float carry=SmoothStep(0,1,InverseLerp(.56f,.78f,use));
            float turn=SmoothStep(0,1,InverseLerp(.60f,.79f,use));
            var seat=FrameSeat(site,left);
            seat.y+=rack.FloorOffset;
            var point=Vector3.Lerp(rest,seat,carry);
            point.y=Lerp(rest.y,seat.y,lift)+.052f*Sin(PI*carry);
            top.localPosition=point;
            top.localRotation=Quaternion.Euler(0,0,90*turn);
        }

        Rack FrameJob(Walker actor)
        {
            foreach(var rack in racks)
                if(rack.Joiner==actor) return rack;
            return null;
        }

        static void FitBoard(Rack job,Vector2 gate,ref Vector2 pos,out float reach,out float turn)
        {
            var board=job.Pieces[job.Pieces.Count-1];
            float use=FitProgress(job.Site,job.Pieces.Count);
            var grip=board.position-job.House.forward*.32f;
            float walk=SmoothStep(0,1,InverseLerp(.24f,.39f,use))*SmoothStep(1,0,InverseLerp(.87f,1,use));
            pos=Vector2.Lerp(gate,new Vector2(grip.x,-grip.z),walk);
            reach=SmoothStep(0,1,InverseLerp(.39f,.46f,use))*SmoothStep(1,0,InverseLerp(.80f,.87f,use));
            turn=SmoothStep(0,1,InverseLerp(.60f,.79f,use));
        }

        // Extrude each cross section along local X. Separate faces keep the
        // sawn edges crisp and allow a lighter cut surface beneath the bark.
        static Mesh Timber(bool round)
        {
            var points=new List<Vector3>();
            var colors=new List<Color>();
            var indices=new List<int>();
            void Triangle(Vector3 a,Vector3 b,Vector3 c,Color color)
            {
                foreach(var p in new[]{a,b,c})
                {
                    indices.Add(points.Count);
                    points.Add(p);
                    colors.Add(color);
                }
            }
            // Chamfered edges and alternating strips of heartwood on the cut plank.
            int sides=round ? 24 : 16;
            Vector3 Rim(int i)
            {
                float angle=(i%sides+.5f)*2*PI/sides;
                if(round)
                {
                    float bark=.103f-.003f*Sin(angle*7)-.002f*Cos(angle*11);
                    return new Vector3(0,Cos(angle),Sin(angle))*bark;
                }
                var edge=(i%8) switch {
                    0 => new Vector3(0,.05f,-.09f), 1 => new Vector3(0,.05f,-.032f),
                    2 => new Vector3(0,.05f,-.026f), 3 => new Vector3(0,.05f,.046f),
                    4 => new Vector3(0,.05f,.09f), 5 => new Vector3(0,.04f,.10f),
                    6 => new Vector3(0,.009f,.10f), _ => new Vector3(0,-.04f,.10f)
                };
                return i%16<8 ? edge : -edge;
            }
            var end=Vector3.right*(CutLength/2);
            var cut=new Color(1,.79f,.49f);
            for(int i=0;i<sides;i++)
            {
                var a=Rim(i);
                var b=Rim(i+1);
                if(round)
                {
                    // Irregular bark, a broken bevel and concentric end grain.
                    // Both ends stay inside the same 0.66-unit cut length.
                    var bark=new Color(.53f,.296f,.155f)*(.93f+.13f*Sin(i*13.7f));
                    var shoulder=end-Vector3.right*.009f;
                    Triangle(a-shoulder,b-shoulder,b+shoulder,bark);
                    Triangle(a-shoulder,b+shoulder,a+shoulder,bark*.95f);
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        var face=end*sign;
                        var near=shoulder*sign;
                        var u=sign>0 ? a : b;
                        var v=sign>0 ? b : a;
                        Triangle(near+u,near+v,face+v*.9f,bark);
                        Triangle(near+u,face+v*.9f,face+u*.9f,bark*1.17f);
                        Triangle(face+u*.9f,face+v*.9f,face+v*.63f,cut);
                        Triangle(face+u*.9f,face+v*.63f,face+u*.63f,cut);
                        Triangle(face,face+u*.63f,face+v*.63f,new Color(.87f,.595f,.326f));
                    }
                }
                else
                {
                    var wood=new Color(.95f,.71f,.4f)*(i%8==1 ? .75f : i%2==0 ? 1 : .9f);
                    Triangle(a-end,b-end,b+end,wood);
                    Triangle(a-end,b+end,a+end,wood);
                    Triangle(end,end+a,end+b,cut);
                    Triangle(-end,b-end,a-end,cut);
                }
            }
            var mesh=new Mesh {name=round ? "Log" : "Plank"};
            mesh.SetVertices(points);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            return mesh;
        }

#if VALLEY_PROOF
        internal Vector3 CheckMillGrip(Site mill)
        {
            var rack=racks.Find(r=>r.Site==mill);
            var grip=rack.Feeder.Claw.localPosition;
            var raw=rack.Pieces[0].localPosition;
            if(Vector3.Distance(grip,raw+new Vector3(-.2f,.104f,0))>.005f)
                throw new System.Exception("Powered gripper missed timber "+grip+" vs "+raw);
            return grip;
        }

        internal void CheckOutput(Site mill)
        {
            var operatorAtSaw=walkers.Find(a=>a.Reach.Site==mill && a.Reach.TakingBoard);
            if(operatorAtSaw==null || operatorAtSaw.Resident.Cargo!=Good.Plank ||
                !operatorAtSaw.Solid.enabled || operatorAtSaw.Filter.sharedMesh!=plank)
                throw new System.Exception("Sawyer left before receiving the first plank");
            var board=operatorAtSaw.Solid.transform;
            for(int i=0;i<2;i++)
            {
                var grip=board.InverseTransformPoint(WorkerPalm(operatorAtSaw.Resident,i));
                if(Vector3.Distance(grip,new Vector3(i==0 ? -.174f : .174f,-.056f,0))>.01f)
                    throw new System.Exception("First board missed hand "+grip);
            }
            var rack=racks.Find(r=>r.Site==mill);
            if(rack.Count!=mill.Logs+mill.ReadyCount || rack.Inputs!=mill.Logs ||
                Abs(plank.bounds.size.x-log.bounds.size.x)>.001f)
                throw new System.Exception("Mill output count or length");
            for(int i=rack.Inputs;i<rack.Count;i++)
            {
                var piece=rack.Pieces[i];
                if(piece.GetComponent<MeshFilter>().sharedMesh!=plank || piece.localScale!=Vector3.one)
                    throw new System.Exception("Output differs from carried plank");
            }
        }

        internal void CheckStoredTimber(Site shed)
        {
            var rack=racks.Find(r=>r.Site==shed);
            if(rack==null || rack.Count!=shed.Logs) throw new System.Exception("Missing timber rack");
            for(int i=0;i<rack.Count;i++)
            {
                var piece=rack.Pieces[i];
                var mesh=piece.GetComponent<MeshFilter>().sharedMesh;
                if(mesh!=log || piece.localScale!=Vector3.one)
                    throw new System.Exception("Stored log size "+Vector3.Scale(mesh.bounds.size,piece.localScale)+" carried "+log.bounds.size);
                if(Vector3.Distance(piece.localPosition,RackSlot(i))>.001f ||
                    Quaternion.Angle(piece.localRotation,StoredDirection)>.1f)
                    throw new System.Exception("Log still moving after release "+i);
                int supports=0;
                for(int j=0;j<i;j++)
                {
                    var offset=piece.localPosition-rack.Pieces[j].localPosition;
                    float spacing=new Vector2(offset.x,offset.y).magnitude;
                    if(spacing<.20f) throw new System.Exception("Overlapping logs");
                    if(offset.y>.1f && spacing<.214f) supports++;
                }
                if(piece.localPosition.y>.4f && supports!=2)
                    throw new System.Exception("Unsupported log "+i);
            }
        }

        internal void CheckAxeBite(Worker worker)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            var axe=actor.Hammer.transform;
            var edge=axe.TransformPoint(new Vector3(.08f,.304f,0))-Ground(worker.PickupX,worker.PickupZ);
            if(!actor.Hammer.enabled || new Vector2(edge.x,edge.z).magnitude>.12f || edge.y<.2f || edge.y>.6f)
                throw new System.Exception("Axe missed trunk "+edge);
            for(int i=0;i<2;i++)
            {
                var grip=axe.InverseTransformPoint(WorkerPalm(worker,i));
                if(Vector3.Distance(grip,Vector3.up*(i==0 ? .112f : 0))>.005f)
                    throw new System.Exception("Axe grip "+grip);
            }
        }

        internal void CheckCutLength(Worker worker)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            var piece=actor.Solid.transform;
            if(worker.Cargo!=Good.Log || actor.Filter.sharedMesh!=log || !actor.Solid.enabled ||
                actor.Hammer.enabled)
                throw new System.Exception("Expected one log after the final stroke");
            var cut=Ground(worker.PickupX,worker.PickupZ)+Vector3.up*.17f;
            if(Vector3.Distance(piece.TransformPoint(Vector3.left*.33f),cut)>.03f)
                throw new System.Exception("Cut length detached from the trunk");
            var position=piece.position;
            Refresh(0);
            if(piece.position!=position) throw new System.Exception("Paused cut length moved");
        }

        internal bool HasGroundGrip(Worker worker)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            var piece=actor.Solid.transform;
            return actor.Solid.enabled && piece.localPosition.y<=.15f && !actor.Hammer.enabled &&
                SupportsLog(worker,piece,.012f);
        }

        bool SupportsLog(Worker worker,Transform piece,float tolerance)
        {
            for(int i=0;i<2;i++)
            {
                var contact=piece.InverseTransformPoint(WorkerPalm(worker,i));
                if(Vector3.Distance(contact,new Vector3(i==0 ? -.174f : .174f,-.098f,0))>tolerance) return false;
            }
            return true;
        }

        internal void CheckRelease(int siteIndex)
        {
            var site=town.Sites[siteIndex];
            var carrier=walkers.Find(a=>a.Reach.Site==site && a.Resident.Cargo==Good.None);
            if(carrier==null || carrier.Solid.enabled || carrier.Hammer.enabled)
                throw new System.Exception("Expected empty hands before tools at "+site.Kind);
            var rack=racks.Find(r=>r.Site==site);
            if(site.Kind==Kind.Woodcutter)
            {
                CheckStoredTimber(site);
                if(Quaternion.Angle(carrier.Solid.transform.rotation,rack.House.rotation*StoredDirection)>2)
                    throw new System.Exception("Log released across the rack");
            }
            var piece=rack.Pieces[0];
            if(site.Kind==Kind.Sawmill && rack.House.InverseTransformPoint(carrier.Root.position).z>BuildingModel.SawDeckZ-.40f)
                throw new System.Exception("Porter inside mill deck");
            var centre=piece.position;
            // The disabled renderer retains the last hand position relative to the planted feet.
            if(Vector3.Distance(centre,carrier.Solid.transform.position)>.035f)
                throw new System.Exception("Timber jumped on release "+site.Kind+" "+centre+" from "+carrier.Solid.transform.position);
        }

        internal void CheckLift(Worker worker)
        {
            var actor=walkers[town.Workers.IndexOf(worker)];
            var piece=actor.Solid.transform;
            var shed=town.Sites.Find(s=>s.Kind==Kind.Woodcutter && s.X==worker.PickupX && s.Z==worker.PickupZ);
            if(!actor.Solid.enabled || actor.Filter.sharedMesh!=log || shed==null ||
                Abs(piece.localPosition.y-RackSlot(shed.Logs).y)>.035f)
                throw new System.Exception("Log missed pickup row "+piece.localPosition);
            var rack=racks.Find(r=>r.Site==shed);
            var expected=rack.House.TransformPoint(RackSlot(shed.Logs));
            if(Vector3.Distance(piece.position,expected)>.035f ||
                Quaternion.Angle(piece.rotation,rack.House.rotation*StoredDirection)>2)
                throw new System.Exception("Pickup moved before grip");
            for(int i=0;i<2;i++)
            {
                var contact=piece.InverseTransformPoint(WorkerPalm(worker,i));
                if(Vector3.Distance(contact,new Vector3(-.30f,-.068f,i==0 ? .065f : -.065f))>.01f)
                    throw new System.Exception("Grip on rack end "+contact);
            }
            var before=piece.position;
            Refresh(0);
            if(piece.position!=before) throw new System.Exception("Paused pickup moved");
        }

        internal void VerifyAssembly(int index)
        {
            var site=town.Sites[index];
            int stones=0,boards=0;
            foreach(Transform piece in houses[index])
            {
                if(!piece.gameObject.activeSelf) continue;
                if(piece.name=="Delivered stone") stones++;
                if(piece.name=="Delivered plank")
                {
                    if(piece.localPosition.z>-.89f) throw new System.Exception("Plank inside loading platform");
                    boards++;
                }
            }
            // Warehouse fixture starts with two stones and four planks.
            int expectedStone=site.Progress<1f/30 ? 2 : site.Progress<1f/15 ? 1 : 0;
            int expectedWood=Clamp(CeilToInt(8-12*site.Progress),0,4);
            if(stones!=expectedStone || boards!=expectedWood)
                throw new System.Exception($"Warehouse at {site.Progress}: {stones} stones, {boards} boards");
            if(site.Complete) return;
            var (current,next,_)=assembly[index];
            if(!next || next.enabled!=(expectedStone==0) || current.enabled!=(expectedStone>0 || site.Stage>1))
                throw new System.Exception("Wrong footing or frame at "+site.Progress);
        }

        internal Vector2 VerifyCrewWork(int index,int expected)
        {
            Vector2 stroke=default;
            var rack=racks.Find(r=>r.Site==town.Sites[index]);
            if(rack.Pieces.Count!=BoardsLeft(rack.Site)) throw new System.Exception("Lost warehouse stock");
            for(int i=0;i<rack.Pieces.Count;i++)
                if(rack.Pieces[i].localPosition!=StackPoint(rack.Site,i) || rack.Pieces[i].localRotation!=Quaternion.identity)
                    throw new System.Exception("Crew lifted staged timber");
            int stations=0,count=0;
            foreach(var actor in walkers)
            {
                var worker=actor.Resident;
                if(actor.Plane && actor.Plane.enabled && (worker.HasHammer || worker.BuildTicks<=0))
                    throw new System.Exception("Plane followed a released builder");
                if(worker.SiteIndex!=index || worker.BuildTicks<=0)
                {
                    if(actor.Trestle && actor.Trestle.enabled && worker.Task!=Work.Processing && worker.Task!=Work.Dismantle)
                        throw new System.Exception("Bench followed a released builder");
                    continue;
                }
                if(!worker.HasHammer)
                {
                    if(!actor.Trestle || !actor.Trestle.enabled || !actor.Plane || !actor.Plane.enabled)
                        throw new System.Exception("Missing bench plane");
                    var plane=actor.Plane.transform;
                    var body=actor.Body.transform;
                    var point=body.InverseTransformPoint(plane.position)/actor.Model.Stature;
                    if(Vector3.Dot(-plane.right,body.forward)<.999f || Abs(point.x)>.002f)
                        throw new System.Exception("Plane is not cutting straight ahead");
                    stroke=new Vector2(point.z,point.y);
                    var sole=plane.localPosition;
                    if(Abs(sole.x)>.13f || sole.y<.419f || sole.y>.44f || Abs(sole.z-.355f)>.002f)
                        throw new System.Exception("Plane off board "+sole);
                    for(int side=0;side<2;side++)
                    {
                        if(!actor.Model.IsTraveller && Vector3.Dot(actor.Model.GripAxis(side),Vector3.up)<.999f)
                            throw new System.Exception("Wrist twisted away from the plane handle");
                        var palm=plane.InverseTransformPoint(WorkerPalm(worker,side));
                        if(Vector3.Distance(palm,new Vector3(side==0 ? -.064f : .064f,.069f,0))>.012f)
                            throw new System.Exception("Lost plane grip "+palm);
                    }
                }
                if(FrameJob(actor)!=null || actor.Hammer.enabled!=worker.HasHammer)
                    throw new System.Exception("Builder left independent work");
                var foot=rack.House.InverseTransformPoint(actor.Root.position);
                stations|=foot.x< -1.5f ? 1 : foot.x>1 ? 2 : foot.z< -1 ? 4 : 0;
                count++;
            }
            if(count!=expected || stations!=(expected==3 ? 7 : 5))
                throw new System.Exception($"Warehouse builders {count}, stations {stations}");
            return stroke;
        }

        internal void VerifyFrameLift(int index)
        {
            var rack=racks.Find(r=>r.Site==town.Sites[index]);
            var worker=rack.Joiner;
            if(worker==null || worker.Hammer.enabled || worker.Trestle && worker.Trestle.enabled ||
                worker.Solid.enabled || worker.Resident.Cargo!=Good.None)
                throw new System.Exception("Builder has no free hands");
            var board=rack.Pieces[rack.Pieces.Count-1];
            if(board.localPosition.y<.4f || board.localScale!=Vector3.one)
                throw new System.Exception("Board not lifted at delivered size");
            for(int i=0;i<2;i++)
            {
                var grip=board.InverseTransformPoint(WorkerPalm(worker.Resident,i));
                if(Abs(grip.x-(i==0 ? -.16f : .16f))>.02f || Abs(grip.y)>.06f || Abs(grip.z)>.1f)
                    throw new System.Exception("Builder missed the plank "+grip);
            }
            VerifyQuietLift(rack,board);
        }

        void VerifyQuietLift(Rack rack,Transform board)
        {
            var before=board.position;
            Refresh(0);
            if(board.position!=before) throw new System.Exception("Paused frame moved");
            Refresh(0,true);
            if(rack.Joiner!=null || board.localPosition!=StackPoint(rack.Site,rack.Pieces.Count-1))
                throw new System.Exception("Active lift during reduced motion");
            Refresh(0);
            if(board.position!=before) throw new System.Exception("Lost frame progress");
        }

        internal void VerifyBoardStack(int index,int expected,bool raised=false)
        {
            int count=0;
            foreach(var piece in houses[index].GetComponentsInChildren<MeshFilter>())
                if(piece.sharedMesh==plank)
                {
                    if(piece.transform.localScale!=Vector3.one)
                        throw new System.Exception("Staged plank changed size "+piece.transform.localScale);
                    if(raised &&
                        Vector3.Dot(piece.transform.localRotation*Vector3.right,Vector3.up)<.99f)
                        throw new System.Exception("Plank was never raised into the frame");
                    var site=town.Sites[index];
                    if(count==0 && expected==1 && (site.Stage<2 || site.Suspended) &&
                        Vector3.Distance(piece.transform.localPosition,StackPoint(site,0))>.01f)
                        throw new System.Exception("Plank handoff at the gate");
                    count++;
                }
            if(count!=expected || count==0) throw new System.Exception("Staged boards "+count+" expected "+expected);
        }
#endif

        internal void VerifyTimber(Good expected, int worker=-1)
        {
            bool found=false;
            foreach(var actor in walkers)
            {
                Good cargo=actor.Resident.Cargo;
                Mesh shape=CarriedMesh(actor.Resident);
                if(actor.Solid.enabled!=(shape!=null) || actor.Bundle.enabled!=(shape==null && cargo!=Good.None)
                    || (shape && (actor.Filter.sharedMesh!=shape || shape.bounds.size.z<=0)))
                    throw new System.Exception("Wrong load for "+actor.Resident.Name);
                if(cargo==expected && (worker<0 || actor.Resident==town.Workers[worker])) found=true;
            }
            if(!found) throw new System.Exception("Missing proof load "+expected);
        }
    }
}
