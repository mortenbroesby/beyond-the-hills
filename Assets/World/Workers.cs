using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        sealed class Walker
        {
            public Worker Resident;
            public Transform Root;
            public MeshRenderer Body,Bundle,Shadow;
            public Vector2 Previous;
            public float Cycle;
            public int Pose=1;
            public bool Rear,Flip;
        }
        readonly List<Walker> walkers=new List<Walker>();
        // Roster order is stable across jobs and saves. Each person has a row
        // of three near and three far poses, mirrored for the other two bearings.
        static readonly float[] Heights={1f,.96f,1.08f,.98f,1.01f,.99f,1.09f,.97f};
        public static string FolkSheet(int i) => i<4 ? "VillagersA" : "VillagersB";
        // Torso centre and ground contact in each painted 256px cell, from top left.
        static readonly (int x,int y)[,] Anchors={
            {(138,250),(134,244),(130,250),(131,249),(129,248),(130,246)},
            {(130,251),(129,248),(126,251),(127,251),(129,249),(124,251)},
            {(131,250),(127,244),(127,248),(130,248),(126,243),(131,247)},
            {(132,245),(130,244),(131,245),(129,245),(130,244),(131,245)},
            {(140,254),(109,245),(107,252),(102,252),(99,246),(103,252)},
            {(125,254),(113,250),(104,256),(112,255),(122,248),(134,254)},
            {(134,251),(124,245),(114,252),(124,252),(125,245),(131,252)},
            {(129,251),(122,245),(110,252),(123,249),(123,241),(123,249)}
        };
        public static Rect FolkFrame(int i,bool rear,int phase) => FolkFrame(i,rear,phase,out _);
        static Rect FolkFrame(int i,bool rear,int phase,out float stance)
        {
            int column=(rear ? 3 : 0)+(phase==3 ? 1 : phase);
            var anchor=Anchors[i,column];
            int top=Clamp(anchor.y-248,0,6);
            stance=(top+250-anchor.y)/250f;
            return new Rect(column*256+anchor.x-125,i%4*256+top,250,250);
        }

        void Figures()
        {
            foreach (var w in town.Workers)
            {
                var root=Root(w.Name,w.X,w.Z);
                walkers.Add(new Walker {
                    Resident=w, Root=root, Previous=new Vector2(w.FootX,w.FootZ), Flip=walkers.Count%4>=2,
                    Body=Draw("Walk",quad,paint,root),
                    Shadow=SunShadow(root,Heights[w.Face]),
                    Bundle=Draw("Bundle",quad,paint,root)
                });
            }
        }

        public Vector2 WorkerPoint(int index) =>
            View.WorldToScreenPoint(walkers[index].Root.position+View.transform.up*.43f);

        // Sample the same completed step for both the camera and the sprite.
        public Vector2 Feet(Worker w)
        {
            var current=new Vector2(w.FootX,w.FootZ);
            if (!w.HasPreviousFoot) return current;
            return Vector2.Lerp(new Vector2(w.PreviousFootX,w.PreviousFootZ),current,(float)town.Fraction);
        }

        // The poses alternate between a planted foot and a passing stance.
        // Match short movements to distance, but keep the cadence relaxed when
        // road bonuses, gate spacing or fast-forward cover more ground.
        internal static float WalkCycle(float distance,float seconds,bool stroll) =>
            Min(distance/1.5f,seconds*(stroll ? .8f : .95f));

        void Animate(float delta,bool reduced)
        {
            if(walkers.Count!=town.Workers.Count)
                for(int j=walkers.Count-1;j>=0;j--)
                    if(!town.Workers.Contains(walkers[j].Resident))
                    {
                        Destroy(walkers[j].Root.gameObject);
                        walkers.RemoveAt(j);
                    }
            for (int i=0;i<walkers.Count;i++)
            {
                var w=town.Workers[i];
                var actor=walkers[i];
                bool visible=w.Task!=Work.Sleeping;
                if(actor.Root.gameObject.activeSelf!=visible) actor.Root.gameObject.SetActive(visible);
                if(!visible) continue;
                var pos=Feet(w);
                var stride=new Vector2(w.FootX-w.PreviousFootX,w.FootZ-w.PreviousFootZ);
                if (w.HasPreviousFoot && stride.sqrMagnitude>.0001f)
                {
                    // Hold the last facing near a diagonal so tiny passing nudges
                    // don't flip the sprite back and forth.
                    if (Abs(stride.x-stride.y)>.01f) actor.Rear=stride.x>stride.y;
                    if (Abs(stride.x+stride.y)>.01f) actor.Flip=stride.x+stride.y<0;
                    bool stroll=w.Task==Work.Visit || w.Task==Work.StrollHome;
                    actor.Cycle=Repeat(actor.Cycle+WalkCycle(Vector2.Distance(pos,actor.Previous),delta,stroll),1);
                    actor.Pose=FloorToInt(actor.Cycle*4+1.5f)%4;
                }
                else { actor.Pose=1; actor.Cycle=0; }
                actor.Previous=pos;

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
                float bridge=Abs(pos.y)<.7f ? SmoothStep(0,.105f,InverseLerp(2,1.3f,Abs(pos.x-8))) : 0;
                actor.Root.position=Ground(pos.x,pos.y)+Vector3.up*bridge;

                var rect=FolkFrame(w.Face,actor.Rear,actor.Pose,out float stance);
                float height=Heights[w.Face];
                Frame(actor.Body,FolkSheet(w.Face),rect,height,new Vector2(.5f,stance),actor.Flip,cast:actor.Shadow);
                if (chopping && !reduced)
                {
                    // Wind up slowly and strike quickly around the boot pivot.
                    int rhythm=w.WorkTicks(Gear.Axe,Town.StrikeTicks);
                    float phase=(town.ChopTicks%rhythm)/(float)rhythm;
                    float lean=phase<.67f ? SmoothStep(-12,6,phase/.67f) : SmoothStep(6,-12,(phase-.67f)/.33f);
                    actor.Body.transform.RotateAround(actor.Root.position,View.transform.forward,lean);
                }
                // Transfer weight over the planted boot. The bundle follows the
                // shoulders while the shadow and the camera stay on the ground.
                float sway=reduced || chopping ? 0 : 1.65f*Sin(actor.Cycle*2*PI);
                if(sway!=0) actor.Body.transform.RotateAround(actor.Root.position,View.transform.forward,sway);
                actor.Bundle.enabled=w.Cargo!=Good.None;
                if (actor.Bundle.enabled)
                {
                    bool timber=w.Cargo==Good.Log || w.Cargo==Good.Plank;
                    var pack=actor.Bundle;
                    Frame(pack,"Harvest",HarvestCell((int)w.Cargo-1),timber ? .53f : .38f,new Vector2(.5f,.5f),actor.Flip);
                    float offset=actor.Rear ? .19f : .075f;
                    pack.transform.localPosition+=View.transform.rotation*new Vector3(
                        actor.Flip ? -offset : offset,height*(.39f+stance),actor.Rear ? .04f : -.05f);
                    if(sway!=0) pack.transform.RotateAround(actor.Root.position,View.transform.forward,sway);
                }
            }
        }
    }
}
