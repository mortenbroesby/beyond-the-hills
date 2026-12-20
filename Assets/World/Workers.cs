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
            public MeshRenderer Body,Bundle,Shadow,Solid;
            public MeshFilter Filter;
            public Vector2 Previous;
            public WalkingRig Rig;
            public ResidentRig Model;
            public Vector3 Heading=Vector3.back;
            public float Cycle, Weight;
            public Vector3 Forward;
            public bool Rear,Flip;
        }
        readonly List<Walker> walkers=new List<Walker>();
        // A face stays with its original sheet row even when a neighbour leaves.
        static readonly float[] Heights={1f,.96f,1.08f,.98f,1.01f,.99f,1.09f,.97f};
        public static string FolkSheet(int i) => i<4 ? "VillagersA" : "VillagersB";
        // Torso centre and boot contact in the two standing views.
        static readonly (int x,int y)[,] Anchors={
            {(134,244),(129,248)}, {(129,248),(127,251)},
            {(127,244),(127,251)}, {(130,244),(130,244)},
            {(109,245),(99,246)},  {(113,250),(122,248)},
            {(124,245),(124,251)}, {(122,245),(123,241)}
        };
        public static Rect FolkFrame(int i,bool rear,out float stance)
        {
            int column=rear ? 4 : 1;
            var anchor=Anchors[i,rear ? 1 : 0];
            int top=Clamp(anchor.y-248,0,6);
            stance=(top+250-anchor.y)/250f;
            return new Rect(column*256+anchor.x-125,i%4*256+top,250,250);
        }

        void Figures()
        {
            log=Keep(Timber(true));
            plank=Keep(Timber(false));
            var wood=Keep(new Material(Resources.Load<Shader>("Timber")));
            var knit=Keep(new Material(Resources.Load<Shader>("Resident")));
            foreach (var w in town.Workers)
            {
                var root=Root(w.Name,w.X,w.Z);
                var model=w.Face==0 ? new ResidentRig() : null;
                var rig=model==null ? new WalkingRig() : null;
                var skin=Keep(model?.Skin ?? rig.Skin);
                var solid=Draw("Timber",log,wood,root);
                solid.enabled=false;
                walkers.Add(new Walker {
                    Resident=w, Root=root, Previous=new Vector2(w.FootX,w.FootZ), Flip=walkers.Count%4>=2,
                    Solid=solid, Filter=solid.GetComponent<MeshFilter>(),
                    Model=model, Rig=rig, Body=Draw("Walk",skin,model==null ? paint : knit,root),
                    Shadow=model==null ? SunShadow(root,Heights[w.Face]) : Shadow(root,.23f),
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

        // Upright paintings have a single depth at the plot centre. Near a
        // corner that can put a walker on the wrong side of an entire wall.
        // Shift only the figure and pack along the orthographic sight line.
        Vector3 WallDepth(Vector2 feet,Vector3 ground,float clearance)
        {
            Vector3 axis=View.transform.forward;
            foreach(var site in town.Sites)
            {
                if(site.Kind==Kind.Hall) continue; // Real walls already test depth.
                var body=Town.Body(site.X,site.Z);
                float x=feet.x-body.CentreX, z=feet.y-body.CentreZ;
                if(Abs(x)>2 || Abs(z)>1.5f) continue;
                float depth=Vector3.Dot(ground-Ground(site.X,site.Z),axis);
                // The camera looks towards increasing X and decreasing map Z.
                bool front=x < -1.5f || z > 1;
                float shift=front ? Min(0,-clearance-depth) : Max(0,clearance-depth);
                if(shift!=0) return axis*shift;
            }
            return Vector3.zero;
        }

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
                    actor.Forward=WalkingRig.ProjectStep(stride);
                    actor.Heading=new Vector3(stride.x,0,-stride.y).normalized;
                    bool stroll=w.Task==Work.Visit || w.Task==Work.StrollHome;
                    actor.Cycle=Repeat(actor.Cycle+WalkCycle(Vector2.Distance(pos,actor.Previous),delta,stroll),1);
                    actor.Weight=MoveTowards(actor.Weight,1,delta*5);
                }
                else
                {
                    // Finish the swing into a planted stance rather than
                    // freezing a raised boot as soon as the route ends.
                    actor.Weight=MoveTowards(actor.Weight,0,delta*4.5f);
                    if(actor.Weight==0) actor.Cycle=0;
                    else actor.Cycle=Repeat(actor.Cycle+delta*actor.Weight*.8f,1);
                }
                actor.Previous=pos;

                bool chopping=town.Controlled==i && w.Task==Work.Manual && town.ChopTicks>0;
                bool building=w.Task==Work.Processing && w.SiteIndex>0 &&
                    !town.Sites[w.SiteIndex].Complete;
                if(building) actor.Rear=true;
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

                float weight=chopping ? 0 : SmoothStep(0,1,actor.Weight)*(reduced ? .55f : 1);
                bool timber=w.Cargo==Good.Log || w.Cargo==Good.Plank;
                actor.Solid.enabled=timber;
                actor.Bundle.enabled=!timber && w.Cargo!=Good.None;
                if(timber) actor.Filter.sharedMesh=w.Cargo==Good.Log ? log : plank;
                if(actor.Model!=null)
                {
                    float strike=0;
                    if(chopping)
                    {
                        actor.Heading=new Vector3(1,0,-1).normalized;
                        int ticks=w.WorkTicks(Gear.Axe,Town.StrikeTicks);
                        if(!reduced) strike=Pow(Sin(PI*(town.ChopTicks%ticks)/ticks),2);
                    }
                    if(building)
                    {
                        var site=town.Sites[w.SiteIndex];
                        var toward=new Vector3(site.X-pos.x,0,pos.y-site.Z);
                        if(toward.sqrMagnitude>.001f) actor.Heading=toward.normalized;
                        if(!reduced) strike=Pow(.5f+.5f*Cos(w.Timer*2*PI/14),3);
                    }
                    actor.Model.Pose(actor.Cycle,weight,w.Cargo,strike);
                    var facing=Quaternion.LookRotation(actor.Heading);
                    // The head is above the wall pivot. Keep the whole model
                    // on its assigned side of the remaining painted buildings.
                    var shift=WallDepth(pos,actor.Root.position,.88f);
                    actor.Body.transform.localRotation=facing;
                    actor.Body.transform.localPosition=shift;
                    var centre=shift+facing*actor.Model.Grip;
                    if(timber)
                    {
                        actor.Solid.transform.localPosition=centre;
                        actor.Solid.transform.localRotation=facing;
                    }
                    else if(actor.Bundle.enabled)
                    {
                        Frame(actor.Bundle,"Harvest",HarvestCell((int)w.Cargo-1),.38f,new Vector2(.5f,.5f));
                        actor.Bundle.transform.localPosition+=centre;
                    }
                    continue;
                }
                var rect=FolkFrame(w.Face,actor.Rear,out float stance);
                float transition=reduced || chopping ? 0 : 4*weight*(1-weight);
                Vector3 shoulders=actor.Rig.Pose(actor.Cycle,weight,
                    actor.Rear,w.Face,w.Cargo!=Good.None,actor.Forward,transition);
                float height=Heights[w.Face];
                Frame(actor.Body,FolkSheet(w.Face),rect,height,new Vector2(.5f,stance),actor.Flip,cast:actor.Shadow);
                if(building && !reduced)
                {
                    float strike=Pow(.5f+.5f*Cos(w.Timer*2*PI/14),3);
                    actor.Body.transform.RotateAround(actor.Root.position,View.transform.forward,
                        (actor.Flip ? 1 : -1)*strike*8);
                }
                if (chopping && !reduced)
                {
                    // Wind up slowly and strike quickly around the boot pivot.
                    int rhythm=w.WorkTicks(Gear.Axe,Town.StrikeTicks);
                    float phase=(town.ChopTicks%rhythm)/(float)rhythm;
                    float lean=phase<.67f ? SmoothStep(-12,6,phase/.67f) : SmoothStep(6,-12,(phase-.67f)/.33f);
                    actor.Body.transform.RotateAround(actor.Root.position,View.transform.forward,lean);
                }
                // At fixed isometry either load projects at most .31 units
                // along the sight line, plus .15 for the near grip.
                Vector3 depthShift=WallDepth(pos,actor.Root.position,timber ? .47f : .35f);
                actor.Body.transform.position+=depthShift;
                if (w.Cargo!=Good.None)
                {
                    float sign=actor.Flip ? -1 : 1;
                    float offset=actor.Rear ? .19f : .075f;
                    var grip=new Vector3(sign*(offset+height*shoulders.x),height*(.39f+stance+shoulders.y),actor.Rear ? .04f : -.05f);
                    if(timber)
                    {
                        // The torso is still flat. Keep the near cut end clear
                        // of its plane while the far end passes behind it.
                        grip.z=actor.Rear ? .015f : -.15f;
                        actor.Solid.transform.localPosition=View.transform.rotation*grip+depthShift;
                        actor.Solid.transform.localRotation=Quaternion.Euler(0,actor.Flip ? 90 : 0,0);
                    }
                    else
                    {
                        Frame(actor.Bundle,"Harvest",HarvestCell((int)w.Cargo-1),.38f,new Vector2(.5f,.5f),actor.Flip);
                        actor.Bundle.transform.localPosition+=View.transform.rotation*grip+depthShift;
                    }
                }
            }
        }
    }
}
