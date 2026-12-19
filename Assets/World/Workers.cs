using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Walker
        {
            public Transform Root;
            public MeshRenderer Body,Bundle,Shadow;
            public Vector2 Previous;
            public float Distance;
            public int Pose=1;
            public bool Rear,Flip;
        }
        readonly List<Walker> walkers=new List<Walker>();
        // Roster order is stable across jobs and saves. Each person has a row
        // of three near and three far poses, mirrored for the other two bearings.
        static readonly float[] Heights={1f,.96f,1.08f,.98f,1.01f,.99f,1.09f,.97f};
        public static string FolkSheet(int i) => i<4 ? "VillagersA" : "VillagersB";
        public static Rect FolkFrame(int i,bool rear,int phase)
        {
            int column=(rear ? 3 : 0)+(phase==3 ? 1 : phase);
            return new Rect(column*256+3,i%4*256+3,250,250);
        }

        void Figures()
        {
            foreach (var w in town.Workers)
            {
                var root=Root(w.Name,w.X,w.Z);
                walkers.Add(new Walker {
                    Root=root, Previous=new Vector2(w.X,w.Z),
                    Body=Draw("Walk",quad,paint,root),
                    Shadow=SunShadow(root,Heights[walkers.Count]),
                    Bundle=Draw("Bundle",quad,paint,root)
                });
            }
        }

        public Vector2 WorkerPoint(int index) =>
            View.WorldToScreenPoint(walkers[index].Root.position+View.transform.up*.43f);

        void Animate(bool reduced)
        {
            for (int i=0;i<walkers.Count;i++)
            {
                var w=town.Workers[i];
                var actor=walkers[i];
                bool visible=w.Task!=Work.Sleeping;
                if(actor.Root.gameObject.activeSelf!=visible) actor.Root.gameObject.SetActive(visible);
                if(!visible) continue;
                var pos=new Vector2(w.X,w.Z);
                var motion=pos-actor.Previous;
                actor.Previous=pos;
                if (motion.sqrMagnitude>.000001f)
                {
                    actor.Rear=motion.x>motion.y;
                    actor.Flip=motion.x+motion.y<0;
                    actor.Distance=Repeat(actor.Distance+motion.magnitude,1.12f);
                    actor.Pose=FloorToInt(actor.Distance/.28f);
                }
                if (w.Task==Work.Idle || w.Task==Work.Processing || (w.Task==Work.Manual && w.Steps==0))
                {
                    actor.Pose=1;
                    if (w.Task==Work.Idle) { actor.Rear=false; actor.Flip=i%4>=2; }
                }

                // Gate and passing offsets should never reverse a walking pose.
                pos=new Vector2(w.FootX,w.FootZ);
                bool chopping=town.Controlled==i && w.Task==Work.Manual && town.ChopTicks>0;
                if (chopping)
                {
                    // Stand beside the trunk, facing it, instead of behind its crown.
                    pos-=new Vector2(.39f,.39f);
                    actor.Flip=actor.Rear=false;
                }
                else if (town.Controlled==i && w.Task==Work.Manual)
                {
                    // Work from the far corner of an occupied tile. Leave the
                    // small plants visible while the villager tends the bed.
                    var tile=new Vector2Int(RoundToInt(pos.x),RoundToInt(pos.y));
                    if (gardenTiles.Contains(tile))
                    {
                        float reach=1-SmoothStep(0,1,Vector2.Distance(pos,tile)*2);
                        pos+=new Vector2(.51f,-.51f)*reach;
                    }
                }
                actor.Root.position=Ground(pos.x,pos.y)+Vector3.up*(Abs(pos.x-8)<1.55f && Abs(pos.y)<.7f ? .105f : 0);

                var rect=FolkFrame(i,actor.Rear,actor.Pose);
                float height=Heights[i];
                float stance=actor.Pose%2==0 ? .045f : .03f;
                Frame(actor.Body,FolkSheet(i),rect,height,new Vector2(.5f,stance),actor.Flip,cast:actor.Shadow);
                if (chopping && !reduced)
                {
                    // Wind up slowly and strike quickly around the boot pivot.
                    float phase=(town.ChopTicks%Town.StrikeTicks)/(float)Town.StrikeTicks;
                    float lean=phase<.67f ? SmoothStep(-12,6,phase/.67f) : SmoothStep(6,-12,(phase-.67f)/.33f);
                    actor.Body.transform.RotateAround(actor.Root.position,View.transform.forward,lean);
                }
                actor.Bundle.enabled=w.Cargo!=Good.None;
                if (actor.Bundle.enabled)
                {
                    bool timber=w.Cargo==Good.Log || w.Cargo==Good.Plank;
                    var pack=actor.Bundle;
                    Frame(pack,"Harvest",HarvestCell((int)w.Cargo-1),timber ? .53f : .38f,new Vector2(.5f,.5f),actor.Flip);
                    float offset=actor.Rear ? .19f : .075f;
                    pack.transform.localPosition+=View.transform.rotation*new Vector3(
                        actor.Flip ? -offset : offset,height*(.39f+stance),actor.Rear ? .04f : -.05f);
                }
            }
        }
    }
}
