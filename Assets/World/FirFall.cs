using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Fall
        {
            public Transform Root, Crown, Stump;
            public Quaternion Upright;
            public Vector3 Axis;
            public float Elapsed,CutterRate;
            public float Motion => Elapsed*Max(1,CutterRate);
            public readonly Transform[] Chips=new Transform[7];
        }

        readonly List<Fall> falls=new();

        // Start the carried mesh as a section of the lower trunk. While
        // the crown tips, let that same length roll down to the waiting hands.
        static void SettleCutLength(Fall fall,Transform piece)
        {
            float settle=SmoothStep(0,1,InverseLerp(.4f,.71f,fall.Motion));
            if(settle>=1) return;
            Vector3 axis=fall.Crown.up;
            var centre=fall.Root.position+Vector3.up*.17f+axis*.33f;
            piece.position=Vector3.Lerp(centre,piece.position,settle);
            piece.rotation=Quaternion.Slerp(Quaternion.FromToRotation(piece.right,axis)*piece.rotation,piece.rotation,settle);
            float width=Lerp(.55f,1,settle);
            piece.localScale=new Vector3(1,width,width);
        }

        // Prefer a clear strip across the view. Choose once so turning the
        // camera cannot change a trunk's direction halfway through the cut.
        Vector3 FallDirection(Vector3 foot,bool cutter)
        {
            var best=Vector3.right;
            float highest=float.NegativeInfinity;
            for(int i=0;i<24;i++)
            {
                var dir=Quaternion.Euler(0,15*i,0)*Vector3.right;
                if(cutter && Vector3.Dot(dir,CuttingDirection)<0) continue;
                float score=Abs(Vector3.Dot(dir,View.transform.right));
                for(int step=1;step<=2;step++)
                {
                    var p=foot+dir*step;
                    if(town.Occupied(Town.StepArea(RoundToInt(p.x),RoundToInt(-p.z)))) score-=4;
                    // Allow for the width of both crowns beyond the trunk cell.
                    foreach(var tree in town.Trees)
                    {
                        var offset=new Vector2(Town.Parent(tree.GX)-p.x,Town.Parent(tree.GZ)+p.z);
                        score-=.5f*Max(0,1.3f-offset.magnitude);
                    }
                    foreach(var w in town.Workers)
                    {
                        var offset=new Vector2(w.FootX-p.x,w.FootZ+p.z);
                        if(offset.sqrMagnitude<.9f) score-=2;
                    }
                }
                if(score>highest) { highest=score; best=dir; }
            }
            return best;
        }

        void StartFall(Transform root)
        {
            root.name="Falling fir";
            var crown=root.Find("Boughs");
            var fall=new Fall { Root=root,Crown=crown,Upright=crown.localRotation };
            // Only a witnessed final stroke can start a pickup. Restoring a
            // carrier or clearing a building plot must not replay the cut.
            bool collecting=false;
            foreach(var actor in walkers)
            {
                var w=actor.Resident;
                if(!actor.Cutting || w.Task!=Work.Out || w.Cargo!=Good.Log ||
                    w.PickupX!=RoundToInt(root.position.x) || w.PickupZ!=RoundToInt(-root.position.z)) continue;
                var lodge=town.Sites[w.SiteIndex];
                float trip=Vector2.Distance(new Vector2(w.PickupX,w.PickupZ),new Vector2(lodge.GateX,lodge.GateZ));
                // Leave time for the walk back, even beside the gate.
                fall.CutterRate=1/Clamp(.17f*trip,.24f,1);
                actor.Cut=fall;
                collecting=true;
                break;
            }
            fall.Axis=Vector3.Cross(Vector3.up,FallDirection(root.position,collecting));
            var stump=Draw("Cut",log,solidSurface,root).transform;
            fall.Stump=stump;
            stump.localRotation=Quaternion.Euler(0,0,90);
            stump.localScale=new Vector3(.3f,1,1);
            stump.localPosition=Vector3.up*.095f;
            for(int i=0;i<fall.Chips.Length;i++)
                fall.Chips[i]=Draw("Chip",plank,solidSurface,root).transform;
            falls.Add(fall);
        }

        void UpdateFalls(float delta,bool reduced)
        {
            for(int i=falls.Count-1;i>=0;i--)
            {
                var f=falls[i];
                f.Elapsed+=f.CutterRate>0 ? workDelta : delta;
                float t=f.Motion;
                var foot=f.Root.position;
                if(reduced || f.Elapsed>=7f || firTiles.ContainsKey(new Vector2Int(RoundToInt(foot.x),RoundToInt(-foot.z))))
                {
                    f.Elapsed=7;
                    Destroy(f.Root.gameObject);
                    falls.RemoveAt(i);
                    continue;
                }

                if(t>=1.15f)
                {
                    f.Root.name="Stump";
                    foreach(var chip in f.Chips) chip.gameObject.SetActive(false);
                    f.Crown.gameObject.SetActive(false);
                    f.Stump.localScale=new Vector3(.3f,1,1)*SmoothStep(1,0,InverseLerp(6,7,f.Elapsed));
                    continue;
                }

                // Accelerate around the cut, then let the low boughs cushion impact.
                float swing=Clamp01(t/.72f);
                float rebound=Clamp01((t-.72f)/.22f);
                float angle=78*Pow(swing,2.4f)-6*Sin(PI*rebound)*(1-rebound);
                var rotation=Quaternion.AngleAxis(angle,f.Axis);
                var hinge=Vector3.up*.17f;
                f.Crown.localRotation=rotation*f.Upright;
                f.Crown.localPosition=hinge-rotation*hinge;
                f.Crown.localScale=Vector3.one*SmoothStep(1,0,InverseLerp(.93f,1.15f,t));

                for(int j=0;j<f.Chips.Length;j++)
                {
                    var chip=f.Chips[j];
                    float duration=.38f+.045f*j;
                    float u=Clamp01(t/duration);
                    var outward=Quaternion.Euler(0,j*137,0)*Vector3.right;
                    chip.localPosition=outward*(.08f+t*(.8f+.17f*(j%4)))+
                        Vector3.up*((1-u)*(.19f+4.9f*duration*t));
                    chip.localRotation=Quaternion.Euler(j*43+t*590,j*137,t*405);
                    chip.localScale=new Vector3(.21f,.4f,.22f)*(1-u*u);
                }
            }
        }
    }
}
