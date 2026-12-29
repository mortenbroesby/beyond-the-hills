#if VALLEY_PROOF
using System;
using UnityEngine;

namespace Hills
{
    public sealed partial class ValleyGame
    {
        ProofAction CheckGroveEdge(int step)
        {
            if(step==1)
            {
                temporary=true;
                StartValley(null,Town.HillsideVillage());
                if(!Save()) throw new Exception("Missing woodland checkpoint");
            }
            if(step<=16)
            {
                bool close=step>8, visible=step%2==0;
                int bearing=(step-1)/2%4;
                world.RotateMap(90*bearing-world.Yaw);
                if(narrow) world.Focus(close ? -21 : -15,close ? -21 : -16);
                else world.Focus(close ? -18 : -9,close ? -20 : -10);
                world.Size=zoom=close ? 4 : 9;
                world.Refresh(0,true);
                var edge=world.transform.Find("Woodland edge");
                if(!edge) throw new Exception("Missing woodland edge beside the ridge");
                edge.gameObject.SetActive(visible);
                Shot((close ? "Close" : "Village")+bearing+(visible ? "After" : "Before"));
            }
            if(step==17)
            {
                var before=GroundCover();
                StartValley(saved);
                var recovered=GroundCover();
                if(before.Length!=recovered.Length) throw new Exception("Changed cover count");
                for(int i=0;i<before.Length;i++)
                    if(before[i]!=recovered[i]) throw new Exception("Moved cover on recovery");

                // Seed a temporary tree on surveyed open ground, then remove it.
                var tree=new Plot {GX=Town.Fine(-5),GZ=Town.Fine(-16),Kind=PlotKind.Sapling,Ripe=true,Growth=1};
                town.Trees.Add(tree);
                world.Refresh(0,true);
                if(GroundCover().Length==before.Length) throw new Exception("Missing planted canopy");
                town.Trees.Remove(tree);
                world.Refresh(0,true);
                if(GroundCover().Length!=before.Length) throw new Exception("Stale felled canopy");
                int farm=town.Sites.FindIndex(s=>s.Kind==Kind.Farm);
                bool marked=false, raised=false;
                foreach(var v in before)
                {
                    int x=Mathf.RoundToInt(v.x),z=Mathf.RoundToInt(-v.z);
                    if(!marked && town.MarkField(farm,new CropSquare(x,z))) marked=true;
                    if(!raised && town.ShapeLand(x,z,Earthwork.Raise,0)==null) raised=true;
                    if(marked && raised) break;
                }
                if(!marked || !raised) throw new Exception($"Missing field {marked} or earthwork {raised}");
                world.Refresh(0,true);
                GroundCover();
                StartValley(saved);
                bool built=false;
                foreach(var v in before)
                {
                    int x=Mathf.RoundToInt(v.x),z=Mathf.RoundToInt(-v.z);
                    if(!town.BuildRoad(x,z,x+1,z)) continue;
                    world.Refresh(0,true);
                    GroundCover();
                    built=true;
                    break;
                }
                if(!built) throw new Exception("Could not test a woodland road");
                StartValley(saved);
                if(GroundCover().Length!=before.Length) throw new Exception("Road survived recovery");
                StartValley(null,Town.RiverMeadow(9,Difficulty.Easy,false,false));
                if(world.transform.Find("Woodland edge")) throw new Exception("Meadow received highland cover");
            }
            if(step==18)
            {
                var solo=Town.RiverMeadow(9,Difficulty.Easy,false);
                // Give the walk the same surveyed hillside as the comparison.
                Array.Copy(saved.Town.Discovered,solo.Discovered,solo.Discovered.Length);
                solo.DiscoveryRevision++;
                var runa=solo.Workers[solo.Controlled];
                runa.X=-16;
                runa.Z=-21.4f;
                StartValley(null,solo);
                town.Hold();
                paused=false;
                world.Size=zoom=3;
                world.Focus(runa.X,runa.Z);
            }
            if(step>=18)
            {
                var runa=town.Workers[town.Controlled];
                stickInput=new Vector2(-Town.WalkInput*.51f,0);
                Advance(.05f);
                bool filming=Environment.GetEnvironmentVariable("VALLEY_WALK_FRAMES")=="1";
                if(!filming && (step==18 || step%20==0))
                {
                    Debug.Log($"GROVE {step} {runa.FootX} {runa.FootZ}");
                    Shot("Walk"+step);
                }
                if(filming)
                    Shot($"Frame{step:000}");
                if(step==178 && runa.FootX>-23) throw new Exception("Runa never reached the grove");
            }
            return ProofAction.Hold;
        }

        Vector3[] GroundCover()
        {
            var edge=world.transform.Find("Woodland edge");
            var vertices=edge.GetComponent<MeshFilter>().sharedMesh.vertices;
            if(vertices.Length==0) throw new Exception("Empty woodland");
            foreach(var v in vertices)
            {
                int x=Mathf.RoundToInt(v.x),z=Mathf.RoundToInt(-v.z);
                if(!town.Known(x,z) || town.Occupied(Town.StepArea(x,z)) || town.Water(x,z))
                    throw new Exception($"Covered protected ground {x} {z}");
            }
            return vertices;
        }
    }
}
#endif
