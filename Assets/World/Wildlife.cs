using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        enum Visitor { Hare, Fox, Troll }
        readonly System.Random forestRandom=new System.Random(862);
        Transform visitor;
        MeshRenderer animal, visitorShadow;
        Vector2 start,heading;
        Visitor species;
        int sightings;
        float nextVisit=9, arrival;

        // Both directions point toward the camera. Mirroring the southeast
        // artwork swaps +Z for -X, the other visible 30 degree ground axis.
        bool FindClearing()
        {
            if(groves.Count==0) return false;
            int first=forestRandom.Next(groves.Count);
            for(int i=0;i<groves.Count;i++)
            {
                var (root,area,tree)=groves[(i+first)%groves.Count];
                if(!tree || !root.gameObject.activeSelf) continue;
                var trunk=new Vector2(area.CentreX,area.CentreZ);
                if((trunk-Centre).sqrMagnitude>Size*Size*2) continue;
                heading=trunk.x+trunk.y<Centre.x+Centre.y ? Vector2.up : Vector2.left;
                start=trunk+heading*.85f;
                bool clear=true;
                for(int step=0;step<=(species==Visitor.Hare?3:0);step++)
                {
                    var p=start+heading*(step*.45f);
                    var v=View.WorldToViewportPoint(Ground(p.x,p.y));
                    if(v.x<.09f || v.x>.91f || v.y<.2f || v.y>.84f || !Free(p)) { clear=false; break; }
                }
                if(clear && VisibleGap()) return true;
            }
            return false;
        }

        // Check the view once per sighting. An empty tile may still be hidden
        // behind a nearer treetop, especially in the spruce forest.
        bool VisibleGap()
        {
            var point=Ground(start.x,start.y);
            foreach(var (root,area,tree) in groves)
            {
                if(!tree || !root.gameObject.activeSelf) continue;
                var offset=point-root.position;
                if(offset.sqrMagnitude>36 || Vector3.Dot(offset,View.transform.forward)<=0) continue;
                float high=Vector3.Dot(offset,View.transform.up);
                if(high>-.2f && high<area.Width*1.03f &&
                    Abs(Vector3.Dot(offset,View.transform.right))<area.Width*.37f) return false;
            }
            return true;
        }

        bool Free(Vector2 p)
        {
            if(!town.Known(RoundToInt(p.x),RoundToInt(p.y))) return false;
            if(town.Occupied(Town.StepArea(RoundToInt(p.x),RoundToInt(p.y)))) return false;
            foreach(var w in town.Workers)
                if((new Vector2(w.FootX,w.FootZ)-p).sqrMagnitude<.55f) return false;
            return true;
        }

        void Wildlife(bool reduced)
        {
            if(reduced)
            {
                if(visitor) visitor.gameObject.SetActive(false);
                return;
            }
            if(clock>=nextVisit)
            {
                species=sightings%4==3 ? Visitor.Troll : sightings%4==1 ? Visitor.Fox : Visitor.Hare;
                nextVisit=clock+7;
                if(!FindClearing()) return;
                sightings++;
                nextVisit=clock+forestRandom.Next(25,41);
                arrival=clock;
                if(!visitor)
                {
                    visitor=Root("Woodland visitor",start.x,start.y);
                    // Only the visitor blends over the finished landscape.
                    var ink=Keep(new Material(paint));
                    ink.renderQueue=(int)UnityEngine.Rendering.RenderQueue.Transparent;
                    ink.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    animal=Draw("Visitor",quad,ink,visitor);
                    visitorShadow=Shadow(visitor,.26f);
                }
                visitor.gameObject.SetActive(true);
            }
            if(!visitor || !visitor.gameObject.activeSelf) return;
            float age=clock-arrival;
            float duration=species==Visitor.Troll?6.5f:8;
            float hops=Clamp((age-2)*1.6f,0,3);
            float leap=Clamp01((hops-Floor(hops))/.72f);
            var point=start;
            if(species==Visitor.Hare) point+=heading*(.45f*(Floor(hops)+leap));
            if(age>=duration || !Free(point)) { visitor.gameObject.SetActive(false); return; }
            visitor.position=Ground(point.x,point.y);
            bool jumping=species==Visitor.Hare && leap>0 && leap<1;
            bool stone=species==Visitor.Troll;
            // A sleeping boulder raises its head, looks around, scratches
            // its brow and settles. Reverse the hand-drawn poses on the way down.
            float awake=Min(age,duration-age);
            int pose=awake<.94f?0:awake<1.32f?1:awake<2.64f?2:3;
            bool fox=species==Visitor.Fox;
            bool glance=age>=3f && age<5.2f;
            int tile=stone?pose:fox?(glance?3:2):jumping?1:0;
            float side=stone?1.52f:fox?.82f:tile==1?.60f:.54f;
            float foot=stone?.14f:fox?.145f:.20f;
            // Fade the complete illustration and its contact shadow together.
            // Cropping the frame here used to lower the paws through the ground.
            float fade=1-SmoothStep(0,1,awake/.78f);
            var frame=new Rect(tile%2*627+4,tile/2*627+4,619,619);
            Frame(animal,stone?"StoneTroll":"Visitors",frame,side,new Vector2(.5f,foot),heading.x<0);
            animal.sharedMaterial.SetFloat("_Fade",fade);
            props.Clear();
            props.SetFloat("_Fade",fade);
            visitorShadow.SetPropertyBlock(props);
            if(jumping) animal.transform.localPosition+=Vector3.up*(.19f*4*leap*(1-leap));
        }
    }
}
