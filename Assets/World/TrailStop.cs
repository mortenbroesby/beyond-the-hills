using UnityEngine;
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

        void PrepareHearth()
        {
            hearth=Root("Runa's hearth",0,0);
            hearth.gameObject.SetActive(false);
            kindling=Draw("Fire circle",Keep(new BuildingModel().FireCircle()),solidSurface,hearth).transform;
            standingPoles=Draw("Tent poles",Keep(new BuildingModel().ShelterPoles()),solidSurface,hearth).transform;
            standingPoles.localPosition=TentSpot;
            standingPoles.localScale=new Vector3(1,1,.92f);
            var flames=Keep(new BuildingModel().RoomFire());
            // The outdoor material treats this alpha range as self-lit even at dusk.
            var dye=flames.colors;
            for(int i=0;i<dye.Length;i++) dye[i].a=.2f;
            flames.colors=dye;
            blaze=Draw("Campfire",flames,solidSurface,kindling).transform;
            blaze.localPosition=Vector3.up*.125f;
            Draw("Cross flame",flames,solidSurface,blaze).transform.localRotation=Quaternion.Euler(0,90,0);
            var bag=Keep(new BuildingModel().GrainBag());
            rations=new Transform[Town.StartingGrain+Town.PartyGrain];
            for(int i=0;i<rations.Length;i++)
                rations[i]=Draw("Grain",bag,solidSurface,hearth).transform;
        }

        void ShowTrailStop(bool reduced)
        {
            bool working=town.BuildingStop;
            if(!working && !town.HasStop)
            {
                if(hearth && hearth.gameObject.activeSelf)
                {
                    hearth.gameObject.SetActive(false);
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
            kindling.localScale=Vector3.one*(working ? Lerp(.46f,1,Clamp01(town.StopProgress*2)) : 1);
            blaze.gameObject.SetActive(lit);
            float flicker=reduced ? 0 : .12f*Sin(13*clock)+.065f*Sin(21*clock);
            blaze.localScale=new Vector3(.54f,.72f+flicker,.54f);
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
