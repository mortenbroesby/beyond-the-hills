using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Hills
{
    public sealed partial class ValleyWorld
    {
        // Keep the front walking row and the rear strip for the arriving cart clear.
        static readonly Vector3 TentSpot=new(-.54f,0,.111f);
        Mesh pitchedTent;
        Transform hearth,kindling,standingPoles,blaze;
        Transform[] rations;

        Transform Shelter(int x,int z)
        {
            if(!pitchedTent) pitchedTent=Keep(new BuildingModel().JourneyTent());
            var root=Root("Founding shelter",x,z);
            var textile=Draw("Structure",pitchedTent,solidSurface,root);
            textile.transform.localPosition=TentSpot;
            textile.transform.localScale=new Vector3(1,1,.92f);
            return root;
        }

        Material openFire,enclosedFire;
        Mesh firePlane;
        MeshRenderer fireCircle;
        Mesh hearthMesh;
        int[] hearthEnds;
        int visiblePieces=15;

        // Two reaches lay the ring. The last lays the three sticks. The coals
        // appear on ignition. All pieces retain their final resting positions.
        void AssembleHearth(float progress)
        {
            int pieces=progress<.34f ? 1+FloorToInt(5*Clamp01(progress/.18f)) :
                progress<.68f ? 6+FloorToInt(5*InverseLerp(.34f,.54f,progress)) :
                progress<1 ? 12+FloorToInt(2*InverseLerp(.68f,.9f,progress)) : 15;
            if(visiblePieces==pieces) return;
            visiblePieces=pieces;
            // Adjust one draw range on the private mesh, never the communal bonfire.
            var range=hearthMesh.GetSubMesh(0);
            range.indexCount=hearthEnds[pieces-1];
            hearthMesh.SetSubMesh(0,range,MeshUpdateFlags.DontRecalculateBounds);
        }

        MeshRenderer DrawFire(Transform parent,bool open=false)
        {
            if(!firePlane)
            {
                firePlane=Keep(new Mesh { name="Fire and sparks" });
                firePlane.vertices=new[] { new Vector3(-1,-.6f),new Vector3(-1,1.8f),
                    new Vector3(1,1.8f),new Vector3(1,-.6f) };
                firePlane.triangles=quad.triangles;
                // Include the camera-facing rotation at the outdoor stop.
                firePlane.bounds=new Bounds(Vector3.zero,Vector3.one*4);
            }
            return Draw(open ? "Campfire" : "Oven fire",firePlane,open ? openFire : enclosedFire,parent);
        }

        void PrepareHearth()
        {
            hearth=Root("Runa's hearth",0,0);
            hearth.gameObject.SetActive(false);
            hearthEnds=new int[15];
            hearthMesh=Keep(new BuildingModel().FireCircle(ends:hearthEnds));
            fireCircle=Draw("Fire circle",hearthMesh,solidSurface,hearth);
            kindling=fireCircle.transform;
            standingPoles=Draw("Tent poles",Keep(new BuildingModel().ShelterPoles()),solidSurface,hearth).transform;
            standingPoles.localPosition=TentSpot;
            standingPoles.localScale=new Vector3(1,1,.92f);
            blaze=DrawFire(kindling,true).transform;
            blaze.localPosition=Vector3.up*.145f;
            blaze.localScale=new Vector3(.41f,.224f,.41f);
            var bag=Keep(new BuildingModel().GrainBag());
            rations=new Transform[Town.StartingGrain+Town.PartyGrain];
            for(int i=0;i<rations.Length;i++)
                rations[i]=Draw("Grain",bag,solidSurface,hearth).transform;
        }

        void ShowTrailStop()
        {
            bool working=town.BuildingStop;
            if(town.SoloCabin || !working && !town.HasStop)
            {
                if(hearth && hearth.gameObject.activeSelf)
                {
                    hearth.gameObject.SetActive(false);
                    terrain.SetVector("_CampLight",Vector4.zero);
                    RefreshGroves();
                }
                return;
            }

            if(!hearth) PrepareHearth();
            bool home=working ? town.BuildingHome : !town.TemporaryFire;
            bool lit=!working;
            var anchor=working ? Ground(town.BuildX,town.BuildZ) : Ground(town.StopX,town.StopZ);
            if(!hearth.gameObject.activeSelf || hearth.position!=anchor || blaze.gameObject.activeSelf!=lit)
            {
                hearth.gameObject.SetActive(true);
                hearth.position=anchor;
                RefreshGroves();
            }
            // Unlit kindling and poles are a preview of the work, never a completed stop.
            standingPoles.gameObject.SetActive(working && home && town.StopProgress>=.35f);
            kindling.localPosition=new Vector3(home ? .69f : 0,0,-.114f);
            // The first three tent reaches build the identical fire, unless
            // Runa is adding shelter beside an already completed ring.
            AssembleHearth(working && !town.TemporaryFire ? town.StopProgress*(home ? 2 : 1) : 1);
            blaze.gameObject.SetActive(lit);
            var source=kindling.position;
            float warmth=lit ? .76f+.06f*Sin(3*clock)+.029f*Sin(8*clock) : 0;
            props.Clear();
            props.SetFloat("_Firelight",warmth);
            props.SetFloat("_Clock",clock);
            fireCircle.SetPropertyBlock(props);
            terrain.SetVector("_CampLight",new Vector4(source.x,-source.z,warmth,0));
            for(int i=0;i<rations.Length;i++)
            {
                rations[i].gameObject.SetActive(!working && i<town.CampGrain);
                // Keep the new sacks beside the traveller's supplies, short of the cart.
                rations[i].localScale=Vector3.one*.85f;
                rations[i].localPosition=i<Town.StartingGrain ?
                    new Vector3((home ? .69f : 0)+.22f*(i-1),0,.61f) :
                    new Vector3(.58f+.22f*(i-Town.StartingGrain),0,.387f);
            }
        }
    }
}
