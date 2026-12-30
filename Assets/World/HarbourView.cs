using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        internal Mesh RiverLanding(bool repaired)
        {
            // Leave the dry centre of the tile free for the fisher and the walking route.
            for(int side=-1;side<=1;side+=2)
            {
                float z=side*.51f;
                Block(.69f,.056f,z,.97f,.11f,.108f,Weather(Bark));
                var foot=new Vector3(1.075f,0,z);
                Log(foot-Vector3.up*.39f,foot+Vector3.up*.49f,.077f,Bark,Heart,.92f);
                Log(foot+Vector3.up*.425f,foot+Vector3.up*.47f,.078f,repaired ? Red : Ash,Heart);
                for(int turn=0;turn<3;turn++)
                for(int i=0;i<16;i++)
                {
                    Vector3 Coil(int n)
                    {
                        float a=n*PI/8;
                        return foot+new Vector3(.087f*Cos(a),.267f+.024f*(turn+n/16f),.087f*Sin(a));
                    }
                    Beam(Coil(i),Coil(i+1),.019f,Weather(Ochre));
                }
                Beam(foot-Vector3.up*.23f,new Vector3(.56f,.049f,z),.075f,Bark);
            }
            for(int i=0;i<7;i++)
            {
                if(!repaired && (i==2 || i==4)) continue;
                float x=.29f+i*.133f;
                bool loose=!repaired && i==3;
                Board(new Vector3(x,.136f,loose ? .14f : 0),new Vector3(.125f,.05f,1.31f),
                    Weather(repaired ? Heart : Ash),Quaternion.Euler(loose ? -7 : 0,loose ? 9 : 0,0));
                if(loose || i==6) continue;
                for(int side=-1;side<=1;side+=2)
                {
                    var nail=new Vector3(x,.161f,side*.51f);
                    Log(nail,nail+Vector3.up*.009f,.013f,Iron,Iron);
                }
            }
            return Join(repaired ? "Freight landing" : "Broken landing");
        }
    }

    public sealed partial class ValleyWorld
    {
        Mesh brokenWharf,soundWharf;
        MeshFilter willows,bend;
        Transform freight,freightLog,freightFish,portBoard,starboardBoard;

        void Landing(int row,ref MeshFilter dock)
        {
            int x=town.LandingX(row);
            if(!town.LandingVisible(row))
            {
                if(dock && dock.gameObject.activeSelf) dock.gameObject.SetActive(false);
                return;
            }
            if(dock && !dock.gameObject.activeSelf) dock.gameObject.SetActive(true);
            if(!dock)
            {
                if(!brokenWharf) brokenWharf=Keep(new BuildingModel().RiverLanding(false));
                dock=Draw("West bank",brokenWharf,solidSurface).GetComponent<MeshFilter>();
                dock.transform.position=new Vector3(x,0,-row);
            }
            if(town.LandingRepaired(row))
            {
                if(!soundWharf) soundWharf=Keep(new BuildingModel().RiverLanding(true));
                if(dock.sharedMesh!=soundWharf) dock.sharedMesh=soundWharf;
            }
        }

        void ShowHarbour()
        {
            if(!town.OpenMeadow || layout!=null) return;
            Landing(Town.LowerWharf,ref willows);
            Landing(Town.UpperWharf,ref bend);
            if(town.SkiffFrom==0) return;
            if(!freight)
            {
                freight=Draw("Harbour skiff",Keep(new BuildingModel().RiverSkiff()),solidSurface).transform;
                if(!yardLog) yardLog=Keep(new BuildingModel().YardLog());
                freightLog=Draw("Timber aboard",yardLog,solidSurface,freight).transform;
                freightLog.localPosition=Vector3.up*.417f;
                freightLog.localRotation=Quaternion.Euler(0,90,0);
                freightFish=Draw("Catch aboard",trout,solidSurface,freight).transform;
                freightFish.localPosition=Vector3.up*.344f;
                freightFish.localRotation=Quaternion.Euler(90,0,0);
                portBoard=Draw("Port plank",plank,solidSurface,freight).transform;
                starboardBoard=Draw("Starboard plank",plank,solidSurface,freight).transform;
                portBoard.localPosition=new Vector3(-.12f,.346f,-.062f);
                starboardBoard.localPosition=new Vector3(.12f,.346f,.062f);
                portBoard.localRotation=starboardBoard.localRotation=Quaternion.Euler(0,90,0);
            }
            // Arrival flips SkiffFrom. A moored skiff is at the start of its next crossing.
            int tick=town.SailingTicks==0 ? 0 : Town.SkiffTicks-town.SailingTicks;
            var p=town.SkiffPoint(tick);
            var a=town.SkiffPoint(tick-6);
            var b=town.SkiffPoint(tick+6);
            // Double-ended boat. Keep the same end pointing upstream on the return.
            var heading=new Vector3(b.x-a.x,0,a.z-b.z);
            freight.SetPositionAndRotation(new Vector3(p.x,.018f,-p.z),
                Quaternion.LookRotation(town.SkiffFrom==Town.LowerWharf ? heading : -heading));
            if(freightLog.gameObject.activeSelf==town.SkiffLoad.Empty)
                freightLog.gameObject.SetActive(!town.SkiffLoad.Empty);
            bool fish=town.Voyage==RiverRun.Catch, boards=town.Voyage==RiverRun.Boards;
            if(freightFish.gameObject.activeSelf!=fish) freightFish.gameObject.SetActive(fish);
            if(portBoard.gameObject.activeSelf!=boards)
            {
                portBoard.gameObject.SetActive(boards);
                starboardBoard.gameObject.SetActive(boards);
            }
        }
    }
}
